using Invox.Application.Common.Interfaces;
using Invox.Application.Features.SiteSettings.Dtos;
using Invox.Application.Features.SiteSettings.Services;
using Invox.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Invox.Infrastructure.Services;

public class SiteHeroSettingsService : ISiteHeroSettingsService
{
    private readonly IApplicationDbContext _context;

    public SiteHeroSettingsService(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<SiteHeroSettingsDto> GetAsync(CancellationToken cancellationToken = default)
    {
        var entity = await _context.SiteHeroSettings
            .AsNoTracking()
            .OrderBy(x => x.CreatedAtUtc)
            .FirstOrDefaultAsync(cancellationToken);

        if (entity == null)
        {
            return new SiteHeroSettingsDto
            {
                BackgroundImageUrl = SiteHeroSettings.DefaultBackgroundImageUrl,
                OverlayOpacity = SiteHeroSettings.DefaultOverlayOpacity,
                EyebrowAr = SiteHeroSettings.DefaultEyebrowAr,
                EyebrowEn = SiteHeroSettings.DefaultEyebrowEn,
                TitleAr = SiteHeroSettings.DefaultTitleAr,
                TitleEn = SiteHeroSettings.DefaultTitleEn,
                SubtitleAr = SiteHeroSettings.DefaultSubtitleAr,
                SubtitleEn = SiteHeroSettings.DefaultSubtitleEn,
                PrimaryCtaAr = SiteHeroSettings.DefaultPrimaryCtaAr,
                PrimaryCtaEn = SiteHeroSettings.DefaultPrimaryCtaEn,
                SecondaryCtaAr = SiteHeroSettings.DefaultSecondaryCtaAr,
                SecondaryCtaEn = SiteHeroSettings.DefaultSecondaryCtaEn,
                Highlight1Ar = SiteHeroSettings.DefaultHighlight1Ar,
                Highlight1En = SiteHeroSettings.DefaultHighlight1En,
                Highlight2Ar = SiteHeroSettings.DefaultHighlight2Ar,
                Highlight2En = SiteHeroSettings.DefaultHighlight2En,
                Highlight3Ar = SiteHeroSettings.DefaultHighlight3Ar,
                Highlight3En = SiteHeroSettings.DefaultHighlight3En,
                Highlight4Ar = SiteHeroSettings.DefaultHighlight4Ar,
                Highlight4En = SiteHeroSettings.DefaultHighlight4En,
                ServicesTagAr = SiteHeroSettings.DefaultServicesTagAr,
                ServicesTagEn = SiteHeroSettings.DefaultServicesTagEn,
                ServicesTitleAr = SiteHeroSettings.DefaultServicesTitleAr,
                ServicesTitleEn = SiteHeroSettings.DefaultServicesTitleEn,
                ServicesTitleHighlightAr = SiteHeroSettings.DefaultServicesTitleHighlightAr,
                ServicesTitleHighlightEn = SiteHeroSettings.DefaultServicesTitleHighlightEn,
                ServicesSubtitleAr = SiteHeroSettings.DefaultServicesSubtitleAr,
                ServicesSubtitleEn = SiteHeroSettings.DefaultServicesSubtitleEn,
                MethodologyTagAr = SiteHeroSettings.DefaultMethodologyTagAr,
                MethodologyTagEn = SiteHeroSettings.DefaultMethodologyTagEn,
                MethodologyTitleAr = SiteHeroSettings.DefaultMethodologyTitleAr,
                MethodologyTitleEn = SiteHeroSettings.DefaultMethodologyTitleEn,
                MethodologyTitleHighlightAr = SiteHeroSettings.DefaultMethodologyTitleHighlightAr,
                MethodologyTitleHighlightEn = SiteHeroSettings.DefaultMethodologyTitleHighlightEn,
                MethodologySubtitleAr = SiteHeroSettings.DefaultMethodologySubtitleAr,
                MethodologySubtitleEn = SiteHeroSettings.DefaultMethodologySubtitleEn,
                ProjectsTagAr = SiteHeroSettings.DefaultProjectsTagAr,
                ProjectsTagEn = SiteHeroSettings.DefaultProjectsTagEn,
                ProjectsTitleAr = SiteHeroSettings.DefaultProjectsTitleAr,
                ProjectsTitleEn = SiteHeroSettings.DefaultProjectsTitleEn,
                ProjectsSubtitleAr = SiteHeroSettings.DefaultProjectsSubtitleAr,
                ProjectsSubtitleEn = SiteHeroSettings.DefaultProjectsSubtitleEn,
                AboutTagAr = SiteHeroSettings.DefaultAboutTagAr,
                AboutTagEn = SiteHeroSettings.DefaultAboutTagEn,
                AboutTitleAr = SiteHeroSettings.DefaultAboutTitleAr,
                AboutTitleEn = SiteHeroSettings.DefaultAboutTitleEn,
                AboutSubtitleAr = SiteHeroSettings.DefaultAboutSubtitleAr,
                AboutSubtitleEn = SiteHeroSettings.DefaultAboutSubtitleEn,
                CtaTitleAr = SiteHeroSettings.DefaultCtaTitleAr,
                CtaTitleEn = SiteHeroSettings.DefaultCtaTitleEn,
                CtaSubtitleAr = SiteHeroSettings.DefaultCtaSubtitleAr,
                CtaSubtitleEn = SiteHeroSettings.DefaultCtaSubtitleEn,
                CtaButtonAr = SiteHeroSettings.DefaultCtaButtonAr,
                CtaButtonEn = SiteHeroSettings.DefaultCtaButtonEn,
                ShowServices = true,
                ShowProjects = true,
                ShowClients = true,
                ShowPartners = true,
                ShowFounders = true,
                ShowContact = true,
                UpdatedAtUtc = null
            };
        }

        return MapToDto(entity);
    }

    public async Task<SiteHeroSettingsDto> UpdateAsync(
        UpdateSiteHeroSettingsDto dto,
        CancellationToken cancellationToken = default)
    {
        var bgUrl = ValidateBackgroundUrl(dto.BackgroundImageUrl);
        var videoUrl = ValidateOptionalVideoUrl(dto.BackgroundVideoUrl);

        var entity = await _context.SiteHeroSettings
            .OrderBy(x => x.CreatedAtUtc)
            .FirstOrDefaultAsync(cancellationToken);

        if (entity == null)
        {
            entity = new SiteHeroSettings(
                bgUrl, dto.OverlayOpacity,
                dto.EyebrowAr, dto.EyebrowEn,
                dto.TitleAr, dto.TitleEn,
                dto.SubtitleAr, dto.SubtitleEn,
                dto.PrimaryCtaAr, dto.PrimaryCtaEn,
                dto.SecondaryCtaAr, dto.SecondaryCtaEn,
                dto.Highlight1Ar, dto.Highlight1En,
                dto.Highlight2Ar, dto.Highlight2En,
                dto.Highlight3Ar, dto.Highlight3En,
                dto.Highlight4Ar, dto.Highlight4En);
            _context.SiteHeroSettings.Add(entity);
        }
        else
        {
            entity.Update(
                bgUrl, dto.OverlayOpacity,
                dto.EyebrowAr, dto.EyebrowEn,
                dto.TitleAr, dto.TitleEn,
                dto.SubtitleAr, dto.SubtitleEn,
                dto.PrimaryCtaAr, dto.PrimaryCtaEn,
                dto.SecondaryCtaAr, dto.SecondaryCtaEn,
                dto.Highlight1Ar, dto.Highlight1En,
                dto.Highlight2Ar, dto.Highlight2En,
                dto.Highlight3Ar, dto.Highlight3En,
                dto.Highlight4Ar, dto.Highlight4En);
        }

        ApplySectionTitles(entity, dto);
        entity.UpdateBackgroundVideo(videoUrl);

        try
        {
            await _context.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateException)
        {
            var existing = await _context.SiteHeroSettings
                .OrderBy(x => x.CreatedAtUtc)
                .FirstOrDefaultAsync(cancellationToken);
            if (existing == null) throw;

            existing.Update(
                bgUrl, dto.OverlayOpacity,
                dto.EyebrowAr, dto.EyebrowEn,
                dto.TitleAr, dto.TitleEn,
                dto.SubtitleAr, dto.SubtitleEn,
                dto.PrimaryCtaAr, dto.PrimaryCtaEn,
                dto.SecondaryCtaAr, dto.SecondaryCtaEn,
                dto.Highlight1Ar, dto.Highlight1En,
                dto.Highlight2Ar, dto.Highlight2En,
                dto.Highlight3Ar, dto.Highlight3En,
                dto.Highlight4Ar, dto.Highlight4En);
            ApplySectionTitles(existing, dto);
            existing.UpdateBackgroundVideo(videoUrl);

            await _context.SaveChangesAsync(cancellationToken);
            return MapToDto(existing);
        }

        return MapToDto(entity);
    }

    private static string ValidateBackgroundUrl(string? url)
    {
        if (string.IsNullOrWhiteSpace(url))
        {
            return SiteHeroSettings.DefaultBackgroundImageUrl;
        }

        var trimmed = url.Trim();
        if (trimmed.Length > 600)
        {
            throw new ArgumentException("Background image URL must not exceed 600 characters.");
        }

        // Allow local relative asset/upload paths
        if (trimmed.StartsWith("assets/", StringComparison.OrdinalIgnoreCase) ||
            trimmed.StartsWith("/assets/", StringComparison.OrdinalIgnoreCase) ||
            trimmed.StartsWith("/uploads/", StringComparison.OrdinalIgnoreCase))
        {
            if (trimmed.Contains(".."))
            {
                throw new ArgumentException("Invalid background image path.");
            }
            return trimmed;
        }

        // Otherwise require absolute http:// or https:// URL
        if (Uri.TryCreate(trimmed, UriKind.Absolute, out var uri) &&
            (uri.Scheme == Uri.UriSchemeHttp || uri.Scheme == Uri.UriSchemeHttps))
        {
            return trimmed;
        }

        throw new ArgumentException("Background image URL must be a valid local path or http(s) URL.");
    }

    private static string? ValidateOptionalVideoUrl(string? url)
    {
        if (string.IsNullOrWhiteSpace(url))
        {
            return null;
        }

        var trimmed = url.Trim();
        if (trimmed.Length > 600)
        {
            throw new ArgumentException("Background video URL must not exceed 600 characters.");
        }

        if (trimmed.StartsWith("assets/", StringComparison.OrdinalIgnoreCase) ||
            trimmed.StartsWith("/assets/", StringComparison.OrdinalIgnoreCase) ||
            trimmed.StartsWith("/uploads/", StringComparison.OrdinalIgnoreCase))
        {
            if (trimmed.Contains(".."))
            {
                throw new ArgumentException("Invalid background video path.");
            }
            return trimmed;
        }

        if (Uri.TryCreate(trimmed, UriKind.Absolute, out var uri) &&
            (uri.Scheme == Uri.UriSchemeHttp || uri.Scheme == Uri.UriSchemeHttps))
        {
            return trimmed;
        }

        throw new ArgumentException("Background video URL must be a valid local path or http(s) URL.");
    }

    private static void ApplySectionTitles(SiteHeroSettings entity, UpdateSiteHeroSettingsDto dto)
    {
        entity.UpdateSectionTitles(
            dto.ServicesTagAr, dto.ServicesTagEn,
            dto.ServicesTitleAr, dto.ServicesTitleEn,
            dto.ServicesTitleHighlightAr, dto.ServicesTitleHighlightEn,
            dto.ServicesSubtitleAr, dto.ServicesSubtitleEn,
            dto.MethodologyTagAr, dto.MethodologyTagEn,
            dto.MethodologyTitleAr, dto.MethodologyTitleEn,
            dto.MethodologyTitleHighlightAr, dto.MethodologyTitleHighlightEn,
            dto.MethodologySubtitleAr, dto.MethodologySubtitleEn,
            dto.ProjectsTagAr, dto.ProjectsTagEn,
            dto.ProjectsTitleAr, dto.ProjectsTitleEn,
            dto.ProjectsSubtitleAr, dto.ProjectsSubtitleEn,
            dto.AboutTagAr, dto.AboutTagEn,
            dto.AboutTitleAr, dto.AboutTitleEn,
            dto.AboutSubtitleAr, dto.AboutSubtitleEn,
            dto.CtaTitleAr, dto.CtaTitleEn,
            dto.CtaSubtitleAr, dto.CtaSubtitleEn,
            dto.CtaButtonAr, dto.CtaButtonEn);

        entity.UpdateVisibility(
            dto.ShowServices ?? entity.ShowServices,
            dto.ShowProjects ?? entity.ShowProjects,
            dto.ShowClients ?? entity.ShowClients,
            dto.ShowFounders ?? entity.ShowFounders,
            dto.ShowContact ?? entity.ShowContact,
            dto.ShowPartners ?? entity.ShowPartners);

        if (dto.HomeSectionsJson != null)
        {
            entity.UpdateHomeSectionsJson(ValidateOptionalJson(dto.HomeSectionsJson));
        }
    }

    private static string? ValidateOptionalJson(string? json)
    {
        if (string.IsNullOrWhiteSpace(json))
        {
            return null;
        }
        var trimmed = json.Trim();
        try
        {
            using var doc = System.Text.Json.JsonDocument.Parse(trimmed);
            if (doc.RootElement.ValueKind != System.Text.Json.JsonValueKind.Object)
            {
                throw new ArgumentException("HomeSectionsJson must be a JSON object.");
            }
            return trimmed;
        }
        catch (System.Text.Json.JsonException ex)
        {
            throw new ArgumentException("HomeSectionsJson must contain valid JSON.", ex);
        }
    }

    private static SiteHeroSettingsDto MapToDto(SiteHeroSettings entity)
    {
        return new SiteHeroSettingsDto
        {
            BackgroundImageUrl = entity.BackgroundImageUrl,
            BackgroundVideoUrl = entity.BackgroundVideoUrl,
            OverlayOpacity = entity.OverlayOpacity,
            EyebrowAr = entity.EyebrowAr,
            EyebrowEn = entity.EyebrowEn,
            TitleAr = entity.TitleAr,
            TitleEn = entity.TitleEn,
            SubtitleAr = entity.SubtitleAr,
            SubtitleEn = entity.SubtitleEn,
            PrimaryCtaAr = entity.PrimaryCtaAr,
            PrimaryCtaEn = entity.PrimaryCtaEn,
            SecondaryCtaAr = entity.SecondaryCtaAr,
            SecondaryCtaEn = entity.SecondaryCtaEn,
            Highlight1Ar = entity.Highlight1Ar,
            Highlight1En = entity.Highlight1En,
            Highlight2Ar = entity.Highlight2Ar,
            Highlight2En = entity.Highlight2En,
            Highlight3Ar = entity.Highlight3Ar,
            Highlight3En = entity.Highlight3En,
            Highlight4Ar = entity.Highlight4Ar,
            Highlight4En = entity.Highlight4En,
            ServicesTagAr = entity.ServicesTagAr,
            ServicesTagEn = entity.ServicesTagEn,
            ServicesTitleAr = entity.ServicesTitleAr,
            ServicesTitleEn = entity.ServicesTitleEn,
            ServicesTitleHighlightAr = entity.ServicesTitleHighlightAr,
            ServicesTitleHighlightEn = entity.ServicesTitleHighlightEn,
            ServicesSubtitleAr = entity.ServicesSubtitleAr,
            ServicesSubtitleEn = entity.ServicesSubtitleEn,
            MethodologyTagAr = entity.MethodologyTagAr,
            MethodologyTagEn = entity.MethodologyTagEn,
            MethodologyTitleAr = entity.MethodologyTitleAr,
            MethodologyTitleEn = entity.MethodologyTitleEn,
            MethodologyTitleHighlightAr = entity.MethodologyTitleHighlightAr,
            MethodologyTitleHighlightEn = entity.MethodologyTitleHighlightEn,
            MethodologySubtitleAr = entity.MethodologySubtitleAr,
            MethodologySubtitleEn = entity.MethodologySubtitleEn,
            ProjectsTagAr = entity.ProjectsTagAr,
            ProjectsTagEn = entity.ProjectsTagEn,
            ProjectsTitleAr = entity.ProjectsTitleAr,
            ProjectsTitleEn = entity.ProjectsTitleEn,
            ProjectsSubtitleAr = entity.ProjectsSubtitleAr,
            ProjectsSubtitleEn = entity.ProjectsSubtitleEn,
            AboutTagAr = entity.AboutTagAr,
            AboutTagEn = entity.AboutTagEn,
            AboutTitleAr = entity.AboutTitleAr,
            AboutTitleEn = entity.AboutTitleEn,
            AboutSubtitleAr = entity.AboutSubtitleAr,
            AboutSubtitleEn = entity.AboutSubtitleEn,
            CtaTitleAr = entity.CtaTitleAr,
            CtaTitleEn = entity.CtaTitleEn,
            CtaSubtitleAr = entity.CtaSubtitleAr,
            CtaSubtitleEn = entity.CtaSubtitleEn,
            CtaButtonAr = entity.CtaButtonAr,
            CtaButtonEn = entity.CtaButtonEn,
            ShowServices = entity.ShowServices,
            ShowProjects = entity.ShowProjects,
            ShowClients = entity.ShowClients,
            ShowPartners = entity.ShowPartners,
            ShowFounders = entity.ShowFounders,
            ShowContact = entity.ShowContact,
            HomeSectionsJson = entity.HomeSectionsJson,
            UpdatedAtUtc = entity.UpdatedAtUtc ?? entity.CreatedAtUtc
        };
    }
}
