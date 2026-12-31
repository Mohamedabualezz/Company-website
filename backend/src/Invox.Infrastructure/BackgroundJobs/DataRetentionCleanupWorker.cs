using Invox.Domain.Enums;
using Invox.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace Invox.Infrastructure.BackgroundJobs;

/// <summary>
/// Periodically purges expired OTPs, stale OAuth transaction/exchange records, and aged sent OutboxEmails
/// to keep database tables lean and performant.
/// </summary>
public sealed class DataRetentionCleanupWorker : BackgroundService
{
    private static readonly TimeSpan Interval = TimeSpan.FromHours(6);
    private readonly IServiceScopeFactory _scopeFactory;
    private readonly ILogger<DataRetentionCleanupWorker> _logger;

    public DataRetentionCleanupWorker(
        IServiceScopeFactory scopeFactory,
        ILogger<DataRetentionCleanupWorker> logger)
    {
        _scopeFactory = scopeFactory;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        // Initial delay avoids adding work during startup
        try
        {
            await Task.Delay(TimeSpan.FromMinutes(2), stoppingToken);
        }
        catch (OperationCanceledException)
        {
            return;
        }

        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                await CleanupExpiredRecordsAsync(stoppingToken);
            }
            catch (OperationCanceledException)
            {
                return;
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "DataRetentionCleanupWorker cycle failed.");
            }

            try
            {
                await Task.Delay(Interval, stoppingToken);
            }
            catch (OperationCanceledException)
            {
                return;
            }
        }
    }

    private async Task CleanupExpiredRecordsAsync(CancellationToken cancellationToken)
    {
        using var scope = _scopeFactory.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        var now = DateTime.UtcNow;

        var otpCutoff = now.AddDays(-7);
        var oauthCutoff = now.AddDays(-1);
        var outboxCutoff = now.AddDays(-30);

        var deletedOtps = await db.PasswordResetOtps
            .Where(o => o.ExpiresAtUtc < otpCutoff)
            .ExecuteDeleteAsync(cancellationToken);

        var deletedOAuthTx = await db.OAuthAuthTransactions
            .Where(t => t.ExpiresAtUtc < oauthCutoff)
            .ExecuteDeleteAsync(cancellationToken);

        var deletedOAuthCodes = await db.OAuthExchangeCodes
            .Where(c => c.ExpiresAtUtc < oauthCutoff)
            .ExecuteDeleteAsync(cancellationToken);

        var deletedEmails = await db.OutboxEmails
            .Where(e => e.Status == OutboxEmailStatus.Sent && e.SentAtUtc != null && e.SentAtUtc < outboxCutoff)
            .ExecuteDeleteAsync(cancellationToken);

        if (deletedOtps + deletedOAuthTx + deletedOAuthCodes + deletedEmails > 0)
        {
            _logger.LogInformation(
                "DataRetentionCleanupWorker pruned {Otps} OTPs, {OAuthTx} OAuth transactions, {OAuthCodes} exchange codes, and {Emails} aged sent emails.",
                deletedOtps, deletedOAuthTx, deletedOAuthCodes, deletedEmails);
        }
    }
}
