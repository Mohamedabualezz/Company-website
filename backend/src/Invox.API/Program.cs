using System.IO.Compression;
using System.Text;
using System.Threading.RateLimiting;
using Invox.API.Localization;
using Invox.API.Middleware;
using Invox.Application;
using Invox.Application.Common.Interfaces;
using Invox.Infrastructure;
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

// Configure JWT Bearer Authentication (supports both Jwt:SecretKey and SESSION_SECRET)
var jwtSecretKey = builder.Configuration["Jwt:SecretKey"];
if (string.IsNullOrWhiteSpace(jwtSecretKey))
{
    jwtSecretKey = builder.Configuration["SESSION_SECRET"];
}
if (builder.Environment.IsProduction())
{
    var missing = new List<string>();
    if (string.IsNullOrWhiteSpace(jwtSecretKey) || jwtSecretKey.Length < 32 || jwtSecretKey.Contains("DefaultDevelopmentSecretKey") || jwtSecretKey.Contains("REPLACE_WITH_"))
        missing.Add("Jwt:SecretKey / SESSION_SECRET (min 32 chars)");

    var otpSecret = builder.Configuration["Otp:SecretKey"] ?? builder.Configuration["OTP_SECRET"] ?? builder.Configuration["INVOX_OTP_SECRET"];
    if (string.IsNullOrWhiteSpace(otpSecret) || otpSecret.Length < 32 || otpSecret.Contains("REPLACE_WITH_"))
        missing.Add("Otp:SecretKey / OTP_SECRET (min 32 chars)");

    var appUrl = builder.Configuration["App:FrontendUrl"] ?? builder.Configuration["APP_URL"];
    if (string.IsNullOrWhiteSpace(appUrl))
        missing.Add("App:FrontendUrl / APP_URL");

    var conn = builder.Configuration.GetConnectionString("DefaultConnection")
        ?? builder.Configuration["DATABASE_URL"]
        ?? builder.Configuration["INVOX_CONNECTION_STRING"];
    if (string.IsNullOrWhiteSpace(conn) || conn.Contains("YOUR_MONSTERASP_DB_SERVER", StringComparison.OrdinalIgnoreCase))
        missing.Add("ConnectionStrings:DefaultConnection / DATABASE_URL");

    var smtpHost = builder.Configuration["INVOX_SMTP_HOST"] ?? builder.Configuration["Email:SmtpHost"];
    var smtpUser = builder.Configuration["INVOX_SMTP_USERNAME"] ?? builder.Configuration["Email:Username"];
    var smtpPass = builder.Configuration["INVOX_SMTP_PASSWORD"] ?? builder.Configuration["Email:Password"];
    if (string.IsNullOrWhiteSpace(smtpHost) || string.IsNullOrWhiteSpace(smtpUser) || string.IsNullOrWhiteSpace(smtpPass))
        missing.Add("Email SMTP (INVOX_SMTP_HOST, INVOX_SMTP_USERNAME, INVOX_SMTP_PASSWORD)");

    var googleEnabled = !bool.TryParse(builder.Configuration["GOOGLE_AUTH_ENABLED"] ?? builder.Configuration["GoogleAuth:Enabled"], out var parsedG) || parsedG;
    if (googleEnabled)
    {
        var gId = builder.Configuration["GOOGLE_CLIENT_ID"] ?? builder.Configuration["GoogleAuth:ClientId"];
        var gSecret = builder.Configuration["GOOGLE_CLIENT_SECRET"] ?? builder.Configuration["GoogleAuth:ClientSecret"];
        var gRedirect = builder.Configuration["GOOGLE_REDIRECT_URI"] ?? builder.Configuration["GoogleAuth:RedirectUri"];
        if (string.IsNullOrWhiteSpace(gId) || gId.Contains("REPLACE_WITH_"))
            missing.Add("GOOGLE_CLIENT_ID / GoogleAuth:ClientId");
        if (string.IsNullOrWhiteSpace(gSecret) || gSecret.Contains("REPLACE_WITH_"))
            missing.Add("GOOGLE_CLIENT_SECRET / GoogleAuth:ClientSecret");
        if (string.IsNullOrWhiteSpace(gRedirect) || gRedirect.Contains("REPLACE_WITH_"))
            missing.Add("GOOGLE_REDIRECT_URI / GoogleAuth:RedirectUri");
    }

    if (missing.Count > 0)
    {
        throw new InvalidOperationException($"CRITICAL: Missing required production environment settings: {string.Join(", ", missing)}.");
    }
}
jwtSecretKey ??= "DefaultDevelopmentSecretKeyMustBeOverriddenInProduction32BytesLong!";
var jwtIssuer = builder.Configuration["Jwt:Issuer"] ?? "https://localhost:7140";
var jwtAudience = builder.Configuration["Jwt:Audience"] ?? "http://localhost:4200";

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
        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSecretKey)),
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

    options.AddPolicy("auth-login", httpContext =>
    {
        var remoteIp = httpContext.Connection.RemoteIpAddress;
        if (remoteIp is null)
        {
            return RateLimitPartition.GetNoLimiter("test-server");
        }

        return RateLimitPartition.GetFixedWindowLimiter(
            partitionKey: remoteIp.ToString(),
            factory: _ => new FixedWindowRateLimiterOptions
            {
                PermitLimit = 10,
                Window = TimeSpan.FromMinutes(1),
                QueueProcessingOrder = QueueProcessingOrder.OldestFirst,
                QueueLimit = 0
            });
    });

    options.AddPolicy("public-submissions", httpContext =>
    {
        var remoteIp = httpContext.Connection.RemoteIpAddress;
        if (remoteIp is null)
        {
            return RateLimitPartition.GetNoLimiter("test-server");
        }

        return RateLimitPartition.GetFixedWindowLimiter(
            partitionKey: remoteIp.ToString(),
            factory: _ => new FixedWindowRateLimiterOptions
            {
                PermitLimit = 5,
                Window = TimeSpan.FromMinutes(1),
                QueueProcessingOrder = QueueProcessingOrder.OldestFirst,
                QueueLimit = 0
            });
    });

    options.AddPolicy("otp-request", httpContext =>
    {
        var remoteIp = httpContext.Connection.RemoteIpAddress;
        if (remoteIp is null)
        {
            return RateLimitPartition.GetNoLimiter("test-server");
        }

        return RateLimitPartition.GetFixedWindowLimiter(
            partitionKey: $"otp-req:{remoteIp}",
            factory: _ => new FixedWindowRateLimiterOptions
            {
                PermitLimit = 5,
                Window = TimeSpan.FromMinutes(1),
                QueueProcessingOrder = QueueProcessingOrder.OldestFirst,
                QueueLimit = 0
            });
    });

    options.AddPolicy("otp-verify", httpContext =>
    {
        var remoteIp = httpContext.Connection.RemoteIpAddress;
        if (remoteIp is null)
        {
            return RateLimitPartition.GetNoLimiter("test-server");
        }

        return RateLimitPartition.GetFixedWindowLimiter(
            partitionKey: $"otp-ver:{remoteIp}",
            factory: _ => new FixedWindowRateLimiterOptions
            {
                PermitLimit = 10,
                Window = TimeSpan.FromMinutes(1),
                QueueProcessingOrder = QueueProcessingOrder.OldestFirst,
                QueueLimit = 0
            });
    });
});

