using System.ComponentModel.DataAnnotations;
using Invox.API.Localization;
using Invox.Application.Common.Interfaces;
using Invox.Application.Common.Models;
using Invox.Application.Features.Admin.ProjectRequests.Dtos;
using Invox.Application.Features.Admin.ProjectRequests.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

namespace Invox.API.Controllers;

public sealed class SendProjectStatusEmailRequest
{
    [MaxLength(1500)]
    public string? Note { get; set; }

    [MaxLength(5)]
    public string? Language { get; set; }
}

public sealed class AdminEmailSendResultDto
{
    public bool EmailSent { get; set; }
    public string Recipient { get; set; } = string.Empty;
    public string Subject { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;
    public string? ErrorMessage { get; set; }
}

/// <summary>
/// Founder administrative endpoints for inspecting and managing customer project requests.
/// </summary>
[Route("api/admin/project-requests")]
[Authorize(Policy = "FounderPolicy")]
public class AdminProjectRequestsController : ApiControllerBase
{
    private readonly IAdminProjectRequestService _projectRequestService;
    private readonly IApplicationDbContext _context;
    private readonly IEmailTemplateService _emailTemplateService;
    private readonly IEmailSender _emailSender;
    private readonly EmailOptions _emailOptions;
    private readonly ILogger<AdminProjectRequestsController> _logger;

    public AdminProjectRequestsController(
        IAdminProjectRequestService projectRequestService,
        IApplicationDbContext context,
        IEmailTemplateService emailTemplateService,
        IEmailSender emailSender,
        IOptions<EmailOptions> emailOptions,
        ILogger<AdminProjectRequestsController> logger)
    {
        _projectRequestService = projectRequestService;
        _context = context;
        _emailTemplateService = emailTemplateService;
        _emailSender = emailSender;
        _emailOptions = emailOptions.Value;
        _logger = logger;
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

    /// <summary>
    /// Manually sends a branded status update email for the project request's current status.
    /// Does not modify the status itself.
    /// </summary>
    [HttpPost("{id:guid}/send-status-email")]
    [ProducesResponseType(typeof(AdminEmailSendResultDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> SendStatusEmail(
        Guid id,
        [FromBody] SendProjectStatusEmailRequest? dto,
        CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        var entity = await _context.ProjectRequests
            .AsNoTracking()
            .FirstOrDefaultAsync(r => r.Id == id, cancellationToken);

        if (entity == null)
        {
            return NotFound(new { message = $"Project request with ID '{id}' was not found." });
        }

        var lang = string.Equals(dto?.Language, "ar", StringComparison.OrdinalIgnoreCase)
            ? "ar"
            : string.Equals(dto?.Language, "en", StringComparison.OrdinalIgnoreCase)
                ? "en"
                : (ApiLocalizer.IsArabic(HttpContext) ? "ar" : "en");

        var (subject, htmlBody, plainTextBody) = _emailTemplateService.RenderProjectStatusUpdateEmail(
            entity,
            dto?.Note,
            lang);

        var result = new AdminEmailSendResultDto
        {
            Recipient = entity.Email,
            Subject = subject
        };

        if (!_emailSender.IsConfigured)
        {
            result.EmailSent = false;
            result.ErrorMessage = "SMTP is not configured on this server.";
            result.Message = ApiLocalizer.Pick(
                HttpContext,
                "Email delivery is not configured on this server.",
                "إعدادات إرسال البريد غير مكتملة على السيرفر.");
            return Ok(result);
        }

        try
        {
            await _emailSender.SendEmailAsync(entity.Email, subject, htmlBody, plainTextBody, cancellationToken);
            result.EmailSent = true;
            result.Message = ApiLocalizer.Pick(
                HttpContext,
                $"Status email sent to {entity.Email}.",
                $"تم إرسال إيميل تحديث الحالة إلى {entity.Email} بنجاح.");
            _logger.LogInformation("Manual status email sent for ProjectRequest {Id} ({Ref}) to {Recipient}.",
                entity.Id, entity.ReferenceNumber, entity.Email);
        }
        catch (Exception ex)
        {
            result.EmailSent = false;
            var rawError = ex.InnerException != null
                ? $"{ex.Message} | {ex.InnerException.Message}"
                : ex.Message;
            result.ErrorMessage = AdminDiagnosticsController.SanitizeError(rawError, _emailOptions.Password);
            result.Message = ApiLocalizer.Pick(
                HttpContext,
                "Could not send email via SMTP. Check SMTP settings in Account Settings.",
                "تعذر إرسال الإيميل عبر SMTP. تحقق من إعدادات البريد في صفحة الإعدادات.");
            _logger.LogError(ex, "Failed to send manual status email for ProjectRequest {Id} to {Recipient}.",
                entity.Id, entity.Email);
        }

        return Ok(result);
    }

    /// <summary>
    /// Exports project requests as a UTF-8 BOM CSV file safe for Excel (neutralizes formula injection).
    /// </summary>
    [HttpGet("export")]
    public async Task<IActionResult> ExportCsv(CancellationToken cancellationToken)
    {
        var rows = await _context.ProjectRequests
            .AsNoTracking()
            .OrderByDescending(r => r.CreatedAtUtc)
            .Select(r => new
            {
                r.ReferenceNumber,
                r.FullName,
                r.Email,
                r.Phone,
                r.CompanyName,
                r.ProjectType,
                r.ProjectScope,
                Status = r.Status.ToString(),
                r.CreatedAtUtc
            })
            .ToListAsync(cancellationToken);

        static string Csv(string? value)
        {
            var s = value ?? string.Empty;
            if (s.Length > 0 && (s[0] == '=' || s[0] == '+' || s[0] == '-' || s[0] == '@' || s[0] == '\t' || s[0] == '\r'))
            {
                s = "'" + s;
            }
            return "\"" + s.Replace("\"", "\"\"") + "\"";
        }

        var sb = new System.Text.StringBuilder();
        sb.AppendLine("ReferenceNumber,FullName,Email,Phone,CompanyName,ProjectType,ProjectScope,Status,CreatedAtUtc");
        foreach (var r in rows)
        {
            sb.AppendLine(string.Join(",",
                Csv(r.ReferenceNumber),
                Csv(r.FullName),
                Csv(r.Email),
                Csv(r.Phone),
                Csv(r.CompanyName),
                Csv(r.ProjectType),
                Csv(r.ProjectScope),
                Csv(r.Status),
                Csv(r.CreatedAtUtc.ToString("O"))));
        }

        var utf8Bom = System.Text.Encoding.UTF8.GetPreamble();
        var bytes = utf8Bom.Concat(System.Text.Encoding.UTF8.GetBytes(sb.ToString())).ToArray();
        return File(bytes, "text/csv; charset=utf-8", $"invox-project-requests-{DateTime.UtcNow:yyyyMMdd}.csv");
    }
}
