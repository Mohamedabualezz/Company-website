using System.ComponentModel.DataAnnotations;

namespace Invox.Application.Features.Contact.Dtos;

/// <summary>
/// Data transfer object received from the public Contact page form.
/// </summary>
public class CreateContactMessageDto
{
    [Required(ErrorMessage = "Full name is required.")]
    [StringLength(150, MinimumLength = 2, ErrorMessage = "Full name must be between 2 and 150 characters.")]
    public string FullName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Email address is required.")]
    [EmailAddress(ErrorMessage = "Please provide a valid email address.")]
    [StringLength(256, ErrorMessage = "Email address cannot exceed 256 characters.")]
    public string Email { get; set; } = string.Empty;

    [RegularExpression(@"^[+0-9\s\-()]{7,32}$", ErrorMessage = "Please provide a valid phone number (7-20 digits and standard separators).")]
    [StringLength(32, ErrorMessage = "Phone number cannot exceed 32 characters.")]
    public string? Phone { get; set; }

    [Required(ErrorMessage = "Subject is required.")]
    [StringLength(256, MinimumLength = 3, ErrorMessage = "Subject must be between 3 and 256 characters.")]
    public string Subject { get; set; } = string.Empty;

    [Required(ErrorMessage = "Message is required.")]
    [StringLength(2000, MinimumLength = 10, ErrorMessage = "Message must be between 10 and 2000 characters.")]
    public string Message { get; set; } = string.Empty;
}
