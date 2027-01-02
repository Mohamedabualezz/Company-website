using System.IO.Compression;
using System.Text;
using System.Threading.RateLimiting;
using Invox.API.Localization;
using Invox.API.Middleware;
using Invox.Application;
using Invox.Application.Common.Constants;
using Invox.Application.Common.Interfaces;
using Invox.Infrastructure;
using InfraDI = Invox.Infrastructure.DependencyInjection;
using Invox.Infrastructure.Hubs;
using Invox.Infrastructure.Identity;
using Invox.Infrastructure.Persistence;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.HttpOverrides;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.AspNetCore.ResponseCompression;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi;

var builder = WebApplication.CreateBuilder(args);

// Add Controllers & HttpClientFactory (used for Google OAuth token validation)
builder.Services.AddControllers();
builder.Services.AddHttpClient();

// Fail-fast validation for required environment variables (ZERO fallback secrets in code)
var missingSettings = new List<string>();

var jwtSecretKey = InfraDI.ResolveFirstNonEmpty(builder.Configuration, "SESSION_SECRET", "Jwt:SecretKey");
if (string.IsNullOrWhiteSpace(jwtSecretKey) || jwtSecretKey.Length < 32)
{
    missingSettings.Add("SESSION_SECRET (min 32 random chars)");
}

var otpSecretKey = InfraDI.ResolveFirstNonEmpty(builder.Configuration, "OTP_SECRET", "Otp:SecretKey");
if (string.IsNullOrWhiteSpace(otpSecretKey) || otpSecretKey.Length < 32)
{
    missingSettings.Add("OTP_SECRET (min 32 random chars)");
}

var isDev = builder.Environment.IsDevelopment();
var appUrl = InfraDI.ResolveFirstNonEmpty(builder.Configuration, "APP_URL", "App:FrontendUrl")?.TrimEnd('/')
    ?? AppConfig.Urls.GetFrontendUrl(isProduction: !isDev);
var apiUrl = InfraDI.ResolveFirstNonEmpty(builder.Configuration, "API_URL", "App:ApiUrl")?.TrimEnd('/')
    ?? AppConfig.Urls.GetApiUrl(isProduction: !isDev);

var dbConn = InfraDI.ResolveDefaultConnectionString(builder.Configuration);
if (string.IsNullOrWhiteSpace(dbConn))
{
    missingSettings.Add("DATABASE_URL");
}

// Fail fast if Google OAuth is only half-configured
var googleClientId = InfraDI.ResolveFirstNonEmpty(builder.Configuration, "GOOGLE_CLIENT_ID", "GoogleAuth:ClientId");
var googleClientSecret = InfraDI.ResolveFirstNonEmpty(builder.Configuration, "GOOGLE_CLIENT_SECRET", "GoogleAuth:ClientSecret");
if (string.IsNullOrWhiteSpace(googleClientId) != string.IsNullOrWhiteSpace(googleClientSecret))
{
    missingSettings.Add("Both GOOGLE_CLIENT_ID and GOOGLE_CLIENT_SECRET must be set together");
}

// Fail fast if Web Push VAPID keys are only half-configured
var vapidPublicKey = InfraDI.ResolveFirstNonEmpty(builder.Configuration, "VAPID_PUBLIC_KEY", "WebPush:PublicKey");
var vapidPrivateKey = InfraDI.ResolveFirstNonEmpty(builder.Configuration, "VAPID_PRIVATE_KEY", "WebPush:PrivateKey");
if (string.IsNullOrWhiteSpace(vapidPublicKey) != string.IsNullOrWhiteSpace(vapidPrivateKey))
{
    missingSettings.Add("Both VAPID_PUBLIC_KEY and VAPID_PRIVATE_KEY must be set together");
}

