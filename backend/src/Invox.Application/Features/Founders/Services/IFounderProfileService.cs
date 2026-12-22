using Invox.Application.Features.Founders.Dtos;

namespace Invox.Application.Features.Founders.Services;

public interface IFounderProfileService
{
    Task<IReadOnlyList<FounderProfileDto>> GetPublishedAsync(CancellationToken cancellationToken = default);
    Task<IReadOnlyList<FounderProfileDto>> GetAllAdminAsync(CancellationToken cancellationToken = default);
    Task<FounderProfileDto?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<FounderProfileDto> CreateAsync(UpsertFounderProfileDto dto, CancellationToken cancellationToken = default);
    Task<FounderProfileDto?> UpdateAsync(Guid id, UpsertFounderProfileDto dto, CancellationToken cancellationToken = default);
    Task<bool> DeleteAsync(Guid id, CancellationToken cancellationToken = default);
}
