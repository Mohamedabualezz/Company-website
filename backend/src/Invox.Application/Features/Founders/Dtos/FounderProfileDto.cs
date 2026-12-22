using System.ComponentModel.DataAnnotations;

namespace Invox.Application.Features.Founders.Dtos;

public class FounderProfileDto
{
    public Guid Id { get; set; }
    public string NameAr { get; set; } = string.Empty;
    public string NameEn { get; set; } = string.Empty;
    public string RoleAr { get; set; } = string.Empty;
    public string RoleEn { get; set; } = string.Empty;
    public string? BioAr { get; set; }
    public string? BioEn { get; set; }
    public string? EducationAr { get; set; }
    public string? EducationEn { get; set; }
    public string? PhotoUrl { get; set; }
    public string? PortfolioUrl { get; set; }
    public string? Phone { get; set; }
    public string? Email { get; set; }
    public string? WhatsAppUrl { get; set; }
    public string? LinkedInUrl { get; set; }
    public string? GitHubUrl { get; set; }
    public int DisplayOrder { get; set; }
    public bool IsPublished { get; set; }
    public DateTime CreatedAtUtc { get; set; }
    public DateTime? UpdatedAtUtc { get; set; }
}

public class UpsertFounderProfileDto
{
    [Required, MaxLength(150)]
    public string NameAr { get; set; } = string.Empty;

    [Required, MaxLength(150)]
    public string NameEn { get; set; } = string.Empty;

    [Required, MaxLength(150)]
    public string RoleAr { get; set; } = string.Empty;

    [Required, MaxLength(150)]
    public string RoleEn { get; set; } = string.Empty;

    [MaxLength(1500)]
    public string? BioAr { get; set; }

    [MaxLength(1500)]
    public string? BioEn { get; set; }

    [MaxLength(600)]
    public string? EducationAr { get; set; }

    [MaxLength(600)]
    public string? EducationEn { get; set; }

    [MaxLength(600)]
    public string? PhotoUrl { get; set; }

    [MaxLength(500)]
    public string? PortfolioUrl { get; set; }

    [MaxLength(40)]
    public string? Phone { get; set; }

    [MaxLength(256)]
    public string? Email { get; set; }

    [MaxLength(500)]
    public string? WhatsAppUrl { get; set; }

    [MaxLength(500)]
    public string? LinkedInUrl { get; set; }

    [MaxLength(500)]
    public string? GitHubUrl { get; set; }

    public int DisplayOrder { get; set; } = 0;

    public bool IsPublished { get; set; } = true;
}