// Configure CORS with configurable origins and strict credential handling
var configuredOrigins = (builder.Configuration["INVOX_ALLOWED_ORIGINS"] ?? builder.Configuration["Cors:AllowedOrigins"])?
    .Split([';', ','], StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
    ?? ["http://localhost:4200", "https://localhost:4200", "http://127.0.0.1:4200", "https://127.0.0.1:4200"];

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
            "connect-src 'self' ws: wss: https://accounts.google.com https://oauth2.googleapis.com; " +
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
        else if (path.StartsWith("/uploads/", StringComparison.OrdinalIgnoreCase))
        {
            ctx.Context.Response.Headers.CacheControl = "public, max-age=604800";
            if (path.EndsWith(".svg", StringComparison.OrdinalIgnoreCase))
            {
                ctx.Context.Response.Headers["Content-Security-Policy"] = "sandbox; default-src 'none'; style-src 'unsafe-inline'";
            }
        }
        else if (path.EndsWith(".js", StringComparison.OrdinalIgnoreCase)
                 || path.EndsWith(".css", StringComparison.OrdinalIgnoreCase)
                 || path.StartsWith("/media/", StringComparison.OrdinalIgnoreCase))
        {
            ctx.Context.Response.Headers.CacheControl = "public, max-age=31536000, immutable";
        }
        else
        {
            ctx.Context.Response.Headers.CacheControl = "public, max-age=86400";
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
    var configuredJwtKey = builder.Configuration["Jwt:SecretKey"];
    if (string.IsNullOrWhiteSpace(configuredJwtKey) || configuredJwtKey.Length < 32)
    {
        logger.LogWarning("Jwt:SecretKey is missing or shorter than 32 characters. Login endpoints will fail until configured via user-secrets or environment variables.");
    }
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
}

app.Run();

// Required for WebApplicationFactory<Program> in Integration Tests
public partial class Program { }
