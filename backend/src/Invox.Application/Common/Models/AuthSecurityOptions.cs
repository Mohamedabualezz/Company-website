namespace Invox.Application.Common.Models;

public class AppOptions
{
    public const string SectionName = "App";

    /// <summary>
    /// Canonical public frontend base URL (e.g. https://invox-solutions.runasp.net or http://localhost:4200).
    /// </summary>
    public string FrontendUrl { get; set; } = "http://localhost:4200";
}

public class GoogleAuthOptions
{
    public const string SectionName = "GoogleAuth";

    public bool Enabled { get; set; } = true;
    public string ClientId { get; set; } = string.Empty;
    public string ClientSecret { get; set; } = string.Empty;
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
    /// High-entropy secret key used for HMAC-SHA256 hashing of OTP codes and reset email hashes.
    /// </summary>
    public string SecretKey { get; set; } = string.Empty;
    public int ExpiryMinutes { get; set; } = 10;
    public int MaxAttempts { get; set; } = 5;
    public int ResendCooldownSeconds { get; set; } = 60;
    public int ResetTokenExpiryMinutes { get; set; } = 10;
    public int MaxRequestsPerEmailPerHour { get; set; } = 5;
}
