using System.ComponentModel.DataAnnotations;

namespace Invox.Application.Features.ShowcaseClients.Dtos;

public class ShowcaseClientDto
{
    public Guid Id { get; init; }
    public string Name { get; init; } = string.Empty;
    public string? Description { get; init; }
    public string LogoUrl { get; init; } = string.Empty;
    public string? WebsiteUrl { get; init; }
    public int DisplayOrder { get; init; }
    public bool IsPublished { get; init; }
    public DateTime CreatedAtUtc { get; init; }
    public DateTime? UpdatedAtUtc { get; init; }
}

public class UpsertShowcaseClientDto
{
    [Required(ErrorMessage = "Client name is required.")]
    [MinLength(2)]
    [MaxLength(150)]
    public string Name { get; set; } = string.Empty;

    [MaxLength(500)]
    public string? Description { get; set; }

    [MaxLength(500)]
    public string? LogoUrl { get; set; }

    [MaxLength(500)]
    public string? WebsiteUrl { get; set; }

    public int DisplayOrder { get; set; } = 0;

    public bool IsPublished { get; set; } = true;
}
