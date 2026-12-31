using System.ComponentModel.DataAnnotations;
using System.Security.Claims;
using Invox.API.Localization;
using Invox.Application.Common.Interfaces;
using Invox.Application.Common.Models;
using Invox.Domain.Enums;
using Invox.Infrastructure.Persistence;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

namespace Invox.API.Controllers;

public sealed class TestEmailRequest
{
    [EmailAddress]
    [MaxLength(256)]
    public string? Recipient { get; set; }
}

public sealed class TestEmailResultDto
{
    public bool Succeeded { get; set; }
    public bool IsConfigured { get; set; }
    public string Recipient { get; set; } = string.Empty;
    public string SmtpHost { get; set; } = string.Empty;
    public int SmtpPort { get; set; }
    public bool EnableSsl { get; set; }
    public string FromAddress { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;
    public string? ErrorType { get; set; }
    public string? ErrorMessage { get; set; }
    public string? InnerErrorMessage { get; set; }
}

/// <summary>
/// Protected diagnostic endpoints for Founders to verify production infrastructure (such as SMTP delivery)
/// without exposing secrets or environment credentials.
/// </summary>
[Route("api/admin/diagnostics")]
[Authorize(Policy = "FounderPolicy")]
public class AdminDiagnosticsController : ApiControllerBase
{
    private readonly IEmailSender _emailSender;
    private readonly ApplicationDbContext _dbContext;
    private readonly EmailOptions _emailOptions;
    private readonly ILogger<AdminDiagnosticsController> _logger;

    public AdminDiagnosticsController(
        IEmailSender emailSender,
        ApplicationDbContext dbContext,
        IOptions<EmailOptions> emailOptions,
        ILogger<AdminDiagnosticsController> logger)
    {
        _emailSender = emailSender;
        _dbContext = dbContext;
        _emailOptions = emailOptions.Value;
        _logger = logger;
    }

