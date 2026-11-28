namespace Invox.Application.Common.Models;

/// <summary>
/// Safe, sanitized real-time notification payload broadcast to connected founders via SignalR.
/// </summary>
public class NotificationDto
{
    public Guid Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;
    public string NotificationType { get; set; } = string.Empty;
    public string? RelatedEntityId { get; set; }
    public DateTime CreatedAtUtc { get; set; }
}
