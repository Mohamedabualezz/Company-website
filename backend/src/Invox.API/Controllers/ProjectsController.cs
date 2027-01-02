using Invox.Application.Features.Portfolio.Dtos;
using Invox.Application.Features.Portfolio.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Invox.API.Controllers;

/// <summary>
/// Public read-only endpoints for browsing published portfolio case studies and project details.
/// </summary>
[Route("api/projects")]
public class ProjectsController : ApiControllerBase
{
    private readonly IPortfolioService _portfolioService;

    public ProjectsController(IPortfolioService portfolioService)
    {
        _portfolioService = portfolioService;
    }

    /// <summary>
    /// Retrieves all published portfolio projects, optionally filtered by category.
    /// </summary>
    /// <param name="category">Optional category filter (e.g. 'Web', 'Mobile', 'AI', 'SaaS', 'ERP', or 'All').</param>
    /// <param name="cancellationToken">Request cancellation token.</param>
    /// <returns>Ordered list of published public portfolio projects.</returns>
    [HttpGet]
    [AllowAnonymous]
    [ProducesResponseType(typeof(IReadOnlyList<PortfolioProjectDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetProjects(
        [FromQuery] string? category,
        CancellationToken cancellationToken)
    {
        Response.Headers.CacheControl = "no-store, no-cache, must-revalidate";
        var projects = await _portfolioService.GetPublishedProjectsAsync(category, cancellationToken);
        return Ok(projects);
    }

    /// <summary>
    /// Retrieves a single published portfolio case study by its unique URL slug.
    /// </summary>
    /// <param name="slug">Unique URL slug identifier of the project.</param>
    /// <param name="cancellationToken">Request cancellation token.</param>
    /// <returns>Public project detail representation or 404 if not found / unpublished.</returns>
    [HttpGet("{slug}")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(PortfolioProjectDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetProjectBySlug(
        string slug,
        CancellationToken cancellationToken)
    {
        Response.Headers.CacheControl = "no-store, no-cache, must-revalidate";
        var project = await _portfolioService.GetPublishedProjectBySlugAsync(slug, cancellationToken);

        if (project == null)
        {
            return NotFound(new { message = $"Project with slug '{slug}' was not found or is not published." });
        }

        return Ok(project);
    }
}
