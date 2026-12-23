namespace Invox.Application.Common.Models;

/// <summary>
/// Configuration options for VAPID-based Web Push notifications.
/// </summary>
public class WebPushOptions
{
    public const string SectionName = "WebPush";

    public bool Enabled { get; set; } = true;
    public string Subject { get; set; } = "mailto:notifications@invox.local";
    public string PublicKey { get; set; } = string.Empty;
    public string PrivateKey { get; set; } = string.Empty;

    public bool IsConfigured =>
        Enabled &&
        !string.IsNullOrWhiteSpace(PublicKey) &&
        !string.IsNullOrWhiteSpace(PrivateKey) &&
        !string.IsNullOrWhiteSpace(Subject);
}
