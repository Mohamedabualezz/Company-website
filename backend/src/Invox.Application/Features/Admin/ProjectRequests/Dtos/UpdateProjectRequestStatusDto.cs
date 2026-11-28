using System.ComponentModel.DataAnnotations;

namespace Invox.Application.Features.Admin.ProjectRequests.Dtos;

public class UpdateProjectRequestStatusDto
{
    [Required(ErrorMessage = "Status is required.")]
    public string Status { get; set; } = string.Empty;
}
