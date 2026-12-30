using Invox.Domain.Common;

namespace Invox.Domain.Entities;

/// <summary>
/// Represents a strategic, technology, or business partner displayed in the public "Our Partners" 3D showcase.
/// Managed by founder administrators.
/// </summary>
public class Partner : BaseEntity, IAggregateRoot
{
    public string Name { get; private set; } = string.Empty;
    public string? TagAr { get; private set; }
    public string? TagEn { get; private set; }
    public string? Description { get; private set; }
    public string LogoUrl { get; private set; } = string.Empty;
    public int DisplayOrder { get; private set; }
    public bool IsPublished { get; private set; } = true;

    // Required for EF Core
    private Partner() { }

    public Partner(
        string name,
        string? tagAr = null,
        string? tagEn = null,
        string? description = null,
        string? logoUrl = null,
        int displayOrder = 0,
        bool isPublished = true)
    {
        ApplyValues(name, tagAr, tagEn, description, logoUrl, displayOrder, isPublished);
        CreatedAtUtc = DateTime.UtcNow;
    }

    public void Update(
        string name,
        string? tagAr,
        string? tagEn,
        string? description,
        string? logoUrl,
        int displayOrder,
        bool isPublished)
    {
        ApplyValues(name, tagAr, tagEn, description, logoUrl, displayOrder, isPublished);
        UpdatedAtUtc = DateTime.UtcNow;
    }

    private void ApplyValues(
        string name,
        string? tagAr,
        string? tagEn,
        string? description,
        string? logoUrl,
        int displayOrder,
        bool isPublished)
    {
        if (string.IsNullOrWhiteSpace(name) || name.Trim().Length < 2)
        {
            throw new ArgumentException("Partner name must be at least 2 characters long.", nameof(name));
        }

        Name = name.Trim();
        TagAr = string.IsNullOrWhiteSpace(tagAr) ? null : tagAr.Trim();
        TagEn = string.IsNullOrWhiteSpace(tagEn) ? null : tagEn.Trim();
        Description = string.IsNullOrWhiteSpace(description) ? null : description.Trim();
        LogoUrl = string.IsNullOrWhiteSpace(logoUrl) ? string.Empty : logoUrl.Trim();
        DisplayOrder = Math.Max(0, displayOrder);
        IsPublished = isPublished;
    }
}
