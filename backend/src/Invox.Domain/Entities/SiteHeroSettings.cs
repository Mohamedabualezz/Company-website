using Invox.Domain.Common;

namespace Invox.Domain.Entities;

/// <summary>
/// Stores the editable background image, overlay opacity, and bilingual text content
/// for the public home page Hero Section.
/// </summary>
public class SiteHeroSettings : BaseEntity, IAggregateRoot
{
    public const string DefaultBackgroundImageUrl = "assets/images/hero/hero-bg.jpg";
    public const int DefaultOverlayOpacity = 72;

    public const string DefaultEyebrowAr = "شريكك التقني للنمو والنجاح";
    public const string DefaultEyebrowEn = "Your Tech Partner for Growth";

    public const string DefaultTitleAr = "نبني برمجيات مخصصة تنمّي أعمالك";
    public const string DefaultTitleEn = "Custom Software Built to Grow Your Business";

    public const string DefaultSubtitleAr = "في إنفوكس، نحوّل أفكارك إلى منصات رقمية سريعة وآمنة وقابلة للتوسع، لتدير أعمالك بكفاءة أعلى وتقدّم تجربة استثنائية لعملائك.";
    public const string DefaultSubtitleEn = "At INVOX, we turn your ideas into fast, secure, and scalable digital platforms that streamline operations and deliver an exceptional experience for your customers.";

    public const string DefaultPrimaryCtaAr = "ابدأ مشروعك";
    public const string DefaultPrimaryCtaEn = "Start a Project";

    public const string DefaultSecondaryCtaAr = "شاهد مشاريعنا";
    public const string DefaultSecondaryCtaEn = "View Our Projects";

    public const string DefaultHighlight1Ar = "شغل مضمون وأمان كامل";
    public const string DefaultHighlight1En = "Reliable & Secure";

    public const string DefaultHighlight2Ar = "سرعة عالية وأداء سلس";
    public const string DefaultHighlight2En = "Fast & High Performance";

    public const string DefaultHighlight3Ar = "تكبر معاك وقت ما تكبر";
    public const string DefaultHighlight3En = "Built to Scale";

    public const string DefaultHighlight4Ar = "معاك في الدعم علطول";
    public const string DefaultHighlight4En = "Ongoing Support";

    public string BackgroundImageUrl { get; private set; } = DefaultBackgroundImageUrl;
    public int OverlayOpacity { get; private set; } = DefaultOverlayOpacity;

    public string EyebrowAr { get; private set; } = DefaultEyebrowAr;
    public string EyebrowEn { get; private set; } = DefaultEyebrowEn;

    public string TitleAr { get; private set; } = DefaultTitleAr;
    public string TitleEn { get; private set; } = DefaultTitleEn;

    public string SubtitleAr { get; private set; } = DefaultSubtitleAr;
    public string SubtitleEn { get; private set; } = DefaultSubtitleEn;

    public string PrimaryCtaAr { get; private set; } = DefaultPrimaryCtaAr;
    public string PrimaryCtaEn { get; private set; } = DefaultPrimaryCtaEn;

    public string SecondaryCtaAr { get; private set; } = DefaultSecondaryCtaAr;
    public string SecondaryCtaEn { get; private set; } = DefaultSecondaryCtaEn;

    public string Highlight1Ar { get; private set; } = DefaultHighlight1Ar;
    public string Highlight1En { get; private set; } = DefaultHighlight1En;

    public string Highlight2Ar { get; private set; } = DefaultHighlight2Ar;
    public string Highlight2En { get; private set; } = DefaultHighlight2En;

    public string Highlight3Ar { get; private set; } = DefaultHighlight3Ar;
    public string Highlight3En { get; private set; } = DefaultHighlight3En;

    public string Highlight4Ar { get; private set; } = DefaultHighlight4Ar;
    public string Highlight4En { get; private set; } = DefaultHighlight4En;

    // Required for EF Core
    private SiteHeroSettings() { }

    public SiteHeroSettings(
        string? backgroundImageUrl,
        int overlayOpacity,
        string eyebrowAr,
        string eyebrowEn,
        string titleAr,
        string titleEn,
        string subtitleAr,
        string subtitleEn,
        string primaryCtaAr,
        string primaryCtaEn,
        string secondaryCtaAr,
        string secondaryCtaEn,
        string highlight1Ar,
        string highlight1En,
        string highlight2Ar,
        string highlight2En,
        string highlight3Ar,
        string highlight3En,
        string highlight4Ar,
        string highlight4En)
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
        string eyebrowAr,
        string eyebrowEn,
        string titleAr,
        string titleEn,
        string subtitleAr,
        string subtitleEn,
        string primaryCtaAr,
        string primaryCtaEn,
        string secondaryCtaAr,
        string secondaryCtaEn,
        string highlight1Ar,
        string highlight1En,
        string highlight2Ar,
        string highlight2En,
        string highlight3Ar,
        string highlight3En,
        string highlight4Ar,
        string highlight4En)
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
        string eyebrowAr,
        string eyebrowEn,
        string titleAr,
        string titleEn,
        string subtitleAr,
        string subtitleEn,
        string primaryCtaAr,
        string primaryCtaEn,
        string secondaryCtaAr,
        string secondaryCtaEn,
        string highlight1Ar,
        string highlight1En,
        string highlight2Ar,
        string highlight2En,
        string highlight3Ar,
        string highlight3En,
        string highlight4Ar,
        string highlight4En)
    {
        BackgroundImageUrl = string.IsNullOrWhiteSpace(backgroundImageUrl)
            ? DefaultBackgroundImageUrl
            : backgroundImageUrl.Trim();
        OverlayOpacity = Math.Clamp(overlayOpacity, 20, 92);

        EyebrowAr = eyebrowAr.Trim();
        EyebrowEn = eyebrowEn.Trim();
        TitleAr = titleAr.Trim();
        TitleEn = titleEn.Trim();
        SubtitleAr = subtitleAr.Trim();
        SubtitleEn = subtitleEn.Trim();
        PrimaryCtaAr = primaryCtaAr.Trim();
        PrimaryCtaEn = primaryCtaEn.Trim();
        SecondaryCtaAr = secondaryCtaAr.Trim();
        SecondaryCtaEn = secondaryCtaEn.Trim();
        Highlight1Ar = highlight1Ar.Trim();
        Highlight1En = highlight1En.Trim();
        Highlight2Ar = highlight2Ar.Trim();
        Highlight2En = highlight2En.Trim();
        Highlight3Ar = highlight3Ar.Trim();
        Highlight3En = highlight3En.Trim();
        Highlight4Ar = highlight4Ar.Trim();
        Highlight4En = highlight4En.Trim();
    }
}
