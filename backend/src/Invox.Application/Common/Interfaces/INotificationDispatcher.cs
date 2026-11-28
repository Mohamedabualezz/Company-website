using Invox.Domain.Entities;

namespace Invox.Application.Common.Interfaces;

/// <summary>
/// Dispatches real-time notifications to connected clients (e.g. SignalR) safely after database commit.
/// </summary>
public interface INotificationDispatcher
{
    Task BroadcastProjectRequestNotificationAsync(Notification notification, CancellationToken cancellationToken = default);
    Task BroadcastContactMessageNotificationAsync(Notification notification, CancellationToken cancellationToken = default);
}