// Gmail SMTP credentials are mandatory in Production (EMAIL_FROM doubles as SMTP_USERNAME & COMPANY_EMAIL)
if (builder.Environment.IsProduction())
{
    var emailFrom = InfraDI.ResolveFirstNonEmpty(builder.Configuration, "EMAIL_FROM", "SMTP_USERNAME", "INVOX_SMTP_USERNAME", "Email:FromAddress");
    var smtpPass = InfraDI.ResolveFirstNonEmpty(builder.Configuration, "SMTP_PASSWORD", "INVOX_SMTP_PASSWORD", "Email:Password");
    if (string.IsNullOrWhiteSpace(emailFrom)) missingSettings.Add("EMAIL_FROM");
    if (string.IsNullOrWhiteSpace(smtpPass)) missingSettings.Add("SMTP_PASSWORD");
}

if (missingSettings.Count > 0)
{
    throw new InvalidOperationException(
        $"Startup aborted — missing required environment variable(s): {string.Join(", ", missingSettings)}. " +
        "Configure them via server environment variables or local 'dotnet user-secrets' (never hardcode secrets in code).");
}

var jwtIssuer = apiUrl!;
var jwtAudience = appUrl!;

builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(options =>
{
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = true,
        ValidIssuer = jwtIssuer,
        ValidateAudience = true,
        ValidAudience = jwtAudience,
        ValidateLifetime = true,
        ValidateIssuerSigningKey = true,
        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSecretKey!)),
        ClockSkew = TimeSpan.Zero
    };

    // Support SignalR WebSocket token extraction from query string and enforce security stamp revocation
    options.Events = new JwtBearerEvents
    {
        OnMessageReceived = context =>
        {
            var accessToken = context.Request.Query["access_token"];
            var path = context.HttpContext.Request.Path;
            if (!string.IsNullOrEmpty(accessToken) && path.StartsWithSegments("/hubs"))
            {
                context.Token = accessToken;
            }
            return Task.CompletedTask;
        },
        OnTokenValidated = async context =>
        {
            var tokenStamp = context.Principal?.FindFirst("sec_stamp")?.Value;
            if (string.IsNullOrEmpty(tokenStamp))
            {
                context.Fail("Token is missing security stamp.");
                return;
            }

            var userId = context.Principal?.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value
                ?? context.Principal?.FindFirst(System.IdentityModel.Tokens.Jwt.JwtRegisteredClaimNames.Sub)?.Value;

            if (string.IsNullOrEmpty(userId))
            {
                context.Fail("Invalid token subject.");
                return;
            }

            var userManager = context.HttpContext.RequestServices.GetRequiredService<UserManager<ApplicationUser>>();
            var user = await userManager.FindByIdAsync(userId);
            if (user == null || !user.IsActive || !string.Equals(user.SecurityStamp, tokenStamp, StringComparison.Ordinal))
            {
                context.Fail("Token has been revoked or user is inactive.");
            }
        }
    };
});

// Register SignalR for real-time dashboard notifications
builder.Services.AddSignalR();

// Configure Authorization Policies
builder.Services.AddAuthorization(options =>
{
    options.AddPolicy("FounderPolicy", policy =>
    {
        policy.RequireAuthenticatedUser();
        policy.RequireRole("Founder");
    });

    options.AddPolicy("MustChangePasswordPolicy", policy =>
    {
        policy.RequireAuthenticatedUser();
        policy.RequireRole("Founder");
    });

    options.AddPolicy("ClientPolicy", policy =>
    {
        policy.RequireAuthenticatedUser();
        policy.RequireRole("Client");
    });
});

// Add Swagger / OpenAPI documentation services
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "INVOX Software Company API",
        Version = "v1",
        Description = "Backend REST API for INVOX Software Company platform."
    });

    options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = SecuritySchemeType.Http,
        Scheme = "Bearer",
        BearerFormat = "JWT",
        In = ParameterLocation.Header,
        Description = "Enter JWT Bearer token."
    });

    options.AddSecurityRequirement(_ => new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecuritySchemeReference("Bearer"),
            new List<string>()
        }
    });
});

// Configure Response Compression (Brotli + Gzip) for API & static payloads
builder.Services.AddResponseCompression(options =>
{
    options.EnableForHttps = true;
    options.Providers.Add<BrotliCompressionProvider>();
    options.Providers.Add<GzipCompressionProvider>();
    options.MimeTypes = ResponseCompressionDefaults.MimeTypes.Concat([
        "image/svg+xml",
        "application/json",
        "application/problem+json"
    ]);
});

