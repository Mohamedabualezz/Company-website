using Invox.Application.Features.SiteSettings.Dtos;

namespace Invox.Application.Features.SiteSettings.Services;

public interface ISiteHeroSettingsService
{
    Task<SiteHeroSettingsDto> GetAsync(CancellationToken cancellationToken = default);
    Task<SiteHeroSettingsDto> UpdateAsync(UpdateSiteHeroSettingsDto dto, CancellationToken cancellationToken = default);
}
