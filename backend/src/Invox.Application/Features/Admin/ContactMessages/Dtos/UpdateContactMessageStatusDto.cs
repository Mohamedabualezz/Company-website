using System.ComponentModel.DataAnnotations;

namespace Invox.Application.Features.Admin.ContactMessages.Dtos;

public class UpdateContactMessageStatusDto
{
    [Required(ErrorMessage = "Status is required.")]
    public string Status { get; set; } = string.Empty;
}
