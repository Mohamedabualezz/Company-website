using System.ComponentModel.DataAnnotations;

namespace Invox.Application.Common.Models;

/// <summary>
/// Payload to update the authenticated founder's profile display details.
/// </summary>
public class UpdateProfileRequest
{
    [Required(ErrorMessage = "Full name is required.")]
    [StringLength(100, MinimumLength = 2, ErrorMessage = "Full name must be between 2 and 100 characters.")]
    public string FullName { get; set; } = string.Empty;

    [MaxLength(32, ErrorMessage = "Phone number must not exceed 32 characters.")]
    public string? PhoneNumber { get; set; }
}