builder.Services.Configure<BrotliCompressionProviderOptions>(options =>
{
    options.Level = CompressionLevel.Fastest;
});

builder.Services.Configure<GzipCompressionProviderOptions>(options =>
{
    options.Level = CompressionLevel.Optimal;
});

// Honor IIS / Reverse Proxy forwarded headers for HTTPS scheme & client IP
builder.Services.Configure<ForwardedHeadersOptions>(options =>
{
    options.ForwardedHeaders = ForwardedHeaders.XForwardedFor | ForwardedHeaders.XForwardedProto;
    options.ForwardLimit = 1;
    var knownProxiesRaw = Environment.GetEnvironmentVariable("KNOWN_PROXIES");
    if (!string.IsNullOrWhiteSpace(knownProxiesRaw))
    {
        foreach (var entry in knownProxiesRaw.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries))
        {
            if (System.Net.IPAddress.TryParse(entry, out var proxyIp))
            {
                options.KnownProxies.Add(proxyIp);
            }
        }
    }
});

// Configure IP-based rate limiting for authentication & public form submissions
builder.Services.AddRateLimiter(options =>
{
    options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
    options.OnRejected = async (context, cancellationToken) =>
    {
        context.HttpContext.Response.ContentType = "application/json";
        if (context.Lease.TryGetMetadata(MetadataName.RetryAfter, out var retryAfter))
        {
            context.HttpContext.Response.Headers.RetryAfter = Math.Max(1, (int)retryAfter.TotalSeconds).ToString();
        }
        await context.HttpContext.Response.WriteAsJsonAsync(
            new
            {
                message = ApiLocalizer.Pick(
                    context.HttpContext,
                    "Too many requests. Please wait a moment and try again.",
                    "تم إرسال طلبات كثيرة جداً. يرجى الانتظار لحظة والمحاولة مرة أخرى.")
            },
            cancellationToken);
    };

    static bool IsInMemoryTestServer(HttpContext ctx) =>
        ctx.Connection.RemoteIpAddress is null
        && ctx.Connection.LocalIpAddress is null
        && ctx.Connection.LocalPort == 0;

    options.AddPolicy("auth-login", httpContext =>
    {
        var remoteIp = httpContext.Connection.RemoteIpAddress;
        if (remoteIp is null && (builder.Environment.IsEnvironment("Testing") || IsInMemoryTestServer(httpContext)))
        {
            return RateLimitPartition.GetNoLimiter("test-server");
        }

        return RateLimitPartition.GetFixedWindowLimiter(
            partitionKey: remoteIp?.ToString() ?? "unknown-ip",
            factory: _ => new FixedWindowRateLimiterOptions
            {
                PermitLimit = AppConfig.RateLimits.AuthLoginPermitLimit,
                Window = TimeSpan.FromMinutes(AppConfig.RateLimits.AuthLoginWindowMinutes),
                QueueProcessingOrder = QueueProcessingOrder.OldestFirst,
                QueueLimit = 0
            });
    });

    options.AddPolicy("public-submissions", httpContext =>
    {
        var remoteIp = httpContext.Connection.RemoteIpAddress;
        if (remoteIp is null && (builder.Environment.IsEnvironment("Testing") || IsInMemoryTestServer(httpContext)))
        {
            return RateLimitPartition.GetNoLimiter("test-server");
        }

        return RateLimitPartition.GetFixedWindowLimiter(
            partitionKey: remoteIp?.ToString() ?? "unknown-ip",
            factory: _ => new FixedWindowRateLimiterOptions
            {
                PermitLimit = AppConfig.RateLimits.PublicSubmissionPermitLimit,
                Window = TimeSpan.FromMinutes(AppConfig.RateLimits.PublicSubmissionWindowMinutes),
                QueueProcessingOrder = QueueProcessingOrder.OldestFirst,
                QueueLimit = 0
            });
    });

    options.AddPolicy("otp-request", httpContext =>
    {
        var remoteIp = httpContext.Connection.RemoteIpAddress;
        if (remoteIp is null && (builder.Environment.IsEnvironment("Testing") || IsInMemoryTestServer(httpContext)))
        {
            return RateLimitPartition.GetNoLimiter("test-server");
        }

        return RateLimitPartition.GetFixedWindowLimiter(
            partitionKey: $"otp-req:{remoteIp?.ToString() ?? "unknown-ip"}",
            factory: _ => new FixedWindowRateLimiterOptions
            {
                PermitLimit = AppConfig.RateLimits.OtpRequestPermitLimit,
                Window = TimeSpan.FromMinutes(AppConfig.RateLimits.OtpRequestWindowMinutes),
                QueueProcessingOrder = QueueProcessingOrder.OldestFirst,
                QueueLimit = 0
            });
    });

    options.AddPolicy("otp-verify", httpContext =>
    {
        var remoteIp = httpContext.Connection.RemoteIpAddress;
        if (remoteIp is null && (builder.Environment.IsEnvironment("Testing") || IsInMemoryTestServer(httpContext)))
        {
            return RateLimitPartition.GetNoLimiter("test-server");
        }

        return RateLimitPartition.GetFixedWindowLimiter(
            partitionKey: $"otp-ver:{remoteIp?.ToString() ?? "unknown-ip"}",
            factory: _ => new FixedWindowRateLimiterOptions
            {
                PermitLimit = AppConfig.RateLimits.OtpVerifyPermitLimit,
                Window = TimeSpan.FromMinutes(AppConfig.RateLimits.OtpVerifyWindowMinutes),
                QueueProcessingOrder = QueueProcessingOrder.OldestFirst,
                QueueLimit = 0
            });
    });
});