    /// <summary>
    /// Attempts a live SMTP send to the specified address (or the signed-in founder's email) and returns
    /// sanitized delivery/error details without exposing passwords or secrets.
    /// </summary>
    [HttpPost("test-email")]
    [EnableRateLimiting("auth-login")]
    [ProducesResponseType(typeof(TestEmailResultDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> SendTestEmail(
        [FromBody] TestEmailRequest? request,
        CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        var founderEmail = User.FindFirstValue(ClaimTypes.Email)
            ?? User.FindFirstValue("email")
            ?? string.Empty;

        var targetEmail = string.IsNullOrWhiteSpace(request?.Recipient)
            ? founderEmail.Trim()
            : request!.Recipient!.Trim();

        var emailValidator = new EmailAddressAttribute();
        if (string.IsNullOrWhiteSpace(targetEmail) || !emailValidator.IsValid(targetEmail))
        {
            return BadRequest(new
            {
                message = ApiLocalizer.Pick(
                    HttpContext,
                    "Please enter a valid recipient email address.",
                    "يرجى إدخال بريد إلكتروني صحيح للاستقبال.")
            });
        }

        var result = new TestEmailResultDto
        {
            IsConfigured = _emailSender.IsConfigured,
            Recipient = targetEmail,
            SmtpHost = _emailOptions.SmtpHost ?? string.Empty,
            SmtpPort = _emailOptions.SmtpPort,
            EnableSsl = _emailOptions.EnableSsl,
            FromAddress = _emailOptions.FromAddress
        };

        if (!_emailSender.IsConfigured)
        {
            result.Succeeded = false;
            result.ErrorType = "NotConfigured";
            result.ErrorMessage = "SMTP host or sender username is missing.";
            result.Message = ApiLocalizer.Pick(
                HttpContext,
                "Email delivery is not configured on this server.",
                "إعدادات إرسال البريد غير مكتملة على السيرفر.");
            return Ok(result);
        }

        var isAr = ApiLocalizer.IsArabic(HttpContext);
        var nowUtc = DateTime.UtcNow.ToString("yyyy-MM-dd HH:mm:ss") + " UTC";
        var subject = isAr
            ? "اختبار إرسال البريد الإلكتروني – INVOX"
            : "SMTP Delivery Test – INVOX";
        var html = isAr
            ? $@"<div dir=""rtl"" style=""font-family:'Segoe UI',Tahoma,Arial,sans-serif;padding:24px;background:#f8fafc;color:#0f172a;""><div style=""max-width:520px;margin:0 auto;background:#ffffff;border:1px solid #e2e8f0;border-radius:12px;padding:24px;""><h2 style=""margin:0 0 12px;color:#0f2342;"">تم الإرسال بنجاح</h2><p style=""margin:0 0 10px;line-height:1.7;"">هذه رسالة اختبار من لوحة تحكم <strong>INVOX</strong> للتأكد من أن إعدادات البريد الإلكتروني (SMTP) تعمل بشكل سليم.</p><p style=""margin:0;color:#64748b;font-size:13px;direction:ltr;text-align:right;"">{nowUtc}</p></div></div>"
            : $@"<div dir=""ltr"" style=""font-family:'Segoe UI',Tahoma,Arial,sans-serif;padding:24px;background:#f8fafc;color:#0f172a;""><div style=""max-width:520px;margin:0 auto;background:#ffffff;border:1px solid #e2e8f0;border-radius:12px;padding:24px;""><h2 style=""margin:0 0 12px;color:#0f2342;"">SMTP Test Successful</h2><p style=""margin:0 0 10px;line-height:1.7;"">This is a diagnostic test message from your <strong>INVOX</strong> Admin Dashboard confirming SMTP delivery works properly.</p><p style=""margin:0;color:#64748b;font-size:13px;"">{nowUtc}</p></div></div>";
        var plainText = isAr
            ? $"رسالة اختبار من لوحة تحكم INVOX. إعدادات SMTP تعمل بنجاح. ({nowUtc})"
            : $"Diagnostic test message from INVOX Admin Dashboard. SMTP delivery works properly. ({nowUtc})";

        try
        {
            await _emailSender.SendEmailAsync(targetEmail, subject, html, plainText, cancellationToken);
            result.Succeeded = true;
            result.Message = ApiLocalizer.Pick(
                HttpContext,
                $"Test email delivered to {targetEmail}. Please check your inbox and Spam folder.",
                $"تم إرسال رسالة الاختبار إلى {targetEmail} بنجاح. يرجى مراجعة البريد الوارد ومجلد Spam.");
            _logger.LogInformation("Founder SMTP diagnostic test succeeded for {Recipient}.", targetEmail);
        }
        catch (Exception ex)
        {
            result.Succeeded = false;
            result.ErrorType = ex.GetType().Name;
            result.ErrorMessage = SanitizeSecret(ex.Message, _emailOptions.Password);
            result.InnerErrorMessage = ex.InnerException != null
                ? SanitizeSecret(ex.InnerException.Message, _emailOptions.Password)
                : null;
            result.Message = ApiLocalizer.Pick(
                HttpContext,
                "SMTP test failed. Check the error details below.",
                "فشل إرسال رسالة الاختبار. راجع تفاصيل الخطأ بالأسفل.");
            _logger.LogError(ex, "Founder SMTP diagnostic test failed for {Recipient} via {Host}:{Port}.",
                targetEmail, _emailOptions.SmtpHost, _emailOptions.SmtpPort);
        }

        return Ok(result);
    }

    /// <summary>
    /// Lists recent failed or pending OutboxEmail entries for founder monitoring (never exposes email bodies).
    /// </summary>
    [HttpGet("outbox")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> ListOutboxEmails(
        [FromQuery] string? status,
        CancellationToken cancellationToken)
    {
        var query = _dbContext.OutboxEmails.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(status) && Enum.TryParse<OutboxEmailStatus>(status, true, out var parsedStatus))
        {
            query = query.Where(e => e.Status == parsedStatus);
        }

        var items = await query
            .OrderByDescending(e => e.CreatedAtUtc)
            .Take(100)
            .Select(e => new
            {
                e.Id,
                e.Recipient,
                e.Subject,
                Status = e.Status.ToString(),
                e.RetryCount,
                e.NextRetryAtUtc,
                e.SentAtUtc,
                e.ErrorMessage,
                e.CreatedAtUtc
            })
            .ToListAsync(cancellationToken);

        return Ok(items);
    }

    /// <summary>
    /// Re-queues a failed OutboxEmail entry for immediate background retry.
    /// </summary>
    [HttpPost("outbox/{id:guid}/retry")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> RetryOutboxEmail(Guid id, CancellationToken cancellationToken)
    {
        var email = await _dbContext.OutboxEmails.FirstOrDefaultAsync(e => e.Id == id, cancellationToken);
        if (email == null)
        {
            return NotFound(new { message = "Outbox email not found." });
        }

        email.ResetForManualRetry();
        await _dbContext.SaveChangesAsync(cancellationToken);

        _logger.LogInformation("Founder manually re-queued OutboxEmail {Id} for retry.", id);
        return Ok(new { id = email.Id, status = email.Status.ToString() });
    }

    internal static string SanitizeError(string message, string? password)
        => SanitizeSecret(message, password);

    private static string SanitizeSecret(string message, string? password)
    {
        if (string.IsNullOrWhiteSpace(message) || string.IsNullOrWhiteSpace(password))
        {
            return message;
        }

        var redacted = message.Replace(password, "***", StringComparison.Ordinal);
        var noSpaces = string.Concat(password.Where(c => !char.IsWhiteSpace(c)));
        if (!string.IsNullOrEmpty(noSpaces))
        {
            redacted = redacted.Replace(noSpaces, "***", StringComparison.Ordinal);
        }
        return redacted;
    }
}
