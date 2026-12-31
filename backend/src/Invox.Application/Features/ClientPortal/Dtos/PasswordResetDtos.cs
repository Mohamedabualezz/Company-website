using System.ComponentModel.DataAnnotations;

namespace Invox.Application.Features.ClientPortal.Dtos;

public class PasswordResetRequestDto
{
    [Required(ErrorMessage = "Email address is required.")]
    [EmailAddress(ErrorMessage = "Please enter a valid email address.")]
    [MaxLength(256)]
    public string Email { get; set; } = string.Empty;
}

public class PasswordResetVerifyDto
{
    [Required(ErrorMessage = "Email address is required.")]
    [EmailAddress(ErrorMessage = "Please enter a valid email address.")]
    [MaxLength(256)]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "Verification code is required.")]
    [RegularExpression(@"^\d{6}$", ErrorMessage = "Verification code must be exactly 6 digits.")]
    public string Otp { get; set; } = string.Empty;
}

public class PasswordResetConfirmDto
{
    [Required(ErrorMessage = "Email address is required.")]
    [EmailAddress(ErrorMessage = "Please enter a valid email address.")]
    [MaxLength(256)]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "Reset token is required.")]
    [MaxLength(256)]
    public string ResetToken { get; set; } = string.Empty;

    [Required(ErrorMessage = "New password is required.")]
    [MinLength(6, ErrorMessage = "Password must be at least 6 characters.")]
    [MaxLength(100)]
    public string NewPassword { get; set; } = string.Empty;

    [Required(ErrorMessage = "Password confirmation is required.")]
    [Compare(nameof(NewPassword), ErrorMessage = "Passwords do not match.")]
    public string ConfirmPassword { get; set; } = string.Empty;
}

public class ConfirmEmailVerificationDto
{
    [Required(ErrorMessage = "Verification code is required.")]
    [StringLength(6, MinimumLength = 6, ErrorMessage = "Verification code must be 6 digits.")]
    public string Otp { get; set; } = string.Empty;
}

public class PasswordResetGenericResponseDto
{
    public bool Accepted { get; init; } = true;
    public int ResendCooldownSeconds { get; init; } = 60;
    public string Message { get; init; } = string.Empty;
}

public class PasswordResetVerifyResponseDto
{
    public string ResetToken { get; init; } = string.Empty;
    public DateTime ExpiresAtUtc { get; init; }
    public string Message { get; init; } = string.Empty;
}

public class GoogleExchangeRequestDto
{
    [Required(ErrorMessage = "Exchange code is required.")]
    [MaxLength(256)]
    public string ExchangeCode { get; set; } = string.Empty;
}

public class GoogleExchangeResponseDto
{
    public string ReturnUrl { get; init; } = "/portal";
    public ClientAuthResponse ClientAuth { get; init; } = new();
}