// Derive CORS allowed origins directly from APP_URL (plus localhost/127.0.0.1 in Development)
string[] configuredOrigins = [appUrl!];

builder.Services.AddCors(options =>
{
    options.AddPolicy("InvoxCorsPolicy", policy =>
    {
        policy.SetIsOriginAllowed(origin =>
              {
                  if (string.IsNullOrWhiteSpace(origin)) return false;
                  if (configuredOrigins.Contains(origin, StringComparer.OrdinalIgnoreCase)) return true;
                  if (builder.Environment.IsDevelopment() && Uri.TryCreate(origin, UriKind.Absolute, out var uri))
                  {
                      return uri.Host.Equals("localhost", StringComparison.OrdinalIgnoreCase)
                          || uri.Host.Equals("127.0.0.1", StringComparison.OrdinalIgnoreCase)
                          || uri.Host.Equals("::1", StringComparison.OrdinalIgnoreCase);
                  }
                  return false;
              })
              .AllowAnyHeader()
              .AllowAnyMethod()
              .AllowCredentials();
    });
});

// Register Clean Architecture layers
builder.Services.AddApplicationServices();
builder.Services.AddInfrastructureServices(builder.Configuration);

var app = builder.Build();

app.UseForwardedHeaders();

// Global unhandled exception middleware
app.UseMiddleware<GlobalExceptionHandlerMiddleware>();

// Apply baseline HTTP security headers across API, static assets, and SPA pages
app.Use(async (context, next) =>
{
    var headers = context.Response.Headers;
    headers["X-Content-Type-Options"] = "nosniff";
    headers["X-Frame-Options"] = "SAMEORIGIN";
    headers["Referrer-Policy"] = "strict-origin-when-cross-origin";
    headers["Permissions-Policy"] = "camera=(), microphone=(), geolocation=()";
    headers["X-Permitted-Cross-Domain-Policies"] = "none";

    if (!app.Environment.IsDevelopment() && !context.Request.Path.StartsWithSegments("/swagger"))
    {
        headers["Content-Security-Policy"] =
            "default-src 'self'; " +
            "script-src 'self' https://accounts.google.com/gsi/client; " +
            "style-src 'self' 'unsafe-inline' https://fonts.googleapis.com https://accounts.google.com/gsi/style; " +
            "font-src 'self' https://fonts.gstatic.com data:; " +
            "img-src 'self' data: blob: https:; " +
            "media-src 'self' data: blob: https:; " +
            "connect-src 'self' wss: https://accounts.google.com https://oauth2.googleapis.com; " +
            "frame-src 'self' https://accounts.google.com; " +
            "frame-ancestors 'self'; " +
            "base-uri 'self'; " +
            "form-action 'self'; " +
            "object-src 'none'";
    }

    await next();
});

