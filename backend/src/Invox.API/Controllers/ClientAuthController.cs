using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using Invox.API.Localization;
using Invox.Application.Common.Constants;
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
/// Endpoints for client portal authentication (registration, login, Google OAuth 2.0 PKCE/OIDC, OTP password reset, and password management).
/// Strictly isolated from Founder administrative authentication.
/// </summary>
[Route("api/client-auth")]
public class ClientAuthController : ApiControllerBase
{
    public const string ClientRoleName = "Client";
    private const string OAuthStateCookieName = AppConfig.GoogleOAuth.StateCookieName;

    private readonly UserManager<ApplicationUser> _userManager;
    private readonly RoleManager<IdentityRole<Guid>> _roleManager;
    private readonly ApplicationDbContext _dbContext;
    private readonly IJwtTokenService _jwtTokenService;
    private readonly IGoogleOAuthService _googleOAuthService;
    private readonly IPasswordResetOtpService _passwordResetOtpService;
    private readonly ILogger<ClientAuthController> _logger;

    public ClientAuthController(
        UserManager<ApplicationUser> userManager,
        RoleManager<IdentityRole<Guid>> roleManager,
        ApplicationDbContext dbContext,
        IJwtTokenService jwtTokenService,
        IGoogleOAuthService googleOAuthService,
        IPasswordResetOtpService passwordResetOtpService,
        ILogger<ClientAuthController> logger)
    {
        _userManager = userManager;
        _roleManager = roleManager;
        _dbContext = dbContext;
        _jwtTokenService = jwtTokenService;
        _googleOAuthService = googleOAuthService;
        _passwordResetOtpService = passwordResetOtpService;
        _logger = logger;
    }

