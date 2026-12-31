using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using Google.Apis.Auth;
using Invox.Application.Common.Constants;
using Invox.Application.Common.Interfaces;
using Invox.Application.Common.Models;
using Invox.Application.Features.ClientPortal.Dtos;
using Invox.Domain.Entities;
using Invox.Infrastructure.Identity;
using Invox.Infrastructure.Persistence;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.WebUtilities;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace Invox.Infrastructure.Services;

public sealed record VerifiedGoogleIdentity(
    string Subject,
    string Email,
    bool EmailVerified,
    string? Name,
    string? Picture,
    string? Nonce,
    string? Issuer,
    long? ExpirationTimeSeconds);

public interface IGoogleTokenProtocolClient
{
    Task<string?> ExchangeAuthorizationCodeAsync(
        string code,
        string codeVerifier,
        GoogleAuthOptions options,
        CancellationToken cancellationToken);

    Task<VerifiedGoogleIdentity?> ValidateIdTokenAsync(
        string idToken,
        string expectedClientId,
        CancellationToken cancellationToken);
}

public sealed class GoogleTokenProtocolClient : IGoogleTokenProtocolClient
{
    private const string TokenEndpoint = AppConfig.GoogleOAuth.TokenEndpoint;
    private readonly IHttpClientFactory _httpClientFactory;
    private readonly ILogger<GoogleTokenProtocolClient> _logger;

    public GoogleTokenProtocolClient(
        IHttpClientFactory httpClientFactory,
        ILogger<GoogleTokenProtocolClient> logger)
    {
        _httpClientFactory = httpClientFactory;
        _logger = logger;
    }

    public async Task<string?> ExchangeAuthorizationCodeAsync(
        string code,
        string codeVerifier,
        GoogleAuthOptions options,
        CancellationToken cancellationToken)
    {
        try
        {
            var http = _httpClientFactory.CreateClient();
            using var content = new FormUrlEncodedContent(new Dictionary<string, string>
            {
                ["code"] = code,
                ["client_id"] = options.ClientId.Trim(),
                ["client_secret"] = options.ClientSecret.Trim(),
                ["redirect_uri"] = options.RedirectUri.Trim(),
                ["grant_type"] = "authorization_code",
                ["code_verifier"] = codeVerifier
            });

            using var response = await http.PostAsync(TokenEndpoint, content, cancellationToken);
            if (!response.IsSuccessStatusCode)
            {
                string? oauthError = null;
                try
                {
                    var errJson = await response.Content.ReadAsStringAsync(cancellationToken);
                    using var errDoc = JsonDocument.Parse(errJson);
                    if (errDoc.RootElement.TryGetProperty("error", out var errProp))
                    {
                        oauthError = errProp.GetString();
                    }
                }
                catch
                {
                    // Ignore malformed error body
                }
                _logger.LogWarning("Google authorization code exchange failed with HTTP {StatusCode} (error={OAuthError}).",
                    (int)response.StatusCode, oauthError ?? "unknown");
                return null;
            }

            var json = await response.Content.ReadAsStringAsync(cancellationToken);
            using var doc = JsonDocument.Parse(json);
            return doc.RootElement.TryGetProperty("id_token", out var idTokenProp)
                ? idTokenProp.GetString()
                : null;
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Google authorization code exchange threw an unexpected error.");
            return null;
        }
    }

    public async Task<VerifiedGoogleIdentity?> ValidateIdTokenAsync(
        string idToken,
        string expectedClientId,
        CancellationToken cancellationToken)
    {
        try
        {
            // Cryptographically verifies Google's RS256 signature, issuer, audience, and expiration
            var payload = await GoogleJsonWebSignature.ValidateAsync(idToken, new GoogleJsonWebSignature.ValidationSettings
            {
                Audience = [expectedClientId.Trim()],
                HostedDomain = null
            });

            if (payload == null)
            {
                return null;
            }

            var validIssuer = string.Equals(payload.Issuer, "https://accounts.google.com", StringComparison.Ordinal)
                || string.Equals(payload.Issuer, "accounts.google.com", StringComparison.Ordinal);

            if (!validIssuer || string.IsNullOrWhiteSpace(payload.Subject) || string.IsNullOrWhiteSpace(payload.Email))
            {
                return null;
            }

            var nonce = ExtractJwtNonceClaim(idToken);

            return new VerifiedGoogleIdentity(
                Subject: payload.Subject,
                Email: payload.Email,
                EmailVerified: payload.EmailVerified,
                Name: payload.Name,
                Picture: payload.Picture,
                Nonce: nonce,
                Issuer: payload.Issuer,
                ExpirationTimeSeconds: payload.ExpirationTimeSeconds);
        }
        catch (InvalidJwtException ex)
        {
            _logger.LogWarning(ex, "Google ID token failed cryptographic validation.");
            return null;
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Unexpected failure validating Google ID token.");
            return null;
        }
    }

