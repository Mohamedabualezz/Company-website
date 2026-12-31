using System.ComponentModel.DataAnnotations;
using System.Text.RegularExpressions;
using Invox.Infrastructure.Persistence;
using Invox.Infrastructure.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace Invox.Infrastructure.Identity;

/// <summary>
/// Centralizes email-or-phone login resolution, phone format validation, and phone uniqueness checks
/// across Client and Founder/Admin accounts.
/// </summary>
public static partial class PhoneIdentifierHelper
{
    private static readonly EmailAddressAttribute EmailValidator = new();

    [GeneratedRegex(@"^[+0-9\s\-()]+$")]
    private static partial Regex AllowedPhoneCharsRegex();

    public static string NormalizeDigits(string? phone)
        => ProjectRequestService.NormalizePhoneDigits(phone);

    public static bool IsValidEmailInput(string? input)
    {
        if (string.IsNullOrWhiteSpace(input))
        {
            return false;
        }

        var trimmed = input.Trim();
        return trimmed.Contains('@', StringComparison.Ordinal) && EmailValidator.IsValid(trimmed);
    }

    public static bool IsValidPhoneInput(string? input)
    {
        if (string.IsNullOrWhiteSpace(input))
        {
            return false;
        }

        var trimmed = input.Trim();
        if (trimmed.Length > 32 || trimmed.Contains('@', StringComparison.Ordinal))
        {
            return false;
        }

        if (!AllowedPhoneCharsRegex().IsMatch(trimmed))
        {
            return false;
        }

        var digits = NormalizeDigits(trimmed);
        return digits.Length >= 7 && digits.Length <= 20;
    }

    /// <summary>
    /// Resolves an ApplicationUser by normalized email address or normalized phone number.
    /// Returns null when no unique match exists (prevents ambiguous login across duplicate phone records).
    /// </summary>
    public static async Task<ApplicationUser?> FindUserByIdentifierAsync(
        UserManager<ApplicationUser> userManager,
        ApplicationDbContext dbContext,
        string? identifier,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(identifier))
        {
            return null;
        }

        var trimmed = identifier.Trim();
        if (trimmed.Contains('@', StringComparison.Ordinal))
        {
            return await userManager.FindByEmailAsync(trimmed.ToLowerInvariant());
        }

        if (!IsValidPhoneInput(trimmed))
        {
            return null;
        }

        var targetDigits = NormalizeDigits(trimmed);

        // 1. Primary lookup: AspNetUsers.PhoneNumber (covers Founders/Admins and synced Client accounts)
        var userCandidates = await userManager.Users
            .AsNoTracking()
            .Where(u => u.PhoneNumber != null && u.PhoneNumber != "")
            .Select(u => new { u.Id, u.PhoneNumber })
            .ToListAsync(cancellationToken);

        var matchedUserIds = userCandidates
            .Where(u => NormalizeDigits(u.PhoneNumber) == targetDigits)
            .Select(u => u.Id)
            .Distinct()
            .ToList();

        if (matchedUserIds.Count == 1)
        {
            return await userManager.FindByIdAsync(matchedUserIds[0].ToString());
        }

        if (matchedUserIds.Count > 1)
        {
            return null;
        }

        // 2. Fallback lookup for legacy client accounts whose Clients.Phone is set but AspNetUsers.PhoneNumber is still null/empty
        var linkedUsers = await userManager.Users
            .AsNoTracking()
            .Where(u => u.ClientId.HasValue)
            .Select(u => new { u.Id, ClientId = u.ClientId!.Value })
            .ToListAsync(cancellationToken);

        if (linkedUsers.Count == 0)
        {
            return null;
        }

        var clientIds = linkedUsers.Select(u => u.ClientId).Distinct().ToList();
        var clientCandidates = await dbContext.Clients
            .AsNoTracking()
            .Where(c => clientIds.Contains(c.Id) && c.Phone != null && c.Phone != "")
            .Select(c => new { c.Id, c.Phone })
            .ToListAsync(cancellationToken);

        var matchedClientIds = clientCandidates
            .Where(c => NormalizeDigits(c.Phone) == targetDigits)
            .Select(c => c.Id)
            .ToHashSet();

        if (matchedClientIds.Count == 0)
        {
            return null;
        }

        var fallbackUserIds = linkedUsers
            .Where(u => matchedClientIds.Contains(u.ClientId))
            .Select(u => u.Id)
            .Distinct()
            .ToList();

        if (fallbackUserIds.Count != 1)
        {
            return null;
        }

        return await userManager.FindByIdAsync(fallbackUserIds[0].ToString());
    }

    /// <summary>
    /// Checks whether a normalized phone number is already associated with any other loginable account
    /// (either via AspNetUsers.PhoneNumber or via a Client record linked to an ApplicationUser).
    /// Unclaimed guest Client records do not block registration so guest request linking stays intact.
    /// </summary>
    public static async Task<bool> IsPhoneInUseByAnotherUserAsync(
        UserManager<ApplicationUser> userManager,
        ApplicationDbContext dbContext,
        string? phone,
        Guid? excludeUserId = null,
        Guid? excludeClientId = null,
        CancellationToken cancellationToken = default)
    {
        var targetDigits = NormalizeDigits(phone);
        if (targetDigits.Length < 7)
        {
            return false;
        }

        var userCandidates = await userManager.Users
            .AsNoTracking()
            .Where(u => u.PhoneNumber != null && u.PhoneNumber != "" && (!excludeUserId.HasValue || u.Id != excludeUserId.Value))
            .Select(u => u.PhoneNumber)
            .ToListAsync(cancellationToken);

        if (userCandidates.Any(p => NormalizeDigits(p) == targetDigits))
        {
            return true;
        }

        var otherLinkedClientIds = await userManager.Users
            .AsNoTracking()
            .Where(u => u.ClientId.HasValue
                && (!excludeUserId.HasValue || u.Id != excludeUserId.Value)
                && (!excludeClientId.HasValue || u.ClientId.Value != excludeClientId.Value))
            .Select(u => u.ClientId!.Value)
            .Distinct()
            .ToListAsync(cancellationToken);

        if (otherLinkedClientIds.Count == 0)
        {
            return false;
        }

        var clientPhones = await dbContext.Clients
            .AsNoTracking()
            .Where(c => otherLinkedClientIds.Contains(c.Id) && c.Phone != null && c.Phone != "")
            .Select(c => c.Phone)
            .ToListAsync(cancellationToken);

        return clientPhones.Any(p => NormalizeDigits(p) == targetDigits);
    }
}
