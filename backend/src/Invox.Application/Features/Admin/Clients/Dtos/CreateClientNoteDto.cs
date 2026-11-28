using System.ComponentModel.DataAnnotations;

namespace Invox.Application.Features.Admin.Clients.Dtos;

public class CreateClientNoteDto
{
    [Required(ErrorMessage = "Note content is required.")]
    [StringLength(4000, MinimumLength = 1, ErrorMessage = "Note content cannot exceed 4000 characters.")]
    public string Content { get; set; } = string.Empty;
}
