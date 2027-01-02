using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Invox.Infrastructure.Persistence.Migrations;

/// <inheritdoc />
public partial class _20270102193938_RemoveSiteHeroSettingsColumnDefaults : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AlterColumn<string>(
            name: "ServicesTitleHighlightEn",
            table: "SiteHeroSettings",
            type: "nvarchar(120)",
            maxLength: 120,
            nullable: false,
            defaultValue: "",
            oldClrType: typeof(string),
            oldType: "nvarchar(120)",
            oldMaxLength: 120,
            oldDefaultValue: "Capabilities");

        migrationBuilder.AlterColumn<string>(
            name: "ServicesTitleHighlightAr",
            table: "SiteHeroSettings",
            type: "nvarchar(120)",
            maxLength: 120,
            nullable: false,
            defaultValue: "",
            oldClrType: typeof(string),
            oldType: "nvarchar(120)",
            oldMaxLength: 120,
            oldDefaultValue: "وتريّح بالك");

        migrationBuilder.AlterColumn<string>(
            name: "ServicesTitleEn",
            table: "SiteHeroSettings",
            type: "nvarchar(200)",
            maxLength: 200,
            nullable: false,
            defaultValue: "",
            oldClrType: typeof(string),
            oldType: "nvarchar(200)",
            oldMaxLength: 200,
            oldDefaultValue: "End-to-End Software Engineering");

        migrationBuilder.AlterColumn<string>(
            name: "ServicesTitleAr",
            table: "SiteHeroSettings",
            type: "nvarchar(200)",
            maxLength: 200,
            nullable: false,
            defaultValue: "",
            oldClrType: typeof(string),
            oldType: "nvarchar(200)",
            oldMaxLength: 200,
            oldDefaultValue: "خدماتنا اللي بتكبّر شغلك");

        migrationBuilder.AlterColumn<string>(
            name: "ServicesTagEn",
            table: "SiteHeroSettings",
            type: "nvarchar(120)",
            maxLength: 120,
            nullable: false,
            defaultValue: "",
            oldClrType: typeof(string),
            oldType: "nvarchar(120)",
            oldMaxLength: 120,
            oldDefaultValue: "Our Services");

        migrationBuilder.AlterColumn<string>(
            name: "ServicesTagAr",
            table: "SiteHeroSettings",
            type: "nvarchar(120)",
            maxLength: 120,
            nullable: false,
            defaultValue: "",
            oldClrType: typeof(string),
            oldType: "nvarchar(120)",
            oldMaxLength: 120,
            oldDefaultValue: "بنعملك إيه؟");

        migrationBuilder.AlterColumn<string>(
            name: "ServicesSubtitleEn",
            table: "SiteHeroSettings",
            type: "nvarchar(500)",
            maxLength: 500,
            nullable: false,
            defaultValue: "",
            oldClrType: typeof(string),
            oldType: "nvarchar(500)",
            oldMaxLength: 500,
            oldDefaultValue: "We architect and build robust software across five specialized domains, translating business goals into scalable technical reality.");

        migrationBuilder.AlterColumn<string>(
            name: "ServicesSubtitleAr",
            table: "SiteHeroSettings",
            type: "nvarchar(500)",
            maxLength: 500,
            nullable: false,
            defaultValue: "",
            oldClrType: typeof(string),
            oldType: "nvarchar(500)",
            oldMaxLength: 500,
            oldDefaultValue: "نصمم ونبني برمجيات متطورة عبر خمسة مجالات تقنية متخصصة، محولين رؤيتك التجارية إلى واقع تقني صلب وقابل للنمو.");

        migrationBuilder.AlterColumn<string>(
            name: "ProjectsTitleEn",
            table: "SiteHeroSettings",
            type: "nvarchar(200)",
            maxLength: 200,
            nullable: false,
            defaultValue: "",
            oldClrType: typeof(string),
            oldType: "nvarchar(200)",
            oldMaxLength: 200,
            oldDefaultValue: "Recent Production Deployments");

        migrationBuilder.AlterColumn<string>(
            name: "ProjectsTitleAr",
            table: "SiteHeroSettings",
            type: "nvarchar(200)",
            maxLength: 200,
            nullable: false,
            defaultValue: "",
            oldClrType: typeof(string),
            oldType: "nvarchar(200)",
            oldMaxLength: 200,
            oldDefaultValue: "مشاريع حقيقية شغّالة وبتجيب نتيجة");

        migrationBuilder.AlterColumn<string>(
            name: "ProjectsTagEn",
            table: "SiteHeroSettings",
            type: "nvarchar(120)",
            maxLength: 120,
            nullable: false,
            defaultValue: "",
            oldClrType: typeof(string),
            oldType: "nvarchar(120)",
            oldMaxLength: 120,
            oldDefaultValue: "Featured Work");

        migrationBuilder.AlterColumn<string>(
            name: "ProjectsTagAr",
            table: "SiteHeroSettings",
            type: "nvarchar(120)",
            maxLength: 120,
            nullable: false,
            defaultValue: "",
            oldClrType: typeof(string),
            oldType: "nvarchar(120)",
            oldMaxLength: 120,
            oldDefaultValue: "شغلنا على أرض الواقع");

        migrationBuilder.AlterColumn<string>(
            name: "ProjectsSubtitleEn",
            table: "SiteHeroSettings",
            type: "nvarchar(500)",
            maxLength: 500,
            nullable: false,
            defaultValue: "",
            oldClrType: typeof(string),
            oldType: "nvarchar(500)",
            oldMaxLength: 500,
            oldDefaultValue: "Explore real-world case studies demonstrating our engineering rigor, performance metrics, and commercial impact.");

        migrationBuilder.AlterColumn<string>(
            name: "ProjectsSubtitleAr",
            table: "SiteHeroSettings",
            type: "nvarchar(500)",
            maxLength: 500,
            nullable: false,
            defaultValue: "",
            oldClrType: typeof(string),
            oldType: "nvarchar(500)",
            oldMaxLength: 500,
            oldDefaultValue: "استكشف دراسات حالة واقعية تعكس عمقنا الهندسي، ومعايير أدائنا، والأثر التجاري الحقيقي الذي أحدثناه.");

        migrationBuilder.AlterColumn<string>(
            name: "MethodologyTitleHighlightEn",
            table: "SiteHeroSettings",
            type: "nvarchar(120)",
            maxLength: 120,
            nullable: false,
            defaultValue: "",
            oldClrType: typeof(string),
            oldType: "nvarchar(120)",
            oldMaxLength: 120,
            oldDefaultValue: "Full Operational Launch");

        migrationBuilder.AlterColumn<string>(
            name: "MethodologyTitleHighlightAr",
            table: "SiteHeroSettings",
            type: "nvarchar(120)",
            maxLength: 120,
            nullable: false,
            defaultValue: "",
            oldClrType: typeof(string),
            oldType: "nvarchar(120)",
            oldMaxLength: 120,
            oldDefaultValue: "يشتغل على أرض الواقع");

        migrationBuilder.AlterColumn<string>(
            name: "MethodologyTitleEn",
            table: "SiteHeroSettings",
            type: "nvarchar(200)",
            maxLength: 200,
            nullable: false,
            defaultValue: "",
            oldClrType: typeof(string),
            oldType: "nvarchar(200)",
            oldMaxLength: 200,
            oldDefaultValue: "From Concept to");

        migrationBuilder.AlterColumn<string>(
            name: "MethodologyTitleAr",
            table: "SiteHeroSettings",
            type: "nvarchar(200)",
            maxLength: 200,
            nullable: false,
            defaultValue: "",
            oldClrType: typeof(string),
            oldType: "nvarchar(200)",
            oldMaxLength: 200,
            oldDefaultValue: "من أول فكرة لحد ما مشروعك");

        migrationBuilder.AlterColumn<string>(
            name: "MethodologyTagEn",
            table: "SiteHeroSettings",
            type: "nvarchar(120)",
            maxLength: 120,
            nullable: false,
            defaultValue: "",
            oldClrType: typeof(string),
            oldType: "nvarchar(120)",
            oldMaxLength: 120,
            oldDefaultValue: "Engineering Methodology");

        migrationBuilder.AlterColumn<string>(
            name: "MethodologyTagAr",
            table: "SiteHeroSettings",
            type: "nvarchar(120)",
            maxLength: 120,
            nullable: false,
            defaultValue: "",
            oldClrType: typeof(string),
            oldType: "nvarchar(120)",
            oldMaxLength: 120,
            oldDefaultValue: "إزاي بنشتغل");

        migrationBuilder.AlterColumn<string>(
            name: "MethodologySubtitleEn",
            table: "SiteHeroSettings",
            type: "nvarchar(500)",
            maxLength: 500,
            nullable: false,
            defaultValue: "",
            oldClrType: typeof(string),
            oldType: "nvarchar(500)",
            oldMaxLength: 500,
            oldDefaultValue: "A structured, transparent workflow engineered for clarity, speed, and lasting business quality at every stage.");

        migrationBuilder.AlterColumn<string>(
            name: "MethodologySubtitleAr",
            table: "SiteHeroSettings",
            type: "nvarchar(500)",
            maxLength: 500,
            nullable: false,
            defaultValue: "",
            oldClrType: typeof(string),
            oldType: "nvarchar(500)",
            oldMaxLength: 500,
            oldDefaultValue: "نتبع مسار تنفيذ واضح يضمن الشفافية التامة، سرعة الإنجاز، وجودة عالية في كل مرحلة.");

        migrationBuilder.AlterColumn<string>(
            name: "CtaTitleEn",
            table: "SiteHeroSettings",
            type: "nvarchar(200)",
            maxLength: 200,
            nullable: false,
            defaultValue: "",
            oldClrType: typeof(string),
            oldType: "nvarchar(200)",
            oldMaxLength: 200,
            oldDefaultValue: "Ready to Turn Your Vision Into a Growing Business?");

        migrationBuilder.AlterColumn<string>(
            name: "CtaTitleAr",
            table: "SiteHeroSettings",
            type: "nvarchar(200)",
            maxLength: 200,
            nullable: false,
            defaultValue: "",
            oldClrType: typeof(string),
            oldType: "nvarchar(200)",
            oldMaxLength: 200,
            oldDefaultValue: "جاهز تبدأ مشروعك وتكبّر شغلك بثقة؟");

        migrationBuilder.AlterColumn<string>(
            name: "CtaSubtitleEn",
            table: "SiteHeroSettings",
            type: "nvarchar(500)",
            maxLength: 500,
            nullable: false,
            defaultValue: "",
            oldClrType: typeof(string),
            oldType: "nvarchar(500)",
            oldMaxLength: 500,
            oldDefaultValue: "Share your goals with our team and get a clear roadmap, realistic timeline, and dedicated support from day one.");

        migrationBuilder.AlterColumn<string>(
            name: "CtaSubtitleAr",
            table: "SiteHeroSettings",
            type: "nvarchar(500)",
            maxLength: 500,
            nullable: false,
            defaultValue: "",
            oldClrType: typeof(string),
            oldType: "nvarchar(500)",
            oldMaxLength: 500,
            oldDefaultValue: "شاركنا فكرتك الآن واحصل على استشارة واضحة وخطة تنفيذ عملية تناسب أهدافك وميزانيتك من اليوم الأول.");

        migrationBuilder.AlterColumn<string>(
            name: "CtaButtonEn",
            table: "SiteHeroSettings",
            type: "nvarchar(80)",
            maxLength: 80,
            nullable: false,
            defaultValue: "",
            oldClrType: typeof(string),
            oldType: "nvarchar(80)",
            oldMaxLength: 80,
            oldDefaultValue: "Start Your Project");

        migrationBuilder.AlterColumn<string>(
            name: "CtaButtonAr",
            table: "SiteHeroSettings",
            type: "nvarchar(80)",
            maxLength: 80,
            nullable: false,
            defaultValue: "",
            oldClrType: typeof(string),
            oldType: "nvarchar(80)",
            oldMaxLength: 80,
            oldDefaultValue: "ابدأ مشروعك الآن");

        migrationBuilder.AlterColumn<string>(
            name: "AboutTitleEn",
            table: "SiteHeroSettings",
            type: "nvarchar(200)",
            maxLength: 200,
            nullable: false,
            defaultValue: "",
            oldClrType: typeof(string),
            oldType: "nvarchar(200)",
            oldMaxLength: 200,
            oldDefaultValue: "Your Technology Partner for Sustainable Business Growth");

        migrationBuilder.AlterColumn<string>(
            name: "AboutTitleAr",
            table: "SiteHeroSettings",
            type: "nvarchar(200)",
            maxLength: 200,
            nullable: false,
            defaultValue: "",
            oldClrType: typeof(string),
            oldType: "nvarchar(200)",
            oldMaxLength: 200,
            oldDefaultValue: "شريكك التقني اللي يحوّل فكرتك لمشروع شغّال وبيكبر معاك");

        migrationBuilder.AlterColumn<string>(
            name: "AboutTagEn",
            table: "SiteHeroSettings",
            type: "nvarchar(120)",
            maxLength: 120,
            nullable: false,
            defaultValue: "",
            oldClrType: typeof(string),
            oldType: "nvarchar(120)",
            oldMaxLength: 120,
            oldDefaultValue: "About INVOX");

        migrationBuilder.AlterColumn<string>(
            name: "AboutTagAr",
            table: "SiteHeroSettings",
            type: "nvarchar(120)",
            maxLength: 120,
            nullable: false,
            defaultValue: "",
            oldClrType: typeof(string),
            oldType: "nvarchar(120)",
            oldMaxLength: 120,
            oldDefaultValue: "مين إحنا");

        migrationBuilder.AlterColumn<string>(
            name: "AboutSubtitleEn",
            table: "SiteHeroSettings",
            type: "nvarchar(600)",
            maxLength: 600,
            nullable: false,
            defaultValue: "",
            oldClrType: typeof(string),
            oldType: "nvarchar(600)",
            oldMaxLength: 600,
            oldDefaultValue: "At INVOX, your business growth comes first. We create smart digital products that boost sales, save your team hours every day, and deliver a smooth customer experience that sets you apart.");

        migrationBuilder.AlterColumn<string>(
            name: "AboutSubtitleAr",
            table: "SiteHeroSettings",
            type: "nvarchar(600)",
            maxLength: 600,
            nullable: false,
            defaultValue: "",
            oldClrType: typeof(string),
            oldType: "nvarchar(600)",
            oldMaxLength: 600,
            oldDefaultValue: "في إنفوكس، نركز على نجاح مشروعك قبل أي شيء — نبني معك حلولاً رقمية ذكية تضاعف مبيعاتك، توفر وقت فريقك، وتمنح عملاءك تجربة مريحة واحترافية تضعك دائماً في الصدارة.");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AlterColumn<string>(
            name: "ServicesTitleHighlightEn",
            table: "SiteHeroSettings",
            type: "nvarchar(120)",
            maxLength: 120,
            nullable: false,
            defaultValue: "Capabilities",
            oldClrType: typeof(string),
            oldType: "nvarchar(120)",
            oldMaxLength: 120,
            oldDefaultValue: "");

        migrationBuilder.AlterColumn<string>(
            name: "ServicesTitleHighlightAr",
            table: "SiteHeroSettings",
            type: "nvarchar(120)",
            maxLength: 120,
            nullable: false,
            defaultValue: "وتريّح بالك",
            oldClrType: typeof(string),
            oldType: "nvarchar(120)",
            oldMaxLength: 120,
            oldDefaultValue: "");

        migrationBuilder.AlterColumn<string>(
            name: "ServicesTitleEn",
            table: "SiteHeroSettings",
            type: "nvarchar(200)",
            maxLength: 200,
            nullable: false,
            defaultValue: "End-to-End Software Engineering",
            oldClrType: typeof(string),
            oldType: "nvarchar(200)",
            oldMaxLength: 200,
            oldDefaultValue: "");

        migrationBuilder.AlterColumn<string>(
            name: "ServicesTitleAr",
            table: "SiteHeroSettings",
            type: "nvarchar(200)",
            maxLength: 200,
            nullable: false,
            defaultValue: "خدماتنا اللي بتكبّر شغلك",
            oldClrType: typeof(string),
            oldType: "nvarchar(200)",
            oldMaxLength: 200,
            oldDefaultValue: "");

        migrationBuilder.AlterColumn<string>(
            name: "ServicesTagEn",
            table: "SiteHeroSettings",
            type: "nvarchar(120)",
            maxLength: 120,
            nullable: false,
            defaultValue: "Our Services",
            oldClrType: typeof(string),
            oldType: "nvarchar(120)",
            oldMaxLength: 120,
            oldDefaultValue: "");

        migrationBuilder.AlterColumn<string>(
            name: "ServicesTagAr",
            table: "SiteHeroSettings",
            type: "nvarchar(120)",
            maxLength: 120,
            nullable: false,
            defaultValue: "بنعملك إيه؟",
            oldClrType: typeof(string),
            oldType: "nvarchar(120)",
            oldMaxLength: 120,
            oldDefaultValue: "");

        migrationBuilder.AlterColumn<string>(
            name: "ServicesSubtitleEn",
            table: "SiteHeroSettings",
            type: "nvarchar(500)",
            maxLength: 500,
            nullable: false,
            defaultValue: "We architect and build robust software across five specialized domains, translating business goals into scalable technical reality.",
            oldClrType: typeof(string),
            oldType: "nvarchar(500)",
            oldMaxLength: 500,
            oldDefaultValue: "");

        migrationBuilder.AlterColumn<string>(
            name: "ServicesSubtitleAr",
            table: "SiteHeroSettings",
            type: "nvarchar(500)",
            maxLength: 500,
            nullable: false,
            defaultValue: "نصمم ونبني برمجيات متطورة عبر خمسة مجالات تقنية متخصصة، محولين رؤيتك التجارية إلى واقع تقني صلب وقابل للنمو.",
            oldClrType: typeof(string),
            oldType: "nvarchar(500)",
            oldMaxLength: 500,
            oldDefaultValue: "");

        migrationBuilder.AlterColumn<string>(
            name: "ProjectsTitleEn",
            table: "SiteHeroSettings",
            type: "nvarchar(200)",
            maxLength: 200,
            nullable: false,
            defaultValue: "Recent Production Deployments",
            oldClrType: typeof(string),
            oldType: "nvarchar(200)",
            oldMaxLength: 200,
            oldDefaultValue: "");

        migrationBuilder.AlterColumn<string>(
            name: "ProjectsTitleAr",
            table: "SiteHeroSettings",
            type: "nvarchar(200)",
            maxLength: 200,
            nullable: false,
            defaultValue: "مشاريع حقيقية شغّالة وبتجيب نتيجة",
            oldClrType: typeof(string),
            oldType: "nvarchar(200)",
            oldMaxLength: 200,
            oldDefaultValue: "");

        migrationBuilder.AlterColumn<string>(
            name: "ProjectsTagEn",
            table: "SiteHeroSettings",
            type: "nvarchar(120)",
            maxLength: 120,
            nullable: false,
            defaultValue: "Featured Work",
            oldClrType: typeof(string),
            oldType: "nvarchar(120)",
            oldMaxLength: 120,
            oldDefaultValue: "");

        migrationBuilder.AlterColumn<string>(
            name: "ProjectsTagAr",
            table: "SiteHeroSettings",
            type: "nvarchar(120)",
            maxLength: 120,
            nullable: false,
            defaultValue: "شغلنا على أرض الواقع",
            oldClrType: typeof(string),
            oldType: "nvarchar(120)",
            oldMaxLength: 120,
            oldDefaultValue: "");

        migrationBuilder.AlterColumn<string>(
            name: "ProjectsSubtitleEn",
            table: "SiteHeroSettings",
            type: "nvarchar(500)",
            maxLength: 500,
            nullable: false,
            defaultValue: "Explore real-world case studies demonstrating our engineering rigor, performance metrics, and commercial impact.",
            oldClrType: typeof(string),
            oldType: "nvarchar(500)",
            oldMaxLength: 500,
            oldDefaultValue: "");

        migrationBuilder.AlterColumn<string>(
            name: "ProjectsSubtitleAr",
            table: "SiteHeroSettings",
            type: "nvarchar(500)",
            maxLength: 500,
            nullable: false,
            defaultValue: "استكشف دراسات حالة واقعية تعكس عمقنا الهندسي، ومعايير أدائنا، والأثر التجاري الحقيقي الذي أحدثناه.",
            oldClrType: typeof(string),
            oldType: "nvarchar(500)",
            oldMaxLength: 500,
            oldDefaultValue: "");

        migrationBuilder.AlterColumn<string>(
            name: "MethodologyTitleHighlightEn",
            table: "SiteHeroSettings",
            type: "nvarchar(120)",
            maxLength: 120,
            nullable: false,
            defaultValue: "Full Operational Launch",
            oldClrType: typeof(string),
            oldType: "nvarchar(120)",
            oldMaxLength: 120,
            oldDefaultValue: "");

        migrationBuilder.AlterColumn<string>(
            name: "MethodologyTitleHighlightAr",
            table: "SiteHeroSettings",
            type: "nvarchar(120)",
            maxLength: 120,
            nullable: false,
            defaultValue: "يشتغل على أرض الواقع",
            oldClrType: typeof(string),
            oldType: "nvarchar(120)",
            oldMaxLength: 120,
            oldDefaultValue: "");

        migrationBuilder.AlterColumn<string>(
            name: "MethodologyTitleEn",
            table: "SiteHeroSettings",
            type: "nvarchar(200)",
            maxLength: 200,
            nullable: false,
            defaultValue: "From Concept to",
            oldClrType: typeof(string),
            oldType: "nvarchar(200)",
            oldMaxLength: 200,
            oldDefaultValue: "");

        migrationBuilder.AlterColumn<string>(
            name: "MethodologyTitleAr",
            table: "SiteHeroSettings",
            type: "nvarchar(200)",
            maxLength: 200,
            nullable: false,
            defaultValue: "من أول فكرة لحد ما مشروعك",
            oldClrType: typeof(string),
            oldType: "nvarchar(200)",
            oldMaxLength: 200,
            oldDefaultValue: "");

        migrationBuilder.AlterColumn<string>(
            name: "MethodologyTagEn",
            table: "SiteHeroSettings",
            type: "nvarchar(120)",
            maxLength: 120,
            nullable: false,
            defaultValue: "Engineering Methodology",
            oldClrType: typeof(string),
            oldType: "nvarchar(120)",
            oldMaxLength: 120,
            oldDefaultValue: "");

        migrationBuilder.AlterColumn<string>(
            name: "MethodologyTagAr",
            table: "SiteHeroSettings",
            type: "nvarchar(120)",
            maxLength: 120,
            nullable: false,
            defaultValue: "إزاي بنشتغل",
            oldClrType: typeof(string),
            oldType: "nvarchar(120)",
            oldMaxLength: 120,
            oldDefaultValue: "");

        migrationBuilder.AlterColumn<string>(
            name: "MethodologySubtitleEn",
            table: "SiteHeroSettings",
            type: "nvarchar(500)",
            maxLength: 500,
            nullable: false,
            defaultValue: "A structured, transparent workflow engineered for clarity, speed, and lasting business quality at every stage.",
            oldClrType: typeof(string),
            oldType: "nvarchar(500)",
            oldMaxLength: 500,
            oldDefaultValue: "");

        migrationBuilder.AlterColumn<string>(
            name: "MethodologySubtitleAr",
            table: "SiteHeroSettings",
            type: "nvarchar(500)",
            maxLength: 500,
            nullable: false,
            defaultValue: "نتبع مسار تنفيذ واضح يضمن الشفافية التامة، سرعة الإنجاز، وجودة عالية في كل مرحلة.",
            oldClrType: typeof(string),
            oldType: "nvarchar(500)",
            oldMaxLength: 500,
            oldDefaultValue: "");

        migrationBuilder.AlterColumn<string>(
            name: "CtaTitleEn",
            table: "SiteHeroSettings",
            type: "nvarchar(200)",
            maxLength: 200,
            nullable: false,
            defaultValue: "Ready to Turn Your Vision Into a Growing Business?",
            oldClrType: typeof(string),
            oldType: "nvarchar(200)",
            oldMaxLength: 200,
            oldDefaultValue: "");

        migrationBuilder.AlterColumn<string>(
            name: "CtaTitleAr",
            table: "SiteHeroSettings",
            type: "nvarchar(200)",
            maxLength: 200,
            nullable: false,
            defaultValue: "جاهز تبدأ مشروعك وتكبّر شغلك بثقة؟",
            oldClrType: typeof(string),
            oldType: "nvarchar(200)",
            oldMaxLength: 200,
            oldDefaultValue: "");

        migrationBuilder.AlterColumn<string>(
            name: "CtaSubtitleEn",
            table: "SiteHeroSettings",
            type: "nvarchar(500)",
            maxLength: 500,
            nullable: false,
            defaultValue: "Share your goals with our team and get a clear roadmap, realistic timeline, and dedicated support from day one.",
            oldClrType: typeof(string),
            oldType: "nvarchar(500)",
            oldMaxLength: 500,
            oldDefaultValue: "");

        migrationBuilder.AlterColumn<string>(
            name: "CtaSubtitleAr",
            table: "SiteHeroSettings",
            type: "nvarchar(500)",
            maxLength: 500,
            nullable: false,
            defaultValue: "شاركنا فكرتك الآن واحصل على استشارة واضحة وخطة تنفيذ عملية تناسب أهدافك وميزانيتك من اليوم الأول.",
            oldClrType: typeof(string),
            oldType: "nvarchar(500)",
            oldMaxLength: 500,
            oldDefaultValue: "");

        migrationBuilder.AlterColumn<string>(
            name: "CtaButtonEn",
            table: "SiteHeroSettings",
            type: "nvarchar(80)",
            maxLength: 80,
            nullable: false,
            defaultValue: "Start Your Project",
            oldClrType: typeof(string),
            oldType: "nvarchar(80)",
            oldMaxLength: 80,
            oldDefaultValue: "");

        migrationBuilder.AlterColumn<string>(
            name: "CtaButtonAr",
            table: "SiteHeroSettings",
            type: "nvarchar(80)",
            maxLength: 80,
            nullable: false,
            defaultValue: "ابدأ مشروعك الآن",
            oldClrType: typeof(string),
            oldType: "nvarchar(80)",
            oldMaxLength: 80,
            oldDefaultValue: "");

        migrationBuilder.AlterColumn<string>(
            name: "AboutTitleEn",
            table: "SiteHeroSettings",
            type: "nvarchar(200)",
            maxLength: 200,
            nullable: false,
            defaultValue: "Your Technology Partner for Sustainable Business Growth",
            oldClrType: typeof(string),
            oldType: "nvarchar(200)",
            oldMaxLength: 200,
            oldDefaultValue: "");

        migrationBuilder.AlterColumn<string>(
            name: "AboutTitleAr",
            table: "SiteHeroSettings",
            type: "nvarchar(200)",
            maxLength: 200,
            nullable: false,
            defaultValue: "شريكك التقني اللي يحوّل فكرتك لمشروع شغّال وبيكبر معاك",
            oldClrType: typeof(string),
            oldType: "nvarchar(200)",
            oldMaxLength: 200,
            oldDefaultValue: "");

        migrationBuilder.AlterColumn<string>(
            name: "AboutTagEn",
            table: "SiteHeroSettings",
            type: "nvarchar(120)",
            maxLength: 120,
            nullable: false,
            defaultValue: "About INVOX",
            oldClrType: typeof(string),
            oldType: "nvarchar(120)",
            oldMaxLength: 120,
            oldDefaultValue: "");

        migrationBuilder.AlterColumn<string>(
            name: "AboutTagAr",
            table: "SiteHeroSettings",
            type: "nvarchar(120)",
            maxLength: 120,
            nullable: false,
            defaultValue: "مين إحنا",
            oldClrType: typeof(string),
            oldType: "nvarchar(120)",
            oldMaxLength: 120,
            oldDefaultValue: "");

        migrationBuilder.AlterColumn<string>(
            name: "AboutSubtitleEn",
            table: "SiteHeroSettings",
            type: "nvarchar(600)",
            maxLength: 600,
            nullable: false,
            defaultValue: "At INVOX, your business growth comes first. We create smart digital products that boost sales, save your team hours every day, and deliver a smooth customer experience that sets you apart.",
            oldClrType: typeof(string),
            oldType: "nvarchar(600)",
            oldMaxLength: 600,
            oldDefaultValue: "");

        migrationBuilder.AlterColumn<string>(
            name: "AboutSubtitleAr",
            table: "SiteHeroSettings",
            type: "nvarchar(600)",
            maxLength: 600,
            nullable: false,
            defaultValue: "في إنفوكس، نركز على نجاح مشروعك قبل أي شيء — نبني معك حلولاً رقمية ذكية تضاعف مبيعاتك، توفر وقت فريقك، وتمنح عملاءك تجربة مريحة واحترافية تضعك دائماً في الصدارة.",
            oldClrType: typeof(string),
            oldType: "nvarchar(600)",
            oldMaxLength: 600,
            oldDefaultValue: "");
    }
}
