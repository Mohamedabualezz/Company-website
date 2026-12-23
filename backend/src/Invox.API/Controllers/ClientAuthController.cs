using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text.Json;
using Invox.API.Localization;
using Invox.Application.Common.Interfaces;
using Invox.Application.Common.Models;
using Invox.Application.Features.ClientPortal.Dtos;
using Invox.Domain.Entities;
using Invox.Infrastructure.Identity;
using Invox.Infrastructure.Persistence;
using Invox.Infrastructure.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.EntityFrameworkCore;

namespace Invox.API.Controllers;

/// <summary>
/// Endpoints for client portal authentication (registration, login, Google Sign-In, and password management).
/// Strictly isolated from Founder administrative authentication.
/// </summary>
[Route("api/client-auth")]
public class ClientAuthController : ApiControllerBase
{
    public const string ClientRoleName = "Client";

    private readonly UserManager<ApplicationUser> _userManager;
    private readonly RoleManager<IdentityRole<Guid>> _roleManager;
    private readonly ApplicationDbContext _dbContext;
    private readonly IJwtTokenService _jwtTokenService;
    private readonly IConfiguration _configuration;
    private readonly IHttpClientFactory _httpClientFactory;
    private readonly ILogger<ClientAuthController> _logger;

    public ClientAuthController(
        UserManager<ApplicationUser> userManager,
        RoleManager<IdentityRole<Guid>> roleManager,
        ApplicationDbContext dbContext,
        IJwtTokenService jwtTokenService,
        IConfiguration configuration,
        IHttpClientFactory httpClientFactory,
        ILogger<ClientAuthController> logger)
    {
        _userManager = userManager;
        _roleManager = roleManager;
        _dbContext = dbContext;
        _jwtTokenService = jwtTokenService;
        _configuration = configuration;
        _httpClientFactory = httpClientFactory;
        _logger = logger;
    }

