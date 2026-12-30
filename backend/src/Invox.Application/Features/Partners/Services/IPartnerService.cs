using Invox.Application.Features.Partners.Dtos;

namespace Invox.Application.Features.Partners.Services;

public interface IPartnerService
{
    Task<IReadOnlyList<PartnerDto>> GetPublishedAsync(CancellationToken cancellationToken = default);
    Task<IReadOnlyList<PartnerDto>> GetAllAdminAsync(CancellationToken cancellationToken = default);
    Task<PartnerDto?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<PartnerDto> CreateAsync(UpsertPartnerDto dto, CancellationToken cancellationToken = default);
    Task<PartnerDto?> UpdateAsync(Guid id, UpsertPartnerDto dto, CancellationToken cancellationToken = default);
    Task<bool> DeleteAsync(Guid id, CancellationToken cancellationToken = default);
}