if (!app.Environment.IsDevelopment() && builder.Configuration.GetValue<bool>("HttpsRedirection:Enabled"))
{
    app.UseHsts();
    app.UseHttpsRedirection();
}

app.UseResponseCompression();

// Enable Swagger UI in development environment
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint("/swagger/v1/swagger.json", "INVOX API v1");
        options.RoutePrefix = "swagger";
    });
}

// Ensure wwwroot and uploads directories exist before serving static files
var webRootPath = app.Environment.WebRootPath ?? Path.Combine(Directory.GetCurrentDirectory(), "wwwroot");
Directory.CreateDirectory(Path.Combine(webRootPath, "uploads", "portfolio"));
Directory.CreateDirectory(Path.Combine(webRootPath, "uploads", "avatars"));
Directory.CreateDirectory(Path.Combine(webRootPath, "uploads", "clients"));
Directory.CreateDirectory(Path.Combine(webRootPath, "uploads", "partners"));
Directory.CreateDirectory(Path.Combine(webRootPath, "uploads", "founders"));
Directory.CreateDirectory(Path.Combine(webRootPath, "uploads", "hero"));

app.UseDefaultFiles();
app.UseStaticFiles(new StaticFileOptions
{
    OnPrepareResponse = ctx =>
    {
        var path = ctx.Context.Request.Path.Value ?? string.Empty;
        if (path.Equals("/index.html", StringComparison.OrdinalIgnoreCase)
            || path.Equals("/sw.js", StringComparison.OrdinalIgnoreCase))
        {
            ctx.Context.Response.Headers.CacheControl = "no-store, no-cache, must-revalidate";
        }
        else if (path.Equals("/init-theme.js", StringComparison.OrdinalIgnoreCase))
        {
            ctx.Context.Response.Headers.CacheControl = "public, max-age=86400";
        }
        else if (path.StartsWith("/uploads/hero/", StringComparison.OrdinalIgnoreCase))
        {
            // Uploaded hero assets use unique timestamp + GUID filenames and are never overwritten
            ctx.Context.Response.Headers.CacheControl = "public, max-age=31536000, immutable";
        }
        else if (path.StartsWith("/uploads/", StringComparison.OrdinalIgnoreCase))
        {
            ctx.Context.Response.Headers.CacheControl = "public, max-age=2592000";
            if (path.EndsWith(".svg", StringComparison.OrdinalIgnoreCase))
            {
                ctx.Context.Response.Headers["Content-Security-Policy"] = "sandbox; default-src 'none'; style-src 'unsafe-inline'";
            }
        }
        else if (path.StartsWith("/assets/", StringComparison.OrdinalIgnoreCase)
                 || path.EndsWith(".webp", StringComparison.OrdinalIgnoreCase)
                 || path.EndsWith(".png", StringComparison.OrdinalIgnoreCase)
                 || path.EndsWith(".jpg", StringComparison.OrdinalIgnoreCase)
                 || path.EndsWith(".jpeg", StringComparison.OrdinalIgnoreCase)
                 || path.EndsWith(".svg", StringComparison.OrdinalIgnoreCase)
                 || path.EndsWith(".ico", StringComparison.OrdinalIgnoreCase))
        {
            ctx.Context.Response.Headers.CacheControl = "public, max-age=2592000";
        }
        else if (path.EndsWith(".js", StringComparison.OrdinalIgnoreCase)
                 || path.EndsWith(".css", StringComparison.OrdinalIgnoreCase)
                 || path.EndsWith(".woff2", StringComparison.OrdinalIgnoreCase)
                 || path.EndsWith(".woff", StringComparison.OrdinalIgnoreCase)
                 || path.StartsWith("/media/", StringComparison.OrdinalIgnoreCase))
        {
            ctx.Context.Response.Headers.CacheControl = "public, max-age=31536000, immutable";
        }
        else
        {
            ctx.Context.Response.Headers.CacheControl = "public, max-age=604800";
        }
    }
});

app.UseRouting();
app.UseCors("InvoxCorsPolicy");
app.UseRateLimiter();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();
app.MapHub<DashboardHub>("/hubs/dashboard");

