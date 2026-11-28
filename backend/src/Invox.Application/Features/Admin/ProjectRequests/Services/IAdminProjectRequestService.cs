using Invox.Application.Common.Models;
using Invox.Application.Features.Admin.ProjectRequests.Dtos;

namespace Invox.Application.Features.Admin.ProjectRequests.Services;

public interface IAdminProjectRequestService
{
    Task<PagedResult<AdminProjectRequestDto>> GetProjectRequestsAsync(
        ProjectRequestFilterDto filter,
        CancellationToken cancellationToken = default);

    Task<AdminProjectRequestDto?> GetProjectRequestByIdAsync(
        Guid id,
        CancellationToken cancellationToken = default);

    Task<AdminProjectRequestDto?> GetProjectRequestByReferenceNumberAsync(
        string referenceNumber,
        CancellationToken cancellationToken = default);

    Task<AdminProjectRequestDto?> UpdateStatusAsync(
        Guid id,
        string newStatus,
        CancellationToken cancellationToken = default);
}
