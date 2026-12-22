using Invox.Domain.Common;

namespace Invox.Domain.Entities;

/// <summary>
/// Represents a direct message between a registered client and founder administrators.
/// </summary>
public class ClientMessage : BaseEntity
{
    public Guid ClientId { get; private set; }
    public Client? Client { get; private set; }

    public Guid? ProjectRequestId { get; private set; }
    public ProjectRequest? ProjectRequest { get; private set; }

    public string SenderRole { get; private set; } = "Client"; // "Client" | "Admin"
    public string SenderName { get; private set; } = string.Empty;
    public string? Subject { get; private set; }
    public string Body { get; private set; } = string.Empty;
    public bool IsReadByAdmin { get; private set; }
    public bool IsReadByClient { get; private set; }

    // Required for EF Core
    private ClientMessage() { }

    public ClientMessage(
        Guid clientId,
        string senderRole,
        string senderName,
        string body,
        string? subject = null,
        Guid? projectRequestId = null)
    {
        ClientId = clientId;
        SenderRole = string.Equals(senderRole, "Admin", StringComparison.OrdinalIgnoreCase) ? "Admin" : "Client";
        SenderName = senderName.Trim();
        Subject = string.IsNullOrWhiteSpace(subject) ? null : subject.Trim();
        Body = body.Trim();
        ProjectRequestId = projectRequestId;
        IsReadByAdmin = SenderRole == "Admin";
        IsReadByClient = SenderRole == "Client";
        CreatedAtUtc = DateTime.UtcNow;
    }

    public void MarkReadByAdmin()
    {
        if (!IsReadByAdmin)
        {
            IsReadByAdmin = true;
            UpdatedAtUtc = DateTime.UtcNow;
        }
    }

    public void MarkReadByClient()
    {
        if (!IsReadByClient)
        {
            IsReadByClient = true;
            UpdatedAtUtc = DateTime.UtcNow;
        }
    }

    public void ReassignToClient(Guid newClientId)
    {
        ClientId = newClientId;
        UpdatedAtUtc = DateTime.UtcNow;
    }
}
