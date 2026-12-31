using Invox.Application.Common.Interfaces;
using Invox.Application.Common.Models;
using Invox.Application.Features.Admin.Portfolio.Dtos;
using Invox.Application.Features.Admin.Portfolio.Services;
using Invox.Domain.Entities;
using Invox.Domain.Enums;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Invox.Infrastructure.Services;

public class AdminPortfolioService : IAdminPortfolioService
{
    private readonly IApplicationDbContext _context;
    private readonly ILogger<AdminPortfolioService> _logger;

    public AdminPortfolioService(
        IApplicationDbContext context,
        ILogger<AdminPortfolioService> logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task<PagedResult<AdminPortfolioProjectDto>> GetProjectsAsync(
        AdminPortfolioFilterDto filter,
        CancellationToken cancellationToken = default)
    {
        var query = _context.PortfolioProjects.AsNoTracking();

        // 1. Category Filter
        if (!string.IsNullOrWhiteSpace(filter.Category) && !string.Equals(filter.Category.Trim(), "All", StringComparison.OrdinalIgnoreCase))
        {
            if (Enum.TryParse<PortfolioCategory>(filter.Category.Trim(), ignoreCase: true, out var parsedCategory))
            {
                query = query.Where(p => p.Category == parsedCategory);
            }
            else
            {
                return new PagedResult<AdminPortfolioProjectDto>([], 0, filter.Page, filter.PageSize);
            }
        }

        // 2. Published Filter
        if (filter.IsPublished.HasValue)
        {
            query = query.Where(p => p.IsPublished == filter.IsPublished.Value);
        }

        // 3. Search Filter
        if (!string.IsNullOrWhiteSpace(filter.Search))
        {
            var search = filter.Search.Trim().ToLower();
            query = query.Where(p =>
                p.Title.ToLower().Contains(search) ||
                p.Slug.ToLower().Contains(search) ||
                p.ShortDescription.ToLower().Contains(search));
        }

        var totalCount = await query.CountAsync(cancellationToken);

        var items = await query
            .OrderBy(p => p.DisplayOrder)
            .ThenByDescending(p => p.CreatedAtUtc)
            .Skip((filter.Page - 1) * filter.PageSize)
            .Take(filter.PageSize)
            .Select(p => new AdminPortfolioProjectDto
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
                IsPublished = p.IsPublished,
                CreatedAtUtc = p.CreatedAtUtc,
                UpdatedAtUtc = p.UpdatedAtUtc
            })
            .ToListAsync(cancellationToken);

        return new PagedResult<AdminPortfolioProjectDto>(items, totalCount, filter.Page, filter.PageSize);
    }

    public async Task<AdminPortfolioProjectDto?> GetProjectByIdAsync(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        var entity = await _context.PortfolioProjects
            .AsNoTracking()
            .FirstOrDefaultAsync(p => p.Id == id, cancellationToken);

        if (entity == null)
        {
            return null;
        }

        return MapToDto(entity);
    }

