namespace Invox.Application.Common.Models;

/// <summary>
/// Configuration options for outbound email delivery, SMTP transport, and background outbox processing.
/// </summary>
public class EmailOptions
{
    public const string SectionName = "Email";

    /// <summary>
    /// The official company recipient address for all customer inquiries and contact submissions.
    /// Default: mohamedebrahim24556@gmail.com
    /// Can be overridden via environment variable INVOX_COMPANY_EMAIL or Email:CompanyEmail.
    /// </summary>
    public string CompanyEmail { get; set; } = "mohamedebrahim24556@gmail.com";

    /// <summary>
    /// Outgoing SMTP host (e.g., smtp.gmail.com or mail.invox.local).
    /// </summary>
    public string? SmtpHost { get; set; }

    /// <summary>
    /// Outgoing SMTP port. Defaults to 587 (STARTTLS).
    /// </summary>
    public int SmtpPort { get; set; } = 587;

    /// <summary>
    /// SMTP authentication username.
    /// </summary>
    public string? Username { get; set; }

    /// <summary>
    /// SMTP authentication password.
    /// </summary>
    public string? Password { get; set; }

    /// <summary>
    /// Sender email address appearing on outgoing notification emails.
    /// </summary>
    public string FromAddress { get; set; } = "noreply@invox.local";

    /// <summary>
    /// Sender display name.
    /// </summary>
    public string FromName { get; set; } = "INVOX Software Company";

    /// <summary>
    /// Whether SSL/TLS encryption is enabled on the SMTP connection.
    /// </summary>
    public bool EnableSsl { get; set; } = true;

    /// <summary>
    /// Frequency at which the background outbox worker polls for queued emails (in seconds).
    /// </summary>
    public int PollingIntervalSeconds { get; set; } = 5;

    /// <summary>
    /// Maximum number of queued emails processed in a single worker cycle.
    /// </summary>
    public int BatchSize { get; set; } = 10;

    /// <summary>
    /// Maximum number of delivery attempts before an email is permanently marked as Failed.
    /// </summary>
    public int MaxRetryAttempts { get; set; } = 5;

    /// <summary>
    /// Base delay in seconds used for bounded exponential backoff calculation.
    /// </summary>
    public int BaseRetryDelaySeconds { get; set; } = 30;

    /// <summary>
    /// Upper bound cap for exponential backoff delay (in seconds).
    /// </summary>
    public int MaxRetryDelaySeconds { get; set; } = 3600;

    /// <summary>
    /// Optional pickup directory path where outgoing emails are saved as .eml files when SMTP host is unconfigured or during testing.
    /// </summary>
    public string? PickupDirectory { get; set; }

    /// <summary>
    /// Whether to allow anonymous SMTP transmission without username/password (e.g. localhost mail sinks like Papercut, Mailpit, MailHog).
    /// </summary>
    public bool AllowAnonymousSmtp { get; set; } = false;

    /// <summary>
    /// Public base URL of the frontend admin dashboard used in notification email links.
    /// Can be overridden via INVOX_ADMIN_URL or Email:AdminDashboardBaseUrl.
    /// </summary>
    public string AdminDashboardBaseUrl { get; set; } = "http://localhost:4200";
}
