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
using Invox.Application.Features.ShowcaseClients.Services;
using Invox.Application.Features.SiteSettings.Services;
using Invox.Application.Features.Portfolio.Services;
using Invox.Application.Features.ProjectRequests.Services;
using Invox.Infrastructure.BackgroundJobs;
using Invox.Infrastructure.Hubs;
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
    /// <summary>
    /// Registers infrastructure services, database context, Identity, and authentication services.
    /// </summary>
    public static IServiceCollection AddInfrastructureServices(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.AddSingleton<IDateTimeProvider, DateTimeProvider>();

        // Register Entity Framework Core ApplicationDbContext
        services.AddDataProtection();
        services.AddDbContext<ApplicationDbContext>((sp, options) =>
        {
            var connectionString = ResolveDefaultConnectionString(configuration);

            if (string.IsNullOrWhiteSpace(connectionString))
            {
                throw new InvalidOperationException(
                    "Database connection string 'DefaultConnection' was not found. " +
                    "Please configure 'ConnectionStrings:DefaultConnection' (or 'ConnectionStrings__DefaultConnection' / 'INVOX_CONNECTION_STRING') via .NET User Secrets or environment variables.");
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

        // Register interface mapping for Clean Architecture separation
        services.AddScoped<IApplicationDbContext>(sp =>
            sp.GetRequiredService<ApplicationDbContext>());

        // Configure ASP.NET Core Identity with Guid keys
        services.AddIdentityCore<ApplicationUser>(options =>
        {
            // Password requirements: Minimum 6 characters and at least one letter (enforced by RequireLetterPasswordValidator)
            options.Password.RequireDigit = false;
            options.Password.RequireLowercase = false;
            options.Password.RequireUppercase = false;
            options.Password.RequireNonAlphanumeric = false;
            options.Password.RequiredLength = 6;

            // Unique email requirement
            options.User.RequireUniqueEmail = true;

            // Brute-force lockout protections
            options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(15);
            options.Lockout.MaxFailedAccessAttempts = 5;
            options.Lockout.AllowedForNewUsers = true;
        })
        .AddRoles<IdentityRole<Guid>>()
        .AddEntityFrameworkStores<ApplicationDbContext>()
        .AddDefaultTokenProviders()
        .AddPasswordValidator<RequireLetterPasswordValidator>();

        // Register JWT Token generation service
        services.AddScoped<IJwtTokenService, JwtTokenService>();

        // Register Founder bootstrap provisioning service
        services.AddScoped<IFounderProvisioningService, FounderProvisioningService>();

        // Register Phase 04 Public API Services
        services.AddScoped<IReferenceNumberGenerator, ReferenceNumberGenerator>();
        services.AddScoped<IProjectRequestService, ProjectRequestService>();
        services.AddScoped<IContactMessageService, ContactMessageService>();
        services.AddScoped<IPortfolioService, PortfolioService>();

        // Register Phase 05 Email, Outbox and SignalR Notification Services
        services.Configure<EmailOptions>(options =>
        {
            configuration.GetSection(EmailOptions.SectionName).Bind(options);
            var envCompanyEmail = configuration["INVOX_COMPANY_EMAIL"];
            if (!string.IsNullOrWhiteSpace(envCompanyEmail))
            {
                options.CompanyEmail = envCompanyEmail.Trim();
            }

            var envSmtpHost = configuration["INVOX_SMTP_HOST"];
            if (!string.IsNullOrWhiteSpace(envSmtpHost))
            {
                options.SmtpHost = envSmtpHost.Trim();
            }

            var envSmtpUser = configuration["INVOX_SMTP_USERNAME"];
            if (!string.IsNullOrWhiteSpace(envSmtpUser))
            {
                options.Username = envSmtpUser.Trim();
            }

            var envSmtpPass = configuration["INVOX_SMTP_PASSWORD"];
            if (!string.IsNullOrWhiteSpace(envSmtpPass))
            {
                options.Password = envSmtpPass.Trim();
            }

            var envSmtpPort = configuration["INVOX_SMTP_PORT"];
            if (int.TryParse(envSmtpPort, out var parsedPort))
            {
                options.SmtpPort = parsedPort;
            }

            var envFromAddress = configuration["INVOX_EMAIL_FROM_ADDRESS"];
            if (!string.IsNullOrWhiteSpace(envFromAddress))
            {
                options.FromAddress = envFromAddress.Trim();
            }

            var envFromName = configuration["INVOX_EMAIL_FROM_NAME"];
            if (!string.IsNullOrWhiteSpace(envFromName))
            {
                options.FromName = envFromName.Trim();
            }

            var envEnableSsl = configuration["INVOX_EMAIL_ENABLE_SSL"];
            if (bool.TryParse(envEnableSsl, out var parsedEnableSsl))
            {
                options.EnableSsl = parsedEnableSsl;
            }

            var envPickupDir = configuration["INVOX_EMAIL_PICKUP_DIR"];
            if (!string.IsNullOrWhiteSpace(envPickupDir))
            {
                options.PickupDirectory = envPickupDir.Trim();
            }

            var envAdminUrl = configuration["INVOX_ADMIN_URL"];
            if (!string.IsNullOrWhiteSpace(envAdminUrl))
            {
                options.AdminDashboardBaseUrl = envAdminUrl.Trim().TrimEnd('/');
            }
            else if (string.Equals(options.AdminDashboardBaseUrl, "http://localhost:4200", StringComparison.OrdinalIgnoreCase))
            {
                var firstOrigin = configuration["Cors:AllowedOrigins"]?
                    .Split([';', ','], StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
                    .FirstOrDefault();
                if (!string.IsNullOrWhiteSpace(firstOrigin))
                {
                    options.AdminDashboardBaseUrl = firstOrigin.TrimEnd('/');
                }
            }
        });

        services.AddSingleton<IEmailTemplateService, EmailTemplateService>();
        services.AddTransient<IEmailSender, SmtpEmailSender>();
        services.AddScoped<IWebPushService, WebPushService>();
        services.AddScoped<INotificationDispatcher, SignalRNotificationDispatcher>();
        services.AddHostedService<OutboxEmailBackgroundWorker>();

        // Register App, Google OAuth (PKCE/OIDC), and Password Reset OTP options & services
        services.Configure<AppOptions>(options =>
        {
            configuration.GetSection(AppOptions.SectionName).Bind(options);
            var envAppUrl = configuration["APP_URL"];
            if (!string.IsNullOrWhiteSpace(envAppUrl))
            {
                options.FrontendUrl = envAppUrl.Trim().TrimEnd('/');
            }
            else if (string.IsNullOrWhiteSpace(options.FrontendUrl))
            {
                var firstOrigin = (configuration["INVOX_ALLOWED_ORIGINS"] ?? configuration["Cors:AllowedOrigins"])?
                    .Split([';', ','], StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
                    .FirstOrDefault();
                if (!string.IsNullOrWhiteSpace(firstOrigin))
                {
                    options.FrontendUrl = firstOrigin.TrimEnd('/');
                }
            }
        });

        services.Configure<GoogleAuthOptions>(options =>
        {
            configuration.GetSection(GoogleAuthOptions.SectionName).Bind(options);
            var envEnabled = configuration["GOOGLE_AUTH_ENABLED"];
            if (bool.TryParse(envEnabled, out var parsedEnabled))
            {
                options.Enabled = parsedEnabled;
            }

            var envClientId = configuration["GOOGLE_CLIENT_ID"] ?? configuration["INVOX_GOOGLE_CLIENT_ID"];
            if (!string.IsNullOrWhiteSpace(envClientId))
            {
                options.ClientId = envClientId.Trim();
            }

            var envClientSecret = configuration["GOOGLE_CLIENT_SECRET"] ?? configuration["INVOX_GOOGLE_CLIENT_SECRET"];
            if (!string.IsNullOrWhiteSpace(envClientSecret))
            {
                options.ClientSecret = envClientSecret.Trim();
            }

            var envRedirectUri = configuration["GOOGLE_REDIRECT_URI"] ?? configuration["INVOX_GOOGLE_REDIRECT_URI"];
            if (!string.IsNullOrWhiteSpace(envRedirectUri))
            {
                options.RedirectUri = envRedirectUri.Trim();
            }
        });

        services.Configure<OtpOptions>(options =>
        {
            configuration.GetSection(OtpOptions.SectionName).Bind(options);
            var envOtpSecret = configuration["OTP_SECRET"] ?? configuration["INVOX_OTP_SECRET"];
            if (!string.IsNullOrWhiteSpace(envOtpSecret))
            {
                options.SecretKey = envOtpSecret.Trim();
            }
        });

        services.AddScoped<IGoogleTokenProtocolClient, GoogleTokenProtocolClient>();
        services.AddScoped<IGoogleOAuthService, GoogleOAuthService>();
        services.AddScoped<IPasswordResetOtpService, PasswordResetOtpService>();

        // Register VAPID Web Push configuration (supports appsettings and environment variables)
        services.Configure<WebPushOptions>(options =>
        {
            configuration.GetSection(WebPushOptions.SectionName).Bind(options);

            var envPublicKey = configuration["INVOX_VAPID_PUBLIC_KEY"];
            if (!string.IsNullOrWhiteSpace(envPublicKey))
            {
                options.PublicKey = envPublicKey.Trim();
            }

            var envPrivateKey = configuration["INVOX_VAPID_PRIVATE_KEY"];
            if (!string.IsNullOrWhiteSpace(envPrivateKey))
            {
                options.PrivateKey = envPrivateKey.Trim();
            }

            var envSubject = configuration["INVOX_VAPID_SUBJECT"];
            if (!string.IsNullOrWhiteSpace(envSubject))
            {
                options.Subject = envSubject.Trim();
            }
            else if (string.IsNullOrWhiteSpace(options.Subject) || options.Subject == "mailto:notifications@invox.local")
            {
                var companyEmail = configuration["INVOX_COMPANY_EMAIL"] ?? configuration["Email:CompanyEmail"];
                if (!string.IsNullOrWhiteSpace(companyEmail))
                {
                    options.Subject = $"mailto:{companyEmail.Trim()}";
                }
            }
        });

        // Register Phase 06 Admin Management Services
        services.AddScoped<IAdminProjectRequestService, AdminProjectRequestService>();
        services.AddScoped<IAdminContactMessageService, AdminContactMessageService>();
        services.AddScoped<IAdminNotificationService, AdminNotificationService>();
        services.AddScoped<IAdminPortfolioService, AdminPortfolioService>();
        services.AddScoped<IAdminMetricsService, AdminMetricsService>();
        services.AddScoped<IAdminClientService, AdminClientService>();
        services.AddScoped<IClientPortalService, ClientPortalService>();
        services.AddScoped<IShowcaseClientService, ShowcaseClientService>();
        services.AddScoped<IFounderProfileService, FounderProfileService>();
        services.AddScoped<ISiteContactSettingsService, SiteContactSettingsService>();
        services.AddScoped<ISiteHeroSettingsService, SiteHeroSettingsService>();

        return services;
    }

    private static string? ResolveDefaultConnectionString(IConfiguration configuration)
    {
        var candidates = new[]
        {
            configuration.GetConnectionString("DefaultConnection"),
            configuration["DATABASE_URL"],
            configuration["INVOX_CONNECTION_STRING"],
            configuration["DefaultConnection"]
        };

        string? placeholderCandidate = null;
        foreach (var candidate in candidates)
        {
            if (string.IsNullOrWhiteSpace(candidate))
            {
                continue;
            }

            if (candidate.Contains("YOUR_MONSTERASP_DB_SERVER", StringComparison.OrdinalIgnoreCase))
            {
                placeholderCandidate ??= candidate;
                continue;
            }

            return candidate;
        }

        return placeholderCandidate;
    }
}
