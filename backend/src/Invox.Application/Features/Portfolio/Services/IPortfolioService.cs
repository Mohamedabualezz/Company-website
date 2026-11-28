using Invox.Application.Features.Portfolio.Dtos;

namespace Invox.Application.Features.Portfolio.Services;

/// <summary>
/// Public read-only service providing access to published portfolio projects.
/// </summary>
public interface IPortfolioService
{
    Task<IReadOnlyList<PortfolioProjectDto>> GetPublishedProjectsAsync(
        string? category = null,
        CancellationToken cancellationToken = default);

    Task<PortfolioProjectDto?> GetPublishedProjectBySlugAsync(
        string slug,
        CancellationToken cancellationToken = default);
}
