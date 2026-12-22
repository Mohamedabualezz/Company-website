using Invox.Domain.Common;

namespace Invox.Domain.Entities;

/// <summary>
/// Represents an internal administrative note on a client's profile.
/// Notes are strictly internal to founders and administrators and never exposed to clients.
/// </summary>
public class ClientNote : BaseEntity
{
    public Guid ClientId { get; private set; }
    public Client? Client { get; private set; }
    public string Content { get; private set; } = string.Empty;
    public string? AuthorEmail { get; private set; }

    // Required for EF Core
    private ClientNote() { }

    public ClientNote(
        Guid clientId,
        string content,
        string? authorEmail = null)
    {
        ClientId = clientId;
        Content = content.Trim();
        AuthorEmail = string.IsNullOrWhiteSpace(authorEmail) ? null : authorEmail.Trim();
        CreatedAtUtc = DateTime.UtcNow;
    }

    public void UpdateContent(string content)
    {
        Content = content.Trim();
        UpdatedAtUtc = DateTime.UtcNow;
    }

    public void ReassignToClient(Guid targetClientId)
    {
        ClientId = targetClientId;
        UpdatedAtUtc = DateTime.UtcNow;
    }
}
