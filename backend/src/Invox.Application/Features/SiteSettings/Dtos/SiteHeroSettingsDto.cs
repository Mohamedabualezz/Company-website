using System.ComponentModel.DataAnnotations;

namespace Invox.Application.Features.SiteSettings.Dtos;

public class SiteHeroSettingsDto
{
    public string BackgroundImageUrl { get; set; } = string.Empty;
    public string? BackgroundVideoUrl { get; set; }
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

    public string ServicesTagAr { get; set; } = string.Empty;
    public string ServicesTagEn { get; set; } = string.Empty;
    public string ServicesTitleAr { get; set; } = string.Empty;
    public string ServicesTitleEn { get; set; } = string.Empty;
    public string ServicesTitleHighlightAr { get; set; } = string.Empty;
    public string ServicesTitleHighlightEn { get; set; } = string.Empty;
    public string ServicesSubtitleAr { get; set; } = string.Empty;
    public string ServicesSubtitleEn { get; set; } = string.Empty;

    public string MethodologyTagAr { get; set; } = string.Empty;
    public string MethodologyTagEn { get; set; } = string.Empty;
    public string MethodologyTitleAr { get; set; } = string.Empty;
    public string MethodologyTitleEn { get; set; } = string.Empty;
    public string MethodologyTitleHighlightAr { get; set; } = string.Empty;
    public string MethodologyTitleHighlightEn { get; set; } = string.Empty;
    public string MethodologySubtitleAr { get; set; } = string.Empty;
    public string MethodologySubtitleEn { get; set; } = string.Empty;

    public string ProjectsTagAr { get; set; } = string.Empty;
    public string ProjectsTagEn { get; set; } = string.Empty;
    public string ProjectsTitleAr { get; set; } = string.Empty;
    public string ProjectsTitleEn { get; set; } = string.Empty;
    public string ProjectsSubtitleAr { get; set; } = string.Empty;
    public string ProjectsSubtitleEn { get; set; } = string.Empty;

    public string AboutTagAr { get; set; } = string.Empty;
    public string AboutTagEn { get; set; } = string.Empty;
    public string AboutTitleAr { get; set; } = string.Empty;
    public string AboutTitleEn { get; set; } = string.Empty;
    public string AboutSubtitleAr { get; set; } = string.Empty;
    public string AboutSubtitleEn { get; set; } = string.Empty;

    public string CtaTitleAr { get; set; } = string.Empty;
    public string CtaTitleEn { get; set; } = string.Empty;
    public string CtaSubtitleAr { get; set; } = string.Empty;
    public string CtaSubtitleEn { get; set; } = string.Empty;
    public string CtaButtonAr { get; set; } = string.Empty;
    public string CtaButtonEn { get; set; } = string.Empty;

    public bool ShowServices { get; set; } = true;
    public bool ShowProjects { get; set; } = true;
    public bool ShowClients { get; set; } = true;
    public bool ShowPartners { get; set; } = true;
    public bool ShowFounders { get; set; } = true;
    public bool ShowContact { get; set; } = true;

    public string? HomeSectionsJson { get; set; }

    public DateTime? UpdatedAtUtc { get; set; }
}

public class UpdateSiteHeroSettingsDto
{
    [MaxLength(600)]
    public string? BackgroundImageUrl { get; set; }

    [MaxLength(600)]
    public string? BackgroundVideoUrl { get; set; }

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

    [MaxLength(120)] public string? ServicesTagAr { get; set; }
    [MaxLength(120)] public string? ServicesTagEn { get; set; }
    [MaxLength(200)] public string? ServicesTitleAr { get; set; }
    [MaxLength(200)] public string? ServicesTitleEn { get; set; }
    [MaxLength(120)] public string? ServicesTitleHighlightAr { get; set; }
    [MaxLength(120)] public string? ServicesTitleHighlightEn { get; set; }
    [MaxLength(500)] public string? ServicesSubtitleAr { get; set; }
    [MaxLength(500)] public string? ServicesSubtitleEn { get; set; }

    [MaxLength(120)] public string? MethodologyTagAr { get; set; }
    [MaxLength(120)] public string? MethodologyTagEn { get; set; }
    [MaxLength(200)] public string? MethodologyTitleAr { get; set; }
    [MaxLength(200)] public string? MethodologyTitleEn { get; set; }
    [MaxLength(120)] public string? MethodologyTitleHighlightAr { get; set; }
    [MaxLength(120)] public string? MethodologyTitleHighlightEn { get; set; }
    [MaxLength(500)] public string? MethodologySubtitleAr { get; set; }
    [MaxLength(500)] public string? MethodologySubtitleEn { get; set; }

    [MaxLength(120)] public string? ProjectsTagAr { get; set; }
    [MaxLength(120)] public string? ProjectsTagEn { get; set; }
    [MaxLength(200)] public string? ProjectsTitleAr { get; set; }
    [MaxLength(200)] public string? ProjectsTitleEn { get; set; }
    [MaxLength(500)] public string? ProjectsSubtitleAr { get; set; }
    [MaxLength(500)] public string? ProjectsSubtitleEn { get; set; }

    [MaxLength(120)] public string? AboutTagAr { get; set; }
    [MaxLength(120)] public string? AboutTagEn { get; set; }
    [MaxLength(200)] public string? AboutTitleAr { get; set; }
    [MaxLength(200)] public string? AboutTitleEn { get; set; }
    [MaxLength(600)] public string? AboutSubtitleAr { get; set; }
    [MaxLength(600)] public string? AboutSubtitleEn { get; set; }

    [MaxLength(200)] public string? CtaTitleAr { get; set; }
    [MaxLength(200)] public string? CtaTitleEn { get; set; }
    [MaxLength(500)] public string? CtaSubtitleAr { get; set; }
    [MaxLength(500)] public string? CtaSubtitleEn { get; set; }
    [MaxLength(80)] public string? CtaButtonAr { get; set; }
    [MaxLength(80)] public string? CtaButtonEn { get; set; }

    public bool? ShowServices { get; set; }
    public bool? ShowProjects { get; set; }
    public bool? ShowClients { get; set; }
    public bool? ShowPartners { get; set; }
    public bool? ShowFounders { get; set; }
    public bool? ShowContact { get; set; }

    [MaxLength(60000)]
    public string? HomeSectionsJson { get; set; }
}
