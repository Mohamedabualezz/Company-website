using Invox.Application.Common.Interfaces;
using Invox.Application.Common.Models;
using Invox.Domain.Entities;
using Invox.Infrastructure.Hubs;
using Microsoft.AspNetCore.SignalR;
using Microsoft.Extensions.Logging;

namespace Invox.Infrastructure.Services;

public class SignalRNotificationDispatcher : INotificationDispatcher
{
    private readonly IHubContext<DashboardHub, IDashboardClient> _hubContext;
    private readonly ILogger<SignalRNotificationDispatcher> _logger;

    public SignalRNotificationDispatcher(
        IHubContext<DashboardHub, IDashboardClient> hubContext,
        ILogger<SignalRNotificationDispatcher> logger)
    {
        _hubContext = hubContext;
        _logger = logger;
    }

    public async Task BroadcastProjectRequestNotificationAsync(Notification notification, CancellationToken cancellationToken = default)
    {
        try
        {
            var dto = new NotificationDto
            {
                Id = notification.Id,
                Title = notification.Title,
                Message = notification.Message,
                NotificationType = notification.NotificationType.ToString(),
                RelatedEntityId = notification.RelatedEntityId,
                CreatedAtUtc = notification.CreatedAtUtc
            };

            await _hubContext.Clients.Group(DashboardHub.FoundersGroup).NewProjectRequestReceived(dto);
            _logger.LogInformation("SignalR event 'NewProjectRequestReceived' broadcast for notification {Id} (Entity: {EntityId})", 
                notification.Id, notification.RelatedEntityId);
        }
        catch (Exception ex)
        {
            // SignalR failure must never impact the customer response or persisted data
            _logger.LogError(ex, "Failed to broadcast SignalR event 'NewProjectRequestReceived' for notification {Id}. Data remains safely persisted in database.", notification.Id);
        }
    }

    public async Task BroadcastContactMessageNotificationAsync(Notification notification, CancellationToken cancellationToken = default)
    {
        try
        {
            var dto = new NotificationDto
            {
                Id = notification.Id,
                Title = notification.Title,
                Message = notification.Message,
                NotificationType = notification.NotificationType.ToString(),
                RelatedEntityId = notification.RelatedEntityId,
                CreatedAtUtc = notification.CreatedAtUtc
            };

            await _hubContext.Clients.Group(DashboardHub.FoundersGroup).NewContactMessageReceived(dto);
            _logger.LogInformation("SignalR event 'NewContactMessageReceived' broadcast for notification {Id} (Entity: {EntityId})", 
                notification.Id, notification.RelatedEntityId);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to broadcast SignalR event 'NewContactMessageReceived' for notification {Id}. Data remains safely persisted in database.", notification.Id);
        }
    }
}
