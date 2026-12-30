using Invox.Application.Common.Interfaces;
using Invox.Application.Features.Portfolio.Dtos;
using Invox.Application.Features.Portfolio.Services;
using Invox.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace Invox.Infrastructure.Services;

public class PortfolioService : IPortfolioService
{
    private readonly IApplicationDbContext _context;

    public PortfolioService(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IReadOnlyList<PortfolioProjectDto>> GetPublishedProjectsAsync(
        string? category = null,
        CancellationToken cancellationToken = default)
    {
        var query = _context.PortfolioProjects
            .AsNoTracking()
            .Where(p => p.IsPublished);

        if (!string.IsNullOrWhiteSpace(category) && !string.Equals(category.Trim(), "All", StringComparison.OrdinalIgnoreCase))
        {
            if (Enum.TryParse<PortfolioCategory>(category.Trim(), ignoreCase: true, out var parsedCategory))
            {
                query = query.Where(p => p.Category == parsedCategory);
            }
            else
            {
                // If requested category does not exist, return empty list
                return Array.Empty<PortfolioProjectDto>();
            }
        }

        return await query
            .OrderBy(p => p.DisplayOrder)
            .ThenByDescending(p => p.CreatedAtUtc)
            .Select(p => new PortfolioProjectDto
            {
                Id = p.Id,
                Title = p.Title,
                Slug = p.Slug,
                ShortDescription = p.ShortDescription,
                Description = p.Description,
                Category = p.Category.ToString(),
                Technologies = p.Technologies,
                ThumbnailUrl = p.ThumbnailUrl,
                GalleryImages = p.GalleryImages,
                ProjectUrl = p.ProjectUrl,
                IsFeatured = p.IsFeatured,
                DisplayOrder = p.DisplayOrder,
                CreatedAtUtc = p.CreatedAtUtc
            })
            .ToListAsync(cancellationToken);
    }

    public async Task<PortfolioProjectDto?> GetPublishedProjectBySlugAsync(
        string slug,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(slug))
        {
            return null;
        }

        var normalizedSlug = slug.Trim().ToLowerInvariant();

        return await _context.PortfolioProjects
            .AsNoTracking()
            .Where(p => p.IsPublished && p.Slug.ToLower() == normalizedSlug)
            .Select(p => new PortfolioProjectDto
            {
                Id = p.Id,
                Title = p.Title,
                Slug = p.Slug,
                ShortDescription = p.ShortDescription,
                Description = p.Description,
                Category = p.Category.ToString(),
                Technologies = p.Technologies,
                ThumbnailUrl = p.ThumbnailUrl,
                GalleryImages = p.GalleryImages,
                ProjectUrl = p.ProjectUrl,
                IsFeatured = p.IsFeatured,
                DisplayOrder = p.DisplayOrder,
                CreatedAtUtc = p.CreatedAtUtc
            })
            .FirstOrDefaultAsync(cancellationToken);
    }
}
