using Invox.Domain.Common;

namespace Invox.Domain.Entities;

/// <summary>
/// Represents a featured client or partner organization displayed on the public "Our Clients" showcase page.
/// Managed by founder administrators.
/// </summary>
public class ShowcaseClient : BaseEntity, IAggregateRoot
{
    public string Name { get; private set; } = string.Empty;
    public string? Description { get; private set; }
    public string LogoUrl { get; private set; } = string.Empty;
    public string? WebsiteUrl { get; private set; }
    public int DisplayOrder { get; private set; }
    public bool IsPublished { get; private set; } = true;

    // Required for EF Core
    private ShowcaseClient() { }

    public ShowcaseClient(
        string name,
        string? logoUrl = null,
        string? description = null,
        string? websiteUrl = null,
        int displayOrder = 0,
        bool isPublished = true)
    {
        Name = name.Trim();
        LogoUrl = string.IsNullOrWhiteSpace(logoUrl) ? string.Empty : logoUrl.Trim();
        Description = string.IsNullOrWhiteSpace(description) ? null : description.Trim();
        WebsiteUrl = string.IsNullOrWhiteSpace(websiteUrl) ? null : websiteUrl.Trim();
        DisplayOrder = displayOrder;
        IsPublished = isPublished;
        CreatedAtUtc = DateTime.UtcNow;
    }

    public void Update(
        string name,
        string? logoUrl,
        string? description,
        string? websiteUrl,
        int displayOrder,
        bool isPublished)
    {
        Name = name.Trim();
        LogoUrl = string.IsNullOrWhiteSpace(logoUrl) ? string.Empty : logoUrl.Trim();
        Description = string.IsNullOrWhiteSpace(description) ? null : description.Trim();
        WebsiteUrl = string.IsNullOrWhiteSpace(websiteUrl) ? null : websiteUrl.Trim();
        DisplayOrder = displayOrder;
        IsPublished = isPublished;
        UpdatedAtUtc = DateTime.UtcNow;
    }
}
