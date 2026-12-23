using System.Security.Cryptography;
using System.Text;
using Invox.Application.Common.Interfaces;
using Invox.Application.Common.Models;
using Invox.Domain.Entities;
using Invox.Infrastructure.Identity;
using Invox.Infrastructure.Persistence;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.WebUtilities;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace Invox.Infrastructure.Services;

public class PasswordResetOtpService : IPasswordResetOtpService
{
    private readonly ApplicationDbContext _dbContext;
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly IEmailTemplateService _emailTemplateService;
    private readonly IEmailSender _emailSender;
    private readonly IDateTimeProvider _dateTimeProvider;
    private readonly OtpOptions _options;
    private readonly ILogger<PasswordResetOtpService> _logger;

    public PasswordResetOtpService(
        ApplicationDbContext dbContext,
        UserManager<ApplicationUser> userManager,
        IEmailTemplateService emailTemplateService,
        IEmailSender emailSender,
        IDateTimeProvider dateTimeProvider,
        IOptions<OtpOptions> options,
        ILogger<PasswordResetOtpService> logger)
    {
        _dbContext = dbContext;
        _userManager = userManager;
        _emailTemplateService = emailTemplateService;
        _emailSender = emailSender;
        _dateTimeProvider = dateTimeProvider;
        _options = options.Value;
        _logger = logger;
    }

    public int ResendCooldownSeconds => Math.Max(30, _options.ResendCooldownSeconds);

    public Task RequestOtpAsync(
        string email,
        string? remoteIp,
        string language,
        CancellationToken cancellationToken = default)
        => IssueOtpInternalAsync(email, remoteIp, language, cancellationToken);

    public Task ResendOtpAsync(
        string email,
        string? remoteIp,
        string language,
        CancellationToken cancellationToken = default)
        => IssueOtpInternalAsync(email, remoteIp, language, cancellationToken);

