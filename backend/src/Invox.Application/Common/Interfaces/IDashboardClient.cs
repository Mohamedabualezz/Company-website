using Invox.Application.Common.Models;

namespace Invox.Application.Common.Interfaces;

/// <summary>
/// Strongly-typed client contract for SignalR events broadcast to connected founder dashboards.
/// </summary>
public interface IDashboardClient
{
    Task NewProjectRequestReceived(NotificationDto notification);
    Task NewContactMessageReceived(NotificationDto notification);
    Task ForceDisconnect(string reason);
}
