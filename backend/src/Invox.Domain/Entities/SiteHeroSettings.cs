using Invox.Domain.Common;

namespace Invox.Domain.Entities;

/// <summary>
/// Stores the editable background image, overlay opacity, and bilingual text content
/// for the public home page Hero Section. No hardcoded default content is applied.
/// </summary>
public class SiteHeroSettings : BaseEntity, IAggregateRoot
{
    public const int DefaultOverlayOpacity = 72;

    public string BackgroundImageUrl { get; private set; } = string.Empty;
    public string? BackgroundVideoUrl { get; private set; }
    public int OverlayOpacity { get; private set; } = DefaultOverlayOpacity;

    public string EyebrowAr { get; private set; } = string.Empty;
    public string EyebrowEn { get; private set; } = string.Empty;

    public string TitleAr { get; private set; } = string.Empty;
    public string TitleEn { get; private set; } = string.Empty;

    public string SubtitleAr { get; private set; } = string.Empty;
    public string SubtitleEn { get; private set; } = string.Empty;

    public string PrimaryCtaAr { get; private set; } = string.Empty;
    public string PrimaryCtaEn { get; private set; } = string.Empty;

    public string SecondaryCtaAr { get; private set; } = string.Empty;
    public string SecondaryCtaEn { get; private set; } = string.Empty;

    public string Highlight1Ar { get; private set; } = string.Empty;
    public string Highlight1En { get; private set; } = string.Empty;

    public string Highlight2Ar { get; private set; } = string.Empty;
    public string Highlight2En { get; private set; } = string.Empty;

    public string Highlight3Ar { get; private set; } = string.Empty;
    public string Highlight3En { get; private set; } = string.Empty;

    public string Highlight4Ar { get; private set; } = string.Empty;
    public string Highlight4En { get; private set; } = string.Empty;

    // --- Editable Home Page Section Titles ---
    public string ServicesTagAr { get; private set; } = string.Empty;
    public string ServicesTagEn { get; private set; } = string.Empty;
    public string ServicesTitleAr { get; private set; } = string.Empty;
    public string ServicesTitleEn { get; private set; } = string.Empty;
    public string ServicesTitleHighlightAr { get; private set; } = string.Empty;
    public string ServicesTitleHighlightEn { get; private set; } = string.Empty;
    public string ServicesSubtitleAr { get; private set; } = string.Empty;
    public string ServicesSubtitleEn { get; private set; } = string.Empty;

    public string MethodologyTagAr { get; private set; } = string.Empty;
    public string MethodologyTagEn { get; private set; } = string.Empty;
    public string MethodologyTitleAr { get; private set; } = string.Empty;
    public string MethodologyTitleEn { get; private set; } = string.Empty;
    public string MethodologyTitleHighlightAr { get; private set; } = string.Empty;
    public string MethodologyTitleHighlightEn { get; private set; } = string.Empty;
    public string MethodologySubtitleAr { get; private set; } = string.Empty;
    public string MethodologySubtitleEn { get; private set; } = string.Empty;

    public string ProjectsTagAr { get; private set; } = string.Empty;
    public string ProjectsTagEn { get; private set; } = string.Empty;
    public string ProjectsTitleAr { get; private set; } = string.Empty;
    public string ProjectsTitleEn { get; private set; } = string.Empty;
    public string ProjectsSubtitleAr { get; private set; } = string.Empty;
    public string ProjectsSubtitleEn { get; private set; } = string.Empty;

    public string AboutTagAr { get; private set; } = string.Empty;
    public string AboutTagEn { get; private set; } = string.Empty;
    public string AboutTitleAr { get; private set; } = string.Empty;
    public string AboutTitleEn { get; private set; } = string.Empty;
    public string AboutSubtitleAr { get; private set; } = string.Empty;
    public string AboutSubtitleEn { get; private set; } = string.Empty;

    public string CtaTitleAr { get; private set; } = string.Empty;
    public string CtaTitleEn { get; private set; } = string.Empty;
    public string CtaSubtitleAr { get; private set; } = string.Empty;
    public string CtaSubtitleEn { get; private set; } = string.Empty;
    public string CtaButtonAr { get; private set; } = string.Empty;
    public string CtaButtonEn { get; private set; } = string.Empty;

    // --- Public Page & Section Visibility Flags (Home is always visible) ---
    public bool ShowServices { get; private set; } = true;
    public bool ShowProjects { get; private set; } = true;
    public bool ShowClients { get; private set; } = true;
    public bool ShowPartners { get; private set; } = true;
    public bool ShowFounders { get; private set; } = true;
    public bool ShowContact { get; private set; } = true;

    // JSON payload storing editable cards/items for homepage sections (services, methodology, about, partners, CTA)
    public string? HomeSectionsJson { get; private set; }

    // Required for EF Core
    private SiteHeroSettings() { }