    private async Task IssueOtpInternalAsync(
        string rawEmail,
        string? remoteIp,
        string language,
        CancellationToken cancellationToken)
    {
        var normalizedEmail = (rawEmail ?? string.Empty).Trim().ToLowerInvariant();
        if (string.IsNullOrWhiteSpace(normalizedEmail))
        {
            return;
        }

        EnsureSecretConfigured();

        var now = _dateTimeProvider.UtcNow;
        var emailHash = ComputeHmacHex($"email:{normalizedEmail}");
        var ipHash = string.IsNullOrWhiteSpace(remoteIp) ? null : ComputeHmacHex($"ip:{remoteIp}");

        // Enforce per-email hourly cap and 60s resend cooldown silently (same external response)
        var oneHourAgo = now.AddHours(-1);
        var recentByEmail = await _dbContext.PasswordResetOtps
            .AsNoTracking()
            .Where(x => x.EmailHash == emailHash && x.CreatedAtUtc >= oneHourAgo)
            .OrderByDescending(x => x.LastSentAtUtc)
            .Select(x => x.LastSentAtUtc)
            .ToListAsync(cancellationToken);

        var maxPerHour = Math.Max(1, _options.MaxRequestsPerEmailPerHour);
        if (recentByEmail.Count >= maxPerHour)
        {
            _logger.LogInformation("Password reset OTP request suppressed due to hourly email limit.");
            return;
        }

        if (recentByEmail.Count > 0 && recentByEmail[0].AddSeconds(ResendCooldownSeconds) > now)
        {
            _logger.LogInformation("Password reset OTP request suppressed due to resend cooldown.");
            return;
        }

        var user = await _userManager.FindByEmailAsync(normalizedEmail);
        if (user == null || !user.IsActive)
        {
            // Return silently with identical response to prevent account enumeration
            return;
        }

        // Allow self-service recovery for both Client and Founder accounts (unified login shares /portal/forgot-password)
        var isClient = await _userManager.IsInRoleAsync(user, GoogleOAuthService.ClientRoleName);
        var isFounder = await _userManager.IsInRoleAsync(user, FounderProvisioningService.FounderRoleName);
        if (!isClient && !isFounder)
        {
            _logger.LogInformation("Password reset OTP request ignored for user {UserId} with unsupported role.", user.Id);
            return;
        }

        // Invalidate any previously active OTPs or reset tokens for this user
        var activeRecords = await _dbContext.PasswordResetOtps
            .Where(x => x.UserId == user.Id && (x.ConsumedAtUtc == null || (x.ResetTokenHash != null && x.ResetTokenConsumedAtUtc == null)))
            .ToListAsync(cancellationToken);

        foreach (var record in activeRecords)
        {
            record.Invalidate(now);
        }

        // Cryptographically secure 6-digit OTP
        var otpCode = GenerateSixDigitOtp();
        var salt = Convert.ToHexString(RandomNumberGenerator.GetBytes(16)).ToLowerInvariant();
        var otpHash = ComputeOtpHash(emailHash, salt, otpCode);
        var expiryMinutes = Math.Clamp(_options.ExpiryMinutes, 5, 30);

        var entity = new PasswordResetOtp(
            userId: user.Id,
            emailHash: emailHash,
            otpSalt: salt,
            otpHash: otpHash,
            expiresAtUtc: now.AddMinutes(expiryMinutes),
            sentAtUtc: now,
            requestedIpHash: ipHash);

        _dbContext.PasswordResetOtps.Add(entity);
        await _dbContext.SaveChangesAsync(cancellationToken);

        var hasPassword = await _userManager.HasPasswordAsync(user);
        var logins = await _userManager.GetLoginsAsync(user);
        var isGoogleOnlyAccount = !hasPassword && logins.Any(l => l.LoginProvider == GoogleOAuthService.GoogleProviderName);

        var (subject, htmlBody, plainTextBody) = _emailTemplateService.RenderPasswordResetOtpEmail(
            fullName: user.FullName,
            otpCode: otpCode,
            expiryMinutes: expiryMinutes,
            language: language,
            isGoogleOnlyAccount: isGoogleOnlyAccount);

        // Send directly via IEmailSender so plaintext OTP codes are NEVER persisted in OutboxEmails!
        try
        {
            if (_emailSender.IsConfigured)
            {
                await _emailSender.SendEmailAsync(user.Email!, subject, htmlBody, plainTextBody, cancellationToken);
                _logger.LogInformation("Password reset OTP email dispatched for user {UserId}.", user.Id);
            }
            else
            {
                _logger.LogWarning("Email sender is not configured; password reset OTP email could not be delivered for user {UserId}.", user.Id);
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to deliver password reset OTP email for user {UserId}.", user.Id);
        }
    }

    public async Task<OtpVerifyResult> VerifyOtpAsync(
        string rawEmail,
        string rawOtp,
        CancellationToken cancellationToken = default)
    {
        var normalizedEmail = (rawEmail ?? string.Empty).Trim().ToLowerInvariant();
        var otp = (rawOtp ?? string.Empty).Trim();

        if (string.IsNullOrWhiteSpace(normalizedEmail) || otp.Length != 6 || !otp.All(char.IsDigit))
        {
            return new OtpVerifyResult(false, ErrorCode: "invalid_otp");
        }

        EnsureSecretConfigured();

        var now = _dateTimeProvider.UtcNow;
        var emailHash = ComputeHmacHex($"email:{normalizedEmail}");
        var maxAttempts = Math.Clamp(_options.MaxAttempts, 3, 10);

        var latest = await _dbContext.PasswordResetOtps
            .Where(x => x.EmailHash == emailHash && x.ConsumedAtUtc == null)
            .OrderByDescending(x => x.CreatedAtUtc)
            .FirstOrDefaultAsync(cancellationToken);

        if (latest == null)
        {
            return new OtpVerifyResult(false, ErrorCode: "invalid_otp");
        }

        if (latest.ExpiresAtUtc <= now)
        {
            latest.Invalidate(now);
            await _dbContext.SaveChangesAsync(cancellationToken);
            return new OtpVerifyResult(false, ErrorCode: "otp_expired");
        }

        if (latest.AttemptCount >= maxAttempts)
        {
            latest.Invalidate(now);
            await _dbContext.SaveChangesAsync(cancellationToken);
            return new OtpVerifyResult(false, ErrorCode: "otp_max_attempts");
        }

        var expectedHash = ComputeOtpHash(emailHash, latest.OtpSalt, otp);
        if (!FixedTimeEqualsHex(expectedHash, latest.OtpHash))
        {
            latest.IncrementAttempt(now);
            if (latest.AttemptCount >= maxAttempts)
            {
                latest.Invalidate(now);
            }
            await _dbContext.SaveChangesAsync(cancellationToken);
            return new OtpVerifyResult(false, ErrorCode: latest.AttemptCount >= maxAttempts ? "otp_max_attempts" : "invalid_otp");
        }

        // Single-use OTP verified: issue short-lived random reset token (stored hashed only)
        var resetToken = WebEncoders.Base64UrlEncode(RandomNumberGenerator.GetBytes(32));
        var resetTokenHash = ComputeHmacHex($"reset:{resetToken}");
        var resetTokenExpiry = now.AddMinutes(Math.Clamp(_options.ResetTokenExpiryMinutes, 5, 30));

        latest.MarkOtpVerifiedAndIssueResetToken(resetTokenHash, resetTokenExpiry, now);
        await _dbContext.SaveChangesAsync(cancellationToken);

        _logger.LogInformation("Password reset OTP verified for user {UserId}.", latest.UserId);
        return new OtpVerifyResult(true, resetToken, resetTokenExpiry);
    }

    public async Task<PasswordResetConfirmResult> ConfirmResetAsync(
        string rawEmail,
        string rawResetToken,
        string newPassword,
        string language,
        CancellationToken cancellationToken = default)
    {
        var normalizedEmail = (rawEmail ?? string.Empty).Trim().ToLowerInvariant();
        if (string.IsNullOrWhiteSpace(normalizedEmail) || string.IsNullOrWhiteSpace(rawResetToken))
        {
            return new PasswordResetConfirmResult(false, "invalid_reset_token");
        }

        EnsureSecretConfigured();

        var now = _dateTimeProvider.UtcNow;
        var emailHash = ComputeHmacHex($"email:{normalizedEmail}");
        var tokenHash = ComputeHmacHex($"reset:{rawResetToken.Trim()}");

        var record = await _dbContext.PasswordResetOtps
            .FirstOrDefaultAsync(x => x.EmailHash == emailHash && x.ResetTokenHash == tokenHash, cancellationToken);

        if (record == null || !record.IsResetTokenActive(now))
        {
            return new PasswordResetConfirmResult(false, "invalid_reset_token");
        }

        var user = await _userManager.FindByIdAsync(record.UserId.ToString());
        if (user == null || !user.IsActive)
        {
            record.MarkResetTokenConsumed(now);
            await _dbContext.SaveChangesAsync(cancellationToken);
            return new PasswordResetConfirmResult(false, "invalid_reset_token");
        }

        IdentityResult identityResult;
        var hasPassword = await _userManager.HasPasswordAsync(user);
        if (hasPassword)
        {
            var identityResetToken = await _userManager.GeneratePasswordResetTokenAsync(user);
            identityResult = await _userManager.ResetPasswordAsync(user, identityResetToken, newPassword);
        }
        else
        {
            // Google-only user choosing to set a local password after OTP verification
            identityResult = await _userManager.AddPasswordAsync(user, newPassword);
        }

        if (!identityResult.Succeeded)
        {
            return new PasswordResetConfirmResult(
                false,
                "weak_password",
                string.Join(" ", identityResult.Errors.Select(e => e.Description)));
        }

        // Proof of inbox ownership confirms email
        if (!user.EmailConfirmed)
        {
            user.EmailConfirmed = true;
        }
        user.MustChangePassword = false;

        // Revoke ALL existing JWT sessions immediately via SecurityStamp rotation
        await _userManager.ResetAccessFailedCountAsync(user);
        await _userManager.SetLockoutEndDateAsync(user, null);
        await _userManager.UpdateSecurityStampAsync(user);
        await _userManager.UpdateAsync(user);

        // Consume this reset token and invalidate any other pending reset records for this user
        record.MarkResetTokenConsumed(now);
        var others = await _dbContext.PasswordResetOtps
            .Where(x => x.UserId == user.Id && x.Id != record.Id && (x.ConsumedAtUtc == null || x.ResetTokenConsumedAtUtc == null))
            .ToListAsync(cancellationToken);
        foreach (var other in others)
        {
            other.Invalidate(now);
        }
        await _dbContext.SaveChangesAsync(cancellationToken);

        _logger.LogInformation("Password reset completed and sessions revoked for user {UserId}.", user.Id);

        // Dispatch security notification email (failure never rolls back password reset)
        try
        {
            if (_emailSender.IsConfigured)
            {
                var (subject, htmlBody, plainTextBody) = _emailTemplateService.RenderPasswordChangedAlertEmail(
                    fullName: user.FullName,
                    changedAtUtc: now,
                    language: language);
                await _emailSender.SendEmailAsync(user.Email!, subject, htmlBody, plainTextBody, cancellationToken);
            }
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Failed to send password changed security alert email for user {UserId}.", user.Id);
        }

        return new PasswordResetConfirmResult(true);
    }

    private void EnsureSecretConfigured()
    {
        if (string.IsNullOrWhiteSpace(_options.SecretKey) || _options.SecretKey.Length < 32)
        {
            throw new InvalidOperationException("OTP secret key 'Otp:SecretKey' (or 'OTP_SECRET') must be configured with at least 32 characters.");
        }
    }

    private string ComputeOtpHash(string emailHash, string salt, string otpCode)
        => ComputeHmacHex($"otp:{emailHash}:{salt}:{otpCode}");

    private string ComputeHmacHex(string value)
    {
        var keyBytes = Encoding.UTF8.GetBytes(_options.SecretKey);
        var valueBytes = Encoding.UTF8.GetBytes(value);
        return Convert.ToHexString(HMACSHA256.HashData(keyBytes, valueBytes)).ToLowerInvariant();
    }

    private static string GenerateSixDigitOtp()
    {
        var code = RandomNumberGenerator.GetInt32(0, 1_000_000);
        return code.ToString("D6");
    }

    private static bool FixedTimeEqualsHex(string hexA, string hexB)
    {
        var aBytes = Encoding.ASCII.GetBytes(hexA);
        var bBytes = Encoding.ASCII.GetBytes(hexB);
        return CryptographicOperations.FixedTimeEquals(aBytes, bBytes);
    }
}
