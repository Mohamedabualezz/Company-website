using Invox.Application.Common.Constants;

namespace Invox.Application.Common.Models;

public class AppOptions
{
    public const string SectionName = "App";

    /// <summary>
    /// Canonical public frontend base URL (from APP_URL).
    /// </summary>
    public string FrontendUrl { get; set; } = string.Empty;

    /// <summary>
    /// Canonical public backend API base URL (from API_URL).
    /// </summary>
    public string ApiUrl { get; set; } = string.Empty;
}

public class GoogleAuthOptions
{
    public const string SectionName = "GoogleAuth";

    /// <summary>
    /// Automatically enabled when both ClientId and ClientSecret are configured.
    /// </summary>
    public bool Enabled { get; set; } = false;
    public string ClientId { get; set; } = string.Empty;
    public string ClientSecret { get; set; } = string.Empty;

    /// <summary>
    /// Derived automatically from API_URL + <see cref="AppConfig.GoogleOAuth.CallbackPath"/>.
    /// </summary>
    public string RedirectUri { get; set; } = string.Empty;

    public bool IsConfigured =>
        Enabled &&
        !string.IsNullOrWhiteSpace(ClientId) &&
        !string.IsNullOrWhiteSpace(ClientSecret) &&
        !string.IsNullOrWhiteSpace(RedirectUri);
}

public class OtpOptions
{
    public const string SectionName = "Otp";

    /// <summary>
    /// High-entropy secret key used for HMAC-SHA256 hashing of OTP codes and reset email hashes (from OTP_SECRET).
    /// </summary>
    public string SecretKey { get; set; } = string.Empty;
    public int ExpiryMinutes { get; set; } = AppConfig.Otp.ExpiryMinutes;
    public int MaxAttempts { get; set; } = AppConfig.Otp.MaxAttempts;
    public int ResendCooldownSeconds { get; set; } = AppConfig.Otp.ResendCooldownSeconds;
    public int ResetTokenExpiryMinutes { get; set; } = AppConfig.Otp.ResetTokenExpiryMinutes;
    public int MaxRequestsPerEmailPerHour { get; set; } = AppConfig.Otp.MaxRequestsPerEmailPerHour;
}
