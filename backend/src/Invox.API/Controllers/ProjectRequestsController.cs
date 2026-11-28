using Invox.Application.Features.ProjectRequests.Dtos;
using Invox.Application.Features.ProjectRequests.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace Invox.API.Controllers;

/// <summary>
/// Public endpoint for prospective clients submitting requirements through the interactive Project Builder wizard.
/// </summary>
[Route("api/project-requests")]
public class ProjectRequestsController : ApiControllerBase
{
    private readonly IProjectRequestService _projectRequestService;
    private readonly ILogger<ProjectRequestsController> _logger;

    public ProjectRequestsController(
        IProjectRequestService projectRequestService,
        ILogger<ProjectRequestsController> logger)
    {
        _projectRequestService = projectRequestService;
        _logger = logger;
    }

    /// <summary>
    /// Submits a customer inquiry from the interactive Project Builder wizard.
    /// </summary>
    /// <param name="dto">Submitted project scope, technical complexity, features, and contact information.</param>
    /// <param name="cancellationToken">Request cancellation token.</param>
    /// <returns>Created response containing the generated reference number.</returns>
    [HttpPost]
    [AllowAnonymous]
    [EnableRateLimiting("public-submissions")]
    [ProducesResponseType(typeof(ProjectRequestResponseDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status429TooManyRequests)]
    public async Task<IActionResult> CreateProjectRequest(
        [FromBody] CreateProjectRequestDto dto,
        CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        var result = await _projectRequestService.CreateProjectRequestAsync(dto, cancellationToken);

        _logger.LogInformation("Public ProjectRequest created with reference code {ReferenceNumber}", result.ReferenceNumber);

        // Return HTTP 201 Created with reference code payload
        return StatusCode(StatusCodes.Status201Created, result);
    }
}
