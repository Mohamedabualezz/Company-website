namespace Invox.Application.Features.Admin.Notifications.Dtos;

public class AdminNotificationDto
{
    public Guid Id { get; init; }
    public string Title { get; init; } = string.Empty;
    public string Message { get; init; } = string.Empty;
    public string NotificationType { get; init; } = string.Empty;
    public string? RelatedEntityId { get; init; }
    public DateTime CreatedAtUtc { get; init; }
    public bool IsRead { get; init; }
    public DateTime? ReadAtUtc { get; init; }
}
