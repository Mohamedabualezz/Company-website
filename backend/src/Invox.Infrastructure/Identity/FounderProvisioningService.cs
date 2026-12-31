using Invox.Application.Common.Interfaces;
using Invox.Infrastructure.Persistence;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;

namespace Invox.Infrastructure.Identity;

public class FounderProvisioningService : IFounderProvisioningService
{
    public const string FounderRoleName = "Founder";

    private readonly UserManager<ApplicationUser> _userManager;
    private readonly RoleManager<IdentityRole<Guid>> _roleManager;
    private readonly ApplicationDbContext _dbContext;
    private readonly IConfiguration _configuration;
    private readonly ILogger<FounderProvisioningService> _logger;

    public FounderProvisioningService(
        UserManager<ApplicationUser> userManager,
        RoleManager<IdentityRole<Guid>> roleManager,
        ApplicationDbContext dbContext,
        IConfiguration configuration,
        ILogger<FounderProvisioningService> logger)
    {
        _userManager = userManager;
        _roleManager = roleManager;
        _dbContext = dbContext;
        _configuration = configuration;
        _logger = logger;
    }

    public async Task ProvisionFoundersAsync(CancellationToken cancellationToken = default)
    {
        // 1. Ensure Founder role exists
        if (!await _roleManager.RoleExistsAsync(FounderRoleName))
        {
            var roleResult = await _roleManager.CreateAsync(new IdentityRole<Guid>(FounderRoleName));
            if (!roleResult.Succeeded)
            {
                var errors = string.Join("; ", roleResult.Errors.Select(e => e.Description));
                throw new InvalidOperationException($"Failed to create role '{FounderRoleName}': {errors}");
            }
            _logger.LogInformation("Successfully created '{Role}' role.", FounderRoleName);
        }

        var defaultFounders = new[]
        {
            (Index: 1, LegacyEmail: "founder1@invox.local"),
            (Index: 2, LegacyEmail: "founder2@invox.local")
        };

        var configuredEmails = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

        // 2. Validate and provision each of the 2 founders from the 4 environment variables
        //    (INVOX_FOUNDER_1_EMAIL, INVOX_FOUNDER_1_PASSWORD, INVOX_FOUNDER_2_EMAIL, INVOX_FOUNDER_2_PASSWORD)
        foreach (var def in defaultFounders)
        {
            int i = def.Index;
            var rawEmail = GetFirstNonEmpty($"INVOX_FOUNDER_{i}_EMAIL", $"Founders:Founder{i}:Email");
            var password = GetFirstNonEmpty($"INVOX_FOUNDER_{i}_PASSWORD", $"Founders:Founder{i}:Password");
            var configuredName = GetFirstNonEmpty($"INVOX_FOUNDER_{i}_NAME", $"Founders:Founder{i}:Name");

            if (string.IsNullOrWhiteSpace(rawEmail) || string.IsNullOrWhiteSpace(password))
            {
                throw new InvalidOperationException(
                    $"Founder {i} configuration is missing or incomplete. " +
                    $"Required keys: INVOX_FOUNDER_{i}_EMAIL and INVOX_FOUNDER_{i}_PASSWORD (or Founders:Founder{i}:[Email/Password]).");
            }

            // Trim surrounding accidental whitespace from env vars
            password = password.Trim();

            var email = NormalizeEmail(rawEmail);
            configuredEmails.Add(email);
            var name = configuredName ?? DeriveDisplayNameFromEmail(email, i);

            // Look up existing user by target email first
            var existingUser = await _userManager.FindByEmailAsync(email);
            bool isMigratedFromLegacy = false;

            // If not found by target email, look up by known legacy email
            if (existingUser == null && !string.IsNullOrWhiteSpace(def.LegacyEmail))
            {
                existingUser = await _userManager.FindByEmailAsync(def.LegacyEmail);
                if (existingUser != null)
                {
                    isMigratedFromLegacy = true;
                    _logger.LogInformation("Found legacy founder account {OldEmail} for {Name}. Migrating to {NewEmail}...", def.LegacyEmail, name, email);
                }
            }

            if (existingUser == null)
            {
                // Create brand new founder account
                var newUser = new ApplicationUser
                {
                    Id = Guid.NewGuid(),
                    UserName = email,
                    Email = email,
                    FullName = name,
                    EmailConfirmed = true,
                    IsActive = true,
                    CreatedAtUtc = DateTime.UtcNow,
                    MustChangePassword = false // Never forced! Direct login enabled
                };

                var createResult = await _userManager.CreateAsync(newUser, password);
                if (!createResult.Succeeded)
                {
                    var errors = string.Join("; ", createResult.Errors.Select(e => e.Description));
                    throw new InvalidOperationException($"Failed to provision founder {i} account ({email}): {errors}");
                }

                var roleResult = await _userManager.AddToRoleAsync(newUser, FounderRoleName);
                if (!roleResult.Succeeded)
                {
                    var errors = string.Join("; ", roleResult.Errors.Select(e => e.Description));
                    throw new InvalidOperationException($"Failed to assign '{FounderRoleName}' role to founder ({email}): {errors}");
                }

                _logger.LogInformation("Successfully provisioned independent founder {Index} ({Name}) account: {Email}", i, name, email);
            }
            else
            {
                bool userUpdated = false;

                // Migrate username & email if needed while strictly preserving user ID and relationships
                if (existingUser.Email != email)
                {
                    existingUser.Email = email;
                    existingUser.NormalizedEmail = _userManager.NormalizeEmail(email);
                    existingUser.UserName = email;
                    existingUser.NormalizedUserName = _userManager.NormalizeName(email);
                    userUpdated = true;
                }

                // Sync FullName when explicitly configured, migrating legacy accounts, or empty
                if ((configuredName != null || isMigratedFromLegacy || string.IsNullOrWhiteSpace(existingUser.FullName))
                    && existingUser.FullName != name)
                {
                    existingUser.FullName = name;
                    userUpdated = true;
                }

                // Ensure account is active, confirmed, and never forced to change password
                if (!existingUser.IsActive)
                {
                    existingUser.IsActive = true;
                    userUpdated = true;
                }

                if (!existingUser.EmailConfirmed)
                {
                    existingUser.EmailConfirmed = true;
                    userUpdated = true;
                }

                if (existingUser.MustChangePassword)
                {
                    existingUser.MustChangePassword = false;
                    userUpdated = true;
                }

                // Never silently revert founder passwords on app restart/recycle unless explicitly requested
                var forceReset = string.Equals(
                    _configuration["RESET_FOUNDER_PASSWORDS"],
                    "true",
                    StringComparison.OrdinalIgnoreCase);

                if (forceReset)
                {
                    var canLogin = await _userManager.CheckPasswordAsync(existingUser, password);
                    if (!canLogin)
                    {
                        var resetToken = await _userManager.GeneratePasswordResetTokenAsync(existingUser);
                        var resetResult = await _userManager.ResetPasswordAsync(existingUser, resetToken, password);
                        if (!resetResult.Succeeded)
                        {
                            var errors = string.Join("; ", resetResult.Errors.Select(e => e.Description));
                            throw new InvalidOperationException($"Failed to sync password for founder {i} account ({email}): {errors}");
                        }
                        _logger.LogInformation("Reset password from environment configuration for founder account (RESET_FOUNDER_PASSWORDS=true): {Email}", email);
                    }
                }

                // Clear any previous lockout / failed attempts so the founder can sign in immediately
                if (existingUser.LockoutEnd != null && existingUser.LockoutEnd > DateTimeOffset.UtcNow)
                {
                    await _userManager.SetLockoutEndDateAsync(existingUser, null);
                    _logger.LogInformation("Cleared lockout for founder account: {Email}", email);
                }
                if (existingUser.AccessFailedCount > 0)
                {
                    await _userManager.ResetAccessFailedCountAsync(existingUser);
                }

                // Ensure Founder role is present
                if (!await _userManager.IsInRoleAsync(existingUser, FounderRoleName))
                {
                    await _userManager.AddToRoleAsync(existingUser, FounderRoleName);
                    _logger.LogInformation("Assigned missing '{Role}' role to founder account: {Email}", FounderRoleName, email);
                }

                if (userUpdated)
                {
                    await _userManager.UpdateAsync(existingUser);
                }

                _logger.LogInformation("Founder {Index} ({Name}) account ({Email}) verified and ready for direct login.", i, existingUser.FullName, email);
            }
        }

        // 3. Clean up only known orphaned legacy placeholder accounts (never delete real/custom accounts)
        var legacyPlaceholderEmails = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
        {
            "founder1@invox.local",
            "founder2@invox.local"
        };

        var allFounders = await _userManager.GetUsersInRoleAsync(FounderRoleName);
        foreach (var user in allFounders)
        {
            if (!string.IsNullOrEmpty(user.Email) && !configuredEmails.Contains(user.Email))
            {
                if (legacyPlaceholderEmails.Contains(user.Email))
                {
                    var reads = await _dbContext.NotificationReads
                        .Where(nr => nr.FounderUserId == user.Id)
                        .ToListAsync(cancellationToken);
                    if (reads.Count > 0)
                    {
                        _dbContext.NotificationReads.RemoveRange(reads);
                        await _dbContext.SaveChangesAsync(cancellationToken);
                    }

                    await _userManager.DeleteAsync(user);
                    _logger.LogInformation("Cleaned up orphaned legacy placeholder account: {Email}", user.Email);
                }
            }
        }
    }

    private string? GetFirstNonEmpty(params string[] keys)
    {
        foreach (var key in keys)
        {
            var value = _configuration[key];
            if (!string.IsNullOrWhiteSpace(value))
            {
                return value;
            }
        }

        return null;
    }

    private static string DeriveDisplayNameFromEmail(string email, int founderIndex)
    {
        var atIndex = email.IndexOf('@');
        var localPart = atIndex > 0 ? email[..atIndex] : email;
        var tokens = localPart.Split(['.', '_', '-'], StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
        if (tokens.Length == 0)
        {
            return $"Founder {founderIndex}";
        }

        var formatted = tokens.Select(token =>
            token.Length == 1
                ? token.ToUpperInvariant()
                : char.ToUpperInvariant(token[0]) + token[1..]);

        return string.Join(' ', formatted);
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
}
