using System.Net.Mail;
using Invox.Application.Common.Interfaces;
using Invox.Application.Features.Founders.Dtos;
using Invox.Application.Features.Founders.Services;
using Invox.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Invox.Infrastructure.Services;

public class FounderProfileService : IFounderProfileService
{
    private readonly IApplicationDbContext _context;

    public FounderProfileService(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IReadOnlyList<FounderProfileDto>> GetPublishedAsync(CancellationToken cancellationToken = default)
    {
        return await _context.FounderProfiles
            .AsNoTracking()
            .Where(x => x.IsPublished)
            .OrderBy(x => x.DisplayOrder)
            .ThenBy(x => x.CreatedAtUtc)
            .Select(entity => new FounderProfileDto
            {
                Id = entity.Id,
                NameAr = entity.NameAr,
                NameEn = entity.NameEn,
                RoleAr = entity.RoleAr,
                RoleEn = entity.RoleEn,
                BioAr = entity.BioAr,
                BioEn = entity.BioEn,
                EducationAr = entity.EducationAr,
                EducationEn = entity.EducationEn,
                PhotoUrl = entity.PhotoUrl,
                PortfolioUrl = entity.PortfolioUrl,
                Phone = entity.Phone,
                Email = entity.Email,
                WhatsAppUrl = entity.WhatsAppUrl,
                LinkedInUrl = entity.LinkedInUrl,
                GitHubUrl = entity.GitHubUrl,
                DisplayOrder = entity.DisplayOrder,
                IsPublished = entity.IsPublished,
                CreatedAtUtc = entity.CreatedAtUtc,
                UpdatedAtUtc = entity.UpdatedAtUtc
            })
            .ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<FounderProfileDto>> GetAllAdminAsync(CancellationToken cancellationToken = default)
    {
        return await _context.FounderProfiles
            .AsNoTracking()
            .OrderBy(x => x.DisplayOrder)
            .ThenBy(x => x.CreatedAtUtc)
            .Select(entity => new FounderProfileDto
            {
                Id = entity.Id,
                NameAr = entity.NameAr,
                NameEn = entity.NameEn,
                RoleAr = entity.RoleAr,
                RoleEn = entity.RoleEn,
                BioAr = entity.BioAr,
                BioEn = entity.BioEn,
                EducationAr = entity.EducationAr,
                EducationEn = entity.EducationEn,
                PhotoUrl = entity.PhotoUrl,
                PortfolioUrl = entity.PortfolioUrl,
                Phone = entity.Phone,
                Email = entity.Email,
                WhatsAppUrl = entity.WhatsAppUrl,
                LinkedInUrl = entity.LinkedInUrl,
                GitHubUrl = entity.GitHubUrl,
                DisplayOrder = entity.DisplayOrder,
                IsPublished = entity.IsPublished,
                CreatedAtUtc = entity.CreatedAtUtc,
                UpdatedAtUtc = entity.UpdatedAtUtc
            })
            .ToListAsync(cancellationToken);
    }

    public async Task<FounderProfileDto?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var entity = await _context.FounderProfiles
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);

        return entity == null ? null : MapToDto(entity);
    }

    public async Task<FounderProfileDto> CreateAsync(UpsertFounderProfileDto dto, CancellationToken cancellationToken = default)
    {
        ValidateDto(dto);

        var entity = new FounderProfile(
            nameAr: dto.NameAr,
            nameEn: dto.NameEn,
            roleAr: dto.RoleAr,
            roleEn: dto.RoleEn,
            bioAr: dto.BioAr,
            bioEn: dto.BioEn,
            educationAr: dto.EducationAr,
            educationEn: dto.EducationEn,
            photoUrl: dto.PhotoUrl,
            portfolioUrl: dto.PortfolioUrl,
            phone: dto.Phone,
            email: dto.Email,
            whatsAppUrl: dto.WhatsAppUrl,
            linkedInUrl: dto.LinkedInUrl,
            gitHubUrl: dto.GitHubUrl,
            displayOrder: dto.DisplayOrder,
            isPublished: dto.IsPublished);

        _context.FounderProfiles.Add(entity);
        await _context.SaveChangesAsync(cancellationToken);

        return MapToDto(entity);
    }

    public async Task<FounderProfileDto?> UpdateAsync(Guid id, UpsertFounderProfileDto dto, CancellationToken cancellationToken = default)
    {
        ValidateDto(dto);

        var entity = await _context.FounderProfiles
            .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);

