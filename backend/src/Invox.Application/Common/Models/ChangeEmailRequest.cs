using System.ComponentModel.DataAnnotations;

namespace Invox.Application.Common.Models;

/// <summary>
/// Payload to update the authenticated founder's email address.
/// </summary>
public class ChangeEmailRequest
{
    [Required(ErrorMessage = "New email address is required.")]
    [EmailAddress(ErrorMessage = "Invalid email address format.")]
    public string NewEmail { get; set; } = string.Empty;

    [Required(ErrorMessage = "Current password is required to confirm email change.")]
    public string CurrentPassword { get; set; } = string.Empty;
}
