using System.Net;
using System.Text.Json;
using Invox.Application.Common.Interfaces;
using Invox.Application.Common.Models;
using Invox.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using WebPush;

namespace Invox.Infrastructure.Services;

public class WebPushService : IWebPushService
{
    private static readonly JsonSerializerOptions PayloadJsonOptions = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase
    };

    private readonly IApplicationDbContext _context;
    private readonly WebPushOptions _options;
    private readonly ILogger<WebPushService> _logger;

    public WebPushService(
        IApplicationDbContext context,
        IOptions<WebPushOptions> options,
        ILogger<WebPushService> logger)
    {
        _context = context;
        _options = options.Value;
        _logger = logger;
    }

    public bool IsConfigured => _options.IsConfigured;

    public string? PublicKey => _options.IsConfigured ? _options.PublicKey.Trim() : null;

    public async Task SaveSubscriptionAsync(
        Guid userId,
        Guid? clientId,
        string audienceRole,
        PushSubscriptionRequestDto dto,
        string? userAgent = null,
        CancellationToken cancellationToken = default)
    {
        ValidateEndpoint(dto.Endpoint);

        var trimmedEndpoint = dto.Endpoint.Trim();
        var endpointHash = UserPushSubscription.ComputeEndpointHash(trimmedEndpoint);

        var existing = await _context.PushSubscriptions
            .FirstOrDefaultAsync(s => s.EndpointHash == endpointHash, cancellationToken);

        if (existing != null)
        {
            existing.UpdateBinding(
                userId: userId,
                clientId: clientId,
                audienceRole: audienceRole,
                p256dh: dto.Keys.P256dh,
                auth: dto.Keys.Auth,
                userAgent: userAgent);
        }
        else
        {
            var subscription = new UserPushSubscription(
                userId: userId,
                clientId: clientId,
                audienceRole: audienceRole,
                endpoint: trimmedEndpoint,
                p256dh: dto.Keys.P256dh,
                auth: dto.Keys.Auth,
                userAgent: userAgent);

            _context.PushSubscriptions.Add(subscription);
        }

        await _context.SaveChangesAsync(cancellationToken);

        _logger.LogInformation("Saved Web Push subscription for User {UserId} (Role: {Role}).", userId, audienceRole);
    }

    public async Task<bool> RemoveSubscriptionAsync(
        Guid userId,
        string endpoint,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(endpoint))
        {
            return false;
        }

        var endpointHash = UserPushSubscription.ComputeEndpointHash(endpoint);
        var existing = await _context.PushSubscriptions
            .FirstOrDefaultAsync(s => s.EndpointHash == endpointHash && s.UserId == userId, cancellationToken);

        if (existing == null)
        {
            return false;
        }

        _context.PushSubscriptions.Remove(existing);
        await _context.SaveChangesAsync(cancellationToken);

        _logger.LogInformation("Removed Web Push subscription for User {UserId}.", userId);
        return true;
    }

    public async Task<PushStatusResponseDto> GetStatusAsync(
        Guid userId,
        string? endpoint = null,
        CancellationToken cancellationToken = default)
    {
        var userSubscriptions = await _context.PushSubscriptions
            .AsNoTracking()
            .Where(s => s.UserId == userId)
            .Select(s => s.EndpointHash)
            .ToListAsync(cancellationToken);

        bool isSubscribed;
        if (!string.IsNullOrWhiteSpace(endpoint))
        {
            var endpointHash = UserPushSubscription.ComputeEndpointHash(endpoint);
            isSubscribed = userSubscriptions.Contains(endpointHash);
        }
        else
        {
            isSubscribed = userSubscriptions.Count > 0;
        }

        return new PushStatusResponseDto
        {
            Enabled = _options.IsConfigured,
            IsSubscribed = isSubscribed,
            DeviceCount = userSubscriptions.Count
        };
    }

    public async Task SendToFoundersAsync(
        WebPushPayload payload,
        CancellationToken cancellationToken = default)
    {
        if (!_options.IsConfigured)
        {
            return;
        }

        var subscriptions = await _context.PushSubscriptions
            .Where(s => s.AudienceRole == "Founder")
            .ToListAsync(cancellationToken);

        await SendBatchAsync(subscriptions, payload, "Founders", cancellationToken);
    }

    public async Task SendToClientAsync(
        Guid clientId,
        WebPushPayload payload,
        CancellationToken cancellationToken = default)
    {
        if (!_options.IsConfigured)
        {
            return;
        }

        var subscriptions = await _context.PushSubscriptions
            .Where(s => s.AudienceRole == "Client" && s.ClientId == clientId)
            .ToListAsync(cancellationToken);

        await SendBatchAsync(subscriptions, payload, $"Client:{clientId}", cancellationToken);
    }

    public async Task<int> SendToUserAsync(
        Guid userId,
        WebPushPayload payload,
        CancellationToken cancellationToken = default)
    {
        if (!_options.IsConfigured)
        {
            return 0;
        }

        var subscriptions = await _context.PushSubscriptions
            .Where(s => s.UserId == userId)
            .ToListAsync(cancellationToken);

        return await SendBatchAsync(subscriptions, payload, $"User:{userId}", cancellationToken);
    }

    private async Task<int> SendBatchAsync(
        List<UserPushSubscription> subscriptions,
        WebPushPayload payload,
        string targetLabel,
        CancellationToken cancellationToken)
    {
        if (subscriptions.Count == 0)
        {
            return 0;
        }

        var jsonPayload = JsonSerializer.Serialize(payload, PayloadJsonOptions);
        var vapidDetails = new VapidDetails(
            subject: _options.Subject.Trim(),
            publicKey: _options.PublicKey.Trim(),
            privateKey: _options.PrivateKey.Trim());

        var client = new WebPushClient();
        var deliveredCount = 0;
        var hasChanges = false;
        var staleSubscriptions = new List<UserPushSubscription>();
        var now = DateTime.UtcNow;

        foreach (var sub in subscriptions)
        {
            cancellationToken.ThrowIfCancellationRequested();

            try
            {
                var pushSub = new PushSubscription(sub.Endpoint, sub.P256dh, sub.Auth);
                await client.SendNotificationAsync(pushSub, jsonPayload, vapidDetails);
                sub.MarkUsed(now);
                deliveredCount++;
                hasChanges = true;
            }
            catch (WebPushException ex) when (ex.StatusCode is HttpStatusCode.Gone or HttpStatusCode.NotFound)
            {
                _logger.LogInformation("Pruning expired Web Push subscription {Id} (HTTP {StatusCode}).", sub.Id, (int)ex.StatusCode);
                staleSubscriptions.Add(sub);
                hasChanges = true;
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Failed to deliver Web Push notification to subscription {Id} for target {Target}.", sub.Id, targetLabel);
            }
        }

        if (staleSubscriptions.Count > 0)
        {
            _context.PushSubscriptions.RemoveRange(staleSubscriptions);
        }

        if (hasChanges)
        {
            try
            {
                await _context.SaveChangesAsync(cancellationToken);
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Failed to persist Web Push subscription updates after delivery to {Target}.", targetLabel);
            }
        }

        _logger.LogInformation("Web Push delivery to {Target}: {Delivered}/{Total} succeeded, {Pruned} pruned.",
            targetLabel, deliveredCount, subscriptions.Count, staleSubscriptions.Count);

        return deliveredCount;
    }

    private static readonly string[] AllowedPushHostSuffixes =
    [
        ".googleapis.com",
        ".push.services.mozilla.com",
        ".notify.windows.com",
        ".push.apple.com",
        ".wns.windows.com"
    ];

    private static void ValidateEndpoint(string endpoint)
    {
        if (string.IsNullOrWhiteSpace(endpoint) ||
            !Uri.TryCreate(endpoint.Trim(), UriKind.Absolute, out var uri))
        {
            throw new ArgumentException("Invalid push subscription endpoint URL.", nameof(endpoint));
        }

        if (!string.Equals(uri.Scheme, Uri.UriSchemeHttps, StringComparison.OrdinalIgnoreCase))
        {
            throw new ArgumentException("Push subscription endpoint must use HTTPS.", nameof(endpoint));
        }

        var host = uri.Host.ToLowerInvariant();
        var isAllowed = host == "fcm.googleapis.com"
            || host == "android.googleapis.com"
            || AllowedPushHostSuffixes.Any(suffix => host.EndsWith(suffix, StringComparison.OrdinalIgnoreCase));

        if (!isAllowed)
        {
            throw new ArgumentException("Push subscription host is not a supported Web Push service.", nameof(endpoint));
        }
    }
}
