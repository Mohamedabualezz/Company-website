using Invox.API.Localization;
using Invox.Application.Common.Interfaces;
using Invox.Application.Common.Models;
using Invox.Domain.Entities;
using Invox.Infrastructure.Hubs;
using Invox.Infrastructure.Identity;
using Invox.Infrastructure.Persistence;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;

namespace Invox.API.Controllers;

/// <summary>
/// Founder administrative endpoints for managing dashboard login accounts (admins/founders) with full permissions.
/// </summary>
[Route("api/admin/accounts")]
[Authorize(Policy = "FounderPolicy")]
public class AdminAccountsController : ApiControllerBase
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly RoleManager<IdentityRole<Guid>> _roleManager;
    private readonly ApplicationDbContext _dbContext;
    private readonly IHubContext<DashboardHub, IDashboardClient> _dashboardHub;
    private readonly IConfiguration _configuration;
    private readonly ILogger<AdminAccountsController> _logger;

    public AdminAccountsController(
        UserManager<ApplicationUser> userManager,
        RoleManager<IdentityRole<Guid>> roleManager,
        ApplicationDbContext dbContext,
        IHubContext<DashboardHub, IDashboardClient> dashboardHub,
        IConfiguration configuration,
        ILogger<AdminAccountsController> logger)
    {
        _userManager = userManager;
        _roleManager = roleManager;
        _dbContext = dbContext;
        _dashboardHub = dashboardHub;
        _configuration = configuration;
        _logger = logger;
    }

    /// <summary>
    /// Lists all founder/admin accounts with dashboard access.
    /// </summary>
    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyList<AdminAccountDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> ListAccounts()
    {
        var primaryEmails = GetPrimaryFounderEmails();
        var founders = await _userManager.GetUsersInRoleAsync(FounderProvisioningService.FounderRoleName);

        var accounts = founders
            .Select(user => MapToDto(user, primaryEmails))
            .OrderByDescending(a => a.IsPrimary)
            .ThenBy(a => a.CreatedAtUtc)
            .ToList();

        return Ok(accounts);
    }

    /// <summary>
    /// Creates a new admin/founder account with full dashboard permissions.
    /// </summary>
    [HttpPost]
    [ProducesResponseType(typeof(AdminAccountDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> CreateAccount([FromBody] CreateAdminAccountRequest request)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        var normalizedEmail = NormalizeEmail(request.Email);
        var fullName = request.FullName.Trim();

        if (string.IsNullOrWhiteSpace(normalizedEmail))
        {
            return BadRequest(new
            {
                message = ApiLocalizer.Pick(HttpContext, "A valid email address is required.", "يرجى إدخال بريد إلكتروني صحيح.")
            });
        }

        var existingUser = await _userManager.FindByEmailAsync(normalizedEmail);
        if (existingUser != null)
        {
            return BadRequest(new
            {
                message = ApiLocalizer.Pick(
                    HttpContext,
                    "An account with this email address already exists.",
                    "يوجد حساب مسجل بهذا البريد الإلكتروني بالفعل.")
            });
        }

        string? normalizedPhone = null;
        if (!string.IsNullOrWhiteSpace(request.PhoneNumber))
        {
            var trimmedPhone = request.PhoneNumber.Trim();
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
                _userManager, _dbContext, trimmedPhone))
            {
                return BadRequest(new
                {
                    message = ApiLocalizer.Pick(
                        HttpContext,
                        "This phone number is already associated with another account.",
                        "رقم الهاتف هذا مرتبط بحساب آخر بالفعل.")
                });
            }

            normalizedPhone = trimmedPhone;
        }

        if (!await _roleManager.RoleExistsAsync(FounderProvisioningService.FounderRoleName))
        {
            var roleCreateResult = await _roleManager.CreateAsync(new IdentityRole<Guid>(FounderProvisioningService.FounderRoleName));
            if (!roleCreateResult.Succeeded)
            {
                var roleErrors = string.Join("; ", roleCreateResult.Errors.Select(e => e.Description));
                _logger.LogError("Failed to ensure Founder role exists: {Errors}", roleErrors);
                return StatusCode(StatusCodes.Status500InternalServerError, new
                {
                    message = ApiLocalizer.Pick(HttpContext, "Could not prepare admin role.", "تعذر تجهيز صلاحية الأدمن.")
                });
            }
        }

        var newUser = new ApplicationUser
        {
            Id = Guid.NewGuid(),
            UserName = normalizedEmail,
            Email = normalizedEmail,
            PhoneNumber = normalizedPhone,
            FullName = fullName,
            EmailConfirmed = true,
            IsActive = true,
            MustChangePassword = false,
            CreatedAtUtc = DateTime.UtcNow
        };

        var createResult = await _userManager.CreateAsync(newUser, request.Password);
        if (!createResult.Succeeded)
        {
            var errorMessage = FormatIdentityErrors(createResult.Errors);
            return BadRequest(new { message = errorMessage });
        }

        var addRoleResult = await _userManager.AddToRoleAsync(newUser, FounderProvisioningService.FounderRoleName);
        if (!addRoleResult.Succeeded)
        {
            await _userManager.DeleteAsync(newUser);
            var errorMessage = FormatIdentityErrors(addRoleResult.Errors);
            return BadRequest(new { message = errorMessage });
        }

        var actorId = GetCurrentFounderId();
        _logger.LogInformation("Founder {ActorId} created a new admin/founder account {NewUserId} ({Email}).", actorId, newUser.Id, newUser.Email);

        var dto = MapToDto(newUser, GetPrimaryFounderEmails());
        return StatusCode(StatusCodes.Status201Created, dto);
    }

    /// <summary>
    /// Enables or disables a non-primary admin/founder account. Disabling immediately revokes active tokens.
    /// </summary>
    [HttpPatch("{id:guid}/toggle-active")]
    [ProducesResponseType(typeof(AdminAccountDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> ToggleActive(Guid id)
    {
        var currentFounderId = GetCurrentFounderId();
        if (currentFounderId == id)
        {
            return BadRequest(new
            {
                message = ApiLocalizer.Pick(
                    HttpContext,
                    "You cannot deactivate your own account.",
                    "لا يمكنك تعطيل حسابك الحالي.")
            });
        }

        var user = await _userManager.FindByIdAsync(id.ToString());
        if (user == null || !await _userManager.IsInRoleAsync(user, FounderProvisioningService.FounderRoleName))
        {
            return NotFound(new
            {
                message = ApiLocalizer.Pick(HttpContext, "Admin account not found.", "حساب الأدمن غير موجود.")
            });
        }

        var primaryEmails = GetPrimaryFounderEmails();
        if (!string.IsNullOrEmpty(user.Email) && primaryEmails.Contains(NormalizeEmail(user.Email)))
        {
            return BadRequest(new
            {
                message = ApiLocalizer.Pick(
                    HttpContext,
                    "Primary founder accounts configured in the environment cannot be deactivated here.",
                    "لا يمكن تعطيل حسابات المؤسسين الأساسية من هنا.")
            });
        }

        user.IsActive = !user.IsActive;
        var updateResult = await _userManager.UpdateAsync(user);
        if (!updateResult.Succeeded)
        {
            return BadRequest(new { message = FormatIdentityErrors(updateResult.Errors) });
        }

        if (!user.IsActive)
        {
            await _userManager.UpdateSecurityStampAsync(user);
            await DashboardHub.RevokeUserConnectionsAsync(_dashboardHub, user.Id, "account_deactivated");
        }
        else
        {
            if (user.LockoutEnd != null && user.LockoutEnd > DateTimeOffset.UtcNow)
            {
                await _userManager.SetLockoutEndDateAsync(user, null);
            }
            if (user.AccessFailedCount > 0)
            {
                await _userManager.ResetAccessFailedCountAsync(user);
            }
        }

        _logger.LogInformation("Founder {ActorId} set IsActive={IsActive} for admin account {TargetId} ({Email}).",
            currentFounderId, user.IsActive, user.Id, user.Email);

        _dbContext.AuditLogs.Add(new AuditLog(
            actorUserId: currentFounderId?.ToString() ?? "unknown",
            actorEmail: User.FindFirst(System.Security.Claims.ClaimTypes.Email)?.Value ?? "unknown",
            action: user.IsActive ? "AdminAccountActivated" : "AdminAccountDeactivated",
            entityType: "ApplicationUser",
            entityId: user.Id.ToString(),
            summary: $"Email={user.Email}"));
        await _dbContext.SaveChangesAsync();

        return Ok(MapToDto(user, primaryEmails));
    }

    /// <summary>
    /// Permanently deletes a non-primary admin/founder account.
    /// </summary>
    [HttpDelete("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> DeleteAccount(Guid id, CancellationToken cancellationToken)
    {
        var currentFounderId = GetCurrentFounderId();
        if (currentFounderId == id)
        {
            return BadRequest(new
            {
                message = ApiLocalizer.Pick(
                    HttpContext,
                    "You cannot delete your own account.",
                    "لا يمكنك حذف حسابك الحالي.")
            });
        }

        var user = await _userManager.FindByIdAsync(id.ToString());
        if (user == null || !await _userManager.IsInRoleAsync(user, FounderProvisioningService.FounderRoleName))
        {
            return NotFound(new
            {
                message = ApiLocalizer.Pick(HttpContext, "Admin account not found.", "حساب الأدمن غير موجود.")
            });
        }

        var primaryEmails = GetPrimaryFounderEmails();
        if (!string.IsNullOrEmpty(user.Email) && primaryEmails.Contains(NormalizeEmail(user.Email)))
        {
            return BadRequest(new
            {
                message = ApiLocalizer.Pick(
                    HttpContext,
                    "Primary founder accounts configured in the environment cannot be deleted here.",
                    "لا يمكن حذف حسابات المؤسسين الأساسية من هنا.")
            });
        }

        // Remove notification read history rows first because NotificationReads uses DeleteBehavior.Restrict
        var readRows = await _dbContext.NotificationReads
            .Where(nr => nr.FounderUserId == user.Id)
            .ToListAsync(cancellationToken);

        if (readRows.Count > 0)
        {
            _dbContext.NotificationReads.RemoveRange(readRows);
            await _dbContext.SaveChangesAsync(cancellationToken);
        }

        var deleteResult = await _userManager.DeleteAsync(user);
        if (!deleteResult.Succeeded)
        {
            return BadRequest(new { message = FormatIdentityErrors(deleteResult.Errors) });
        }

        await DashboardHub.RevokeUserConnectionsAsync(_dashboardHub, user.Id, "account_deleted");

        _logger.LogInformation("Founder {ActorId} deleted admin account {TargetId} ({Email}).",
            currentFounderId, user.Id, user.Email);

        _dbContext.AuditLogs.Add(new AuditLog(
            actorUserId: currentFounderId?.ToString() ?? "unknown",
            actorEmail: User.FindFirst(System.Security.Claims.ClaimTypes.Email)?.Value ?? "unknown",
            action: "AdminAccountDeleted",
            entityType: "ApplicationUser",
            entityId: user.Id.ToString(),
            summary: $"Email={user.Email}"));
        await _dbContext.SaveChangesAsync(cancellationToken);

        return NoContent();
    }

    private HashSet<string> GetPrimaryFounderEmails()
    {
        var emails = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

        for (int i = 1; i <= 2; i++)
        {
            var raw = _configuration[$"INVOX_FOUNDER_{i}_EMAIL"];
            if (string.IsNullOrWhiteSpace(raw))
            {
                raw = _configuration[$"Founders:Founder{i}:Email"];
            }

            var normalized = NormalizeEmail(raw);
            if (!string.IsNullOrEmpty(normalized))
            {
                emails.Add(normalized);
            }
        }

        return emails;
    }

    private static AdminAccountDto MapToDto(ApplicationUser user, HashSet<string> primaryEmails)
    {
        var email = user.Email ?? string.Empty;
        return new AdminAccountDto
        {
            Id = user.Id,
            Email = email,
            PhoneNumber = user.PhoneNumber,
            FullName = user.FullName,
            Role = FounderProvisioningService.FounderRoleName,
            IsActive = user.IsActive,
            IsPrimary = !string.IsNullOrEmpty(email) && primaryEmails.Contains(NormalizeEmail(email)),
            LastLoginAtUtc = user.LastLoginAtUtc,
            CreatedAtUtc = user.CreatedAtUtc
        };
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

    private string FormatIdentityErrors(IEnumerable<IdentityError> errors)
    {
        var messages = errors.Select(e => e.Code switch
        {
            "DuplicateEmail" or "DuplicateUserName" => ApiLocalizer.Pick(HttpContext, "This email address is already in use.", "هذا البريد الإلكتروني مستخدم بالفعل."),
            "PasswordTooShort" => ApiLocalizer.Pick(HttpContext, "Password must be at least 6 characters.", "كلمة المرور يجب أن تكون 6 أحرف على الأقل."),
            "PasswordRequiresLetter" => ApiLocalizer.Pick(HttpContext, "Password must contain at least one letter.", "كلمة المرور يجب أن تحتوي على حرف واحد على الأقل."),
            _ => e.Description
        });

        return string.Join(" ", messages);
    }
}