    [HttpGet("config")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(ClientAuthConfigDto), StatusCodes.Status200OK)]
    public IActionResult GetAuthConfig()
    {
        var googleClientId = ResolveGoogleClientId();
        return Ok(new ClientAuthConfigDto
        {
            GoogleEnabled = !string.IsNullOrWhiteSpace(googleClientId),
            GoogleClientId = string.IsNullOrWhiteSpace(googleClientId) ? null : googleClientId
        });
    }

    [HttpPost("register")]
    [AllowAnonymous]
    [EnableRateLimiting("auth-login")]
    [ProducesResponseType(typeof(ClientAuthResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Register([FromBody] ClientRegisterRequest request, CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        var email = NormalizeEmail(request.Email);
        var existingUser = await _userManager.FindByEmailAsync(email);
        if (existingUser != null)
        {
            return Conflict(new
            {
                message = ApiLocalizer.Pick(
                    HttpContext,
                    "An account with this email address already exists. Please sign in instead.",
                    "يوجد حساب مسجل بهذا البريد الإلكتروني بالفعل. يرجى تسجيل الدخول بدلاً من ذلك.")
            });
        }

        await EnsureClientRoleExistsAsync();

        var (client, createdNewClient) = await FindOrCreateClientAsync(
            fullName: request.FullName,
            email: email,
            phone: request.Phone,
            companyName: request.CompanyName,
            allowPhoneMatch: false,
            overwriteExistingDetails: false,
            cancellationToken: cancellationToken);

        var user = new ApplicationUser
        {
            Id = Guid.NewGuid(),
            UserName = email,
            Email = email,
            FullName = request.FullName.Trim(),
            ClientId = client.Id,
            EmailConfirmed = false,
            IsActive = true,
            CreatedAtUtc = DateTime.UtcNow,
            LastLoginAtUtc = DateTime.UtcNow,
            MustChangePassword = false
        };

        var createResult = await _userManager.CreateAsync(user, request.Password);
        if (!createResult.Succeeded)
        {
            if (createdNewClient)
            {
                _dbContext.Clients.Remove(client);
                await _dbContext.SaveChangesAsync(cancellationToken);
            }
            return BadRequest(new { message = string.Join(" ", createResult.Errors.Select(e => e.Description)) });
        }

        await _userManager.AddToRoleAsync(user, ClientRoleName);

        var response = await BuildClientAuthResponseAsync(user, client, hasPassword: true, cancellationToken);
        _logger.LogInformation("Registered new Client portal user {UserId} linked to Client {ClientId}.", user.Id, client.Id);

        return StatusCode(StatusCodes.Status201Created, response);
    }

    [HttpPost("login")]
    [AllowAnonymous]
    [EnableRateLimiting("auth-login")]
    [ProducesResponseType(typeof(ClientAuthResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> Login([FromBody] ClientLoginRequest request, CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        var genericError = ApiLocalizer.Pick(HttpContext, "Invalid email or password.", "البريد الإلكتروني أو كلمة المرور غير صحيحة.");
        var lockedError = ApiLocalizer.Pick(
            HttpContext,
            "Account is temporarily locked due to multiple failed login attempts. Please try again later.",
            "تم قفل الحساب مؤقتاً بسبب عدة محاولات دخول فاشلة. يرجى المحاولة لاحقاً.");
        var email = NormalizeEmail(request.Email);

        var user = await _userManager.FindByEmailAsync(email);
        if (user == null || !user.IsActive)
        {
            return Unauthorized(new { message = genericError });
        }

        if (await _userManager.IsLockedOutAsync(user))
        {
            return Unauthorized(new { message = lockedError });
        }

        if (!await _userManager.CheckPasswordAsync(user, request.Password))
        {
            await _userManager.AccessFailedAsync(user);
            return Unauthorized(new { message = genericError });
        }

        if (!await _userManager.IsInRoleAsync(user, ClientRoleName))
        {
            return Unauthorized(new { message = genericError });
        }

        await _userManager.ResetAccessFailedCountAsync(user);
        user.LastLoginAtUtc = DateTime.UtcNow;

        var client = await EnsureLinkedClientForUserAsync(user, cancellationToken);
        await _userManager.UpdateAsync(user);

        var hasPassword = await _userManager.HasPasswordAsync(user);
        var response = await BuildClientAuthResponseAsync(user, client, hasPassword, cancellationToken);

        return Ok(response);
    }

    [HttpPost("unified-login")]
    [AllowAnonymous]
    [EnableRateLimiting("auth-login")]
    [ProducesResponseType(typeof(UnifiedLoginResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> UnifiedLogin([FromBody] ClientLoginRequest request, CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        var genericError = ApiLocalizer.Pick(HttpContext, "Invalid email or password.", "البريد الإلكتروني أو كلمة المرور غير صحيحة.");
        var lockedError = ApiLocalizer.Pick(
            HttpContext,
            "Account is temporarily locked due to multiple failed login attempts. Please try again later.",
            "تم قفل الحساب مؤقتاً بسبب عدة محاولات دخول فاشلة. يرجى المحاولة لاحقاً.");
        var email = NormalizeEmail(request.Email);

        var user = await _userManager.FindByEmailAsync(email);
        if (user == null || !user.IsActive)
        {
            return Unauthorized(new { message = genericError });
        }

        if (await _userManager.IsLockedOutAsync(user))
        {
            return Unauthorized(new { message = lockedError });
        }

        if (!await _userManager.CheckPasswordAsync(user, request.Password))
        {
            await _userManager.AccessFailedAsync(user);
            return Unauthorized(new { message = genericError });
        }

        await _userManager.ResetAccessFailedCountAsync(user);

        if (await _userManager.IsInRoleAsync(user, FounderProvisioningService.FounderRoleName))
        {
            user.LastLoginAtUtc = DateTime.UtcNow;
            if (user.MustChangePassword)
            {
                user.MustChangePassword = false;
            }
            await _userManager.UpdateAsync(user);

            var (token, expiresAtUtc) = _jwtTokenService.GenerateToken(
                user.Id,
                user.Email!,
                user.FullName,
                FounderProvisioningService.FounderRoleName,
                mustChangePassword: false,
                securityStamp: user.SecurityStamp);

            return Ok(new UnifiedLoginResponse
            {
                AccountType = "Founder",
                FounderAuth = new AuthResponse
                {
                    AccessToken = token,
                    TokenType = "Bearer",
                    ExpiresAtUtc = expiresAtUtc,
                    User = new UserInfo
                    {
                        Id = user.Id,
                        Email = user.Email!,
                        FullName = user.FullName,
                        Role = FounderProvisioningService.FounderRoleName,
                        MustChangePassword = false,
                        IsActive = user.IsActive,
                        LastLoginAtUtc = user.LastLoginAtUtc,
                        CreatedAtUtc = user.CreatedAtUtc
                    }
                }
            });
        }

        if (await _userManager.IsInRoleAsync(user, ClientRoleName))
        {
            user.LastLoginAtUtc = DateTime.UtcNow;
            var client = await EnsureLinkedClientForUserAsync(user, cancellationToken);
            await _userManager.UpdateAsync(user);

            var hasPassword = await _userManager.HasPasswordAsync(user);
            var clientAuth = await BuildClientAuthResponseAsync(user, client, hasPassword, cancellationToken);

            return Ok(new UnifiedLoginResponse
            {
                AccountType = "Client",
                ClientAuth = clientAuth
            });
        }

        return Unauthorized(new { message = genericError });
    }

    [HttpPost("google")]
    [AllowAnonymous]
    [EnableRateLimiting("auth-login")]
    [ProducesResponseType(typeof(ClientAuthResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> GoogleLogin([FromBody] ClientGoogleAuthRequest request, CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        var googleClientId = ResolveGoogleClientId();
        if (string.IsNullOrWhiteSpace(googleClientId))
        {
            return BadRequest(new { message = "Google Sign-In is not configured on this server." });
        }

        var tokenPayload = await ValidateGoogleIdTokenAsync(request.IdToken, googleClientId, cancellationToken);
        if (tokenPayload == null)
        {
            return Unauthorized(new { message = "Invalid or expired Google sign-in token." });
        }

        var email = NormalizeEmail(tokenPayload.Email);
        var user = await _userManager.FindByEmailAsync(email);

        if (user != null)
        {
            // Prevent Founder accounts from logging into Client portal via Google
            if (await _userManager.IsInRoleAsync(user, FounderProvisioningService.FounderRoleName) &&
                !await _userManager.IsInRoleAsync(user, ClientRoleName))
            {
                return Unauthorized(new
                {
                    message = ApiLocalizer.Pick(
                        HttpContext,
                        "This email belongs to an administrative account. Please sign in with your email and password.",
                        "هذا البريد خاص بحساب إداري. يرجى تسجيل الدخول بالبريد الإلكتروني وكلمة المرور.")
                });
            }

            if (!user.IsActive)
            {
                return Unauthorized(new
                {
                    message = ApiLocalizer.Pick(HttpContext, "Account is deactivated.", "هذا الحساب معطّل حالياً.")
                });
            }
        }
        else
        {
            await EnsureClientRoleExistsAsync();
            var (clientRecord, createdNewClient) = await FindOrCreateClientAsync(
                fullName: string.IsNullOrWhiteSpace(tokenPayload.Name) ? email.Split('@')[0] : tokenPayload.Name,
                email: email,
                phone: string.Empty,
                companyName: null,
                avatarUrl: tokenPayload.Picture,
                allowPhoneMatch: false,
                overwriteExistingDetails: false,
                cancellationToken: cancellationToken);

            user = new ApplicationUser
            {
                Id = Guid.NewGuid(),
                UserName = email,
                Email = email,
                FullName = clientRecord.FullName,
                ClientId = clientRecord.Id,
                EmailConfirmed = true,
                IsActive = true,
                CreatedAtUtc = DateTime.UtcNow,
                LastLoginAtUtc = DateTime.UtcNow,
                MustChangePassword = false
            };

            var createResult = await _userManager.CreateAsync(user);
            if (!createResult.Succeeded)
            {
                if (createdNewClient)
                {
                    _dbContext.Clients.Remove(clientRecord);
                    await _dbContext.SaveChangesAsync(cancellationToken);
                }
                return BadRequest(new { message = string.Join(" ", createResult.Errors.Select(e => e.Description)) });
            }

            await _userManager.AddToRoleAsync(user, ClientRoleName);
        }

        user.LastLoginAtUtc = DateTime.UtcNow;
        var client = await EnsureLinkedClientForUserAsync(user, cancellationToken);
        if (string.IsNullOrWhiteSpace(client.AvatarUrl) && !string.IsNullOrWhiteSpace(tokenPayload.Picture))
        {
            client.UpdateAvatar(tokenPayload.Picture);
            await _dbContext.SaveChangesAsync(cancellationToken);
        }
        await _userManager.UpdateAsync(user);

        var hasPassword = await _userManager.HasPasswordAsync(user);
        var response = await BuildClientAuthResponseAsync(user, client, hasPassword, cancellationToken);

        return Ok(response);
    }

    [HttpPost("change-password")]
    [Authorize(Policy = "ClientPolicy")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> ChangePassword([FromBody] ClientChangePasswordRequest request, CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        var userIdStr = User.FindFirstValue(ClaimTypes.NameIdentifier)
            ?? User.FindFirstValue(JwtRegisteredClaimNames.Sub);

        if (string.IsNullOrEmpty(userIdStr) || !Guid.TryParse(userIdStr, out var userId))
        {
            return Unauthorized();
        }

        var user = await _userManager.FindByIdAsync(userId.ToString());
        if (user == null || !user.IsActive || !await _userManager.IsInRoleAsync(user, ClientRoleName))
        {
            return Unauthorized();
        }

        var hasPassword = await _userManager.HasPasswordAsync(user);
        IdentityResult result;

        if (hasPassword)
        {
            if (string.IsNullOrWhiteSpace(request.CurrentPassword))
            {
                return BadRequest(new
                {
                    message = ApiLocalizer.Pick(HttpContext, "Current password is required.", "كلمة المرور الحالية مطلوبة.")
                });
            }

            result = await _userManager.ChangePasswordAsync(user, request.CurrentPassword, request.NewPassword);
        }
        else
        {
            result = await _userManager.AddPasswordAsync(user, request.NewPassword);
        }

        if (!result.Succeeded)
        {
            return BadRequest(new { message = string.Join(" ", result.Errors.Select(e => e.Description)) });
        }

        await _userManager.UpdateSecurityStampAsync(user);

        // Mint refreshed JWT with updated security stamp so the client session stays valid
        var client = await EnsureLinkedClientForUserAsync(user, cancellationToken);
        await _userManager.UpdateAsync(user);
        var (token, expiresAtUtc) = _jwtTokenService.GenerateToken(
            user.Id,
            user.Email!,
            client.FullName,
            ClientRoleName,
            mustChangePassword: false,
            securityStamp: user.SecurityStamp);

        return Ok(new
        {
            message = "Password updated successfully.",
            hasPassword = true,
            accessToken = token,
            tokenType = "Bearer",
            expiresAtUtc
        });
    }

    private async Task EnsureClientRoleExistsAsync()
    {
        if (!await _roleManager.RoleExistsAsync(ClientRoleName))
        {
            await _roleManager.CreateAsync(new IdentityRole<Guid>(ClientRoleName));
        }
    }

    private async Task<(Client Client, bool CreatedNew)> FindOrCreateClientAsync(
        string fullName,
        string email,
        string phone,
        string? companyName,
        string? avatarUrl = null,
        bool allowPhoneMatch = false,
        bool overwriteExistingDetails = false,
        CancellationToken cancellationToken = default)
    {
        var normalizedEmail = NormalizeEmail(email);
        var rawPhone = phone?.Trim() ?? string.Empty;
        var canonicalPhone = ProjectRequestService.NormalizePhoneDigits(rawPhone);

        var client = await _dbContext.Clients
            .FirstOrDefaultAsync(c => c.Email == normalizedEmail, cancellationToken);

        if (client == null && allowPhoneMatch && canonicalPhone.Length >= 7)
        {
            var claimedSet = (await _userManager.Users
                .Where(u => u.ClientId.HasValue)
                .Select(u => u.ClientId!.Value)
                .ToListAsync(cancellationToken))
                .ToHashSet();

            var candidates = await _dbContext.Clients
                .AsNoTracking()
                .Where(c => c.Phone != null && c.Phone != "")
                .Select(c => new { c.Id, c.Phone })
                .ToListAsync(cancellationToken);

            var matchedId = candidates
                .FirstOrDefault(c => !claimedSet.Contains(c.Id) &&
                    ProjectRequestService.NormalizePhoneDigits(c.Phone) == canonicalPhone)?.Id;

            if (matchedId.HasValue)
            {
                client = await _dbContext.Clients.FirstOrDefaultAsync(c => c.Id == matchedId.Value, cancellationToken);
            }
        }

        if (client == null)
        {
            client = new Client(fullName, normalizedEmail, rawPhone, companyName);
            if (!string.IsNullOrWhiteSpace(avatarUrl))
            {
                client.UpdateAvatar(avatarUrl);
            }
            _dbContext.Clients.Add(client);
            await _dbContext.SaveChangesAsync(cancellationToken);
            return (client, true);
        }

        if (overwriteExistingDetails)
        {
            client.UpdateDetails(fullName, string.IsNullOrWhiteSpace(rawPhone) ? null : rawPhone, companyName);
        }
        else
        {
            // Preserve existing contact details on account linking; only fill missing values
            var mergedPhone = string.IsNullOrWhiteSpace(client.Phone) && !string.IsNullOrWhiteSpace(rawPhone)
                ? rawPhone
                : null;
            var mergedCompany = string.IsNullOrWhiteSpace(client.CompanyName) && !string.IsNullOrWhiteSpace(companyName)
                ? companyName
                : null;
            if (mergedPhone != null || mergedCompany != null)
            {
                client.UpdateDetails(client.FullName, mergedPhone, mergedCompany);
            }
        }

        if (string.IsNullOrWhiteSpace(client.AvatarUrl) && !string.IsNullOrWhiteSpace(avatarUrl))
        {
            client.UpdateAvatar(avatarUrl);
        }
        await _dbContext.SaveChangesAsync(cancellationToken);
        return (client, false);
    }

    private async Task<Client> EnsureLinkedClientForUserAsync(ApplicationUser user, CancellationToken cancellationToken)
    {
        if (user.ClientId.HasValue)
        {
            var existing = await _dbContext.Clients.FirstOrDefaultAsync(c => c.Id == user.ClientId.Value, cancellationToken);
            if (existing != null)
            {
                return existing;
            }
        }

        var (client, _) = await FindOrCreateClientAsync(
            user.FullName,
            user.Email ?? string.Empty,
            string.Empty,
            null,
            allowPhoneMatch: false,
            overwriteExistingDetails: false,
            cancellationToken: cancellationToken);

        user.ClientId = client.Id;
        return client;
    }

    private async Task<ClientAuthResponse> BuildClientAuthResponseAsync(
        ApplicationUser user,
        Client client,
        bool hasPassword,
        CancellationToken cancellationToken)
    {
        var (token, expiresAtUtc) = _jwtTokenService.GenerateToken(
            user.Id,
            user.Email!,
            client.FullName,
            ClientRoleName,
            mustChangePassword: false,
            securityStamp: user.SecurityStamp);

        var unreadCount = await _dbContext.ClientMessages
            .CountAsync(m => m.ClientId == client.Id && m.SenderRole == "Admin" && !m.IsReadByClient, cancellationToken);

        return new ClientAuthResponse
        {
            AccessToken = token,
            TokenType = "Bearer",
            ExpiresAtUtc = expiresAtUtc,
            Profile = new ClientProfileDto
            {
                ClientId = client.Id,
                UserId = user.Id,
                FullName = client.FullName,
                Email = client.Email,
                Phone = client.Phone,
                CompanyName = client.CompanyName,
                AvatarUrl = client.AvatarUrl,
                HasPassword = hasPassword,
                UnreadMessagesCount = unreadCount,
                CreatedAtUtc = client.CreatedAtUtc
            }
        };
    }

    private string? ResolveGoogleClientId()
    {
        var configured = _configuration["GoogleAuth:ClientId"];
        if (!string.IsNullOrWhiteSpace(configured))
        {
            return configured.Trim();
        }

        var envClientId = _configuration["INVOX_GOOGLE_CLIENT_ID"];
        return !string.IsNullOrWhiteSpace(envClientId) ? envClientId.Trim() : null;
    }

    private async Task<GoogleTokenPayload?> ValidateGoogleIdTokenAsync(
        string idToken,
        string expectedClientId,
        CancellationToken cancellationToken)
    {
        try
        {
            var http = _httpClientFactory.CreateClient();
            var url = $"https://oauth2.googleapis.com/tokeninfo?id_token={Uri.EscapeDataString(idToken)}";
            using var resp = await http.GetAsync(url, cancellationToken);
            if (!resp.IsSuccessStatusCode)
            {
                return null;
            }

            var json = await resp.Content.ReadAsStringAsync(cancellationToken);
            using var doc = JsonDocument.Parse(json);
            var root = doc.RootElement;

            var iss = root.TryGetProperty("iss", out var issProp) ? issProp.GetString() : null;
            var aud = root.TryGetProperty("aud", out var audProp) ? audProp.GetString() : null;
            var email = root.TryGetProperty("email", out var emailProp) ? emailProp.GetString() : null;
            var emailVerified = root.TryGetProperty("email_verified", out var verifiedProp) ? verifiedProp.GetString() : null;
            var name = root.TryGetProperty("name", out var nameProp) ? nameProp.GetString() : null;
            var picture = root.TryGetProperty("picture", out var picProp) ? picProp.GetString() : null;

            var validIssuer = string.Equals(iss, "https://accounts.google.com", StringComparison.Ordinal)
                || string.Equals(iss, "accounts.google.com", StringComparison.Ordinal);

            if (!validIssuer ||
                !string.Equals(aud, expectedClientId, StringComparison.Ordinal) ||
                string.IsNullOrWhiteSpace(email) ||
                !string.Equals(emailVerified, "true", StringComparison.OrdinalIgnoreCase))
            {
                return null;
            }

            return new GoogleTokenPayload(email, name, picture);
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Failed to validate Google ID token.");
            return null;
        }
    }

    private static string NormalizeEmail(string? email)
    {
        if (string.IsNullOrWhiteSpace(email)) return string.Empty;
        var trimmed = email.Trim().ToLowerInvariant();
        if (trimmed.EndsWith(".cim", StringComparison.OrdinalIgnoreCase))
        {
            trimmed = trimmed[..^4] + ".com";
        }
        return trimmed;
    }

    private sealed record GoogleTokenPayload(string Email, string? Name, string? Picture);
}
