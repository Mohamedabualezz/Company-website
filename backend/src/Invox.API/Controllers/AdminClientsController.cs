using System.Security.Claims;
using Invox.Application.Common.Models;
using Invox.Application.Features.Admin.Clients.Dtos;
using Invox.Application.Features.Admin.Clients.Services;
using Invox.Application.Features.ClientPortal.Dtos;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Invox.API.Controllers;

/// <summary>
/// Founder administrative endpoints for client profile management, request history inspection, and internal notes.
/// </summary>
[Route("api/admin/clients")]
[Authorize(Policy = "FounderPolicy")]
public class AdminClientsController : ApiControllerBase
{
    private readonly IAdminClientService _clientService;

    public AdminClientsController(IAdminClientService clientService)
    {
        _clientService = clientService;
    }

    /// <summary>
    /// Retrieves a paginated list of clients with optional keyword search and New vs Returning filter.
    /// </summary>
    [HttpGet]
    [ProducesResponseType(typeof(PagedResult<AdminClientListDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> GetClients(
        [FromQuery] ClientFilterDto filter,
        CancellationToken cancellationToken)
    {
        var result = await _clientService.GetClientsAsync(filter, cancellationToken);
        return Ok(result);
    }

    /// <summary>
    /// Retrieves a client profile including contact information, New/Returning status, request history, and internal notes.
    /// </summary>
    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(AdminClientDetailDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetClientById(
        Guid id,
        CancellationToken cancellationToken)
    {
        var result = await _clientService.GetClientByIdAsync(id, cancellationToken);
        if (result == null)
        {
            return NotFound(new { message = $"Client with ID '{id}' was not found." });
        }

        return Ok(result);
    }

    /// <summary>
    /// Appends an internal administrative note to a client profile.
    /// Notes are strictly internal to administrators and never visible to clients.
    /// </summary>
    [HttpPost("{id:guid}/notes")]
    [ProducesResponseType(typeof(AdminClientNoteDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> AddNote(
        Guid id,
        [FromBody] CreateClientNoteDto dto,
        CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        var authorEmail = User.FindFirstValue(ClaimTypes.Email) 
            ?? User.FindFirstValue(ClaimTypes.Name);

        var result = await _clientService.AddNoteAsync(id, dto, authorEmail, cancellationToken);
        if (result == null)
        {
            return NotFound(new { message = $"Client with ID '{id}' was not found." });
        }

        return StatusCode(StatusCodes.Status201Created, result);
    }

    /// <summary>
    /// Updates a client's name, phone number, or company name.
    /// </summary>
    [HttpPut("{id:guid}")]
    [ProducesResponseType(typeof(AdminClientDetailDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> UpdateClient(
        Guid id,
        [FromBody] UpdateClientDto dto,
        CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        var result = await _clientService.UpdateClientAsync(id, dto, cancellationToken);
        if (result == null)
        {
            return NotFound(new { message = $"Client with ID '{id}' was not found." });
        }

        return Ok(result);
    }

    /// <summary>
    /// Deletes a client profile (associated project requests remain preserved with ClientId cleared).
    /// </summary>
    [HttpDelete("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> DeleteClient(
        Guid id,
        CancellationToken cancellationToken)
    {
        var deleted = await _clientService.DeleteClientAsync(id, cancellationToken);
        if (!deleted)
        {
            return NotFound(new { message = $"Client with ID '{id}' was not found." });
        }

        return NoContent();
    }

    /// <summary>
    /// Merges a duplicate client profile into a target primary client, transferring all project requests and notes.
    /// </summary>
    [HttpPost("{sourceId:guid}/merge/{targetId:guid}")]
    [ProducesResponseType(typeof(AdminClientDetailDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> MergeClients(
        Guid sourceId,
        Guid targetId,
        CancellationToken cancellationToken)
    {
        if (sourceId == targetId)
        {
            return BadRequest(new { message = "Source and target clients must be different." });
        }

        var result = await _clientService.MergeClientsAsync(sourceId, targetId, cancellationToken);
        if (result == null)
        {
            return NotFound(new { message = "One or both client profiles were not found." });
        }

        return Ok(result);
    }

    /// <summary>
    /// Sends a direct administrative reply to a client's portal inbox.
    /// </summary>
    [HttpPost("{id:guid}/messages")]
    [ProducesResponseType(typeof(ClientMessageDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> ReplyToClient(
        Guid id,
        [FromBody] SendClientMessageDto dto,
        CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        var adminName = User.FindFirstValue(ClaimTypes.Name)
            ?? User.FindFirstValue(ClaimTypes.Email)
            ?? "INVOX Team";

        try
        {
            var result = await _clientService.ReplyToClientAsync(id, dto, adminName, cancellationToken);
            if (result == null)
            {
                return NotFound(new { message = $"Client with ID '{id}' was not found." });
            }

            return StatusCode(StatusCodes.Status201Created, result);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }
}
