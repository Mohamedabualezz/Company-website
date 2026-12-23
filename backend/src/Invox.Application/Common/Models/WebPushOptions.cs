using Invox.Application.Common.Constants;

namespace Invox.Application.Common.Models;

/// <summary>
/// Configuration options for VAPID-based Web Push notifications.
/// Enabled automatically when both PublicKey and PrivateKey are provided.
/// Subject is derived automatically from mailto:(COMPANY_EMAIL ?? EMAIL_FROM).
/// </summary>
public class WebPushOptions
{
    public const string SectionName = "WebPush";

    public bool Enabled { get; set; } = false;
    public string Subject { get; set; } = string.Empty;
    public string PublicKey { get; set; } = string.Empty;
    public string PrivateKey { get; set; } = string.Empty;

    public bool IsConfigured =>
        Enabled &&
        !string.IsNullOrWhiteSpace(PublicKey) &&
        !string.IsNullOrWhiteSpace(PrivateKey) &&
        !string.IsNullOrWhiteSpace(Subject);
}

public class WebPushPayloadDefaults
{
    public const string Icon = AppConfig.WebPush.DefaultIcon;
    public const string Badge = AppConfig.WebPush.DefaultBadge;
}
