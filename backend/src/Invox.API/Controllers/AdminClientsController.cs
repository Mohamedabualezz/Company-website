using System.ComponentModel.DataAnnotations;
using System.Security.Claims;
using Invox.API.Localization;
using Invox.Application.Common.Interfaces;
using Invox.Application.Common.Models;
using Invox.Application.Features.Admin.Clients.Dtos;
using Invox.Application.Features.Admin.Clients.Services;
using Invox.Application.Features.ClientPortal.Dtos;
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
    private readonly IEmailTemplateService _emailTemplateService;
    private readonly IEmailSender _emailSender;
    private readonly EmailOptions _emailOptions;
    private readonly ILogger<AdminClientsController> _logger;

    public AdminClientsController(
        IAdminClientService clientService,
        IEmailTemplateService emailTemplateService,
        IEmailSender emailSender,
        IOptions<EmailOptions> emailOptions,
        ILogger<AdminClientsController> logger)
    {
        _clientService = clientService;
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

        var clientDetail = await _clientService.GetClientByIdAsync(id, cancellationToken);
        if (clientDetail == null)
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

        var (subject, htmlBody, plainTextBody) = _emailTemplateService.RenderCustomClientEmail(
            clientDetail.FullName,
            dto.Subject,
            dto.Body,
            lang);

        var response = new SendCustomClientEmailResponseDto
        {
            Recipient = clientDetail.Email,
            Subject = subject,
            ClientMessage = savedMessage
        };

        if (!_emailSender.IsConfigured)
        {
            response.EmailSent = false;
            response.ErrorMessage = "SMTP is not configured on this server.";
            response.Message = ApiLocalizer.Pick(
                HttpContext,
                "Saved to client portal conversation, but SMTP is not configured on this server.",
                "تم حفظ الرسالة داخل محادثة العميل، لكن إعدادات إرسال البريد غير مكتملة على السيرفر.");
            return Ok(response);
        }

        try
        {
            await _emailSender.SendEmailAsync(clientDetail.Email, subject, htmlBody, plainTextBody, cancellationToken);
            response.EmailSent = true;
            response.Message = ApiLocalizer.Pick(
                HttpContext,
                $"Email sent to {clientDetail.Email} and saved in the client conversation.",
                $"تم إرسال الإيميل إلى {clientDetail.Email} وحفظه داخل محادثة العميل بنجاح.");
            _logger.LogInformation("Custom admin email sent and saved for Client {ClientId} ({Recipient}).", id, clientDetail.Email);
        }
        catch (Exception ex)
        {
            response.EmailSent = false;
            var rawError = ex.InnerException != null
                ? $"{ex.Message} | {ex.InnerException.Message}"
                : ex.Message;
            response.ErrorMessage = AdminDiagnosticsController.SanitizeError(rawError, _emailOptions.Password);
            response.Message = ApiLocalizer.Pick(
                HttpContext,
                "Message saved in client portal, but sending the email failed. Check SMTP details.",
                "تم حفظ الرسالة داخل محادثة العميل، لكن فشل إرسال الإيميل عبر SMTP.");
            _logger.LogError(ex, "Custom admin email delivery failed for Client {ClientId} ({Recipient}).", id, clientDetail.Email);
        }

        return Ok(response);
    }
}
