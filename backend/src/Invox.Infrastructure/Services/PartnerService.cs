using Invox.Application.Common.Interfaces;
using Invox.Application.Features.Partners.Dtos;
using Invox.Application.Features.Partners.Services;
using Invox.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Invox.Infrastructure.Services;

public class PartnerService : IPartnerService
{
    private readonly IApplicationDbContext _context;

    public PartnerService(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IReadOnlyList<PartnerDto>> GetPublishedAsync(CancellationToken cancellationToken = default)
    {
        return await _context.Partners
            .AsNoTracking()
            .Where(p => p.IsPublished)
            .OrderBy(p => p.DisplayOrder)
            .ThenByDescending(p => p.CreatedAtUtc)
            .ThenByDescending(p => p.Id)
            .Select(p => new PartnerDto
            {
                Id = p.Id,
                Name = p.Name,
                TagAr = p.TagAr,
                TagEn = p.TagEn,
                Description = p.Description,
                LogoUrl = p.LogoUrl,
                DisplayOrder = p.DisplayOrder,
                IsPublished = p.IsPublished,
                CreatedAtUtc = p.CreatedAtUtc,
                UpdatedAtUtc = p.UpdatedAtUtc
            })
            .ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<PartnerDto>> GetAllAdminAsync(CancellationToken cancellationToken = default)
    {
        return await _context.Partners
            .AsNoTracking()
            .OrderBy(p => p.DisplayOrder)
            .ThenByDescending(p => p.CreatedAtUtc)
            .ThenByDescending(p => p.Id)
            .Select(p => new PartnerDto
            {
                Id = p.Id,
                Name = p.Name,
                TagAr = p.TagAr,
                TagEn = p.TagEn,
                Description = p.Description,
                LogoUrl = p.LogoUrl,
                DisplayOrder = p.DisplayOrder,
                IsPublished = p.IsPublished,
                CreatedAtUtc = p.CreatedAtUtc,
                UpdatedAtUtc = p.UpdatedAtUtc
            })
            .ToListAsync(cancellationToken);
    }

    public async Task<PartnerDto?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var entity = await _context.Partners
            .AsNoTracking()
            .FirstOrDefaultAsync(p => p.Id == id, cancellationToken);

        return entity == null ? null : MapToDto(entity);
    }

    public async Task<PartnerDto> CreateAsync(UpsertPartnerDto dto, CancellationToken cancellationToken = default)
    {
        var safeLogo = ValidateOptionalLogoUrl(dto.LogoUrl);

        var entity = new Partner(
            name: dto.Name,
            tagAr: dto.TagAr,
            tagEn: dto.TagEn,
            description: dto.Description,
            logoUrl: safeLogo,
            displayOrder: dto.DisplayOrder,
            isPublished: dto.IsPublished);

        _context.Partners.Add(entity);
        await _context.SaveChangesAsync(cancellationToken);

        return MapToDto(entity);
    }

    public async Task<PartnerDto?> UpdateAsync(Guid id, UpsertPartnerDto dto, CancellationToken cancellationToken = default)
    {
        var entity = await _context.Partners
            .FirstOrDefaultAsync(p => p.Id == id, cancellationToken);

        if (entity == null)
        {
            return null;
        }

        var safeLogo = ValidateOptionalLogoUrl(dto.LogoUrl);

        entity.Update(
            name: dto.Name,
            tagAr: dto.TagAr,
            tagEn: dto.TagEn,
            description: dto.Description,
            logoUrl: safeLogo,
            displayOrder: dto.DisplayOrder,
            isPublished: dto.IsPublished);

        await _context.SaveChangesAsync(cancellationToken);
        return MapToDto(entity);
    }

    public async Task<bool> DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var entity = await _context.Partners
            .FirstOrDefaultAsync(p => p.Id == id, cancellationToken);

        if (entity == null)
        {
            return false;
        }

        _context.Partners.Remove(entity);
        await _context.SaveChangesAsync(cancellationToken);
        return true;
    }

    private static string? ValidateOptionalLogoUrl(string? url)
    {
        if (string.IsNullOrWhiteSpace(url))
        {
            return null;
        }

        var trimmed = url.Trim();
        if (trimmed.StartsWith("assets/", StringComparison.OrdinalIgnoreCase) ||
            trimmed.StartsWith("/assets/", StringComparison.OrdinalIgnoreCase) ||
            trimmed.StartsWith("/uploads/", StringComparison.OrdinalIgnoreCase))
        {
            if (trimmed.Contains(".."))
            {
                throw new ArgumentException("Invalid logo path.");
            }
            return trimmed;
        }

        if (Uri.TryCreate(trimmed, UriKind.Absolute, out var uri) &&
            (uri.Scheme == Uri.UriSchemeHttp || uri.Scheme == Uri.UriSchemeHttps))
        {
            return trimmed;
        }

        throw new ArgumentException("Logo URL must be a valid local path or http(s) URL.");
    }

    private static PartnerDto MapToDto(Partner p) => new()
    {
        Id = p.Id,
        Name = p.Name,
        TagAr = p.TagAr,
        TagEn = p.TagEn,
        Description = p.Description,
        LogoUrl = p.LogoUrl,
        DisplayOrder = p.DisplayOrder,
        IsPublished = p.IsPublished,
        CreatedAtUtc = p.CreatedAtUtc,
        UpdatedAtUtc = p.UpdatedAtUtc
    };
}
