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

    // --- Home Page Section Titles Defaults ---
    public const string DefaultServicesTagAr = "بنعملك إيه؟";
    public const string DefaultServicesTagEn = "Our Services";
    public const string DefaultServicesTitleAr = "خدماتنا اللي بتكبّر شغلك";
    public const string DefaultServicesTitleEn = "End-to-End Software Engineering";
    public const string DefaultServicesTitleHighlightAr = "وتريّح بالك";
    public const string DefaultServicesTitleHighlightEn = "Capabilities";
    public const string DefaultServicesSubtitleAr = "نصمم ونبني برمجيات متطورة عبر خمسة مجالات تقنية متخصصة، محولين رؤيتك التجارية إلى واقع تقني صلب وقابل للنمو.";
    public const string DefaultServicesSubtitleEn = "We architect and build robust software across five specialized domains, translating business goals into scalable technical reality.";

    public const string DefaultMethodologyTagAr = "إزاي بنشتغل";
    public const string DefaultMethodologyTagEn = "Engineering Methodology";
    public const string DefaultMethodologyTitleAr = "من أول فكرة لحد ما مشروعك";
    public const string DefaultMethodologyTitleEn = "From Concept to";
    public const string DefaultMethodologyTitleHighlightAr = "يشتغل على أرض الواقع";
    public const string DefaultMethodologyTitleHighlightEn = "Full Operational Launch";
    public const string DefaultMethodologySubtitleAr = "نتبع مسار تنفيذ واضح يضمن الشفافية التامة، سرعة الإنجاز، وجودة عالية في كل مرحلة.";
    public const string DefaultMethodologySubtitleEn = "A structured, transparent workflow engineered for clarity, speed, and lasting business quality at every stage.";

    public const string DefaultProjectsTagAr = "شغلنا على أرض الواقع";
    public const string DefaultProjectsTagEn = "Featured Work";
    public const string DefaultProjectsTitleAr = "مشاريع حقيقية شغّالة وبتجيب نتيجة";
    public const string DefaultProjectsTitleEn = "Recent Production Deployments";
    public const string DefaultProjectsSubtitleAr = "استكشف دراسات حالة واقعية تعكس عمقنا الهندسي، ومعايير أدائنا، والأثر التجاري الحقيقي الذي أحدثناه.";
    public const string DefaultProjectsSubtitleEn = "Explore real-world case studies demonstrating our engineering rigor, performance metrics, and commercial impact.";

    public const string DefaultAboutTagAr = "مين إحنا";
    public const string DefaultAboutTagEn = "About INVOX";
    public const string DefaultAboutTitleAr = "شريكك التقني اللي يحوّل فكرتك لمشروع شغّال وبيكبر معاك";
    public const string DefaultAboutTitleEn = "Your Technology Partner for Sustainable Business Growth";
    public const string DefaultAboutSubtitleAr = "في إنفوكس، نركز على نجاح مشروعك قبل أي شيء — نبني معك حلولاً رقمية ذكية تضاعف مبيعاتك، توفر وقت فريقك، وتمنح عملاءك تجربة مريحة واحترافية تضعك دائماً في الصدارة.";
    public const string DefaultAboutSubtitleEn = "At INVOX, your business growth comes first. We create smart digital products that boost sales, save your team hours every day, and deliver a smooth customer experience that sets you apart.";

    public const string DefaultCtaTitleAr = "جاهز تبدأ مشروعك وتكبّر شغلك بثقة؟";
    public const string DefaultCtaTitleEn = "Ready to Turn Your Vision Into a Growing Business?";
    public const string DefaultCtaSubtitleAr = "شاركنا فكرتك الآن واحصل على استشارة واضحة وخطة تنفيذ عملية تناسب أهدافك وميزانيتك من اليوم الأول.";
    public const string DefaultCtaSubtitleEn = "Share your goals with our team and get a clear roadmap, realistic timeline, and dedicated support from day one.";
    public const string DefaultCtaButtonAr = "ابدأ مشروعك الآن";
    public const string DefaultCtaButtonEn = "Start Your Project";

    public string BackgroundImageUrl { get; private set; } = DefaultBackgroundImageUrl;
    public string? BackgroundVideoUrl { get; private set; }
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

    // --- Editable Home Page Section Titles ---
    public string ServicesTagAr { get; private set; } = DefaultServicesTagAr;
    public string ServicesTagEn { get; private set; } = DefaultServicesTagEn;
    public string ServicesTitleAr { get; private set; } = DefaultServicesTitleAr;
    public string ServicesTitleEn { get; private set; } = DefaultServicesTitleEn;
    public string ServicesTitleHighlightAr { get; private set; } = DefaultServicesTitleHighlightAr;
    public string ServicesTitleHighlightEn { get; private set; } = DefaultServicesTitleHighlightEn;
    public string ServicesSubtitleAr { get; private set; } = DefaultServicesSubtitleAr;
    public string ServicesSubtitleEn { get; private set; } = DefaultServicesSubtitleEn;

    public string MethodologyTagAr { get; private set; } = DefaultMethodologyTagAr;
    public string MethodologyTagEn { get; private set; } = DefaultMethodologyTagEn;
    public string MethodologyTitleAr { get; private set; } = DefaultMethodologyTitleAr;
    public string MethodologyTitleEn { get; private set; } = DefaultMethodologyTitleEn;
    public string MethodologyTitleHighlightAr { get; private set; } = DefaultMethodologyTitleHighlightAr;
    public string MethodologyTitleHighlightEn { get; private set; } = DefaultMethodologyTitleHighlightEn;
    public string MethodologySubtitleAr { get; private set; } = DefaultMethodologySubtitleAr;
    public string MethodologySubtitleEn { get; private set; } = DefaultMethodologySubtitleEn;

    public string ProjectsTagAr { get; private set; } = DefaultProjectsTagAr;
    public string ProjectsTagEn { get; private set; } = DefaultProjectsTagEn;
    public string ProjectsTitleAr { get; private set; } = DefaultProjectsTitleAr;
    public string ProjectsTitleEn { get; private set; } = DefaultProjectsTitleEn;
    public string ProjectsSubtitleAr { get; private set; } = DefaultProjectsSubtitleAr;
    public string ProjectsSubtitleEn { get; private set; } = DefaultProjectsSubtitleEn;

    public string AboutTagAr { get; private set; } = DefaultAboutTagAr;
    public string AboutTagEn { get; private set; } = DefaultAboutTagEn;
    public string AboutTitleAr { get; private set; } = DefaultAboutTitleAr;
    public string AboutTitleEn { get; private set; } = DefaultAboutTitleEn;
    public string AboutSubtitleAr { get; private set; } = DefaultAboutSubtitleAr;
    public string AboutSubtitleEn { get; private set; } = DefaultAboutSubtitleEn;

    public string CtaTitleAr { get; private set; } = DefaultCtaTitleAr;
    public string CtaTitleEn { get; private set; } = DefaultCtaTitleEn;
    public string CtaSubtitleAr { get; private set; } = DefaultCtaSubtitleAr;
    public string CtaSubtitleEn { get; private set; } = DefaultCtaSubtitleEn;
    public string CtaButtonAr { get; private set; } = DefaultCtaButtonAr;
    public string CtaButtonEn { get; private set; } = DefaultCtaButtonEn;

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
        ServicesTagAr = OrFallback(servicesTagAr, DefaultServicesTagAr);
        ServicesTagEn = OrFallback(servicesTagEn, DefaultServicesTagEn);
        ServicesTitleAr = OrFallback(servicesTitleAr, DefaultServicesTitleAr);
        ServicesTitleEn = OrFallback(servicesTitleEn, DefaultServicesTitleEn);
        ServicesTitleHighlightAr = servicesTitleHighlightAr?.Trim() ?? string.Empty;
        ServicesTitleHighlightEn = servicesTitleHighlightEn?.Trim() ?? string.Empty;
        ServicesSubtitleAr = OrFallback(servicesSubtitleAr, DefaultServicesSubtitleAr);
        ServicesSubtitleEn = OrFallback(servicesSubtitleEn, DefaultServicesSubtitleEn);

        MethodologyTagAr = OrFallback(methodologyTagAr, DefaultMethodologyTagAr);
        MethodologyTagEn = OrFallback(methodologyTagEn, DefaultMethodologyTagEn);
        MethodologyTitleAr = OrFallback(methodologyTitleAr, DefaultMethodologyTitleAr);
        MethodologyTitleEn = OrFallback(methodologyTitleEn, DefaultMethodologyTitleEn);
        MethodologyTitleHighlightAr = methodologyTitleHighlightAr?.Trim() ?? string.Empty;
        MethodologyTitleHighlightEn = methodologyTitleHighlightEn?.Trim() ?? string.Empty;
        MethodologySubtitleAr = OrFallback(methodologySubtitleAr, DefaultMethodologySubtitleAr);
        MethodologySubtitleEn = OrFallback(methodologySubtitleEn, DefaultMethodologySubtitleEn);

        ProjectsTagAr = OrFallback(projectsTagAr, DefaultProjectsTagAr);
        ProjectsTagEn = OrFallback(projectsTagEn, DefaultProjectsTagEn);
        ProjectsTitleAr = OrFallback(projectsTitleAr, DefaultProjectsTitleAr);
        ProjectsTitleEn = OrFallback(projectsTitleEn, DefaultProjectsTitleEn);
        ProjectsSubtitleAr = OrFallback(projectsSubtitleAr, DefaultProjectsSubtitleAr);
        ProjectsSubtitleEn = OrFallback(projectsSubtitleEn, DefaultProjectsSubtitleEn);

        AboutTagAr = OrFallback(aboutTagAr, DefaultAboutTagAr);
        AboutTagEn = OrFallback(aboutTagEn, DefaultAboutTagEn);
        AboutTitleAr = OrFallback(aboutTitleAr, DefaultAboutTitleAr);
        AboutTitleEn = OrFallback(aboutTitleEn, DefaultAboutTitleEn);
        AboutSubtitleAr = OrFallback(aboutSubtitleAr, DefaultAboutSubtitleAr);
        AboutSubtitleEn = OrFallback(aboutSubtitleEn, DefaultAboutSubtitleEn);

        CtaTitleAr = OrFallback(ctaTitleAr, DefaultCtaTitleAr);
        CtaTitleEn = OrFallback(ctaTitleEn, DefaultCtaTitleEn);
        CtaSubtitleAr = OrFallback(ctaSubtitleAr, DefaultCtaSubtitleAr);
        CtaSubtitleEn = OrFallback(ctaSubtitleEn, DefaultCtaSubtitleEn);
        CtaButtonAr = OrFallback(ctaButtonAr, DefaultCtaButtonAr);
        CtaButtonEn = OrFallback(ctaButtonEn, DefaultCtaButtonEn);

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

    private static string OrFallback(string? value, string fallback)
        => string.IsNullOrWhiteSpace(value) ? fallback : value.Trim();
}
