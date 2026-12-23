using Invox.Domain.Common;

namespace Invox.Domain.Entities;

/// <summary>
/// Stores a hashed, expiring, single-use password reset OTP and the subsequent short-lived reset token.
/// Plaintext OTP codes and reset tokens are never stored in the database.
/// </summary>
public class PasswordResetOtp : BaseEntity, IAggregateRoot
{
    public Guid UserId { get; private set; }
    public string EmailHash { get; private set; } = string.Empty;
    public string OtpSalt { get; private set; } = string.Empty;
    public string OtpHash { get; private set; } = string.Empty;
    public DateTime ExpiresAtUtc { get; private set; }
    public int AttemptCount { get; private set; }
    public DateTime LastSentAtUtc { get; private set; }
    public DateTime? ConsumedAtUtc { get; private set; }
    public string? ResetTokenHash { get; private set; }
    public DateTime? ResetTokenExpiresAtUtc { get; private set; }
    public DateTime? ResetTokenConsumedAtUtc { get; private set; }
    public string? RequestedIpHash { get; private set; }

    // Required for EF Core
    private PasswordResetOtp() { }

    public PasswordResetOtp(
        Guid userId,
        string emailHash,
        string otpSalt,
        string otpHash,
        DateTime expiresAtUtc,
        DateTime sentAtUtc,
        string? requestedIpHash = null)
    {
        UserId = userId;
        EmailHash = emailHash;
        OtpSalt = otpSalt;
        OtpHash = otpHash;
        ExpiresAtUtc = expiresAtUtc;
        LastSentAtUtc = sentAtUtc;
        AttemptCount = 0;
        RequestedIpHash = requestedIpHash;
        CreatedAtUtc = sentAtUtc;
    }

    public bool IsOtpActive(DateTime utcNow, int maxAttempts) =>
        ConsumedAtUtc == null && ExpiresAtUtc > utcNow && AttemptCount < maxAttempts;

    public bool IsResetTokenActive(DateTime utcNow) =>
        ResetTokenHash != null &&
        ResetTokenConsumedAtUtc == null &&
        ResetTokenExpiresAtUtc.HasValue &&
        ResetTokenExpiresAtUtc.Value > utcNow;

    public void IncrementAttempt(DateTime utcNow)
    {
        AttemptCount++;
        UpdatedAtUtc = utcNow;
    }

    public void Invalidate(DateTime utcNow)
    {
        ConsumedAtUtc ??= utcNow;
        if (ResetTokenHash != null)
        {
            ResetTokenConsumedAtUtc ??= utcNow;
        }
        UpdatedAtUtc = utcNow;
    }

    public void MarkOtpVerifiedAndIssueResetToken(string resetTokenHash, DateTime resetTokenExpiresAtUtc, DateTime utcNow)
    {
        ConsumedAtUtc = utcNow;
        ResetTokenHash = resetTokenHash;
        ResetTokenExpiresAtUtc = resetTokenExpiresAtUtc;
        UpdatedAtUtc = utcNow;
    }

    public void MarkResetTokenConsumed(DateTime utcNow)
    {
        ResetTokenConsumedAtUtc = utcNow;
        UpdatedAtUtc = utcNow;
    }
}
