using Invox.Application.Common.Models;
using Invox.Application.Features.Admin.ContactMessages.Dtos;
using Invox.Application.Features.Admin.ContactMessages.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Invox.API.Controllers;

/// <summary>
/// Founder administrative endpoints for inspecting and managing customer contact inquiries.
/// </summary>
[Route("api/admin/contact-messages")]
[Authorize(Policy = "FounderPolicy")]
public class AdminContactMessagesController : ApiControllerBase
{
    private readonly IAdminContactMessageService _contactMessageService;

    public AdminContactMessagesController(IAdminContactMessageService contactMessageService)
    {
        _contactMessageService = contactMessageService;
    }

    /// <summary>
    /// Retrieves a paginated list of contact inquiries with optional status filtering, keyword search, and sorting.
    /// </summary>
    [HttpGet]
    [ProducesResponseType(typeof(PagedResult<AdminContactMessageDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> GetContactMessages(
        [FromQuery] ContactMessageFilterDto filter,
        CancellationToken cancellationToken)
    {
        var result = await _contactMessageService.GetContactMessagesAsync(filter, cancellationToken);
        return Ok(result);
    }

    /// <summary>
    /// Retrieves complete details of a single contact message by its unique identifier.
    /// </summary>
    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(AdminContactMessageDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetContactMessageById(
        Guid id,
        CancellationToken cancellationToken)
    {
        var result = await _contactMessageService.GetContactMessageByIdAsync(id, cancellationToken);
        if (result == null)
        {
            return NotFound(new { message = $"Contact message with ID '{id}' was not found." });
        }

        return Ok(result);
    }

    /// <summary>
    /// Updates the processing status of a contact message.
    /// Valid statuses: Unread, Read, Replied, Archived.
    /// Original submitted message content is immutable.
    /// </summary>
    [HttpPatch("{id:guid}/status")]
    [ProducesResponseType(typeof(AdminContactMessageDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> UpdateStatus(
        Guid id,
        [FromBody] UpdateContactMessageStatusDto dto,
        CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        try
        {
            var result = await _contactMessageService.UpdateStatusAsync(id, dto.Status, cancellationToken);
            if (result == null)
            {
                return NotFound(new { message = $"Contact message with ID '{id}' was not found." });
            }

            return Ok(result);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }
}