        if (entity == null)
        {
            return null;
        }

        entity.Update(
            nameAr: dto.NameAr,
            nameEn: dto.NameEn,
            roleAr: dto.RoleAr,
            roleEn: dto.RoleEn,
            bioAr: dto.BioAr,
            bioEn: dto.BioEn,
            educationAr: dto.EducationAr,
            educationEn: dto.EducationEn,
            photoUrl: dto.PhotoUrl,
            portfolioUrl: dto.PortfolioUrl,
            phone: dto.Phone,
            email: dto.Email,
            whatsAppUrl: dto.WhatsAppUrl,
            linkedInUrl: dto.LinkedInUrl,
            gitHubUrl: dto.GitHubUrl,
            displayOrder: dto.DisplayOrder,
            isPublished: dto.IsPublished);

        await _context.SaveChangesAsync(cancellationToken);

        return MapToDto(entity);
    }

    public async Task<bool> DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var entity = await _context.FounderProfiles
            .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);

        if (entity == null)
        {
            return false;
        }

        _context.FounderProfiles.Remove(entity);
        await _context.SaveChangesAsync(cancellationToken);

        return true;
    }

    private static void ValidateDto(UpsertFounderProfileDto dto)
    {
        if (!string.IsNullOrWhiteSpace(dto.Email))
        {
            var email = dto.Email.Trim();
            if (!MailAddress.TryCreate(email, out var parsed) || !string.Equals(parsed.Address, email, StringComparison.OrdinalIgnoreCase))
            {
                throw new ArgumentException($"'{email}' is not a valid email address.");
            }
        }

        ValidateOptionalHttpUrl(dto.PortfolioUrl, nameof(dto.PortfolioUrl));
        ValidateOptionalHttpUrl(dto.WhatsAppUrl, nameof(dto.WhatsAppUrl));
        ValidateOptionalHttpUrl(dto.LinkedInUrl, nameof(dto.LinkedInUrl));
        ValidateOptionalHttpUrl(dto.GitHubUrl, nameof(dto.GitHubUrl));

        if (!string.IsNullOrWhiteSpace(dto.PhotoUrl))
        {
            var photo = dto.PhotoUrl.Trim();
            var isLocal = (photo.StartsWith("/uploads/", StringComparison.OrdinalIgnoreCase) ||
                           photo.StartsWith("/assets/", StringComparison.OrdinalIgnoreCase) ||
                           photo.StartsWith("assets/", StringComparison.OrdinalIgnoreCase)) &&
                          !photo.Contains("..");

            if (!isLocal &&
                (!Uri.TryCreate(photo, UriKind.Absolute, out var uri) ||
                 (uri.Scheme != Uri.UriSchemeHttp && uri.Scheme != Uri.UriSchemeHttps)))
            {
                throw new ArgumentException("Photo URL must be a valid local path or http(s) URL.");
            }
        }
    }

    private static void ValidateOptionalHttpUrl(string? url, string fieldName)
    {
        if (string.IsNullOrWhiteSpace(url)) return;

        var trimmed = url.Trim();
        if (!Uri.TryCreate(trimmed, UriKind.Absolute, out var uri) ||
            (uri.Scheme != Uri.UriSchemeHttp && uri.Scheme != Uri.UriSchemeHttps))
        {
            throw new ArgumentException($"{fieldName} must be a valid http:// or https:// URL.");
        }
    }

    private static FounderProfileDto MapToDto(FounderProfile entity)
    {
        return new FounderProfileDto
        {
            Id = entity.Id,
            NameAr = entity.NameAr,
            NameEn = entity.NameEn,
            RoleAr = entity.RoleAr,
            RoleEn = entity.RoleEn,
            BioAr = entity.BioAr,
            BioEn = entity.BioEn,
            EducationAr = entity.EducationAr,
            EducationEn = entity.EducationEn,
            PhotoUrl = entity.PhotoUrl,
            PortfolioUrl = entity.PortfolioUrl,
            Phone = entity.Phone,
            Email = entity.Email,
            WhatsAppUrl = entity.WhatsAppUrl,
            LinkedInUrl = entity.LinkedInUrl,
            GitHubUrl = entity.GitHubUrl,
            DisplayOrder = entity.DisplayOrder,
            IsPublished = entity.IsPublished,
            CreatedAtUtc = entity.CreatedAtUtc,
            UpdatedAtUtc = entity.UpdatedAtUtc
        };
    }
}
