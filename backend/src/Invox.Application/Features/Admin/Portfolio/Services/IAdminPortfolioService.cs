using Invox.Application.Common.Models;
using Invox.Application.Features.Admin.Portfolio.Dtos;

namespace Invox.Application.Features.Admin.Portfolio.Services;

public interface IAdminPortfolioService
{
    Task<PagedResult<AdminPortfolioProjectDto>> GetProjectsAsync(
        AdminPortfolioFilterDto filter,
        CancellationToken cancellationToken = default);

    Task<AdminPortfolioProjectDto?> GetProjectByIdAsync(
        Guid id,
        CancellationToken cancellationToken = default);

    Task<AdminPortfolioProjectDto> CreateProjectAsync(
        CreatePortfolioProjectDto dto,
        CancellationToken cancellationToken = default);

    Task<AdminPortfolioProjectDto?> UpdateProjectAsync(
        Guid id,
        UpdatePortfolioProjectDto dto,
        CancellationToken cancellationToken = default);

    Task<bool> DeleteProjectAsync(
        Guid id,
        CancellationToken cancellationToken = default);
}
