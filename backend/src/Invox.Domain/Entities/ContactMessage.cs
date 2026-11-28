using Invox.Domain.Common;
using Invox.Domain.Enums;

namespace Invox.Domain.Entities;

/// <summary>
/// Represents a direct communication message submitted through the Contact page form.
/// </summary>
public class ContactMessage : BaseEntity, IAggregateRoot
{
    public string FullName { get; private set; } = string.Empty;
    public string Email { get; private set; } = string.Empty;
    public string? Phone { get; private set; }
    public string Subject { get; private set; } = string.Empty;
    public string Message { get; private set; } = string.Empty;
    public ContactMessageStatus Status { get; private set; } = ContactMessageStatus.Unread;

    // Required for EF Core
    private ContactMessage() { }

    public ContactMessage(
        string fullName,
        string email,
        string subject,
        string message,
        string? phone = null)
    {
        FullName = fullName;
        Email = email;
        Subject = subject;
        Message = message;
        Phone = phone;
        Status = ContactMessageStatus.Unread;
        CreatedAtUtc = DateTime.UtcNow;
    }

    public void MarkAsRead()
    {
        if (Status == ContactMessageStatus.Unread)
        {
            Status = ContactMessageStatus.Read;
            UpdatedAtUtc = DateTime.UtcNow;
        }
    }

    public void UpdateStatus(ContactMessageStatus newStatus)
    {
        Status = newStatus;
        UpdatedAtUtc = DateTime.UtcNow;
    }
}
