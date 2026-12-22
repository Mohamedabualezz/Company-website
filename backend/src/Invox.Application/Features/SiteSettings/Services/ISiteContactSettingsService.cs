using Invox.Application.Features.SiteSettings.Dtos;

namespace Invox.Application.Features.SiteSettings.Services;

public interface ISiteContactSettingsService
{
    Task<SiteContactSettingsDto> GetAsync(CancellationToken cancellationToken = default);
    Task<SiteContactSettingsDto> UpdateAsync(UpdateSiteContactSettingsDto dto, CancellationToken cancellationToken = default);
}