    public SiteHeroSettings(
        string? backgroundImageUrl,
        int overlayOpacity,
        string? eyebrowAr,
        string? eyebrowEn,
        string? titleAr,
        string? titleEn,
        string? subtitleAr,
        string? subtitleEn,
        string? primaryCtaAr,
        string? primaryCtaEn,
        string? secondaryCtaAr,
        string? secondaryCtaEn,
        string? highlight1Ar,
        string? highlight1En,
        string? highlight2Ar,
        string? highlight2En,
        string? highlight3Ar,
        string? highlight3En,
        string? highlight4Ar,
        string? highlight4En)
    {
        ApplyValues(
            backgroundImageUrl, overlayOpacity,
            eyebrowAr, eyebrowEn, titleAr, titleEn, subtitleAr, subtitleEn,
            primaryCtaAr, primaryCtaEn, secondaryCtaAr, secondaryCtaEn,
            highlight1Ar, highlight1En, highlight2Ar, highlight2En,
            highlight3Ar, highlight3En, highlight4Ar, highlight4En);
        CreatedAtUtc = DateTime.UtcNow;
    }

    public void Update(
        string? backgroundImageUrl,
        int overlayOpacity,
        string? eyebrowAr,
        string? eyebrowEn,
        string? titleAr,
        string? titleEn,
        string? subtitleAr,
        string? subtitleEn,
        string? primaryCtaAr,
        string? primaryCtaEn,
        string? secondaryCtaAr,
        string? secondaryCtaEn,
        string? highlight1Ar,
        string? highlight1En,
        string? highlight2Ar,
        string? highlight2En,
        string? highlight3Ar,
        string? highlight3En,
        string? highlight4Ar,
        string? highlight4En)
    {
        ApplyValues(
            backgroundImageUrl, overlayOpacity,
            eyebrowAr, eyebrowEn, titleAr, titleEn, subtitleAr, subtitleEn,
            primaryCtaAr, primaryCtaEn, secondaryCtaAr, secondaryCtaEn,
            highlight1Ar, highlight1En, highlight2Ar, highlight2En,
            highlight3Ar, highlight3En, highlight4Ar, highlight4En);
        UpdatedAtUtc = DateTime.UtcNow;
    }

    private void ApplyValues(
        string? backgroundImageUrl,
        int overlayOpacity,
        string? eyebrowAr,
        string? eyebrowEn,
        string? titleAr,
        string? titleEn,
        string? subtitleAr,
        string? subtitleEn,
        string? primaryCtaAr,
        string? primaryCtaEn,
        string? secondaryCtaAr,
        string? secondaryCtaEn,
        string? highlight1Ar,
        string? highlight1En,
        string? highlight2Ar,
        string? highlight2En,
        string? highlight3Ar,
        string? highlight3En,
        string? highlight4Ar,
        string? highlight4En)
    {
        BackgroundImageUrl = backgroundImageUrl?.Trim() ?? string.Empty;
        OverlayOpacity = Math.Clamp(overlayOpacity, 20, 92);

        EyebrowAr = eyebrowAr?.Trim() ?? string.Empty;
        EyebrowEn = eyebrowEn?.Trim() ?? string.Empty;
        TitleAr = titleAr?.Trim() ?? string.Empty;
        TitleEn = titleEn?.Trim() ?? string.Empty;
        SubtitleAr = subtitleAr?.Trim() ?? string.Empty;
        SubtitleEn = subtitleEn?.Trim() ?? string.Empty;
        PrimaryCtaAr = primaryCtaAr?.Trim() ?? string.Empty;
        PrimaryCtaEn = primaryCtaEn?.Trim() ?? string.Empty;
        SecondaryCtaAr = secondaryCtaAr?.Trim() ?? string.Empty;
        SecondaryCtaEn = secondaryCtaEn?.Trim() ?? string.Empty;
        Highlight1Ar = highlight1Ar?.Trim() ?? string.Empty;
        Highlight1En = highlight1En?.Trim() ?? string.Empty;
        Highlight2Ar = highlight2Ar?.Trim() ?? string.Empty;
        Highlight2En = highlight2En?.Trim() ?? string.Empty;
        Highlight3Ar = highlight3Ar?.Trim() ?? string.Empty;
        Highlight3En = highlight3En?.Trim() ?? string.Empty;
        Highlight4Ar = highlight4Ar?.Trim() ?? string.Empty;
        Highlight4En = highlight4En?.Trim() ?? string.Empty;
    }

    public void UpdateBackgroundVideo(string? backgroundVideoUrl)
    {
        BackgroundVideoUrl = string.IsNullOrWhiteSpace(backgroundVideoUrl)
            ? null
            : backgroundVideoUrl.Trim();
        UpdatedAtUtc = DateTime.UtcNow;
    }

