using Invox.Application.Common.Models;
using Invox.Application.Features.Admin.ProjectRequests.Dtos;
using Invox.Application.Features.Admin.ProjectRequests.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Invox.API.Controllers;

/// <summary>
/// Founder administrative endpoints for inspecting and managing customer project requests.
/// </summary>
[Route("api/admin/project-requests")]
[Authorize(Policy = "FounderPolicy")]
public class AdminProjectRequestsController : ApiControllerBase
{
    private readonly IAdminProjectRequestService _projectRequestService;

    public AdminProjectRequestsController(IAdminProjectRequestService projectRequestService)
    {
        _projectRequestService = projectRequestService;
    }

    /// <summary>
    /// Retrieves a paginated list of customer project requests with optional status filtering, keyword search, and sorting.
    /// </summary>
    [HttpGet]
    [ProducesResponseType(typeof(PagedResult<AdminProjectRequestDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> GetProjectRequests(
        [FromQuery] ProjectRequestFilterDto filter,
        CancellationToken cancellationToken)
    {
        var result = await _projectRequestService.GetProjectRequestsAsync(filter, cancellationToken);
        return Ok(result);
    }

    /// <summary>
    /// Retrieves complete details of a single customer project request by its unique identifier.
    /// </summary>
    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(AdminProjectRequestDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetProjectRequestById(
        Guid id,
        CancellationToken cancellationToken)
    {
        var result = await _projectRequestService.GetProjectRequestByIdAsync(id, cancellationToken);
        if (result == null)
        {
            return NotFound(new { message = $"Project request with ID '{id}' was not found." });
        }

        return Ok(result);
    }

    /// <summary>
    /// Retrieves complete details of a single customer project request by its unique reference number.
    /// Useful for direct navigation from notifications.
    /// </summary>
    [HttpGet("by-ref/{referenceNumber}")]
    [ProducesResponseType(typeof(AdminProjectRequestDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetProjectRequestByReferenceNumber(
        string referenceNumber,
        CancellationToken cancellationToken)
    {
        var result = await _projectRequestService.GetProjectRequestByReferenceNumberAsync(referenceNumber, cancellationToken);
        if (result == null)
        {
            return NotFound(new { message = $"Project request with reference '{referenceNumber}' was not found." });
        }

        return Ok(result);
    }

    /// <summary>
    /// Updates the review/contact status of a project request.
    /// Valid statuses: New, InReview, Contacted, Archived.
    /// Original customer submission details and reference numbers are immutable.
    /// </summary>
    [HttpPatch("{id:guid}/status")]
    [ProducesResponseType(typeof(AdminProjectRequestDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> UpdateStatus(
        Guid id,
        [FromBody] UpdateProjectRequestStatusDto dto,
        CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        try
        {
            var result = await _projectRequestService.UpdateStatusAsync(id, dto.Status, cancellationToken);
            if (result == null)
            {
                return NotFound(new { message = $"Project request with ID '{id}' was not found." });
            }

            return Ok(result);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }
}
