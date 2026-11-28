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
}
