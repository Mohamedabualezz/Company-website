using System.ComponentModel.DataAnnotations;

namespace Invox.Application.Features.SiteSettings.Dtos;

public class SiteHeroSettingsDto
{
    public string BackgroundImageUrl { get; set; } = string.Empty;
    public int OverlayOpacity { get; set; } = 72;

    public string EyebrowAr { get; set; } = string.Empty;
    public string EyebrowEn { get; set; } = string.Empty;

    public string TitleAr { get; set; } = string.Empty;
    public string TitleEn { get; set; } = string.Empty;

    public string SubtitleAr { get; set; } = string.Empty;
    public string SubtitleEn { get; set; } = string.Empty;

    public string PrimaryCtaAr { get; set; } = string.Empty;
    public string PrimaryCtaEn { get; set; } = string.Empty;

    public string SecondaryCtaAr { get; set; } = string.Empty;
    public string SecondaryCtaEn { get; set; } = string.Empty;

    public string Highlight1Ar { get; set; } = string.Empty;
    public string Highlight1En { get; set; } = string.Empty;

    public string Highlight2Ar { get; set; } = string.Empty;
    public string Highlight2En { get; set; } = string.Empty;

    public string Highlight3Ar { get; set; } = string.Empty;
    public string Highlight3En { get; set; } = string.Empty;

    public string Highlight4Ar { get; set; } = string.Empty;
    public string Highlight4En { get; set; } = string.Empty;

    public DateTime? UpdatedAtUtc { get; set; }
}

public class UpdateSiteHeroSettingsDto
{
    [MaxLength(600)]
    public string? BackgroundImageUrl { get; set; }

    [Range(20, 92)]
    public int OverlayOpacity { get; set; } = 72;

    [Required, MaxLength(160)]
    public string EyebrowAr { get; set; } = string.Empty;

    [Required, MaxLength(160)]
    public string EyebrowEn { get; set; } = string.Empty;

    [Required, MaxLength(200)]
    public string TitleAr { get; set; } = string.Empty;

    [Required, MaxLength(200)]
    public string TitleEn { get; set; } = string.Empty;

    [Required, MaxLength(600)]
    public string SubtitleAr { get; set; } = string.Empty;

    [Required, MaxLength(600)]
    public string SubtitleEn { get; set; } = string.Empty;

    [Required, MaxLength(80)]
    public string PrimaryCtaAr { get; set; } = string.Empty;

    [Required, MaxLength(80)]
    public string PrimaryCtaEn { get; set; } = string.Empty;

    [Required, MaxLength(80)]
    public string SecondaryCtaAr { get; set; } = string.Empty;

    [Required, MaxLength(80)]
    public string SecondaryCtaEn { get; set; } = string.Empty;

    [Required, MaxLength(120)]
    public string Highlight1Ar { get; set; } = string.Empty;

    [Required, MaxLength(120)]
    public string Highlight1En { get; set; } = string.Empty;

    [Required, MaxLength(120)]
    public string Highlight2Ar { get; set; } = string.Empty;

    [Required, MaxLength(120)]
    public string Highlight2En { get; set; } = string.Empty;

    [Required, MaxLength(120)]
    public string Highlight3Ar { get; set; } = string.Empty;

    [Required, MaxLength(120)]
    public string Highlight3En { get; set; } = string.Empty;

    [Required, MaxLength(120)]
    public string Highlight4Ar { get; set; } = string.Empty;

    [Required, MaxLength(120)]
    public string Highlight4En { get; set; } = string.Empty;
}
