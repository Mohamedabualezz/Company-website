using Invox.Domain.Common;
using Invox.Domain.Enums;

namespace Invox.Domain.Entities;

/// <summary>
/// Represents a public portfolio project case study showcased on the website.
/// </summary>
public class PortfolioProject : BaseEntity, IAggregateRoot
{
    public string Title { get; private set; } = string.Empty;
    public string Slug { get; private set; } = string.Empty;
    public string ShortDescription { get; private set; } = string.Empty;
    public string Description { get; private set; } = string.Empty;
    public PortfolioCategory Category { get; private set; } = PortfolioCategory.Web;
    public List<string> Technologies { get; private set; } = [];
    public string ThumbnailUrl { get; private set; } = string.Empty;
    public List<string> GalleryImages { get; private set; } = [];
    public string? ProjectUrl { get; private set; }
    public bool IsFeatured { get; private set; }
    public int DisplayOrder { get; private set; }
    public bool IsPublished { get; private set; } = true;

    // Required for EF Core
    private PortfolioProject() { }

    public PortfolioProject(
        string title,
        string slug,
        string shortDescription,
        string description,
        PortfolioCategory category,
        IEnumerable<string>? technologies,
        string thumbnailUrl,
        IEnumerable<string>? galleryImages = null,
        string? projectUrl = null,
        bool isFeatured = false,
        int displayOrder = 0,
        bool isPublished = true)
    {
        Title = title;
        Slug = slug;
        ShortDescription = shortDescription;
        Description = description;
        Category = category;
        Technologies = technologies?.ToList() ?? [];
        ThumbnailUrl = thumbnailUrl;
        GalleryImages = galleryImages?.ToList() ?? [];
        ProjectUrl = projectUrl;
        IsFeatured = isFeatured;
        DisplayOrder = displayOrder;
        IsPublished = isPublished;
        CreatedAtUtc = DateTime.UtcNow;
    }

    public void Update(
        string title,
        string slug,
        string shortDescription,
        string description,
        PortfolioCategory category,
        IEnumerable<string>? technologies,
        string thumbnailUrl,
        IEnumerable<string>? galleryImages,
        string? projectUrl,
        bool isFeatured,
        int displayOrder,
        bool isPublished)
    {
        Title = title;
        Slug = slug;
        ShortDescription = shortDescription;
        Description = description;
        Category = category;
        Technologies = technologies?.ToList() ?? [];
        ThumbnailUrl = thumbnailUrl;
        GalleryImages = galleryImages?.ToList() ?? [];
        ProjectUrl = projectUrl;
        IsFeatured = isFeatured;
        DisplayOrder = displayOrder;
        IsPublished = isPublished;
        UpdatedAtUtc = DateTime.UtcNow;
    }
}
