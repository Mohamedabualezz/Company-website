using System.ComponentModel.DataAnnotations;

namespace Invox.Application.Features.Partners.Dtos;

public class PartnerDto
{
    public Guid Id { get; init; }
    public string Name { get; init; } = string.Empty;
    public string? TagAr { get; init; }
    public string? TagEn { get; init; }
    public string? Description { get; init; }
    public string LogoUrl { get; init; } = string.Empty;
    public int DisplayOrder { get; init; }
    public bool IsPublished { get; init; }
    public DateTime CreatedAtUtc { get; init; }
    public DateTime? UpdatedAtUtc { get; init; }
}

public class UpsertPartnerDto
{
    [Required(ErrorMessage = "Partner name is required.")]
    [MinLength(2, ErrorMessage = "Partner name must be at least 2 characters.")]
    [MaxLength(150)]
    public string Name { get; set; } = string.Empty;

    [MaxLength(80)]
    public string? TagAr { get; set; }

    [MaxLength(80)]
    public string? TagEn { get; set; }

    [MaxLength(400)]
    public string? Description { get; set; }

    [MaxLength(500)]
    public string? LogoUrl { get; set; }

    [Range(0, 10000)]
    public int DisplayOrder { get; set; } = 0;

    public bool IsPublished { get; set; } = true;
}
