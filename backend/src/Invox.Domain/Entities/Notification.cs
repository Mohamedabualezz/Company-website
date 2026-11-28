using Invox.Domain.Common;
using Invox.Domain.Enums;

namespace Invox.Domain.Entities;

/// <summary>
/// Represents a persistent notification visible to founder administrators.
/// Individual read state is tracked separately per founder via <see cref="NotificationRead"/>.
/// </summary>
public class Notification : BaseEntity, IAggregateRoot
{
    public string Title { get; private set; } = string.Empty;
    public string Message { get; private set; } = string.Empty;
    public NotificationType NotificationType { get; private set; } = NotificationType.System;
    public string? RelatedEntityId { get; private set; }

    // Required for EF Core
    private Notification() { }

    public Notification(
        string title,
        string message,
        NotificationType notificationType,
        string? relatedEntityId = null)
    {
        Title = title;
        Message = message;
        NotificationType = notificationType;
        RelatedEntityId = relatedEntityId;
        CreatedAtUtc = DateTime.UtcNow;
    }
}
