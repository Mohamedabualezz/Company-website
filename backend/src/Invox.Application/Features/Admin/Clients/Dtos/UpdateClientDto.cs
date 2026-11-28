using System.ComponentModel.DataAnnotations;

namespace Invox.Application.Features.Admin.Clients.Dtos;

public class UpdateClientDto
{
    [Required(ErrorMessage = "Full name is required.")]
    [StringLength(150, MinimumLength = 2, ErrorMessage = "Full name must be between 2 and 150 characters.")]
    public string FullName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Phone number is required.")]
    [StringLength(32, MinimumLength = 7, ErrorMessage = "Phone number must be between 7 and 32 characters.")]
    public string Phone { get; set; } = string.Empty;

    [StringLength(150, ErrorMessage = "Company name cannot exceed 150 characters.")]
    public string? CompanyName { get; set; }
}
