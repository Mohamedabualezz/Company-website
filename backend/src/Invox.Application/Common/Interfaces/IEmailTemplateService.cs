using Invox.Domain.Entities;

namespace Invox.Application.Common.Interfaces;

/// <summary>
/// Service responsible for rendering branded, HTML-escaped email bodies for customer inquiries.
/// </summary>
public interface IEmailTemplateService
{
    /// <summary>
    /// Renders branded HTML and plain-text email bodies for a Project Builder inquiry.
    /// </summary>
    (string HtmlBody, string PlainTextBody) RenderProjectRequestEmail(ProjectRequest request);

    /// <summary>
    /// Renders branded HTML and plain-text email bodies for a Contact form submission.
    /// </summary>
    (string HtmlBody, string PlainTextBody) RenderContactMessageEmail(ContactMessage message);

    /// <summary>
    /// Renders a bilingual (Arabic RTL / English LTR) password reset OTP email.
    /// When <paramref name="isGoogleOnlyAccount"/> is true, explains that the user can sign in with Google
    /// or use the OTP code to set a local password.
    /// </summary>
    (string Subject, string HtmlBody, string PlainTextBody) RenderPasswordResetOtpEmail(
        string fullName,
        string otpCode,
        int expiryMinutes,
        string language,
        bool isGoogleOnlyAccount);

    /// <summary>
    /// Renders a bilingual security alert email sent immediately after a password reset/change.
    /// </summary>
    (string Subject, string HtmlBody, string PlainTextBody) RenderPasswordChangedAlertEmail(
        string fullName,
        DateTime changedAtUtc,
        string language);

    /// <summary>
    /// Renders a bilingual project status follow-up email sent manually by an admin.
    /// </summary>
    (string Subject, string HtmlBody, string PlainTextBody) RenderProjectStatusUpdateEmail(
        ProjectRequest request,
        string? note,
        string language);

    /// <summary>
    /// Renders a bilingual custom branded email composed by an admin from a client's profile page.
    /// </summary>
    (string Subject, string HtmlBody, string PlainTextBody) RenderCustomClientEmail(
        string fullName,
        string subject,
        string body,
        string language);
}
