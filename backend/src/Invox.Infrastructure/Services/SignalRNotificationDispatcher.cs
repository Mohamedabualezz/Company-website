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
    private readonly IWebPushService _webPushService;
    private readonly ILogger<SignalRNotificationDispatcher> _logger;

    public SignalRNotificationDispatcher(
        IHubContext<DashboardHub, IDashboardClient> hubContext,
        IWebPushService webPushService,
        ILogger<SignalRNotificationDispatcher> logger)
    {
        _hubContext = hubContext;
        _webPushService = webPushService;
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

        try
        {
            var targetUrl = string.IsNullOrWhiteSpace(notification.RelatedEntityId)
                ? "/admin/project-requests"
                : $"/admin/project-requests/{Uri.EscapeDataString(notification.RelatedEntityId)}";

            await _webPushService.SendToFoundersAsync(new WebPushPayload
            {
                Title = notification.Title,
                Body = notification.Message,
                Url = targetUrl,
                Tag = $"project-request-{notification.RelatedEntityId ?? notification.Id.ToString()}",
                Type = "project-request",
                EntityId = notification.RelatedEntityId,
                CreatedAtUtc = notification.CreatedAtUtc
            }, cancellationToken);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to send Web Push notification to founders for project request notification {Id}.", notification.Id);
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

        try
        {
            var isClientPortalMessage = notification.NotificationType == Invox.Domain.Enums.NotificationType.ClientMessageReceived;
            var targetUrl = isClientPortalMessage && !string.IsNullOrWhiteSpace(notification.RelatedEntityId)
                ? $"/admin/clients/{Uri.EscapeDataString(notification.RelatedEntityId)}"
                : (!string.IsNullOrWhiteSpace(notification.RelatedEntityId)
                    ? $"/admin/contact-messages?id={Uri.EscapeDataString(notification.RelatedEntityId)}"
                    : "/admin/contact-messages");

            await _webPushService.SendToFoundersAsync(new WebPushPayload
            {
                Title = notification.Title,
                Body = notification.Message,
                Url = targetUrl,
                Tag = $"contact-message-{notification.RelatedEntityId ?? notification.Id.ToString()}",
                Type = isClientPortalMessage ? "client-portal-message" : "contact-message",
                EntityId = notification.RelatedEntityId,
                CreatedAtUtc = notification.CreatedAtUtc
            }, cancellationToken);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to send Web Push notification to founders for contact message notification {Id}.", notification.Id);
        }
    }
}
