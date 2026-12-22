using Invox.Application.Features.ShowcaseClients.Dtos;

namespace Invox.Application.Features.ShowcaseClients.Services;

public interface IShowcaseClientService
{
    Task<IReadOnlyList<ShowcaseClientDto>> GetPublishedAsync(CancellationToken cancellationToken = default);
    Task<IReadOnlyList<ShowcaseClientDto>> GetAllAdminAsync(CancellationToken cancellationToken = default);
    Task<ShowcaseClientDto?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<ShowcaseClientDto> CreateAsync(UpsertShowcaseClientDto dto, CancellationToken cancellationToken = default);
    Task<ShowcaseClientDto?> UpdateAsync(Guid id, UpsertShowcaseClientDto dto, CancellationToken cancellationToken = default);
    Task<bool> DeleteAsync(Guid id, CancellationToken cancellationToken = default);
}
