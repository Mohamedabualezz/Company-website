using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using Invox.API.Localization;
using Invox.Application.Common.Interfaces;
using Invox.Application.Common.Models;
using Invox.Infrastructure.Identity;
using Invox.Infrastructure.Persistence;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace Invox.API.Controllers;

/// <summary>
/// Endpoints for founder authentication, security management, and profile operations.
/// </summary>
public class AuthController : ApiControllerBase
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly ApplicationDbContext _dbContext;
    private readonly IJwtTokenService _jwtTokenService;
    private readonly IPasswordResetOtpService _passwordResetOtpService;
    private readonly ILogger<AuthController> _logger;

    public AuthController(
        UserManager<ApplicationUser> userManager,
        ApplicationDbContext dbContext,
        IJwtTokenService jwtTokenService,
        IPasswordResetOtpService passwordResetOtpService,
        ILogger<AuthController> logger)
    {
        _userManager = userManager;
        _dbContext = dbContext;
        _jwtTokenService = jwtTokenService;
        _passwordResetOtpService = passwordResetOtpService;
        _logger = logger;
    }

    /// <summary>
    /// Authenticates a founder administrator with their email or registered phone number and password.
    /// </summary>
    /// <param name="request">Login credentials.</param>
    /// <returns>Signed JWT access token and founder profile metadata.</returns>
    [HttpPost("login")]
    [AllowAnonymous]
    [EnableRateLimiting("auth-login")]
    [ProducesResponseType(typeof(AuthResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status429TooManyRequests)]
    public async Task<IActionResult> Login([FromBody] LoginRequest request, CancellationToken cancellationToken)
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

        // Generic error message to prevent account enumeration
        var genericError = ApiLocalizer.Pick(
            HttpContext,
            "Invalid email, phone number, or password.",
            "البريد الإلكتروني أو رقم الهاتف أو كلمة المرور غير صحيحة.");

        var user = await PhoneIdentifierHelper.FindUserByIdentifierAsync(
            _userManager, _dbContext, identifier, cancellationToken);
        if (user == null || !user.IsActive)
        {
            _logger.LogWarning("Authentication failed: User account not found or is deactivated.");
            return Unauthorized(new { message = genericError });
        }

        // Enforce account lockout protection against brute-force attacks (generic response avoids account enumeration)
        if (await _userManager.IsLockedOutAsync(user))
        {
            _logger.LogWarning("Authentication failed: Account is currently locked out.");
            return Unauthorized(new { message = genericError });
        }

        // Validate password using ASP.NET Core Identity secure hasher
        var passwordValid = await _userManager.CheckPasswordAsync(user, request.Password);
        if (!passwordValid)
        {
            await _userManager.AccessFailedAsync(user);
            _logger.LogWarning("Authentication failed: Password mismatch for user.");
            return Unauthorized(new { message = genericError });
        }

        // Validate user belongs to the Founder role BEFORE resetting failed attempt counter
        var isFounder = await _userManager.IsInRoleAsync(user, FounderProvisioningService.FounderRoleName);
        if (!isFounder)
        {
            _logger.LogWarning("Authentication failed: Account does not possess Founder privileges.");
            return Unauthorized(new { message = genericError });
        }

        // Reset failed attempt count on successful Founder password verification
        await _userManager.ResetAccessFailedCountAsync(user);

        // Update last login timestamp and ensure no forced password change exists
        user.LastLoginAtUtc = DateTime.UtcNow;
        if (user.MustChangePassword)
        {
            user.MustChangePassword = false;
        }
        await _userManager.UpdateAsync(user);

        // Generate signed JWT bearer token with direct administrative privileges
        var (token, expiresAtUtc) = _jwtTokenService.GenerateToken(
            user.Id,
            user.Email!,
            user.FullName,
            FounderProvisioningService.FounderRoleName,
            mustChangePassword: false,
            securityStamp: user.SecurityStamp);

        var response = new AuthResponse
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
        };

        return Ok(response);
    }

    /// <summary>
    /// Returns the currently authenticated founder's profile information.
    /// Accessible by founders requiring initial password change and active founders alike.
    /// </summary>
    /// <returns>User metadata.</returns>
    [HttpGet("me")]
    [Authorize(Policy = "FounderPolicy")]
    [ProducesResponseType(typeof(UserInfo), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> GetCurrentUser()
    {
        var userIdStr = User.FindFirstValue(ClaimTypes.NameIdentifier) 
            ?? User.FindFirstValue(JwtRegisteredClaimNames.Sub);

        if (string.IsNullOrEmpty(userIdStr) || !Guid.TryParse(userIdStr, out var userId))
        {
            return Unauthorized();
        }

        var user = await _userManager.FindByIdAsync(userId.ToString());
        if (user == null || !user.IsActive)
        {
            return Unauthorized();
        }

        var roles = await _userManager.GetRolesAsync(user);
        var primaryRole = roles.FirstOrDefault() ?? FounderProvisioningService.FounderRoleName;

        var userInfo = new UserInfo
        {
            Id = user.Id,
            Email = user.Email ?? string.Empty,
            PhoneNumber = user.PhoneNumber,
            FullName = user.FullName,
            Role = primaryRole,
            MustChangePassword = false,
            IsActive = user.IsActive,
            LastLoginAtUtc = user.LastLoginAtUtc,
            CreatedAtUtc = user.CreatedAtUtc
        };

        return Ok(userInfo);
    }

    /// <summary>
    /// Mandatory first-login password change for founders using initial temporary credentials.
    /// Updates the password, clears the MustChangePassword flag, and mints a refreshed JWT token.
    /// </summary>
    [HttpPost("change-initial-password")]
    [Authorize(Policy = "MustChangePasswordPolicy")]
    [ProducesResponseType(typeof(AuthResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> ChangeInitialPassword([FromBody] ChangePasswordRequest request)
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
        if (user == null || !user.IsActive)
        {
            return Unauthorized();
        }

        // Change password using ASP.NET Core Identity
        var changeResult = await _userManager.ChangePasswordAsync(user, request.CurrentPassword, request.NewPassword);
        if (!changeResult.Succeeded)
        {
            if (changeResult.Errors.Any(e => string.Equals(e.Code, "PasswordMismatch", StringComparison.OrdinalIgnoreCase)))
            {
                await _userManager.AccessFailedAsync(user);
            }
            foreach (var error in changeResult.Errors)
            {
                ModelState.AddModelError(string.Empty, error.Description);
            }
            return BadRequest(ModelState);
        }

        // Mark temporary password as changed
        user.MustChangePassword = false;
        await _userManager.UpdateAsync(user);
        await _userManager.UpdateSecurityStampAsync(user);

        _logger.LogInformation("Founder {Email} successfully changed their initial temporary password.", user.Email);

        // Mint fresh token with must_change_password = false and updated security stamp
        var (token, expiresAtUtc) = _jwtTokenService.GenerateToken(
            user.Id,
            user.Email!,
            user.FullName,
            FounderProvisioningService.FounderRoleName,
            mustChangePassword: false,
            securityStamp: user.SecurityStamp);

        var response = new AuthResponse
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
        };

        return Ok(response);
    }

    /// <summary>
    /// Changes the password for the currently authenticated founder from Account Settings.
    /// </summary>
    [HttpPost("change-password")]
    [Authorize(Policy = "FounderPolicy")]
    [EnableRateLimiting("auth-login")]
    [ProducesResponseType(typeof(AuthResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> ChangePassword([FromBody] ChangePasswordRequest request)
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
        if (user == null || !user.IsActive)
        {
            return Unauthorized();
        }

        var changeResult = await _userManager.ChangePasswordAsync(user, request.CurrentPassword, request.NewPassword);
        if (!changeResult.Succeeded)
        {
            if (changeResult.Errors.Any(e => string.Equals(e.Code, "PasswordMismatch", StringComparison.OrdinalIgnoreCase)))
            {
                await _userManager.AccessFailedAsync(user);
            }
            foreach (var error in changeResult.Errors)
            {
                ModelState.AddModelError(string.Empty, error.Description);
            }
            return BadRequest(ModelState);
        }

        user.MustChangePassword = false;
        await _userManager.UpdateAsync(user);
        await _userManager.UpdateSecurityStampAsync(user);
        await _passwordResetOtpService.InvalidatePendingOtpsForUserAsync(user.Id);

        _logger.LogInformation("Founder {Email} successfully updated their password.", user.Email);

        var (token, expiresAtUtc) = _jwtTokenService.GenerateToken(
            user.Id,
            user.Email!,
            user.FullName,
            FounderProvisioningService.FounderRoleName,
            mustChangePassword: false,
            securityStamp: user.SecurityStamp);

        var response = new AuthResponse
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
        };

        return Ok(response);
    }

    /// <summary>
    /// Changes the email and username for the currently authenticated founder.
    /// Requires current password confirmation for security and prevents duplicate accounts.
    /// </summary>
    [HttpPost("change-email")]
    [Authorize(Policy = "FounderPolicy")]
    [EnableRateLimiting("auth-login")]
    [ProducesResponseType(typeof(AuthResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> ChangeEmail([FromBody] ChangeEmailRequest request)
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
        if (user == null || !user.IsActive)
        {
            return Unauthorized();
        }

        // Verify current password before modifying sensitive credentials
        var passwordValid = await _userManager.CheckPasswordAsync(user, request.CurrentPassword);
        if (!passwordValid)
        {
            await _userManager.AccessFailedAsync(user);
            return BadRequest(new
            {
                message = ApiLocalizer.Pick(
                    HttpContext,
                    "Incorrect password. Cannot change email without valid password confirmation.",
                    "كلمة المرور مش صح. مش هنقدر نغير الإيميل غير بعد تأكيد كلمة المرور.")
            });
        }

        var normalizedNewEmail = request.NewEmail.Trim().ToLowerInvariant();
        if (string.Equals(user.Email, normalizedNewEmail, StringComparison.OrdinalIgnoreCase))
        {
            return BadRequest(new
            {
                message = ApiLocalizer.Pick(
                    HttpContext,
                    "New email address must be different from current email address.",
                    "لازم الإيميل الجديد يكون مختلف عن الإيميل الحالي.")
            });
        }

        // Prevent duplicate accounts across founders
        var existingEmailOwner = await _userManager.FindByEmailAsync(normalizedNewEmail);
        if (existingEmailOwner != null && existingEmailOwner.Id != user.Id)
        {
            return BadRequest(new
            {
                message = ApiLocalizer.Pick(
                    HttpContext,
                    "The specified email address is already in use by another account.",
                    "الإيميل ده مستخدم بالفعل في حساب تاني.")
            });
        }

        // Update email and username in ASP.NET Core Identity atomically (roll back email if username update fails)
        var previousEmail = user.Email;
        var setEmailResult = await _userManager.SetEmailAsync(user, normalizedNewEmail);
        if (!setEmailResult.Succeeded)
        {
            foreach (var error in setEmailResult.Errors)
            {
                ModelState.AddModelError(string.Empty, error.Description);
            }
            return BadRequest(ModelState);
        }

        var setUserNameResult = await _userManager.SetUserNameAsync(user, normalizedNewEmail);
        if (!setUserNameResult.Succeeded)
        {
            if (!string.IsNullOrEmpty(previousEmail))
            {
                await _userManager.SetEmailAsync(user, previousEmail);
            }
            foreach (var error in setUserNameResult.Errors)
            {
                ModelState.AddModelError(string.Empty, error.Description);
            }
            return BadRequest(ModelState);
        }

        user.EmailConfirmed = false;
        await _userManager.UpdateAsync(user);
        await _userManager.UpdateSecurityStampAsync(user);
        await _passwordResetOtpService.InvalidatePendingOtpsForUserAsync(user.Id);

        _logger.LogInformation("Founder {Id} successfully updated email to {NewEmail}.", user.Id, normalizedNewEmail);

        // Mint refreshed token with updated email and security stamp
        var (token, expiresAtUtc) = _jwtTokenService.GenerateToken(
            user.Id,
            user.Email!,
            user.FullName,
            FounderProvisioningService.FounderRoleName,
            mustChangePassword: false,
            securityStamp: user.SecurityStamp);

        var response = new AuthResponse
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
        };

        return Ok(response);
    }

    /// <summary>
    /// Updates the profile full name and optional phone number for the currently authenticated founder.
    /// </summary>
    [HttpPut("profile")]
    [Authorize(Policy = "FounderPolicy")]
    [ProducesResponseType(typeof(UserInfo), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> UpdateProfile([FromBody] UpdateProfileRequest request, CancellationToken cancellationToken)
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
        if (user == null || !user.IsActive)
        {
            return Unauthorized();
        }

        if (request.PhoneNumber != null)
        {
            var trimmedPhone = request.PhoneNumber.Trim();
            if (trimmedPhone.Length == 0)
            {
                user.PhoneNumber = null;
            }
            else
            {
                if (!PhoneIdentifierHelper.IsValidPhoneInput(trimmedPhone))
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
                    _userManager, _dbContext, trimmedPhone, excludeUserId: user.Id, excludeClientId: user.ClientId, cancellationToken))
                {
                    return Conflict(new
                    {
                        message = ApiLocalizer.Pick(
                            HttpContext,
                            "This phone number is already associated with another account.",
                            "رقم الهاتف هذا مرتبط بحساب آخر بالفعل.")
                    });
                }

                user.PhoneNumber = trimmedPhone;
            }
        }

        user.FullName = request.FullName.Trim();
        var updateResult = await _userManager.UpdateAsync(user);
        if (!updateResult.Succeeded)
        {
            foreach (var error in updateResult.Errors)
            {
                ModelState.AddModelError(string.Empty, error.Description);
            }
            return BadRequest(ModelState);
        }

        _logger.LogInformation("Founder {Email} updated profile (name={FullName}).", user.Email, user.FullName);

        var userInfo = new UserInfo
        {
            Id = user.Id,
            Email = user.Email ?? string.Empty,
            PhoneNumber = user.PhoneNumber,
            FullName = user.FullName,
            Role = FounderProvisioningService.FounderRoleName,
            MustChangePassword = user.MustChangePassword,
            IsActive = user.IsActive,
            LastLoginAtUtc = user.LastLoginAtUtc,
            CreatedAtUtc = user.CreatedAtUtc
        };

        return Ok(userInfo);
    }
}
