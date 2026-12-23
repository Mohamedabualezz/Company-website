using Invox.Application.Common.Constants;

namespace Invox.Application.Common.Models;

/// <summary>
/// Configuration options for outbound email delivery, SMTP transport, and background outbox processing.
/// Non-secret defaults are centralized in <see cref="AppConfig.Email"/>.
/// </summary>
public class EmailOptions
{
    public const string SectionName = "Email";

    /// <summary>
    /// Official company recipient address for customer inquiries (from COMPANY_EMAIL, falling back to EMAIL_FROM).
    /// </summary>
    public string CompanyEmail { get; set; } = string.Empty;

    public string? SmtpHost { get; set; }
    public int SmtpPort { get; set; } = AppConfig.Email.DefaultSmtpPort;
    public string? Username { get; set; }
    public string? Password { get; set; }

    /// <summary>
    /// Verified sender email address (from EMAIL_FROM).
    /// </summary>
    public string FromAddress { get; set; } = string.Empty;
    public string FromName { get; set; } = AppConfig.Email.DefaultFromName;
    public bool EnableSsl { get; set; } = AppConfig.Email.EnableSsl;
    public int PollingIntervalSeconds { get; set; } = AppConfig.Email.OutboxPollingIntervalSeconds;
    public int BatchSize { get; set; } = AppConfig.Email.OutboxBatchSize;
    public int MaxRetryAttempts { get; set; } = AppConfig.Email.OutboxMaxRetryAttempts;
    public int BaseRetryDelaySeconds { get; set; } = AppConfig.Email.OutboxBaseRetryDelaySeconds;
    public int MaxRetryDelaySeconds { get; set; } = AppConfig.Email.OutboxMaxRetryDelaySeconds;
    public string? PickupDirectory { get; set; }
    public bool AllowAnonymousSmtp { get; set; } = false;

    /// <summary>
    /// Derived automatically from APP_URL.
    /// </summary>
    public string AdminDashboardBaseUrl { get; set; } = string.Empty;
}
