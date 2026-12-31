using System.ComponentModel.DataAnnotations;
using System.Security.Claims;
using Invox.API.Localization;
using Invox.Application.Common.Interfaces;
using Invox.Application.Common.Models;
using Invox.Application.Features.Admin.Clients.Dtos;
using Invox.Application.Features.Admin.Clients.Services;
using Invox.Application.Features.ClientPortal.Dtos;
using Invox.Domain.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;

namespace Invox.API.Controllers;

public sealed class SendCustomClientEmailRequest
{
    [Required]
    [MaxLength(200)]
    public string Subject { get; set; } = string.Empty;

    [Required]
    [MaxLength(4000)]
    public string Body { get; set; } = string.Empty;

    [MaxLength(5)]
    public string? Language { get; set; }
}

public sealed class SendCustomClientEmailResponseDto
{
    public bool EmailSent { get; set; }
    public string Recipient { get; set; } = string.Empty;
    public string Subject { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;
    public string? ErrorMessage { get; set; }
    public ClientMessageDto? ClientMessage { get; set; }
}

/// <summary>
/// Founder administrative endpoints for client profile management, request history inspection, and internal notes.
/// </summary>
[Route("api/admin/clients")]
[Authorize(Policy = "FounderPolicy")]
public class AdminClientsController : ApiControllerBase
{
    private readonly IAdminClientService _clientService;
    private readonly IApplicationDbContext _context;
    private readonly IEmailTemplateService _emailTemplateService;
    private readonly IEmailSender _emailSender;
    private readonly EmailOptions _emailOptions;
    private readonly ILogger<AdminClientsController> _logger;

    public AdminClientsController(
        IAdminClientService clientService,
        IApplicationDbContext context,
        IEmailTemplateService emailTemplateService,
        IEmailSender emailSender,
        IOptions<EmailOptions> emailOptions,
        ILogger<AdminClientsController> logger)
    {
        _clientService = clientService;
        _context = context;
        _emailTemplateService = emailTemplateService;
        _emailSender = emailSender;
        _emailOptions = emailOptions.Value;
        _logger = logger;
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

        try
        {
            var result = await _clientService.UpdateClientAsync(id, dto, cancellationToken);
            if (result == null)
            {
                return NotFound(new { message = $"Client with ID '{id}' was not found." });
            }

            return Ok(result);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
        catch (InvalidOperationException)
        {
            return Conflict(new
            {
                message = ApiLocalizer.Pick(
                    HttpContext,
                    "This phone number is already associated with another account.",
                    "رقم الهاتف هذا مرتبط بحساب آخر بالفعل.")
            });
        }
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

        try
        {
            var result = await _clientService.MergeClientsAsync(sourceId, targetId, cancellationToken);
            if (result == null)
            {
                return NotFound(new { message = "One or both client profiles were not found." });
            }

            return Ok(result);
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(new { message = ex.Message });
        }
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

    /// <summary>
    /// Saves a custom admin message in the client's portal conversation AND immediately emails it
    /// to the client inside the branded INVOX template.
    /// </summary>
    [HttpPost("{id:guid}/send-email")]
    [ProducesResponseType(typeof(SendCustomClientEmailResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> SendEmailToClient(
        Guid id,
        [FromBody] SendCustomClientEmailRequest dto,
        CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        var clientSummary = await _clientService.GetClientSummaryAsync(id, cancellationToken);
        if (clientSummary == null)
        {
            return NotFound(new { message = $"Client with ID '{id}' was not found." });
        }

        var adminName = User.FindFirstValue(ClaimTypes.Name)
            ?? User.FindFirstValue(ClaimTypes.Email)
            ?? "INVOX Team";

        var savedMessage = await _clientService.ReplyToClientAsync(
            id,
            new SendClientMessageDto
            {
                Subject = dto.Subject.Trim(),
                Body = dto.Body.Trim()
            },
            adminName,
            cancellationToken);

        var lang = string.Equals(dto.Language, "ar", StringComparison.OrdinalIgnoreCase)
            ? "ar"
            : string.Equals(dto.Language, "en", StringComparison.OrdinalIgnoreCase)
                ? "en"
                : (ApiLocalizer.IsArabic(HttpContext) ? "ar" : "en");

        var (subject, htmlBody, _) = _emailTemplateService.RenderCustomClientEmail(
            clientSummary.FullName,
            dto.Subject,
            dto.Body,
            lang);

        var safeSubject = subject.Replace("\r", " ").Replace("\n", " ").Trim();
        if (safeSubject.Length > 256)
        {
            safeSubject = safeSubject[..256];
        }

        var response = new SendCustomClientEmailResponseDto
        {
            Recipient = clientSummary.Email,
            Subject = safeSubject,
            ClientMessage = savedMessage
        };

        var outboxEmail = new OutboxEmail(
            recipient: clientSummary.Email,
            subject: safeSubject,
            body: htmlBody);
        _context.OutboxEmails.Add(outboxEmail);
        await _context.SaveChangesAsync(cancellationToken);

        response.EmailSent = true;
        response.Message = _emailSender.IsConfigured
            ? ApiLocalizer.Pick(
                HttpContext,
                $"Message saved in client portal and queued for delivery to {clientSummary.Email}.",
                $"تم حفظ الرسالة داخل محادثة العميل وجدولة إرسال الإيميل إلى {clientSummary.Email} بنجاح.")
            : ApiLocalizer.Pick(
                HttpContext,
                "Message saved in client portal and queued, but SMTP is not configured on this server yet.",
                "تم حفظ الرسالة وجدولة الإيميل، لكن إعدادات إرسال البريد غير مكتملة على السيرفر حالياً.");

        _logger.LogInformation("Queued custom admin email {OutboxId} for Client {ClientId} ({Recipient}).",
            outboxEmail.Id, id, clientSummary.Email);

        return Ok(response);
    }
}