    private static string? ExtractJwtNonceClaim(string idToken)
    {
        var parts = idToken.Split('.');
        if (parts.Length < 2)
        {
            return null;
        }

        try
        {
            var payloadBytes = WebEncoders.Base64UrlDecode(parts[1]);
            using var doc = JsonDocument.Parse(payloadBytes);
            return doc.RootElement.TryGetProperty("nonce", out var nonceProp)
                ? nonceProp.GetString()
                : null;
        }
        catch
        {
            return null;
        }
    }
}

public class GoogleOAuthService : IGoogleOAuthService
{
    public const string GoogleProviderName = AppConfig.GoogleOAuth.ProviderName;
    public const string ClientRoleName = "Client";
    private const string AuthorizationEndpoint = AppConfig.GoogleOAuth.AuthorizationEndpoint;
    private const string DataProtectorPurpose = "Invox.GoogleOAuth.PkceVerifier.v1";

    private readonly ApplicationDbContext _dbContext;
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly RoleManager<IdentityRole<Guid>> _roleManager;
    private readonly IJwtTokenService _jwtTokenService;
    private readonly IGoogleTokenProtocolClient _protocolClient;
    private readonly IDataProtector _dataProtector;
    private readonly IDateTimeProvider _dateTimeProvider;
    private readonly GoogleAuthOptions _options;
    private readonly AppOptions _appOptions;
    private readonly ILogger<GoogleOAuthService> _logger;

    public GoogleOAuthService(
        ApplicationDbContext dbContext,
        UserManager<ApplicationUser> userManager,
        RoleManager<IdentityRole<Guid>> roleManager,
        IJwtTokenService jwtTokenService,
        IGoogleTokenProtocolClient protocolClient,
        IDataProtectionProvider dataProtectionProvider,
        IDateTimeProvider dateTimeProvider,
        IOptions<GoogleAuthOptions> options,
        IOptions<AppOptions> appOptions,
        ILogger<GoogleOAuthService> logger)
    {
        _dbContext = dbContext;
        _userManager = userManager;
        _roleManager = roleManager;
        _jwtTokenService = jwtTokenService;
        _protocolClient = protocolClient;
        _dataProtector = dataProtectionProvider.CreateProtector(DataProtectorPurpose);
        _dateTimeProvider = dateTimeProvider;
        _options = options.Value;
        _appOptions = appOptions.Value;
        _logger = logger;
    }

    public bool IsConfigured => _options.IsConfigured;

    public string? ClientId => _options.IsConfigured ? _options.ClientId.Trim() : null;

    public async Task<GoogleStartResult> StartAuthorizationAsync(
        string? returnUrl,
        string language,
        CancellationToken cancellationToken = default)
    {
        if (!_options.IsConfigured)
        {
            throw new InvalidOperationException("Google OAuth is not configured on this server.");
        }

        var now = _dateTimeProvider.UtcNow;
        var expiresAt = now.AddMinutes(AppConfig.GoogleOAuth.TransactionExpiryMinutes);

        var safeReturnUrl = SanitizeReturnUrl(returnUrl);
        var state = GenerateRandomUrlToken(32);
        var nonce = GenerateRandomUrlToken(32);
        var codeVerifier = GenerateRandomUrlToken(64);
        var codeChallenge = ComputePkceS256Challenge(codeVerifier);

        var tx = new OAuthAuthTransaction(
            provider: GoogleProviderName,
            stateHash: ComputeSha256Hex(state),
            nonceHash: ComputeSha256Hex(nonce),
            protectedCodeVerifier: _dataProtector.Protect(codeVerifier),
            returnUrl: safeReturnUrl,
            language: language,
            expiresAtUtc: expiresAt);

        _dbContext.OAuthAuthTransactions.Add(tx);
        await _dbContext.SaveChangesAsync(cancellationToken);

        var query = new Dictionary<string, string?>
        {
            ["client_id"] = _options.ClientId.Trim(),
            ["redirect_uri"] = _options.RedirectUri.Trim(),
            ["response_type"] = "code",
            ["scope"] = AppConfig.GoogleOAuth.Scopes,
            ["state"] = state,
            ["nonce"] = nonce,
            ["code_challenge"] = codeChallenge,
            ["code_challenge_method"] = "S256",
            ["prompt"] = "select_account"
        };

        var authUrl = QueryHelpers.AddQueryString(AuthorizationEndpoint, query);
        return new GoogleStartResult(authUrl, state, expiresAt);
    }

