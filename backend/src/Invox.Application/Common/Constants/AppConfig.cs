namespace Invox.Application.Common.Constants;

/// <summary>
/// Single source of truth for all non-secret, fixed application configuration values.
/// Secrets and environment-specific URLs live exclusively in server environment variables / user-secrets.
/// </summary>
public static class AppConfig
{
    public const string AppName = "INVOX";
    public const string CompanyDisplayName = "INVOX Software Company";

    public static class Urls
    {
        public const string ProductionFrontendUrl = "https://invox.doasp.net";
        public const string ProductionApiUrl = "https://invoxbackend.flyasp.net";
        public const string DevelopmentFrontendUrl = "http://localhost:4200";
        public const string DevelopmentApiUrl = "http://localhost:5159";

        public static string GetFrontendUrl(bool isProduction)
            => isProduction ? ProductionFrontendUrl : DevelopmentFrontendUrl;

        public static string GetApiUrl(bool isProduction)
            => isProduction ? ProductionApiUrl : DevelopmentApiUrl;
    }

    public static class Auth
    {
        public const int AccessTokenExpirationMinutes = 60;
        public const int PasswordMinLength = 6;
        public const bool PasswordRequireLetter = true;
        public const int LockoutMaxFailedAttempts = 5;
        public const int LockoutDurationMinutes = 15;
    }

    public static class GoogleOAuth
    {
        public const string ProviderName = "Google";
        public const string AuthorizationEndpoint = "https://accounts.google.com/o/oauth2/v2/auth";
        public const string TokenEndpoint = "https://oauth2.googleapis.com/token";
        public const string CallbackPath = "/api/client-auth/google/callback";
        public const string Scopes = "openid email profile";
        public const string StateCookieName = "invox_oauth_state";
        public const int TransactionExpiryMinutes = 10;
        public const int ExchangeCodeExpirySeconds = 60;
    }

    public static class Otp
    {
        public const int CodeLength = 6;
        public const int ExpiryMinutes = 10;
        public const int MaxAttempts = 5;
        public const int ResendCooldownSeconds = 60;
        public const int ResetTokenExpiryMinutes = 10;
        public const int MaxRequestsPerEmailPerHour = 5;
    }

    public static class Email
    {
        public const string DefaultSmtpHost = "smtp.gmail.com";
        public const int DefaultSmtpPort = 587;
        public const bool EnableSsl = true;
        public const int SmtpTimeoutMs = 15000;
        public const string DefaultFromName = CompanyDisplayName;
        public const string DevPickupDirectory = "EmailDrop";
        public const int OutboxPollingIntervalSeconds = 5;
        public const int OutboxBatchSize = 10;
        public const int OutboxMaxRetryAttempts = 5;
        public const int OutboxBaseRetryDelaySeconds = 30;
        public const int OutboxMaxRetryDelaySeconds = 3600;
    }

    public static class RateLimits
    {
        public const int AuthLoginPermitLimit = 10;
        public const int AuthLoginWindowMinutes = 1;
        public const int PublicSubmissionPermitLimit = 5;
        public const int PublicSubmissionWindowMinutes = 1;
        public const int OtpRequestPermitLimit = 5;
        public const int OtpRequestWindowMinutes = 1;
        public const int OtpVerifyPermitLimit = 10;
        public const int OtpVerifyWindowMinutes = 1;
    }

    public static class WebPush
    {
        public const string DefaultIcon = "/apple-touch-icon.png";
        public const string DefaultBadge = "/favicon-32x32.png";
    }
}
