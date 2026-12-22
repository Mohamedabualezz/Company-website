using Invox.Domain.Common;

namespace Invox.Domain.Entities;

/// <summary>
/// Represents an identified customer or client organization that submits project inquiries.
/// </summary>
public class Client : BaseEntity, IAggregateRoot
{
    public string FullName { get; private set; } = string.Empty;
    public string Email { get; private set; } = string.Empty;
    public string Phone { get; private set; } = string.Empty;
    public string? CompanyName { get; private set; }
    public string? AvatarUrl { get; private set; }

    private readonly List<ProjectRequest> _projectRequests = [];
    public IReadOnlyCollection<ProjectRequest> ProjectRequests => _projectRequests.AsReadOnly();

    private readonly List<ClientNote> _notes = [];
    public IReadOnlyCollection<ClientNote> Notes => _notes.AsReadOnly();

    private readonly List<ClientMessage> _messages = [];
    public IReadOnlyCollection<ClientMessage> Messages => _messages.AsReadOnly();

    // Required for EF Core
    private Client() { }

    public Client(
        string fullName,
        string email,
        string phone,
        string? companyName = null)
    {
        FullName = fullName.Trim();
        Email = email.Trim().ToLowerInvariant();
        Phone = phone.Trim();
        CompanyName = string.IsNullOrWhiteSpace(companyName) ? null : companyName.Trim();
        CreatedAtUtc = DateTime.UtcNow;
    }

    public void UpdateDetails(string? fullName, string? phone, string? companyName)
    {
        if (!string.IsNullOrWhiteSpace(fullName))
        {
            FullName = fullName.Trim();
        }

        if (!string.IsNullOrWhiteSpace(phone))
        {
            Phone = phone.Trim();
        }

        if (companyName != null)
        {
            CompanyName = string.IsNullOrWhiteSpace(companyName) ? null : companyName.Trim();
        }

        UpdatedAtUtc = DateTime.UtcNow;
    }

    public void AddNote(ClientNote note)
    {
        _notes.Add(note);
    }

    public void UpdateAvatar(string? avatarUrl)
    {
        AvatarUrl = string.IsNullOrWhiteSpace(avatarUrl) ? null : avatarUrl.Trim();
        UpdatedAtUtc = DateTime.UtcNow;
    }
}