    public async Task<AdminPortfolioProjectDto> CreateProjectAsync(
        CreatePortfolioProjectDto dto,
        CancellationToken cancellationToken = default)
    {
        var normalizedSlug = dto.Slug.Trim().ToLowerInvariant();

        // 1. Validate Category
        if (!Enum.TryParse<PortfolioCategory>(dto.Category.Trim(), ignoreCase: true, out var category) ||
            !Enum.IsDefined(typeof(PortfolioCategory), category))
        {
            throw new ArgumentException(
                $"Invalid portfolio category '{dto.Category}'. Allowed categories: Web, Mobile, AI, SaaS, ERP.",
                nameof(dto.Category));
        }

        // 2. Prevent duplicate slugs (sargable comparison — slugs are always stored lowercase)
        var slugExists = await _context.PortfolioProjects
            .AnyAsync(p => p.Slug == normalizedSlug, cancellationToken);

        if (slugExists)
        {
            throw new InvalidOperationException($"A portfolio project with slug '{normalizedSlug}' already exists.");
        }

        if (!UrlSecurityValidator.IsSafeAssetOrHttpUrl(dto.ThumbnailUrl))
        {
            throw new ArgumentException("Thumbnail URL must be a safe local asset path or http(s) URL.", nameof(dto.ThumbnailUrl));
        }

        var cleanedProjectUrl = string.IsNullOrWhiteSpace(dto.ProjectUrl) ? null : dto.ProjectUrl.Trim();
        if (cleanedProjectUrl != null && !UrlSecurityValidator.IsSafeExternalHttpUrl(cleanedProjectUrl))
        {
            throw new ArgumentException("Project URL must be a valid http(s) URL.", nameof(dto.ProjectUrl));
        }

        var cleanedTechnologies = (dto.Technologies ?? [])
            .Where(t => !string.IsNullOrWhiteSpace(t))
            .Select(t => t.Trim())
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .ToList();

        var cleanedGallery = CleanGalleryImages(dto.GalleryImages);

        var entity = new PortfolioProject(
            title: dto.Title.Trim(),
            slug: normalizedSlug,
            shortDescription: dto.ShortDescription.Trim(),
            description: dto.Description.Trim(),
            category: category,
            technologies: cleanedTechnologies,
            thumbnailUrl: dto.ThumbnailUrl.Trim(),
            galleryImages: cleanedGallery,
            projectUrl: cleanedProjectUrl,
            isFeatured: dto.IsFeatured,
            displayOrder: dto.DisplayOrder,
            isPublished: dto.IsPublished);

        _context.PortfolioProjects.Add(entity);
        try
        {
            await _context.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateException ex) when (IsUniqueConstraintViolation(ex))
        {
            throw new InvalidOperationException($"A portfolio project with slug '{normalizedSlug}' already exists.", ex);
        }

        _logger.LogInformation("Portfolio project {Id} ('{Title}', slug: '{Slug}') created by founder.",
            entity.Id, entity.Title, entity.Slug);

        return MapToDto(entity);
    }

    public async Task<AdminPortfolioProjectDto?> UpdateProjectAsync(
        Guid id,
        UpdatePortfolioProjectDto dto,
        CancellationToken cancellationToken = default)
    {
        var entity = await _context.PortfolioProjects
            .FirstOrDefaultAsync(p => p.Id == id, cancellationToken);

        if (entity == null)
        {
            return null;
        }

        var normalizedSlug = dto.Slug.Trim().ToLowerInvariant();

        // 1. Validate Category
        if (!Enum.TryParse<PortfolioCategory>(dto.Category.Trim(), ignoreCase: true, out var category) ||
            !Enum.IsDefined(typeof(PortfolioCategory), category))
        {
            throw new ArgumentException(
                $"Invalid portfolio category '{dto.Category}'. Allowed categories: Web, Mobile, AI, SaaS, ERP.",
                nameof(dto.Category));
        }

        // 2. Prevent duplicate slugs on another entity (sargable)
        var slugConflict = await _context.PortfolioProjects
            .AnyAsync(p => p.Id != id && p.Slug == normalizedSlug, cancellationToken);

        if (slugConflict)
        {
            throw new InvalidOperationException($"A portfolio project with slug '{normalizedSlug}' already exists.");
        }

        if (!UrlSecurityValidator.IsSafeAssetOrHttpUrl(dto.ThumbnailUrl))
        {
            throw new ArgumentException("Thumbnail URL must be a safe local asset path or http(s) URL.", nameof(dto.ThumbnailUrl));
        }

        var cleanedProjectUrl = string.IsNullOrWhiteSpace(dto.ProjectUrl) ? null : dto.ProjectUrl.Trim();
        if (cleanedProjectUrl != null && !UrlSecurityValidator.IsSafeExternalHttpUrl(cleanedProjectUrl))
        {
            throw new ArgumentException("Project URL must be a valid http(s) URL.", nameof(dto.ProjectUrl));
        }

        var cleanedTechnologies = (dto.Technologies ?? [])
            .Where(t => !string.IsNullOrWhiteSpace(t))
            .Select(t => t.Trim())
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .ToList();

        var cleanedGallery = CleanGalleryImages(dto.GalleryImages);

        entity.Update(
            title: dto.Title.Trim(),
            slug: normalizedSlug,
            shortDescription: dto.ShortDescription.Trim(),
            description: dto.Description.Trim(),
            category: category,
            technologies: cleanedTechnologies,
            thumbnailUrl: dto.ThumbnailUrl.Trim(),
            galleryImages: cleanedGallery,
            projectUrl: cleanedProjectUrl,
            isFeatured: dto.IsFeatured,
            displayOrder: dto.DisplayOrder,
            isPublished: dto.IsPublished);

        try
        {
            await _context.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateException ex) when (IsUniqueConstraintViolation(ex))
        {
            throw new InvalidOperationException($"A portfolio project with slug '{normalizedSlug}' already exists.", ex);
        }

        _logger.LogInformation("Portfolio project {Id} ('{Title}') updated by founder.", entity.Id, entity.Title);

        return MapToDto(entity);
    }

