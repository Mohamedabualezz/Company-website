namespace Invox.Application.Common.Interfaces;

/// <summary>
/// Abstraction for SMTP email transmission.
/// </summary>
public interface IEmailSender
{
    /// <summary>
    /// Indicates whether valid SMTP host, credentials, and settings are configured.
    /// </summary>
    bool IsConfigured { get; }

    /// <summary>
    /// Transmits an email message with HTML and plain-text alternatives.
    /// </summary>
    Task SendEmailAsync(
        string recipient,
        string subject,
        string htmlBody,
        string plainTextBody,
        CancellationToken cancellationToken = default);
}
