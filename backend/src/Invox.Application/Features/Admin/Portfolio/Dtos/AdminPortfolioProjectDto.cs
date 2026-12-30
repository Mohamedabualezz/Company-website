namespace Invox.Application.Features.Admin.Portfolio.Dtos;

public class AdminPortfolioProjectDto
{
    public Guid Id { get; init; }
    public string Title { get; init; } = string.Empty;
    public string Slug { get; init; } = string.Empty;
    public string ShortDescription { get; init; } = string.Empty;
    public string Description { get; init; } = string.Empty;
    public string Category { get; init; } = string.Empty;
    public IReadOnlyList<string> Technologies { get; init; } = [];
    public string ThumbnailUrl { get; init; } = string.Empty;
    public IReadOnlyList<string> GalleryImages { get; init; } = [];
    public string? ProjectUrl { get; init; }
    public bool IsFeatured { get; init; }
    public int DisplayOrder { get; init; }
    public bool IsPublished { get; init; }
    public DateTime CreatedAtUtc { get; init; }
    public DateTime? UpdatedAtUtc { get; init; }
}