    [HttpGet("config")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(ClientAuthConfigDto), StatusCodes.Status200OK)]
    public IActionResult GetAuthConfig()
    {
        return Ok(new ClientAuthConfigDto
        {
            GoogleEnabled = _googleOAuthService.IsConfigured,
            GoogleClientId = _googleOAuthService.ClientId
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

        var rawPhone = request.Phone.Trim();
        if (!PhoneIdentifierHelper.IsValidPhoneInput(rawPhone))
        {
            return BadRequest(new
            {
                message = ApiLocalizer.Pick(
                    HttpContext,
                    "Please enter a valid phone number.",
                    "يرجى إدخال رقم هاتف صحيح.")
            });
        }

        if (await PhoneIdentifierHelper.IsPhoneInUseByAnotherUserAsync(
            _userManager, _dbContext, rawPhone, cancellationToken: cancellationToken))
        {
            return Conflict(new
            {
                message = ApiLocalizer.Pick(
                    HttpContext,
                    "An account with this phone number already exists. Please sign in instead.",
                    "يوجد حساب مسجل برقم الهاتف هذا بالفعل. يرجى تسجيل الدخول بدلاً من ذلك.")
            });
        }

        await EnsureClientRoleExistsAsync();

        // Security: Prevent email pre-hijacking of existing guest Client records!
        // If a Client record already exists for this email (e.g. from a guest project request),
        // let the user enter the portal immediately, but DO NOT link/expose that history until
        // the user confirms email ownership via OTP.
        var existingGuestClient = await _dbContext.Clients
            .AsNoTracking()
            .FirstOrDefaultAsync(c => c.Email == email, cancellationToken);

        Client? client = null;
        bool createdNewClient = false;
        if (existingGuestClient == null)
        {
            (client, createdNewClient) = await FindOrCreateClientAsync(
                fullName: request.FullName,
                email: email,
                phone: rawPhone,
                companyName: request.CompanyName,
                allowPhoneMatch: false,
                overwriteExistingDetails: false,
                cancellationToken: cancellationToken);
        }

        var user = new ApplicationUser
        {
            Id = Guid.NewGuid(),
            UserName = email,
            Email = email,
            PhoneNumber = rawPhone,
            FullName = request.FullName.Trim(),
            ClientId = client?.Id,
            EmailConfirmed = false,
            IsActive = true,
            CreatedAtUtc = DateTime.UtcNow,
            LastLoginAtUtc = DateTime.UtcNow,
            MustChangePassword = false
        };

        var createResult = await _userManager.CreateAsync(user, request.Password);
        if (!createResult.Succeeded)
        {
            if (createdNewClient && client != null)
            {
                _dbContext.Clients.Remove(client);
                await _dbContext.SaveChangesAsync(cancellationToken);
            }
            return BadRequest(new { message = string.Join(" ", createResult.Errors.Select(e => e.Description)) });
        }

        var roleResult = await _userManager.AddToRoleAsync(user, ClientRoleName);
        if (!roleResult.Succeeded)
        {
            await _userManager.DeleteAsync(user);
            if (createdNewClient && client != null)
            {
                _dbContext.Clients.Remove(client);
                await _dbContext.SaveChangesAsync(cancellationToken);
            }
            return StatusCode(StatusCodes.Status500InternalServerError, new
            {
                message = ApiLocalizer.Pick(HttpContext, "Could not finalize account creation. Please try again.", "حصلت مشكلة وإحنا بنكمل إنشاء الحساب. جرب تاني.")
            });
        }

        var response = await BuildClientAuthResponseAsync(
            user,
            client,
            hasPassword: true,
            hasPendingHistoryLink: existingGuestClient != null,
            cancellationToken);
        _logger.LogInformation("Registered new Client portal user {UserId} (LinkedClient: {ClientId}, PendingVerification: {Pending}).",
            user.Id, client?.Id, existingGuestClient != null);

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

        var identifier = request.ResolveIdentifier();
        if (string.IsNullOrWhiteSpace(identifier))
        {
            return BadRequest(new
            {
                message = ApiLocalizer.Pick(
                    HttpContext,
                    "Email address or phone number is required.",
                    "يرجى إدخال البريد الإلكتروني أو رقم الهاتف.")
            });
        }

        var genericError = ApiLocalizer.Pick(
            HttpContext,
            "Invalid email, phone number, or password.",
            "البريد الإلكتروني أو رقم الهاتف أو كلمة المرور غير صحيحة.");

        var user = await PhoneIdentifierHelper.FindUserByIdentifierAsync(
            _userManager, _dbContext, identifier, cancellationToken);
        if (user == null || !user.IsActive)
        {
            return Unauthorized(new { message = genericError });
        }

        if (await _userManager.IsLockedOutAsync(user))
        {
            return Unauthorized(new { message = genericError });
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

        var (client, hasPendingHistoryLink) = await ResolveOrCreateClientForLoginAsync(user, cancellationToken);
        await _userManager.UpdateAsync(user);

        var hasPassword = await _userManager.HasPasswordAsync(user);
        var response = await BuildClientAuthResponseAsync(user, client, hasPassword, hasPendingHistoryLink, cancellationToken);

        return Ok(response);
    }

    /// <summary>
    /// Formal client logout endpoint that removes registered Web Push subscriptions for the user
    /// so signed-out devices stop receiving private portal notifications.
    /// </summary>
    [HttpPost("logout")]
    [Authorize(Policy = "ClientPolicy")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> Logout(CancellationToken cancellationToken)
    {
        var userIdStr = User.FindFirstValue(ClaimTypes.NameIdentifier)
            ?? User.FindFirstValue(JwtRegisteredClaimNames.Sub);
        if (Guid.TryParse(userIdStr, out var userId))
        {
            await _dbContext.PushSubscriptions
                .Where(s => s.UserId == userId)
                .ExecuteDeleteAsync(cancellationToken);
        }

        return NoContent();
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

        var identifier = request.ResolveIdentifier();
        if (string.IsNullOrWhiteSpace(identifier))
        {
            return BadRequest(new
            {
                message = ApiLocalizer.Pick(
                    HttpContext,
                    "Email address or phone number is required.",
                    "يرجى إدخال البريد الإلكتروني أو رقم الهاتف.")
            });
        }

        var genericError = ApiLocalizer.Pick(
            HttpContext,
            "Invalid email, phone number, or password.",
            "البريد الإلكتروني أو رقم الهاتف أو كلمة المرور غير صحيحة.");

        var user = await PhoneIdentifierHelper.FindUserByIdentifierAsync(
            _userManager, _dbContext, identifier, cancellationToken);
        if (user == null || !user.IsActive)
        {
            return Unauthorized(new { message = genericError });
        }

        if (await _userManager.IsLockedOutAsync(user))
        {
            return Unauthorized(new { message = genericError });
        }

        if (!await _userManager.CheckPasswordAsync(user, request.Password))
        {
            await _userManager.AccessFailedAsync(user);
            return Unauthorized(new { message = genericError });
        }

        var isFounderRole = await _userManager.IsInRoleAsync(user, FounderProvisioningService.FounderRoleName);
        var isClientRole = !isFounderRole && await _userManager.IsInRoleAsync(user, ClientRoleName);

        if (!isFounderRole && !isClientRole)
        {
            return Unauthorized(new { message = genericError });
        }

        await _userManager.ResetAccessFailedCountAsync(user);

        if (isFounderRole)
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
                        PhoneNumber = user.PhoneNumber,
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

        if (isClientRole)
        {
            user.LastLoginAtUtc = DateTime.UtcNow;
            var (client, hasPendingHistoryLink) = await ResolveOrCreateClientForLoginAsync(user, cancellationToken);
            await _userManager.UpdateAsync(user);

            var hasPassword = await _userManager.HasPasswordAsync(user);
            var clientAuth = await BuildClientAuthResponseAsync(user, client, hasPassword, hasPendingHistoryLink, cancellationToken);

            return Ok(new UnifiedLoginResponse
            {
                AccountType = "Client",
                ClientAuth = clientAuth
            });
        }

        return Unauthorized(new { message = genericError });
    }

    /// <summary>
    /// Initiates Google OAuth 2.0 Authorization Code flow with PKCE (S256), state, and nonce.
    /// </summary>
    [HttpGet("google/start")]
    [AllowAnonymous]
    [EnableRateLimiting("auth-login")]
    public async Task<IActionResult> GoogleStart(
        [FromQuery] string? returnUrl,
        CancellationToken cancellationToken)
    {
        if (!_googleOAuthService.IsConfigured)
        {
            return BadRequest(new
            {
                message = ApiLocalizer.Pick(
                    HttpContext,
                    "Google Sign-In is not configured on this server.",
                    "تسجيل الدخول بحساب Google غير مُعدّ على السيرفر حالياً.")
            });
        }

        var lang = ApiLocalizer.IsArabic(HttpContext) ? "ar" : "en";
        var start = await _googleOAuthService.StartAuthorizationAsync(returnUrl, lang, cancellationToken);

        Response.Cookies.Append(OAuthStateCookieName, start.StateCookieValue, new CookieOptions
        {
            HttpOnly = true,
            IsEssential = true,
            SameSite = SameSiteMode.Lax,
            Secure = Request.IsHttps,
            Expires = start.ExpiresAtUtc,
            Path = "/api/client-auth/google"
        });

        return Redirect(start.AuthorizationUrl);
    }

    /// <summary>
    /// Handles Google's OAuth callback, validates state/nonce/PKCE/signature, and redirects back to the frontend
    /// with a single-use short-lived exchange code inside the URL fragment (#exchange=...).
    /// </summary>
    [HttpGet("google/callback")]
    [AllowAnonymous]
    public async Task<IActionResult> GoogleCallback(
        [FromQuery] string? code,
        [FromQuery] string? state,
        [FromQuery] string? error,
        CancellationToken cancellationToken)
    {
        Request.Cookies.TryGetValue(OAuthStateCookieName, out var stateCookie);

        Response.Cookies.Delete(OAuthStateCookieName, new CookieOptions
        {
            HttpOnly = true,
            SameSite = SameSiteMode.Lax,
            Secure = Request.IsHttps,
            Path = "/api/client-auth/google"
        });

        var lang = ApiLocalizer.IsArabic(HttpContext) ? "ar" : "en";
        var result = await _googleOAuthService.HandleCallbackAsync(
            code: code,
            state: state,
            stateCookieValue: stateCookie,
            providerError: error,
            fallbackLanguage: lang,
            cancellationToken: cancellationToken);

        return Redirect(result.RedirectUrl);
    }

    /// <summary>
    /// Exchanges a short-lived single-use OAuth exchange code for the client JWT session.
    /// </summary>
    [HttpPost("google/exchange")]
    [AllowAnonymous]
    [EnableRateLimiting("auth-login")]
    [ProducesResponseType(typeof(GoogleExchangeResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> GoogleExchange(
        [FromBody] GoogleExchangeRequestDto request,
        CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        var response = await _googleOAuthService.ExchangeCodeAsync(request.ExchangeCode, cancellationToken);
        if (response == null)
        {
            return Unauthorized(new
            {
                message = ApiLocalizer.Pick(
                    HttpContext,
                    "Invalid or expired Google sign-in session. Please try again.",
                    "جلسة تسجيل الدخول بحساب Google غير صالحة أو منتهية. يرجى المحاولة مرة أخرى.")
            });
        }

        return Ok(response);
    }

    /// <summary>
    /// Requests a 6-digit password reset OTP. Always returns the same generic response regardless of whether the email exists.
    /// </summary>
    [HttpPost("password-reset/request")]
    [AllowAnonymous]
    [EnableRateLimiting("otp-request")]
    [ProducesResponseType(typeof(PasswordResetGenericResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> RequestPasswordResetOtp(
        [FromBody] PasswordResetRequestDto request,
        CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        var lang = ApiLocalizer.IsArabic(HttpContext) ? "ar" : "en";
        var ip = HttpContext.Connection.RemoteIpAddress?.ToString();
        await _passwordResetOtpService.RequestOtpAsync(request.Email, ip, lang, cancellationToken);

        return Ok(new PasswordResetGenericResponseDto
        {
            Accepted = true,
            ResendCooldownSeconds = _passwordResetOtpService.ResendCooldownSeconds,
            Message = ApiLocalizer.Pick(
                HttpContext,
                "If an account matches that email, a 6-digit verification code has been sent.",
                "إذا كان هذا البريد مسجلاً لدينا، فقد تم إرسال رمز تحقق مكون من 6 أرقام إليه.")
        });
    }

    /// <summary>
    /// Resends a password reset OTP respecting the 60-second cooldown and hourly email cap.
    /// </summary>
    [HttpPost("password-reset/resend")]
    [AllowAnonymous]
    [EnableRateLimiting("otp-request")]
    [ProducesResponseType(typeof(PasswordResetGenericResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> ResendPasswordResetOtp(
        [FromBody] PasswordResetRequestDto request,
        CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        var lang = ApiLocalizer.IsArabic(HttpContext) ? "ar" : "en";
        var ip = HttpContext.Connection.RemoteIpAddress?.ToString();
        await _passwordResetOtpService.ResendOtpAsync(request.Email, ip, lang, cancellationToken);

        return Ok(new PasswordResetGenericResponseDto
        {
            Accepted = true,
            ResendCooldownSeconds = _passwordResetOtpService.ResendCooldownSeconds,
            Message = ApiLocalizer.Pick(
                HttpContext,
                "If eligible, a new 6-digit verification code has been sent.",
                "إذا كان الحساب مؤهلاً، فقد تم إرسال رمز تحقق جديد مكون من 6 أرقام.")
        });
    }

    /// <summary>
    /// Verifies a 6-digit OTP and returns a short-lived single-use reset token.
    /// </summary>
    [HttpPost("password-reset/verify")]
    [AllowAnonymous]
    [EnableRateLimiting("otp-verify")]
    [ProducesResponseType(typeof(PasswordResetVerifyResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> VerifyPasswordResetOtp(
        [FromBody] PasswordResetVerifyDto request,
        CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        var result = await _passwordResetOtpService.VerifyOtpAsync(request.Email, request.Otp, cancellationToken);
        if (!result.Succeeded || string.IsNullOrWhiteSpace(result.ResetToken) || !result.ExpiresAtUtc.HasValue)
        {
            var message = result.ErrorCode switch
            {
                "otp_expired" => ApiLocalizer.Pick(
                    HttpContext,
                    "This verification code has expired. Please request a new code.",
                    "انتهت صلاحية رمز التحقق. يرجى طلب رمز جديد."),
                "otp_max_attempts" => ApiLocalizer.Pick(
                    HttpContext,
                    "Maximum verification attempts exceeded. Please request a new code.",
                    "تم تجاوز الحد الأقصى للمحاولات. يرجى طلب رمز جديد."),
                _ => ApiLocalizer.Pick(
                    HttpContext,
                    "Invalid verification code. Please check the code and try again.",
                    "رمز التحقق غير صحيح. يرجى التأكد والمحاولة مرة أخرى.")
            };

            return BadRequest(new { message, errorCode = result.ErrorCode ?? "invalid_otp" });
        }

        return Ok(new PasswordResetVerifyResponseDto
        {
            ResetToken = result.ResetToken,
            ExpiresAtUtc = result.ExpiresAtUtc.Value,
            Message = ApiLocalizer.Pick(
                HttpContext,
                "Code verified. Please enter your new password.",
                "تم التحقق من الرمز بنجاح. يرجى إدخال كلمة المرور الجديدة.")
        });
    }

    /// <summary>
    /// Resets the password using the single-use reset token, revokes all old sessions, and sends a security alert email.
    /// </summary>
    [HttpPost("password-reset/confirm")]
    [AllowAnonymous]
    [EnableRateLimiting("otp-verify")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> ConfirmPasswordReset(
        [FromBody] PasswordResetConfirmDto request,
        CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        var lang = ApiLocalizer.IsArabic(HttpContext) ? "ar" : "en";
        var result = await _passwordResetOtpService.ConfirmResetAsync(
            email: request.Email,
            resetToken: request.ResetToken,
            newPassword: request.NewPassword,
            language: lang,
            cancellationToken: cancellationToken);

        if (!result.Succeeded)
        {
            var message = result.ErrorCode == "weak_password"
                ? (result.ErrorMessage ?? ApiLocalizer.Pick(HttpContext, "Password must be at least 6 characters and include a letter.", "كلمة المرور يجب أن تكون 6 أحرف على الأقل وتحتوي على حرف واحد على الأقل."))
                : ApiLocalizer.Pick(HttpContext, "Invalid or expired reset session. Please request a new code.", "جلسة إعادة التعيين غير صالحة أو منتهية. يرجى طلب رمز جديد.");

            return BadRequest(new { message, errorCode = result.ErrorCode ?? "invalid_reset_token" });
        }

        return Ok(new
        {
            message = ApiLocalizer.Pick(
                HttpContext,
                "Your password has been updated and all previous sessions have been signed out. You can now sign in.",
                "تم تحديث كلمة المرور بنجاح وتسجيل الخروج من جميع الجلسات القديمة. يمكنك تسجيل الدخول الآن.")
        });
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
        await _passwordResetOtpService.InvalidatePendingOtpsForUserAsync(user.Id, cancellationToken);

        // Mint refreshed JWT with updated security stamp so the client session stays valid
        var (client, hasPendingHistoryLink) = await ResolveOrCreateClientForLoginAsync(user, cancellationToken);
        await _userManager.UpdateAsync(user);
        var (token, expiresAtUtc) = _jwtTokenService.GenerateToken(
            user.Id,
            user.Email!,
            client?.FullName ?? user.FullName,
            ClientRoleName,
            mustChangePassword: false,
            securityStamp: user.SecurityStamp);

        return Ok(new
        {
            message = ApiLocalizer.Pick(HttpContext, "Password updated successfully.", "تم تحديث كلمة المرور بنجاح."),
            hasPassword = true,
            hasPendingHistoryLink,
            accessToken = token,
            tokenType = "Bearer",
            expiresAtUtc
        });
    }

    /// <summary>
    /// Sends a 6-digit OTP to verify the authenticated client's email and unlock any past guest requests.
    /// </summary>
    [HttpPost("verify-email/request")]
    [Authorize(Policy = "ClientPolicy")]
    [EnableRateLimiting("otp-request")]
    [ProducesResponseType(typeof(PasswordResetGenericResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> RequestEmailVerification(CancellationToken cancellationToken)
    {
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

        if (user.EmailConfirmed)
        {
            return Ok(new PasswordResetGenericResponseDto
            {
                Accepted = true,
                ResendCooldownSeconds = 0,
                Message = ApiLocalizer.Pick(HttpContext, "Your email is already verified.", "إيميلك متأكد بالفعل.")
            });
        }

        var lang = ApiLocalizer.IsArabic(HttpContext) ? "ar" : "en";
        var ip = HttpContext.Connection.RemoteIpAddress?.ToString();
        await _passwordResetOtpService.RequestEmailVerificationOtpAsync(user.Id, user.Email ?? string.Empty, ip, lang, cancellationToken);

        return Ok(new PasswordResetGenericResponseDto
        {
            Accepted = true,
            ResendCooldownSeconds = _passwordResetOtpService.ResendCooldownSeconds,
            Message = ApiLocalizer.Pick(
                HttpContext,
                "A 6-digit verification code has been sent to your email address.",
                "بعتنالك كود تأكيد من 6 أرقام على إيميلك.")
        });
    }

    /// <summary>
    /// Confirms the 6-digit OTP, marks email confirmed, links any existing guest client record, and unlocks past requests.
    /// </summary>
    [HttpPost("verify-email/confirm")]
    [Authorize(Policy = "ClientPolicy")]
    [EnableRateLimiting("otp-verify")]
    [ProducesResponseType(typeof(ClientAuthResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> ConfirmEmailVerification(
        [FromBody] ConfirmEmailVerificationDto request,
        CancellationToken cancellationToken)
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

        var result = await _passwordResetOtpService.ConfirmEmailVerificationOtpAsync(
            user.Id, user.Email ?? string.Empty, request.Otp, cancellationToken);

        if (!result.Succeeded)
        {
            var msg = result.ErrorCode switch
            {
                "otp_expired" => ApiLocalizer.Pick(HttpContext, "This code has expired. Please request a new one.", "الكود انتهت صلاحيته، اطلب كود جديد."),
                "otp_max_attempts" => ApiLocalizer.Pick(HttpContext, "Too many attempts. Please request a new code.", "حاولت كتير، اطلب كود جديد."),
                _ => ApiLocalizer.Pick(HttpContext, "Invalid verification code.", "الكود مش صحيح، تأكد وجرب تاني.")
            };
            return BadRequest(new { message = msg, errorCode = result.ErrorCode ?? "invalid_otp" });
        }

        user.EmailConfirmed = true;
        var client = await EnsureLinkedClientForUserAsync(user, cancellationToken);
        await _userManager.UpdateAsync(user);

        var hasPassword = await _userManager.HasPasswordAsync(user);
        var response = await BuildClientAuthResponseAsync(user, client, hasPassword, hasPendingHistoryLink: false, cancellationToken);
        return Ok(response);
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
            await ProjectRequestService.RepairEmailLinkedRequestsAsync(_dbContext, client.Id, normalizedEmail, cancellationToken);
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
        await ProjectRequestService.RepairEmailLinkedRequestsAsync(_dbContext, client.Id, normalizedEmail, cancellationToken);
        return (client, false);
    }

    private async Task<(Client? Client, bool HasPendingHistoryLink)> ResolveOrCreateClientForLoginAsync(
        ApplicationUser user,
        CancellationToken cancellationToken)
    {
        if (user.ClientId.HasValue)
        {
            var existing = await _dbContext.Clients.FirstOrDefaultAsync(c => c.Id == user.ClientId.Value, cancellationToken);
            if (existing != null)
            {
                if (user.EmailConfirmed)
                {
                    await ProjectRequestService.RepairEmailLinkedRequestsAsync(_dbContext, existing.Id, existing.Email, cancellationToken);
                }
                return (existing, false);
            }
        }

        var normalizedEmail = NormalizeEmail(user.Email);
        if (!user.EmailConfirmed)
        {
            var existingGuest = await _dbContext.Clients
                .AsNoTracking()
                .FirstOrDefaultAsync(c => c.Email == normalizedEmail, cancellationToken);
            if (existingGuest != null)
            {
                return (null, true);
            }
        }

        var linked = await EnsureLinkedClientForUserAsync(user, cancellationToken);
        return (linked, false);
    }

    private async Task<Client> EnsureLinkedClientForUserAsync(ApplicationUser user, CancellationToken cancellationToken)
    {
        if (user.ClientId.HasValue)
        {
            var existing = await _dbContext.Clients.FirstOrDefaultAsync(c => c.Id == user.ClientId.Value, cancellationToken);
            if (existing != null)
            {
                await ProjectRequestService.RepairEmailLinkedRequestsAsync(_dbContext, existing.Id, existing.Email, cancellationToken);
                return existing;
            }
        }

        var (client, _) = await FindOrCreateClientAsync(
            user.FullName,
            user.Email ?? string.Empty,
            user.PhoneNumber ?? string.Empty,
            null,
            allowPhoneMatch: false,
            overwriteExistingDetails: false,
            cancellationToken: cancellationToken);

        user.ClientId = client.Id;
        return client;
    }

    private async Task<ClientAuthResponse> BuildClientAuthResponseAsync(
        ApplicationUser user,
        Client? client,
        bool hasPassword,
        bool hasPendingHistoryLink,
        CancellationToken cancellationToken)
    {
        var displayName = client?.FullName ?? user.FullName;
        var (token, expiresAtUtc) = _jwtTokenService.GenerateToken(
            user.Id,
            user.Email!,
            displayName,
            ClientRoleName,
            mustChangePassword: false,
            securityStamp: user.SecurityStamp);

        var unreadCount = client == null
            ? 0
            : await _dbContext.ClientMessages
                .CountAsync(m => m.ClientId == client.Id && m.SenderRole == "Admin" && !m.IsReadByClient, cancellationToken);

        return new ClientAuthResponse
        {
            AccessToken = token,
            TokenType = "Bearer",
            ExpiresAtUtc = expiresAtUtc,
            Profile = new ClientProfileDto
            {
                ClientId = client?.Id ?? Guid.Empty,
                UserId = user.Id,
                FullName = displayName,
                Email = client?.Email ?? (user.Email ?? string.Empty),
                Phone = client?.Phone ?? (user.PhoneNumber ?? string.Empty),
                CompanyName = client?.CompanyName,
                AvatarUrl = client?.AvatarUrl,
                HasPassword = hasPassword,
                EmailConfirmed = user.EmailConfirmed,
                HasPendingHistoryLink = hasPendingHistoryLink,
                UnreadMessagesCount = unreadCount,
                CreatedAtUtc = client?.CreatedAtUtc ?? user.CreatedAtUtc
            }
        };
    }

    private static string NormalizeEmail(string? email)
    {
        return string.IsNullOrWhiteSpace(email) ? string.Empty : email.Trim().ToLowerInvariant();
    }
}