    public void UpdateSectionTitles(
        string? servicesTagAr, string? servicesTagEn,
        string? servicesTitleAr, string? servicesTitleEn,
        string? servicesTitleHighlightAr, string? servicesTitleHighlightEn,
        string? servicesSubtitleAr, string? servicesSubtitleEn,
        string? methodologyTagAr, string? methodologyTagEn,
        string? methodologyTitleAr, string? methodologyTitleEn,
        string? methodologyTitleHighlightAr, string? methodologyTitleHighlightEn,
        string? methodologySubtitleAr, string? methodologySubtitleEn,
        string? projectsTagAr, string? projectsTagEn,
        string? projectsTitleAr, string? projectsTitleEn,
        string? projectsSubtitleAr, string? projectsSubtitleEn,
        string? aboutTagAr, string? aboutTagEn,
        string? aboutTitleAr, string? aboutTitleEn,
        string? aboutSubtitleAr, string? aboutSubtitleEn,
        string? ctaTitleAr, string? ctaTitleEn,
        string? ctaSubtitleAr, string? ctaSubtitleEn,
        string? ctaButtonAr, string? ctaButtonEn)
    {
        ServicesTagAr = servicesTagAr?.Trim() ?? string.Empty;
        ServicesTagEn = servicesTagEn?.Trim() ?? string.Empty;
        ServicesTitleAr = servicesTitleAr?.Trim() ?? string.Empty;
        ServicesTitleEn = servicesTitleEn?.Trim() ?? string.Empty;
        ServicesTitleHighlightAr = servicesTitleHighlightAr?.Trim() ?? string.Empty;
        ServicesTitleHighlightEn = servicesTitleHighlightEn?.Trim() ?? string.Empty;
        ServicesSubtitleAr = servicesSubtitleAr?.Trim() ?? string.Empty;
        ServicesSubtitleEn = servicesSubtitleEn?.Trim() ?? string.Empty;

        MethodologyTagAr = methodologyTagAr?.Trim() ?? string.Empty;
        MethodologyTagEn = methodologyTagEn?.Trim() ?? string.Empty;
        MethodologyTitleAr = methodologyTitleAr?.Trim() ?? string.Empty;
        MethodologyTitleEn = methodologyTitleEn?.Trim() ?? string.Empty;
        MethodologyTitleHighlightAr = methodologyTitleHighlightAr?.Trim() ?? string.Empty;
        MethodologyTitleHighlightEn = methodologyTitleHighlightEn?.Trim() ?? string.Empty;
        MethodologySubtitleAr = methodologySubtitleAr?.Trim() ?? string.Empty;
        MethodologySubtitleEn = methodologySubtitleEn?.Trim() ?? string.Empty;

        ProjectsTagAr = projectsTagAr?.Trim() ?? string.Empty;
        ProjectsTagEn = projectsTagEn?.Trim() ?? string.Empty;
        ProjectsTitleAr = projectsTitleAr?.Trim() ?? string.Empty;
        ProjectsTitleEn = projectsTitleEn?.Trim() ?? string.Empty;
        ProjectsSubtitleAr = projectsSubtitleAr?.Trim() ?? string.Empty;
        ProjectsSubtitleEn = projectsSubtitleEn?.Trim() ?? string.Empty;

        AboutTagAr = aboutTagAr?.Trim() ?? string.Empty;
        AboutTagEn = aboutTagEn?.Trim() ?? string.Empty;
        AboutTitleAr = aboutTitleAr?.Trim() ?? string.Empty;
        AboutTitleEn = aboutTitleEn?.Trim() ?? string.Empty;
        AboutSubtitleAr = aboutSubtitleAr?.Trim() ?? string.Empty;
        AboutSubtitleEn = aboutSubtitleEn?.Trim() ?? string.Empty;

        CtaTitleAr = ctaTitleAr?.Trim() ?? string.Empty;
        CtaTitleEn = ctaTitleEn?.Trim() ?? string.Empty;
        CtaSubtitleAr = ctaSubtitleAr?.Trim() ?? string.Empty;
        CtaSubtitleEn = ctaSubtitleEn?.Trim() ?? string.Empty;
        CtaButtonAr = ctaButtonAr?.Trim() ?? string.Empty;
        CtaButtonEn = ctaButtonEn?.Trim() ?? string.Empty;

        UpdatedAtUtc = DateTime.UtcNow;
    }

    public void UpdateVisibility(
        bool showServices,
        bool showProjects,
        bool showClients,
        bool showFounders,
        bool showContact,
        bool showPartners = true)
    {
        ShowServices = showServices;
        ShowProjects = showProjects;
        ShowClients = showClients;
        ShowPartners = showPartners;
        ShowFounders = showFounders;
        ShowContact = showContact;
        UpdatedAtUtc = DateTime.UtcNow;
    }

    public void UpdateHomeSectionsJson(string? json)
    {
        HomeSectionsJson = string.IsNullOrWhiteSpace(json) ? null : json.Trim();
        UpdatedAtUtc = DateTime.UtcNow;
    }
}
