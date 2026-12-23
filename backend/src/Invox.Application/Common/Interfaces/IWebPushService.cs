using Invox.Application.Common.Models;

namespace Invox.Application.Common.Interfaces;

/// <summary>
/// Manages browser Web Push (VAPID) subscriptions and dispatches push notifications to founders and clients.
/// Delivery failures are caught and logged without interrupting primary request flows.
/// </summary>
public interface IWebPushService
{
    bool IsConfigured { get; }
    string? PublicKey { get; }

    Task SaveSubscriptionAsync(
        Guid userId,
        Guid? clientId,
        string audienceRole,
        PushSubscriptionRequestDto dto,
        string? userAgent = null,
        CancellationToken cancellationToken = default);

    Task<bool> RemoveSubscriptionAsync(
        Guid userId,
        string endpoint,
        CancellationToken cancellationToken = default);

    Task<PushStatusResponseDto> GetStatusAsync(
        Guid userId,
        string? endpoint = null,
        CancellationToken cancellationToken = default);

    Task SendToFoundersAsync(
        WebPushPayload payload,
        CancellationToken cancellationToken = default);

    Task SendToClientAsync(
        Guid clientId,
        WebPushPayload payload,
        CancellationToken cancellationToken = default);

    Task<int> SendToUserAsync(
        Guid userId,
        WebPushPayload payload,
        CancellationToken cancellationToken = default);
}
