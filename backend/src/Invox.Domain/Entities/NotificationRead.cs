using Invox.Domain.Common;

namespace Invox.Domain.Entities;

/// <summary>
/// Tracks the independent read status of a notification for a specific founder administrator.
/// </summary>
public class NotificationRead : BaseEntity, IAggregateRoot
{
    public Guid NotificationId { get; private set; }
    public Guid FounderUserId { get; private set; }
    public bool IsRead { get; private set; }
    public DateTime? ReadAtUtc { get; private set; }

    // Required for EF Core
    private NotificationRead() { }

    public NotificationRead(
        Guid notificationId,
        Guid founderUserId,
        bool isRead = true,
        DateTime? readAtUtc = null)
    {
        NotificationId = notificationId;
        FounderUserId = founderUserId;
        IsRead = isRead;
        ReadAtUtc = readAtUtc ?? (isRead ? DateTime.UtcNow : null);
        CreatedAtUtc = DateTime.UtcNow;
    }

    public void MarkAsRead(DateTime readAtUtc)
    {
        IsRead = true;
        ReadAtUtc = readAtUtc;
        UpdatedAtUtc = DateTime.UtcNow;
    }

    public void MarkAsUnread()
    {
        IsRead = false;
        ReadAtUtc = null;
        UpdatedAtUtc = DateTime.UtcNow;
    }
}