// Serve Angular SPA routes for non-API/non-upload paths when published with wwwroot/index.html
var spaIndexPath = Path.Combine(webRootPath, "index.html");
if (File.Exists(spaIndexPath))
{
    app.MapFallback(context =>
    {
        if (context.Request.Path.StartsWithSegments("/api")
            || context.Request.Path.StartsWithSegments("/hubs")
            || context.Request.Path.StartsWithSegments("/uploads"))
        {
            context.Response.StatusCode = StatusCodes.Status404NotFound;
            return Task.CompletedTask;
        }

        context.Response.ContentType = "text/html; charset=utf-8";
        context.Response.Headers.CacheControl = "no-store, no-cache, must-revalidate";
        return context.Response.SendFileAsync(spaIndexPath);
    });
}
else
{
    app.MapGet("/", () => Results.Ok(new
    {
        service = "INVOX Backend API",
        status = "Running",
        health = "/api/health"
    }));
}

// Apply database migrations and provision founder accounts idempotently (no sample portfolio seeding)
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    var logger = services.GetRequiredService<ILogger<Program>>();
    try
    {
        var dbContext = services.GetRequiredService<ApplicationDbContext>();
        if (dbContext.Database.IsRelational())
        {
            await dbContext.Database.MigrateAsync();
        }
    }
    catch (Exception ex)
    {
        logger.LogError(ex, "An error occurred while applying EF Core database migrations.");
        if (!app.Environment.IsDevelopment())
        {
            throw;
        }
    }

    try
    {
        var provisioningService = services.GetRequiredService<IFounderProvisioningService>();
        await provisioningService.ProvisionFoundersAsync();
    }
    catch (InvalidOperationException ex) when (ex.Message.Contains("missing or incomplete"))
    {
        logger.LogWarning("Founder auto-provisioning deferred: {Message}", ex.Message);
    }
    catch (Exception ex)
    {
        logger.LogError(ex, "An error occurred during founder auto-provisioning.");
    }

    // Backfill AspNetUsers.PhoneNumber from Clients.Phone for existing linked client accounts (idempotent)
    try
    {
        var dbContext = services.GetRequiredService<ApplicationDbContext>();
        var existingPhones = await dbContext.Users
            .Where(u => u.PhoneNumber != null && u.PhoneNumber != "")
            .Select(u => u.PhoneNumber!)
            .ToListAsync();

        var claimedDigits = existingPhones
            .Select(PhoneIdentifierHelper.NormalizeDigits)
            .Where(d => d.Length >= 7)
            .ToHashSet(StringComparer.Ordinal);

        var usersToBackfill = await dbContext.Users
            .Where(u => u.ClientId.HasValue && (u.PhoneNumber == null || u.PhoneNumber == ""))
            .ToListAsync();

        if (usersToBackfill.Count > 0)
        {
            var clientIds = usersToBackfill.Select(u => u.ClientId!.Value).Distinct().ToList();
            var clientPhoneMap = await dbContext.Clients
                .Where(c => clientIds.Contains(c.Id) && c.Phone != null && c.Phone != "")
                .ToDictionaryAsync(c => c.Id, c => c.Phone.Trim());

            var backfilledCount = 0;
            foreach (var user in usersToBackfill)
            {
                if (user.ClientId.HasValue && clientPhoneMap.TryGetValue(user.ClientId.Value, out var phone))
                {
                    var digits = PhoneIdentifierHelper.NormalizeDigits(phone);
                    if (digits.Length >= 7 && claimedDigits.Add(digits))
                    {
                        user.PhoneNumber = phone;
                        backfilledCount++;
                    }
                }
            }

            if (backfilledCount > 0)
            {
                await dbContext.SaveChangesAsync();
                logger.LogInformation("Backfilled PhoneNumber for {Count} existing client user account(s).", backfilledCount);
            }
        }
    }
    catch (Exception ex)
    {
        logger.LogWarning(ex, "Skipped PhoneNumber backfill during startup.");
    }
}

app.Run();

// Required for WebApplicationFactory<Program> in Integration Tests
public partial class Program { }