    public async Task<GoogleCallbackResult> HandleCallbackAsync(
        string? code,
        string? state,
        string? stateCookieValue,
        string? providerError,
        string fallbackLanguage,
        CancellationToken cancellationToken = default)
    {
        var now = _dateTimeProvider.UtcNow;

        if (!_options.IsConfigured)
        {
            return FailureRedirect("google_not_configured");
        }

        // User cancelled or Google returned an error
        if (!string.IsNullOrWhiteSpace(providerError))
        {
            var errCode = string.Equals(providerError, "access_denied", StringComparison.OrdinalIgnoreCase)
                ? "google_cancelled"
                : "google_failed";
            _logger.LogInformation("Google OAuth callback returned error code {ErrorCode}.", errCode);
            return FailureRedirect(errCode);
        }

        if (string.IsNullOrWhiteSpace(code) ||
            string.IsNullOrWhiteSpace(state) ||
            string.IsNullOrWhiteSpace(stateCookieValue))
        {
            return FailureRedirect("google_invalid_state");
        }

        // Bind OAuth callback state to the initiating browser cookie using constant-time comparison
        if (!FixedTimeEquals(state, stateCookieValue))
        {
            _logger.LogWarning("Google OAuth callback state mismatch against initiating cookie.");
            return FailureRedirect("google_invalid_state");
        }

        var stateHash = ComputeSha256Hex(state);
        var tx = await _dbContext.OAuthAuthTransactions
            .FirstOrDefaultAsync(t => t.StateHash == stateHash && t.Provider == GoogleProviderName, cancellationToken);

        if (tx == null || !tx.IsUsable(now))
        {
            _logger.LogWarning("Google OAuth callback state was missing, expired, or already consumed.");
            return FailureRedirect("google_invalid_state");
        }

        // Atomically consume transaction (single-use) to prevent concurrent double-exchange
        var consumedCount = await _dbContext.OAuthAuthTransactions
            .Where(t => t.Id == tx.Id && t.ConsumedAtUtc == null)
            .ExecuteUpdateAsync(s => s.SetProperty(t => t.ConsumedAtUtc, now), cancellationToken);

        if (consumedCount != 1)
        {
            _logger.LogWarning("Google OAuth callback transaction was already consumed concurrently.");
            return FailureRedirect("google_invalid_state");
        }
        tx.MarkConsumed(now);

        string codeVerifier;
        try
        {
            codeVerifier = _dataProtector.Unprotect(tx.ProtectedCodeVerifier);
        }
        catch
        {
            _logger.LogWarning("Failed to unprotect PKCE code verifier for Google OAuth transaction.");
            return FailureRedirect("google_failed");
        }

        var idToken = await _protocolClient.ExchangeAuthorizationCodeAsync(code, codeVerifier, _options, cancellationToken);
        if (string.IsNullOrWhiteSpace(idToken))
        {
            return FailureRedirect("google_failed");
        }

        var identity = await _protocolClient.ValidateIdTokenAsync(idToken, _options.ClientId, cancellationToken);
        if (identity == null)
        {
            return FailureRedirect("google_invalid_token");
        }

        // Verify issuer, expiration, email_verified, and nonce
        var validIssuer = string.Equals(identity.Issuer, "https://accounts.google.com", StringComparison.Ordinal)
            || string.Equals(identity.Issuer, "accounts.google.com", StringComparison.Ordinal);
        if (!validIssuer || !identity.EmailVerified || string.IsNullOrWhiteSpace(identity.Subject))
        {
            return FailureRedirect("google_email_unverified");
        }

        if (identity.ExpirationTimeSeconds.HasValue &&
            DateTimeOffset.FromUnixTimeSeconds(identity.ExpirationTimeSeconds.Value).UtcDateTime <= now)
        {
            return FailureRedirect("google_invalid_token");
        }

        if (string.IsNullOrWhiteSpace(identity.Nonce) ||
            !FixedTimeEquals(ComputeSha256Hex(identity.Nonce), tx.NonceHash))
        {
            _logger.LogWarning("Google OAuth ID token nonce mismatch.");
            return FailureRedirect("google_invalid_token");
        }

        var normalizedEmail = identity.Email.Trim().ToLowerInvariant();

        // 1. Primary lookup strictly by Google's immutable 'sub' identifier via AspNetUserLogins
        var user = await _userManager.FindByLoginAsync(GoogleProviderName, identity.Subject);

        if (user != null)
        {
            if (await _userManager.IsInRoleAsync(user, FounderProvisioningService.FounderRoleName) &&
                !await _userManager.IsInRoleAsync(user, ClientRoleName))
            {
                return FailureRedirect("google_admin_account");
            }

            if (!user.IsActive)
            {
                return FailureRedirect("account_disabled");
            }
        }
        else
        {
            // 2. Check if an account already exists with this email
            var existingByEmail = await _userManager.FindByEmailAsync(normalizedEmail);
            if (existingByEmail != null)
            {
                if (await _userManager.IsInRoleAsync(existingByEmail, FounderProvisioningService.FounderRoleName) &&
                    !await _userManager.IsInRoleAsync(existingByEmail, ClientRoleName))
                {
                    return FailureRedirect("google_admin_account");
                }

                if (!existingByEmail.IsActive)
                {
                    return FailureRedirect("account_disabled");
                }

                // Do NOT auto-link unless email ownership is verified on BOTH sides!
                if (!existingByEmail.EmailConfirmed)
                {
                    _logger.LogInformation("Blocked automatic Google linking for unconfirmed local account {UserId}.", existingByEmail.Id);
                    return FailureRedirect("google_link_requires_verification");
                }

                var addLoginResult = await _userManager.AddLoginAsync(
                    existingByEmail,
                    new UserLoginInfo(GoogleProviderName, identity.Subject, GoogleProviderName));
                if (!addLoginResult.Succeeded)
                {
                    _logger.LogWarning("Failed to link Google login for verified account {UserId}.", existingByEmail.Id);
                    return FailureRedirect("google_failed");
                }

                user = existingByEmail;
            }
            else
            {
                // 3. Provision a new Client account linked exclusively by Google 'sub'
                await EnsureClientRoleExistsAsync();

                var displayName = string.IsNullOrWhiteSpace(identity.Name)
                    ? normalizedEmail.Split('@')[0]
                    : identity.Name.Trim();

                var clientRecord = await FindOrCreateClientRecordAsync(displayName, normalizedEmail, identity.Picture, cancellationToken);

                user = new ApplicationUser
                {
                    Id = Guid.NewGuid(),
                    UserName = normalizedEmail,
                    Email = normalizedEmail,
                    FullName = clientRecord.FullName,
                    ClientId = clientRecord.Id,
                    EmailConfirmed = true, // Verified by Google OIDC
                    IsActive = true,
                    CreatedAtUtc = now,
                    LastLoginAtUtc = now,
                    MustChangePassword = false
                };

                var createResult = await _userManager.CreateAsync(user);
                if (!createResult.Succeeded)
                {
                    _logger.LogWarning("Failed to create new Google client user.");
                    return FailureRedirect("google_failed");
                }

                var addRoleResult = await _userManager.AddToRoleAsync(user, ClientRoleName);
                if (!addRoleResult.Succeeded)
                {
                    _logger.LogWarning("Failed to assign Client role for new Google user {UserId}. Rolling back.", user.Id);
                    await _userManager.DeleteAsync(user);
                    return FailureRedirect("google_failed");
                }

                var addLoginResult = await _userManager.AddLoginAsync(
                    user,
                    new UserLoginInfo(GoogleProviderName, identity.Subject, GoogleProviderName));
                if (!addLoginResult.Succeeded)
                {
                    _logger.LogWarning("Failed to link Google login for new Google user {UserId}. Rolling back.", user.Id);
                    await _userManager.DeleteAsync(user);
                    return FailureRedirect("google_failed");
                }
            }
        }

        // Update avatar if empty & record login time
        user.LastLoginAtUtc = now;
        var linkedClient = await EnsureLinkedClientRecordAsync(user, identity.Picture, cancellationToken);
        if (string.IsNullOrWhiteSpace(linkedClient.AvatarUrl) && !string.IsNullOrWhiteSpace(identity.Picture))
        {
            linkedClient.UpdateAvatar(identity.Picture);
        }
        await _userManager.UpdateAsync(user);

        // Issue short-lived single-use exchange code delivered via URL fragment (#exchange=...)
        var exchangeCode = GenerateRandomUrlToken(48);
        var exchangeEntity = new OAuthExchangeCode(
            userId: user.Id,
            codeHash: ComputeSha256Hex(exchangeCode),
            returnUrl: tx.ReturnUrl,
            expiresAtUtc: now.AddSeconds(AppConfig.GoogleOAuth.ExchangeCodeExpirySeconds));

        _dbContext.OAuthExchangeCodes.Add(exchangeEntity);
        await _dbContext.SaveChangesAsync(cancellationToken);

        var frontendBase = (_appOptions.FrontendUrl ?? "http://localhost:4200").Trim().TrimEnd('/');
        var redirectUrl = $"{frontendBase}/portal/login?google=callback#exchange={Uri.EscapeDataString(exchangeCode)}";
        return new GoogleCallbackResult(true, redirectUrl);
    }