    public async Task<bool> DeleteProjectAsync(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        var entity = await _context.PortfolioProjects
            .FirstOrDefaultAsync(p => p.Id == id, cancellationToken);

        if (entity == null)
        {
            return false;
        }

        _context.PortfolioProjects.Remove(entity);
        await _context.SaveChangesAsync(cancellationToken);

        _logger.LogInformation("Portfolio project {Id} ('{Title}') deleted by founder.", entity.Id, entity.Title);
        return true;
    }

    private static List<string> CleanGalleryImages(IEnumerable<string>? images)
    {
        if (images == null) return [];
        var list = new List<string>();
        var seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

        foreach (var raw in images)
        {
            if (string.IsNullOrWhiteSpace(raw)) continue;
            var trimmed = raw.Trim();
            if (trimmed.Length > 500 || trimmed.Contains("..")) continue;

            var isLocal = trimmed.StartsWith("assets/", StringComparison.OrdinalIgnoreCase)
                || trimmed.StartsWith("/assets/", StringComparison.OrdinalIgnoreCase)
                || trimmed.StartsWith("/uploads/", StringComparison.OrdinalIgnoreCase);
            var isHttp = Uri.TryCreate(trimmed, UriKind.Absolute, out var uri)
                && (uri.Scheme == Uri.UriSchemeHttp || uri.Scheme == Uri.UriSchemeHttps);

            if ((isLocal || isHttp) && seen.Add(trimmed))
            {
                list.Add(trimmed);
            }
        }

        return list;
    }

    private static bool IsUniqueConstraintViolation(DbUpdateException ex)
        => ex.InnerException is SqlException sqlEx && (sqlEx.Number == 2601 || sqlEx.Number == 2627);

    private static AdminPortfolioProjectDto MapToDto(PortfolioProject entity)
    {
        return new AdminPortfolioProjectDto
        {
            Id = entity.Id,
            Title = entity.Title,
            Slug = entity.Slug,
            ShortDescription = entity.ShortDescription,
            Description = entity.Description,
            Category = entity.Category.ToString(),
            Technologies = entity.Technologies,
            ThumbnailUrl = entity.ThumbnailUrl,
            GalleryImages = entity.GalleryImages,
            ProjectUrl = entity.ProjectUrl,
            IsFeatured = entity.IsFeatured,
            DisplayOrder = entity.DisplayOrder,
            IsPublished = entity.IsPublished,
            CreatedAtUtc = entity.CreatedAtUtc,
            UpdatedAtUtc = entity.UpdatedAtUtc
        };
    }
}
