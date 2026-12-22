using Invox.Application.Common.Interfaces;
using Invox.Application.Features.ShowcaseClients.Dtos;
using Invox.Application.Features.ShowcaseClients.Services;
using Invox.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Invox.Infrastructure.Services;

public class ShowcaseClientService : IShowcaseClientService
{
    private readonly IApplicationDbContext _context;

    public ShowcaseClientService(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IReadOnlyList<ShowcaseClientDto>> GetPublishedAsync(CancellationToken cancellationToken = default)
    {
        return await _context.ShowcaseClients
            .AsNoTracking()
            .Where(c => c.IsPublished)
            .OrderBy(c => c.DisplayOrder)
            .ThenByDescending(c => c.CreatedAtUtc)
            .ThenByDescending(c => c.Id)
            .Select(c => MapToDto(c))
            .ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<ShowcaseClientDto>> GetAllAdminAsync(CancellationToken cancellationToken = default)
    {
        return await _context.ShowcaseClients
            .AsNoTracking()
            .OrderBy(c => c.DisplayOrder)
            .ThenByDescending(c => c.CreatedAtUtc)
            .ThenByDescending(c => c.Id)
            .Select(c => MapToDto(c))
            .ToListAsync(cancellationToken);
    }

    public async Task<ShowcaseClientDto?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var entity = await _context.ShowcaseClients
            .AsNoTracking()
            .FirstOrDefaultAsync(c => c.Id == id, cancellationToken);

        return entity == null ? null : MapToDto(entity);
    }

    public async Task<ShowcaseClientDto> CreateAsync(UpsertShowcaseClientDto dto, CancellationToken cancellationToken = default)
    {
        var entity = new ShowcaseClient(
            name: dto.Name,
            logoUrl: dto.LogoUrl,
            description: dto.Description,
            websiteUrl: dto.WebsiteUrl,
            displayOrder: dto.DisplayOrder,
            isPublished: dto.IsPublished);

        _context.ShowcaseClients.Add(entity);
        await _context.SaveChangesAsync(cancellationToken);

        return MapToDto(entity);
    }

    public async Task<ShowcaseClientDto?> UpdateAsync(Guid id, UpsertShowcaseClientDto dto, CancellationToken cancellationToken = default)
    {
        var entity = await _context.ShowcaseClients
            .FirstOrDefaultAsync(c => c.Id == id, cancellationToken);

        if (entity == null)
        {
            return null;
        }

        entity.Update(
            name: dto.Name,
            logoUrl: dto.LogoUrl,
            description: dto.Description,
            websiteUrl: dto.WebsiteUrl,
            displayOrder: dto.DisplayOrder,
            isPublished: dto.IsPublished);

        await _context.SaveChangesAsync(cancellationToken);
        return MapToDto(entity);
    }

    public async Task<bool> DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var entity = await _context.ShowcaseClients
            .FirstOrDefaultAsync(c => c.Id == id, cancellationToken);

        if (entity == null)
        {
            return false;
        }

        _context.ShowcaseClients.Remove(entity);
        await _context.SaveChangesAsync(cancellationToken);
        return true;
    }

    private static ShowcaseClientDto MapToDto(ShowcaseClient c) => new()
    {
        Id = c.Id,
        Name = c.Name,
        Description = c.Description,
        LogoUrl = c.LogoUrl,
        WebsiteUrl = c.WebsiteUrl,
        DisplayOrder = c.DisplayOrder,
        IsPublished = c.IsPublished,
        CreatedAtUtc = c.CreatedAtUtc,
        UpdatedAtUtc = c.UpdatedAtUtc
    };
}
