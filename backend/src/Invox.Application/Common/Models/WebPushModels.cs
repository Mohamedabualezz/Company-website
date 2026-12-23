using System.ComponentModel.DataAnnotations;

namespace Invox.Application.Common.Models;

public class PushSubscriptionKeysDto
{
    [Required]
    [MaxLength(512)]
    public string P256dh { get; set; } = string.Empty;

    [Required]
    [MaxLength(512)]
    public string Auth { get; set; } = string.Empty;
}

public class PushSubscriptionRequestDto
{
    [Required]
    [MaxLength(2048)]
    public string Endpoint { get; set; } = string.Empty;

    [Required]
    public PushSubscriptionKeysDto Keys { get; set; } = new();
}

public class PushUnsubscribeRequestDto
{
    [Required]
    [MaxLength(2048)]
    public string Endpoint { get; set; } = string.Empty;
}

public class PushPublicKeyResponseDto
{
    public bool Enabled { get; set; }
    public string? PublicKey { get; set; }
}

public class PushStatusResponseDto
{
    public bool Enabled { get; set; }
    public bool IsSubscribed { get; set; }
    public int DeviceCount { get; set; }
}

public class WebPushPayload
{
    public string Title { get; set; } = string.Empty;
    public string Body { get; set; } = string.Empty;
    public string Url { get; set; } = "/";
    public string? Tag { get; set; }
    public string Icon { get; set; } = "/apple-touch-icon.png";
    public string Badge { get; set; } = "/favicon-32x32.png";
    public string Type { get; set; } = "general";
    public string? EntityId { get; set; }
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
}
