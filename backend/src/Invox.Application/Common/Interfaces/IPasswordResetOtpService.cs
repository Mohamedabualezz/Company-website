namespace Invox.Application.Common.Interfaces;

public record OtpVerifyResult(
    bool Succeeded,
    string? ResetToken = null,
    DateTime? ExpiresAtUtc = null,
    string? ErrorCode = null);

public record PasswordResetConfirmResult(
    bool Succeeded,
    string? ErrorCode = null,
    string? ErrorMessage = null);

public interface IPasswordResetOtpService
{
    int ResendCooldownSeconds { get; }

    Task RequestOtpAsync(
        string email,
        string? remoteIp,
        string language,
        CancellationToken cancellationToken = default);

    Task ResendOtpAsync(
        string email,
        string? remoteIp,
        string language,
        CancellationToken cancellationToken = default);

    Task<OtpVerifyResult> VerifyOtpAsync(
        string email,
        string otp,
        CancellationToken cancellationToken = default);

    Task<PasswordResetConfirmResult> ConfirmResetAsync(
        string email,
        string resetToken,
        string newPassword,
        string language,
        CancellationToken cancellationToken = default);
}
