using Invox.Application.Features.ProjectRequests.Dtos;

namespace Invox.Application.Features.ProjectRequests.Services;

/// <summary>
/// Service interface handling the business logic and persistence for Project Builder inquiries.
/// </summary>
public interface IProjectRequestService
{
    Task<ProjectRequestResponseDto> CreateProjectRequestAsync(
        CreateProjectRequestDto dto,
        CancellationToken cancellationToken = default);
}