    public async Task<GoogleExchangeResponseDto?> ExchangeCodeAsync(
        string exchangeCode,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(exchangeCode))
        {
            return null;
        }

        var now = _dateTimeProvider.UtcNow;
        var codeHash = ComputeSha256Hex(exchangeCode.Trim());

        var entity = await _dbContext.OAuthExchangeCodes
            .FirstOrDefaultAsync(e => e.CodeHash == codeHash, cancellationToken);

        if (entity == null || !entity.IsUsable(now))
        {
            return null;
        }

        // Atomically consume exchange code (single-use) to prevent concurrent replay
        var consumedExchange = await _dbContext.OAuthExchangeCodes
            .Where(e => e.Id == entity.Id && e.ConsumedAtUtc == null)
            .ExecuteUpdateAsync(s => s.SetProperty(e => e.ConsumedAtUtc, now), cancellationToken);

        if (consumedExchange != 1)
        {
            return null;
        }
        entity.MarkConsumed(now);

        var user = await _userManager.FindByIdAsync(entity.UserId.ToString());
        if (user == null || !user.IsActive || !await _userManager.IsInRoleAsync(user, ClientRoleName))
        {
            return null;
        }

        var client = await EnsureLinkedClientRecordAsync(user, null, cancellationToken);
        var hasPassword = await _userManager.HasPasswordAsync(user);

