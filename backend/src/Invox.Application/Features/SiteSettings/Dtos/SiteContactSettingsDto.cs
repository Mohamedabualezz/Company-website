using System.ComponentModel.DataAnnotations;

namespace Invox.Application.Features.SiteSettings.Dtos;

public class SiteContactSettingsDto
{
    public string Email { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public List<string> Emails { get; set; } = [];
    public List<string> Phones { get; set; } = [];
    public string WorkingHoursAr { get; set; } = string.Empty;
    public string WorkingHoursEn { get; set; } = string.Empty;
    public string? WhatsAppUrl { get; set; }
    public string? FacebookUrl { get; set; }
    public string? InstagramUrl { get; set; }
    public List<string> WhatsAppUrls { get; set; } = [];
    public List<string> FacebookUrls { get; set; } = [];
    public List<string> InstagramUrls { get; set; } = [];
    public DateTime? UpdatedAtUtc { get; set; }
}

public class UpdateSiteContactSettingsDto
{
    // Legacy scalar fields (optional if arrays are supplied)
    [MaxLength(256)]
    public string? Email { get; set; }

    [MaxLength(40)]
    public string? Phone { get; set; }

    // Multi-value arrays
    [MaxLength(10)]
    public List<string>? Emails { get; set; }

    [MaxLength(10)]
    public List<string>? Phones { get; set; }

    [Required(ErrorMessage = "Arabic working hours text is required.")]
    [MaxLength(200)]
    public string WorkingHoursAr { get; set; } = string.Empty;

    [Required(ErrorMessage = "English working hours text is required.")]
    [MaxLength(200)]
    public string WorkingHoursEn { get; set; } = string.Empty;

    // Legacy single URL fields
    [MaxLength(500)]
    public string? WhatsAppUrl { get; set; }

    [MaxLength(500)]
    public string? FacebookUrl { get; set; }

    [MaxLength(500)]
    public string? InstagramUrl { get; set; }

    // Multi-value URL arrays
    [MaxLength(10)]
    public List<string>? WhatsAppUrls { get; set; }

    [MaxLength(10)]
    public List<string>? FacebookUrls { get; set; }

    [MaxLength(10)]
    public List<string>? InstagramUrls { get; set; }
}
