using System.Net;
using System.Text.RegularExpressions;
using Invox.Application.Common.Interfaces;
using Invox.Application.Common.Models;
using Invox.Domain.Entities;
using Invox.Domain.Enums;
using Invox.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace Invox.Infrastructure.BackgroundJobs;

/// <summary>
/// Background worker implementing the Outbox Pattern for reliable, asynchronous email dispatching.
/// Features atomic database claiming, bounded exponential backoff retries, and stale claim recovery.
/// </summary>
public class OutboxEmailBackgroundWorker : BackgroundService
{
    private readonly IServiceScopeFactory _scopeFactory;
    private readonly EmailOptions _options;
    private readonly ILogger<OutboxEmailBackgroundWorker> _logger;

    public OutboxEmailBackgroundWorker(
        IServiceScopeFactory scopeFactory,
        IOptions<EmailOptions> options,
        ILogger<OutboxEmailBackgroundWorker> logger)
    {
        _scopeFactory = scopeFactory;
        _options = options.Value;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _logger.LogInformation("OutboxEmailBackgroundWorker started. Polling every {Interval}s (Batch: {Batch}, MaxRetries: {MaxRetries}).",
            _options.PollingIntervalSeconds, _options.BatchSize, _options.MaxRetryAttempts);

        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                await ProcessPendingEmailsAsync(stoppingToken);
            }
            catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
            {
                break;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unexpected exception occurred in OutboxEmailBackgroundWorker cycle.");
            }

