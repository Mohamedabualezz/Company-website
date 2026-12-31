using Invox.Application.Common.Constants;
using Invox.Application.Common.Interfaces;
using Invox.Application.Common.Models;
using Invox.Application.Features.Admin.Clients.Services;
using Invox.Application.Features.Admin.ContactMessages.Services;
using Invox.Application.Features.Admin.Metrics.Services;
using Invox.Application.Features.Admin.Notifications.Services;
using Invox.Application.Features.Admin.Portfolio.Services;
using Invox.Application.Features.Admin.ProjectRequests.Services;
using Invox.Application.Features.ClientPortal.Services;
using Invox.Application.Features.Contact.Services;
using Invox.Application.Features.Founders.Services;
using Invox.Application.Features.Partners.Services;
using Invox.Application.Features.Portfolio.Services;
using Invox.Application.Features.ProjectRequests.Services;
using Invox.Application.Features.ShowcaseClients.Services;
using Invox.Application.Features.SiteSettings.Services;
using Invox.Infrastructure.BackgroundJobs;
using Invox.Infrastructure.Identity;
using Invox.Infrastructure.Persistence;
using Invox.Infrastructure.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Invox.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructureServices(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.AddSingleton<IDateTimeProvider, DateTimeProvider>();
        services.AddDataProtection();

        // Database connection (DATABASE_URL or ConnectionStrings:DefaultConnection)
        services.AddDbContext<ApplicationDbContext>((_, options) =>
        {
            var connectionString = ResolveDefaultConnectionString(configuration);
            if (string.IsNullOrWhiteSpace(connectionString))
            {
                throw new InvalidOperationException(
                    "Missing required database setting: set 'DATABASE_URL' (or 'ConnectionStrings:DefaultConnection').");
            }

            options.UseSqlServer(connectionString, sqlServerOptions =>
            {
                sqlServerOptions.MigrationsAssembly(typeof(ApplicationDbContext).Assembly.FullName);
                sqlServerOptions.EnableRetryOnFailure(
                    maxRetryCount: 3,
                    maxRetryDelay: TimeSpan.FromSeconds(5),
                    errorNumbersToAdd: null);
            });
        });

        services.AddScoped<IApplicationDbContext>(sp =>
            sp.GetRequiredService<ApplicationDbContext>());

        // ASP.NET Core Identity using centralized AppConfig policy constants
        services.AddIdentityCore<ApplicationUser>(options =>
        {
            options.Password.RequireDigit = false;
            options.Password.RequireLowercase = false;
            options.Password.RequireUppercase = false;
            options.Password.RequireNonAlphanumeric = false;
            options.Password.RequiredLength = AppConfig.Auth.PasswordMinLength;

            options.User.RequireUniqueEmail = true;

            options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(AppConfig.Auth.LockoutDurationMinutes);
            options.Lockout.MaxFailedAccessAttempts = AppConfig.Auth.LockoutMaxFailedAttempts;
            options.Lockout.AllowedForNewUsers = true;
        })
        .AddRoles<IdentityRole<Guid>>()
        .AddEntityFrameworkStores<ApplicationDbContext>()
        .AddDefaultTokenProviders()
        .AddPasswordValidator<RequireLetterPasswordValidator>();

        services.AddScoped<IJwtTokenService, JwtTokenService>();
        services.AddScoped<IFounderProvisioningService, FounderProvisioningService>();

        services.AddScoped<IReferenceNumberGenerator, ReferenceNumberGenerator>();
        services.AddScoped<IProjectRequestService, ProjectRequestService>();
        services.AddScoped<IContactMessageService, ContactMessageService>();
        services.AddScoped<IPortfolioService, PortfolioService>();

        // Resolve URLs automatically from environment (with optional APP_URL / API_URL override)
        var isDevelopment = string.Equals(configuration["ASPNETCORE_ENVIRONMENT"], "Development", StringComparison.OrdinalIgnoreCase);
        var frontendUrl = ResolveFirstNonEmpty(configuration, "APP_URL", "App:FrontendUrl")?.TrimEnd('/')
            ?? AppConfig.Urls.GetFrontendUrl(isProduction: !isDevelopment);
        var apiUrl = ResolveFirstNonEmpty(configuration, "API_URL", "App:ApiUrl")?.TrimEnd('/')
            ?? AppConfig.Urls.GetApiUrl(isProduction: !isDevelopment);

        // EMAIL_FROM doubles as SMTP_USERNAME, COMPANY_EMAIL, and VAPID subject (ideal for Gmail SMTP)
        var emailFrom = ResolveFirstNonEmpty(configuration, "EMAIL_FROM", "SMTP_USERNAME", "INVOX_SMTP_USERNAME", "Email:FromAddress") ?? string.Empty;
        var smtpUser = ResolveFirstNonEmpty(configuration, "SMTP_USERNAME", "INVOX_SMTP_USERNAME", "Email:Username") ?? emailFrom;
        var companyEmail = ResolveFirstNonEmpty(configuration, "COMPANY_EMAIL", "Email:CompanyEmail") ?? emailFrom;
        var smtpPassword = ResolveFirstNonEmpty(configuration, "SMTP_PASSWORD", "INVOX_SMTP_PASSWORD", "Email:Password");
        var configuredSmtpHost = ResolveFirstNonEmpty(configuration, "SMTP_HOST", "INVOX_SMTP_HOST", "Email:SmtpHost");
        var configuredSmtpPortRaw = ResolveFirstNonEmpty(configuration, "SMTP_PORT", "INVOX_SMTP_PORT", "Email:SmtpPort");
        var smtpPort = int.TryParse(configuredSmtpPortRaw, out var parsedPort) && parsedPort > 0 && parsedPort <= 65535
            ? parsedPort
            : AppConfig.Email.DefaultSmtpPort;

        services.Configure<AppOptions>(options =>
        {
            options.FrontendUrl = frontendUrl;
            options.ApiUrl = apiUrl;
        });

        services.Configure<EmailOptions>(options =>
        {
            options.SmtpHost = configuredSmtpHost ?? (isDevelopment && string.IsNullOrWhiteSpace(smtpPassword) ? null : AppConfig.Email.DefaultSmtpHost);
            options.Username = smtpUser;
            options.Password = smtpPassword;
            options.FromAddress = emailFrom;
            options.CompanyEmail = companyEmail;
            options.FromName = AppConfig.Email.DefaultFromName;
            options.SmtpPort = smtpPort;
            options.EnableSsl = AppConfig.Email.EnableSsl;
            options.PollingIntervalSeconds = AppConfig.Email.OutboxPollingIntervalSeconds;
            options.BatchSize = AppConfig.Email.OutboxBatchSize;
            options.MaxRetryAttempts = AppConfig.Email.OutboxMaxRetryAttempts;
            options.BaseRetryDelaySeconds = AppConfig.Email.OutboxBaseRetryDelaySeconds;
            options.MaxRetryDelaySeconds = AppConfig.Email.OutboxMaxRetryDelaySeconds;
            options.AdminDashboardBaseUrl = frontendUrl;

            // Optional local-only pickup folder when SMTP is not configured in Development
            var configuredPickup = configuration["Email:PickupDirectory"];
            options.PickupDirectory = !string.IsNullOrWhiteSpace(configuredPickup)
                ? configuredPickup.Trim()
                : (string.IsNullOrWhiteSpace(options.SmtpHost) && isDevelopment
                    ? AppConfig.Email.DevPickupDirectory
                    : null);
        });

        services.Configure<GoogleAuthOptions>(options =>
        {
            var clientId = ResolveFirstNonEmpty(configuration, "GOOGLE_CLIENT_ID", "GoogleAuth:ClientId");
            var clientSecret = ResolveFirstNonEmpty(configuration, "GOOGLE_CLIENT_SECRET", "GoogleAuth:ClientSecret");
            var hasBoth = !string.IsNullOrWhiteSpace(clientId) && !string.IsNullOrWhiteSpace(clientSecret);

            options.Enabled = hasBoth;
            options.ClientId = clientId ?? string.Empty;
            options.ClientSecret = clientSecret ?? string.Empty;
            options.RedirectUri = !string.IsNullOrWhiteSpace(apiUrl)
                ? $"{apiUrl}{AppConfig.GoogleOAuth.CallbackPath}"
                : string.Empty;
        });

        services.Configure<OtpOptions>(options =>
        {
            options.SecretKey = ResolveFirstNonEmpty(configuration, "OTP_SECRET", "Otp:SecretKey") ?? string.Empty;
            options.ExpiryMinutes = AppConfig.Otp.ExpiryMinutes;
            options.MaxAttempts = AppConfig.Otp.MaxAttempts;
            options.ResendCooldownSeconds = AppConfig.Otp.ResendCooldownSeconds;
            options.ResetTokenExpiryMinutes = AppConfig.Otp.ResetTokenExpiryMinutes;
            options.MaxRequestsPerEmailPerHour = AppConfig.Otp.MaxRequestsPerEmailPerHour;
        });

        services.Configure<WebPushOptions>(options =>
        {
            var publicKey = ResolveFirstNonEmpty(configuration, "VAPID_PUBLIC_KEY", "WebPush:PublicKey");
            var privateKey = ResolveFirstNonEmpty(configuration, "VAPID_PRIVATE_KEY", "WebPush:PrivateKey");
            var configuredSubject = ResolveFirstNonEmpty(configuration, "VAPID_SUBJECT", "WebPush:Subject");
            var hasBoth = !string.IsNullOrWhiteSpace(publicKey) && !string.IsNullOrWhiteSpace(privateKey);

            options.Enabled = hasBoth;
            options.PublicKey = publicKey ?? string.Empty;
            options.PrivateKey = privateKey ?? string.Empty;
            options.Subject = !string.IsNullOrWhiteSpace(configuredSubject)
                ? configuredSubject
                : (!string.IsNullOrWhiteSpace(companyEmail)
                    ? $"mailto:{companyEmail}"
                    : string.Empty);
        });

        services.AddSingleton<IEmailTemplateService, EmailTemplateService>();
        services.AddTransient<IEmailSender, SmtpEmailSender>();
        services.AddScoped<IWebPushService, WebPushService>();
        services.AddScoped<INotificationDispatcher, SignalRNotificationDispatcher>();
        services.AddHostedService<OutboxEmailBackgroundWorker>();
        services.AddHostedService<DataRetentionCleanupWorker>();

        services.AddScoped<IGoogleTokenProtocolClient, GoogleTokenProtocolClient>();
        services.AddScoped<IGoogleOAuthService, GoogleOAuthService>();
        services.AddScoped<IPasswordResetOtpService, PasswordResetOtpService>();

        services.AddScoped<IAdminProjectRequestService, AdminProjectRequestService>();
        services.AddScoped<IAdminContactMessageService, AdminContactMessageService>();
        services.AddScoped<IAdminNotificationService, AdminNotificationService>();
        services.AddScoped<IAdminPortfolioService, AdminPortfolioService>();
        services.AddScoped<IAdminMetricsService, AdminMetricsService>();
        services.AddScoped<IAdminClientService, AdminClientService>();
        services.AddScoped<IClientPortalService, ClientPortalService>();
        services.AddScoped<IShowcaseClientService, ShowcaseClientService>();
        services.AddScoped<IPartnerService, PartnerService>();
        services.AddScoped<IFounderProfileService, FounderProfileService>();
        services.AddScoped<ISiteContactSettingsService, SiteContactSettingsService>();
        services.AddScoped<ISiteHeroSettingsService, SiteHeroSettingsService>();

        return services;
    }

    public static string? ResolveDefaultConnectionString(IConfiguration configuration)
    {
        var candidates = new[]
        {
            configuration["DATABASE_URL"],
            configuration.GetConnectionString("DefaultConnection"),
            configuration["INVOX_CONNECTION_STRING"]
        };

        foreach (var candidate in candidates)
        {
            if (string.IsNullOrWhiteSpace(candidate))
            {
                continue;
            }

            if (candidate.Contains("YOUR_MONSTERASP_DB_SERVER", StringComparison.OrdinalIgnoreCase)
                || candidate.Contains("REPLACE_WITH_", StringComparison.OrdinalIgnoreCase))
            {
                continue;
            }

            return candidate.Trim();
        }

        return null;
    }

    public static string? ResolveFirstNonEmpty(IConfiguration configuration, params string[] keys)
    {
        foreach (var key in keys)
        {
            var value = configuration[key];
            if (!string.IsNullOrWhiteSpace(value) && !value.Contains("REPLACE_WITH_", StringComparison.OrdinalIgnoreCase))
            {
                return value.Trim();
            }
        }

        return null;
    }
}
