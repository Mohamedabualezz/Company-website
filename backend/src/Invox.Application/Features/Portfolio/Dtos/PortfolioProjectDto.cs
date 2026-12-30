namespace Invox.Application.Features.Portfolio.Dtos;

/// <summary>
/// Public read-only projection of a published portfolio case study.
/// </summary>
public class PortfolioProjectDto
{
    public Guid Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Slug { get; set; } = string.Empty;
    public string ShortDescription { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string Category { get; set; } = string.Empty;
    public List<string> Technologies { get; set; } = [];
    public string ThumbnailUrl { get; set; } = string.Empty;
    public List<string> GalleryImages { get; set; } = [];
    public string? ProjectUrl { get; set; }
    public bool IsFeatured { get; set; }
    public int DisplayOrder { get; set; }
    public DateTime CreatedAtUtc { get; set; }
}