            try
            {
                var delay = Math.Max(1, _options.PollingIntervalSeconds);
                await Task.Delay(TimeSpan.FromSeconds(delay), stoppingToken);
            }
            catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
            {
                break;
            }
        }

        _logger.LogInformation("OutboxEmailBackgroundWorker gracefully stopped.");
    }

    public async Task ProcessPendingEmailsAsync(CancellationToken cancellationToken = default)
    {
        using var scope = _scopeFactory.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        var emailSender = scope.ServiceProvider.GetRequiredService<IEmailSender>();
        var dateTimeProvider = scope.ServiceProvider.GetRequiredService<IDateTimeProvider>();

        var now = dateTimeProvider.UtcNow;

        // 1. Recover stale in-flight claims (> 5 minutes old from a previous crashed process)
        // Increment RetryCount and mark permanently Failed after MaxRetryAttempts to stop poison-pill loops.
        var staleThreshold = now.AddMinutes(-5);
        await context.OutboxEmails
            .Where(e => e.Status == OutboxEmailStatus.Processing && e.UpdatedAtUtc < staleThreshold && e.RetryCount + 1 >= _options.MaxRetryAttempts)
            .ExecuteUpdateAsync(s => s
                .SetProperty(e => e.Status, OutboxEmailStatus.Failed)
                .SetProperty(e => e.RetryCount, e => e.RetryCount + 1)
                .SetProperty(e => e.ErrorMessage, "Email processing stalled and exceeded maximum retry attempts.")
                .SetProperty(e => e.UpdatedAtUtc, now), cancellationToken);

        await context.OutboxEmails
            .Where(e => e.Status == OutboxEmailStatus.Processing && e.UpdatedAtUtc < staleThreshold && e.RetryCount + 1 < _options.MaxRetryAttempts)
            .ExecuteUpdateAsync(s => s
                .SetProperty(e => e.Status, OutboxEmailStatus.Pending)
                .SetProperty(e => e.RetryCount, e => e.RetryCount + 1)
                .SetProperty(e => e.UpdatedAtUtc, now), cancellationToken);

        // 2. Query candidate pending email IDs ready for dispatch (status Pending, nextRetry null or past)
        var candidateIds = await context.OutboxEmails
            .AsNoTracking()
            .Where(e => e.Status == OutboxEmailStatus.Pending &&
                       (e.NextRetryAtUtc == null || e.NextRetryAtUtc <= now))
            .OrderBy(e => e.CreatedAtUtc)
            .Take(_options.BatchSize)
            .Select(e => e.Id)
            .ToListAsync(cancellationToken);

        if (candidateIds.Count == 0)
        {
            return;
        }

        // Check if SMTP or local pickup is configured before attempting delivery
        if (!emailSender.IsConfigured)
        {
            _logger.LogWarning("SMTP delivery is not configured (SmtpHost or PickupDirectory is unset). {Count} pending outbox emails remain queued safely in the database.", candidateIds.Count);
            return;
        }

        // 3. Atomically claim each candidate one-by-one to prevent concurrent duplicate delivery
        foreach (var emailId in candidateIds)
        {
            if (cancellationToken.IsCancellationRequested)
            {
                break;
            }

            // Atomic claim via ExecuteUpdateAsync: only one worker can transition from Pending to Processing
            var claimedCount = await context.OutboxEmails
                .Where(e => e.Id == emailId && e.Status == OutboxEmailStatus.Pending)
                .ExecuteUpdateAsync(s => s
                    .SetProperty(e => e.Status, OutboxEmailStatus.Processing)
                    .SetProperty(e => e.UpdatedAtUtc, now), cancellationToken);

            if (claimedCount == 0)
            {
                // Another concurrent worker claimed this email
                continue;
            }

            // Load the claimed email entity
            var email = await context.OutboxEmails.FirstOrDefaultAsync(e => e.Id == emailId, cancellationToken);
            if (email == null)
            {
                continue;
            }

            try
            {
                // Generate readable plain text fallback from the stored HTML body
                var plainTextFallback = BuildPlainTextFromHtml(email.Body);

                await emailSender.SendEmailAsync(
                    recipient: email.Recipient,
                    subject: email.Subject,
                    htmlBody: email.Body,
                    plainTextBody: plainTextFallback,
                    cancellationToken: cancellationToken);

                // Success: mark as Sent
                email.MarkAsSent(dateTimeProvider.UtcNow);
                await context.SaveChangesAsync(cancellationToken);

                _logger.LogInformation("Outbox email {Id} sent successfully to {Recipient}.", email.Id, email.Recipient);
            }
            catch (Exception ex)
            {
                var nextAttemptNumber = email.RetryCount + 1;

                if (nextAttemptNumber >= _options.MaxRetryAttempts)
                {
                    // Permanently failed after exhausting max retry attempts
                    email.MarkAsPermanentlyFailed(ex.Message);
                    _logger.LogError(ex, "Outbox email {Id} permanently failed after {Attempts} attempts. Recipient: {Recipient}",
                        email.Id, nextAttemptNumber, email.Recipient);
                }
                else
                {
                    // Calculate bounded exponential backoff: BaseDelay * 2^(retryCount)
                    var backoffFactor = Math.Pow(2, email.RetryCount);
                    var delaySeconds = Math.Min(
                        _options.BaseRetryDelaySeconds * backoffFactor,
                        _options.MaxRetryDelaySeconds);

                    var nextRetryTime = dateTimeProvider.UtcNow.AddSeconds(delaySeconds);
                    email.ScheduleRetry(ex.Message, nextRetryTime);

                    _logger.LogWarning("Outbox email {Id} delivery failed (attempt {Attempt}/{Max}). Rescheduled for {NextRetryUtc}. Error: {Error}",
                        email.Id, nextAttemptNumber, _options.MaxRetryAttempts, nextRetryTime, ex.Message);
                }

                await context.SaveChangesAsync(cancellationToken);
            }
        }
    }

    private static string BuildPlainTextFromHtml(string? html)
    {
        if (string.IsNullOrWhiteSpace(html))
        {
            return "Please view this message in an HTML-compatible email client.";
        }

        var withoutStyleScript = Regex.Replace(html, @"<(script|style)[^>]*>.*?</\1>", string.Empty, RegexOptions.IgnoreCase | RegexOptions.Singleline);
        var withBreaks = Regex.Replace(withoutStyleScript, @"<(br|/?p|/?div|/?tr|/?h[1-6]|li)[^>]*>", "\n", RegexOptions.IgnoreCase);
        var stripped = Regex.Replace(withBreaks, @"<[^>]+>", " ");
        var decoded = WebUtility.HtmlDecode(stripped);
        var normalizedLines = decoded
            .Split('\n')
            .Select(line => Regex.Replace(line, @"\s+", " ").Trim())
            .Where(line => !string.IsNullOrEmpty(line));

        var result = string.Join("\n", normalizedLines);
        return string.IsNullOrWhiteSpace(result)
            ? "Please view this message in an HTML-compatible email client."
            : result;
    }
}