        var (token, expiresAtUtc) = _jwtTokenService.GenerateToken(
            user.Id,
            user.Email!,
            client.FullName,
            ClientRoleName,
            mustChangePassword: false,
            securityStamp: user.SecurityStamp);

        var unreadCount = await _dbContext.ClientMessages
            .CountAsync(m => m.ClientId == client.Id && m.SenderRole == "Admin" && !m.IsReadByClient, cancellationToken);

        return new GoogleExchangeResponseDto
        {
            ReturnUrl = SanitizeReturnUrl(entity.ReturnUrl),
            ClientAuth = new ClientAuthResponse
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
                    EmailConfirmed = user.EmailConfirmed,
                    HasPendingHistoryLink = false,
                    UnreadMessagesCount = unreadCount,
                    CreatedAtUtc = client.CreatedAtUtc
                }
            }
        };
    }

    private GoogleCallbackResult FailureRedirect(string errorCode)
    {
        var frontendBase = (_appOptions.FrontendUrl ?? "http://localhost:4200").Trim().TrimEnd('/');
        var redirectUrl = $"{frontendBase}/portal/login?googleError={Uri.EscapeDataString(errorCode)}";
        return new GoogleCallbackResult(false, redirectUrl, errorCode);
    }

    private async Task EnsureClientRoleExistsAsync()
    {
        if (!await _roleManager.RoleExistsAsync(ClientRoleName))
        {
            await _roleManager.CreateAsync(new IdentityRole<Guid>(ClientRoleName));
        }
    }

    private async Task<Client> FindOrCreateClientRecordAsync(
        string fullName,
        string email,
        string? avatarUrl,
        CancellationToken cancellationToken)
    {
        var existing = await _dbContext.Clients
            .FirstOrDefaultAsync(c => c.Email == email, cancellationToken);

        if (existing != null)
        {
            var safeAvatar = ClampAvatarUrl(avatarUrl);
            if (string.IsNullOrWhiteSpace(existing.AvatarUrl) && !string.IsNullOrWhiteSpace(safeAvatar))
            {
                existing.UpdateAvatar(safeAvatar);
                await _dbContext.SaveChangesAsync(cancellationToken);
            }
            await ProjectRequestService.RepairEmailLinkedRequestsAsync(_dbContext, existing.Id, email, cancellationToken);
            return existing;
        }

        var client = new Client(fullName, email, string.Empty, null);
        var clampedAvatar = ClampAvatarUrl(avatarUrl);
        if (!string.IsNullOrWhiteSpace(clampedAvatar))
        {
            client.UpdateAvatar(clampedAvatar);
        }
        _dbContext.Clients.Add(client);
        await _dbContext.SaveChangesAsync(cancellationToken);
        await ProjectRequestService.RepairEmailLinkedRequestsAsync(_dbContext, client.Id, email, cancellationToken);
        return client;
    }

    private async Task<Client> EnsureLinkedClientRecordAsync(
        ApplicationUser user,
        string? avatarUrl,
        CancellationToken cancellationToken)
    {
        if (user.ClientId.HasValue)
        {
            var existing = await _dbContext.Clients
                .FirstOrDefaultAsync(c => c.Id == user.ClientId.Value, cancellationToken);
            if (existing != null)
            {
                await ProjectRequestService.RepairEmailLinkedRequestsAsync(_dbContext, existing.Id, existing.Email, cancellationToken);
                return existing;
            }
        }

        var client = await FindOrCreateClientRecordAsync(user.FullName, user.Email ?? string.Empty, avatarUrl, cancellationToken);
        user.ClientId = client.Id;
        await _dbContext.SaveChangesAsync(cancellationToken);
        return client;
    }

    public static string SanitizeReturnUrl(string? returnUrl)
    {
        if (string.IsNullOrWhiteSpace(returnUrl))
        {
            return "/portal";
        }

        var trimmed = returnUrl.Trim();
        var isExactPortalOrChild =
            trimmed.Equals("/portal", StringComparison.OrdinalIgnoreCase)
            || trimmed.StartsWith("/portal/", StringComparison.OrdinalIgnoreCase)
            || trimmed.StartsWith("/portal?", StringComparison.OrdinalIgnoreCase)
            || trimmed.StartsWith("/portal#", StringComparison.OrdinalIgnoreCase);

        if (isExactPortalOrChild &&
            !trimmed.StartsWith("/portal/login", StringComparison.OrdinalIgnoreCase) &&
            !trimmed.StartsWith("/portal/register", StringComparison.OrdinalIgnoreCase) &&
            !trimmed.StartsWith("/portal/forgot-password", StringComparison.OrdinalIgnoreCase) &&
            !trimmed.StartsWith("//", StringComparison.Ordinal) &&
            !trimmed.Contains("..", StringComparison.Ordinal) &&
            !trimmed.Contains('\\'))
        {
            return trimmed;
        }

        return "/portal";
    }

    private static string? ClampAvatarUrl(string? avatarUrl)
    {
        if (string.IsNullOrWhiteSpace(avatarUrl))
        {
            return null;
        }

        var trimmed = avatarUrl.Trim();
        return trimmed.Length <= 500 && UrlSecurityValidator.IsSafeAssetOrHttpUrl(trimmed)
            ? trimmed
            : null;
    }

    public static string ComputePkceS256Challenge(string codeVerifier)
    {
        var hash = SHA256.HashData(Encoding.ASCII.GetBytes(codeVerifier));
        return WebEncoders.Base64UrlEncode(hash);
    }

    private static string GenerateRandomUrlToken(int byteLength)
    {
        var bytes = RandomNumberGenerator.GetBytes(byteLength);
        return WebEncoders.Base64UrlEncode(bytes);
    }

    public static string ComputeSha256Hex(string input)
    {
        var bytes = SHA256.HashData(Encoding.UTF8.GetBytes(input));
        return Convert.ToHexString(bytes).ToLowerInvariant();
    }

    private static bool FixedTimeEquals(string a, string b)
    {
        var aBytes = Encoding.UTF8.GetBytes(a);
        var bBytes = Encoding.UTF8.GetBytes(b);
        return CryptographicOperations.FixedTimeEquals(aBytes, bBytes);
    }
}
