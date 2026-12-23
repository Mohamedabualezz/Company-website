using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Invox.Infrastructure.Persistence.Migrations;

/// <inheritdoc />
public partial class _20261223224046_AddHomeSectionTitlesToSiteHeroSettings : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<string>(
            name: "AboutSubtitleAr",
            table: "SiteHeroSettings",
            type: "nvarchar(600)",
            maxLength: 600,
            nullable: false,
            defaultValue: "في إنفوكس، نركز على نجاح مشروعك قبل أي شيء — نبني معك حلولاً رقمية ذكية تضاعف مبيعاتك، توفر وقت فريقك، وتمنح عملاءك تجربة مريحة واحترافية تضعك دائماً في الصدارة.");

        migrationBuilder.AddColumn<string>(
            name: "AboutSubtitleEn",
            table: "SiteHeroSettings",
            type: "nvarchar(600)",
            maxLength: 600,
            nullable: false,
            defaultValue: "At INVOX, your business growth comes first. We create smart digital products that boost sales, save your team hours every day, and deliver a smooth customer experience that sets you apart.");

        migrationBuilder.AddColumn<string>(
            name: "AboutTagAr",
            table: "SiteHeroSettings",
            type: "nvarchar(120)",
            maxLength: 120,
            nullable: false,
            defaultValue: "مين إحنا");

        migrationBuilder.AddColumn<string>(
            name: "AboutTagEn",
            table: "SiteHeroSettings",
            type: "nvarchar(120)",
            maxLength: 120,
            nullable: false,
            defaultValue: "About INVOX");

        migrationBuilder.AddColumn<string>(
            name: "AboutTitleAr",
            table: "SiteHeroSettings",
            type: "nvarchar(200)",
            maxLength: 200,
            nullable: false,
            defaultValue: "شريكك التقني اللي يحوّل فكرتك لمشروع شغّال وبيكبر معاك");

        migrationBuilder.AddColumn<string>(
            name: "AboutTitleEn",
            table: "SiteHeroSettings",
            type: "nvarchar(200)",
            maxLength: 200,
            nullable: false,
            defaultValue: "Your Technology Partner for Sustainable Business Growth");

        migrationBuilder.AddColumn<string>(
            name: "CtaButtonAr",
            table: "SiteHeroSettings",
            type: "nvarchar(80)",
            maxLength: 80,
            nullable: false,
            defaultValue: "ابدأ مشروعك الآن");

        migrationBuilder.AddColumn<string>(
            name: "CtaButtonEn",
            table: "SiteHeroSettings",
            type: "nvarchar(80)",
            maxLength: 80,
            nullable: false,
            defaultValue: "Start Your Project");

        migrationBuilder.AddColumn<string>(
            name: "CtaSubtitleAr",
            table: "SiteHeroSettings",
            type: "nvarchar(500)",
            maxLength: 500,
            nullable: false,
            defaultValue: "شاركنا فكرتك الآن واحصل على استشارة واضحة وخطة تنفيذ عملية تناسب أهدافك وميزانيتك من اليوم الأول.");

        migrationBuilder.AddColumn<string>(
            name: "CtaSubtitleEn",
            table: "SiteHeroSettings",
            type: "nvarchar(500)",
            maxLength: 500,
            nullable: false,
            defaultValue: "Share your goals with our team and get a clear roadmap, realistic timeline, and dedicated support from day one.");

        migrationBuilder.AddColumn<string>(
            name: "CtaTitleAr",
            table: "SiteHeroSettings",
            type: "nvarchar(200)",
            maxLength: 200,
            nullable: false,
            defaultValue: "جاهز تبدأ مشروعك وتكبّر شغلك بثقة؟");

        migrationBuilder.AddColumn<string>(
            name: "CtaTitleEn",
            table: "SiteHeroSettings",
            type: "nvarchar(200)",
            maxLength: 200,
            nullable: false,
            defaultValue: "Ready to Turn Your Vision Into a Growing Business?");

        migrationBuilder.AddColumn<string>(
            name: "MethodologySubtitleAr",
            table: "SiteHeroSettings",
            type: "nvarchar(500)",
            maxLength: 500,
            nullable: false,
            defaultValue: "نتبع مسار تنفيذ واضح يضمن الشفافية التامة، سرعة الإنجاز، وجودة عالية في كل مرحلة.");

        migrationBuilder.AddColumn<string>(
            name: "MethodologySubtitleEn",
            table: "SiteHeroSettings",
            type: "nvarchar(500)",
            maxLength: 500,
            nullable: false,
            defaultValue: "A structured, transparent workflow engineered for clarity, speed, and lasting business quality at every stage.");

        migrationBuilder.AddColumn<string>(
            name: "MethodologyTagAr",
            table: "SiteHeroSettings",
            type: "nvarchar(120)",
            maxLength: 120,
            nullable: false,
            defaultValue: "إزاي بنشتغل");

        migrationBuilder.AddColumn<string>(
            name: "MethodologyTagEn",
            table: "SiteHeroSettings",
            type: "nvarchar(120)",
            maxLength: 120,
            nullable: false,
            defaultValue: "Engineering Methodology");

        migrationBuilder.AddColumn<string>(
            name: "MethodologyTitleAr",
            table: "SiteHeroSettings",
            type: "nvarchar(200)",
            maxLength: 200,
            nullable: false,
            defaultValue: "من أول فكرة لحد ما مشروعك");

        migrationBuilder.AddColumn<string>(
            name: "MethodologyTitleEn",
            table: "SiteHeroSettings",
            type: "nvarchar(200)",
            maxLength: 200,
            nullable: false,
            defaultValue: "From Concept to");

        migrationBuilder.AddColumn<string>(
            name: "MethodologyTitleHighlightAr",
            table: "SiteHeroSettings",
            type: "nvarchar(120)",
            maxLength: 120,
            nullable: false,
            defaultValue: "يشتغل على أرض الواقع");

        migrationBuilder.AddColumn<string>(
            name: "MethodologyTitleHighlightEn",
            table: "SiteHeroSettings",
            type: "nvarchar(120)",
            maxLength: 120,
            nullable: false,
            defaultValue: "Full Operational Launch");

        migrationBuilder.AddColumn<string>(
            name: "ProjectsSubtitleAr",
            table: "SiteHeroSettings",
            type: "nvarchar(500)",
            maxLength: 500,
            nullable: false,
            defaultValue: "استكشف دراسات حالة واقعية تعكس عمقنا الهندسي، ومعايير أدائنا، والأثر التجاري الحقيقي الذي أحدثناه.");

        migrationBuilder.AddColumn<string>(
            name: "ProjectsSubtitleEn",
            table: "SiteHeroSettings",
            type: "nvarchar(500)",
            maxLength: 500,
            nullable: false,
            defaultValue: "Explore real-world case studies demonstrating our engineering rigor, performance metrics, and commercial impact.");

        migrationBuilder.AddColumn<string>(
            name: "ProjectsTagAr",
            table: "SiteHeroSettings",
            type: "nvarchar(120)",
            maxLength: 120,
            nullable: false,
            defaultValue: "شغلنا على أرض الواقع");

        migrationBuilder.AddColumn<string>(
            name: "ProjectsTagEn",
            table: "SiteHeroSettings",
            type: "nvarchar(120)",
            maxLength: 120,
            nullable: false,
            defaultValue: "Featured Work");

        migrationBuilder.AddColumn<string>(
            name: "ProjectsTitleAr",
            table: "SiteHeroSettings",
            type: "nvarchar(200)",
            maxLength: 200,
            nullable: false,
            defaultValue: "مشاريع حقيقية شغّالة وبتجيب نتيجة");

        migrationBuilder.AddColumn<string>(
            name: "ProjectsTitleEn",
            table: "SiteHeroSettings",
            type: "nvarchar(200)",
            maxLength: 200,
            nullable: false,
            defaultValue: "Recent Production Deployments");

        migrationBuilder.AddColumn<string>(
            name: "ServicesSubtitleAr",
            table: "SiteHeroSettings",
            type: "nvarchar(500)",
            maxLength: 500,
            nullable: false,
            defaultValue: "نصمم ونبني برمجيات متطورة عبر خمسة مجالات تقنية متخصصة، محولين رؤيتك التجارية إلى واقع تقني صلب وقابل للنمو.");

        migrationBuilder.AddColumn<string>(
            name: "ServicesSubtitleEn",
            table: "SiteHeroSettings",
            type: "nvarchar(500)",
            maxLength: 500,
            nullable: false,
            defaultValue: "We architect and build robust software across five specialized domains, translating business goals into scalable technical reality.");

        migrationBuilder.AddColumn<string>(
            name: "ServicesTagAr",
            table: "SiteHeroSettings",
            type: "nvarchar(120)",
            maxLength: 120,
            nullable: false,
            defaultValue: "بنعملك إيه؟");

        migrationBuilder.AddColumn<string>(
            name: "ServicesTagEn",
            table: "SiteHeroSettings",
            type: "nvarchar(120)",
            maxLength: 120,
            nullable: false,
            defaultValue: "Our Services");

        migrationBuilder.AddColumn<string>(
            name: "ServicesTitleAr",
            table: "SiteHeroSettings",
            type: "nvarchar(200)",
            maxLength: 200,
            nullable: false,
            defaultValue: "خدماتنا اللي بتكبّر شغلك");

        migrationBuilder.AddColumn<string>(
            name: "ServicesTitleEn",
            table: "SiteHeroSettings",
            type: "nvarchar(200)",
            maxLength: 200,
            nullable: false,
            defaultValue: "End-to-End Software Engineering");

        migrationBuilder.AddColumn<string>(
            name: "ServicesTitleHighlightAr",
            table: "SiteHeroSettings",
            type: "nvarchar(120)",
            maxLength: 120,
            nullable: false,
            defaultValue: "وتريّح بالك");

        migrationBuilder.AddColumn<string>(
            name: "ServicesTitleHighlightEn",
            table: "SiteHeroSettings",
            type: "nvarchar(120)",
            maxLength: 120,
            nullable: false,
            defaultValue: "Capabilities");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropColumn(
            name: "AboutSubtitleAr",
            table: "SiteHeroSettings");

        migrationBuilder.DropColumn(
            name: "AboutSubtitleEn",
            table: "SiteHeroSettings");

        migrationBuilder.DropColumn(
            name: "AboutTagAr",
            table: "SiteHeroSettings");

        migrationBuilder.DropColumn(
            name: "AboutTagEn",
            table: "SiteHeroSettings");

        migrationBuilder.DropColumn(
            name: "AboutTitleAr",
            table: "SiteHeroSettings");

        migrationBuilder.DropColumn(
            name: "AboutTitleEn",
            table: "SiteHeroSettings");

        migrationBuilder.DropColumn(
            name: "CtaButtonAr",
            table: "SiteHeroSettings");

        migrationBuilder.DropColumn(
            name: "CtaButtonEn",
            table: "SiteHeroSettings");

        migrationBuilder.DropColumn(
            name: "CtaSubtitleAr",
            table: "SiteHeroSettings");

        migrationBuilder.DropColumn(
            name: "CtaSubtitleEn",
            table: "SiteHeroSettings");

        migrationBuilder.DropColumn(
            name: "CtaTitleAr",
            table: "SiteHeroSettings");

        migrationBuilder.DropColumn(
            name: "CtaTitleEn",
            table: "SiteHeroSettings");

        migrationBuilder.DropColumn(
            name: "MethodologySubtitleAr",
            table: "SiteHeroSettings");

        migrationBuilder.DropColumn(
            name: "MethodologySubtitleEn",
            table: "SiteHeroSettings");

        migrationBuilder.DropColumn(
            name: "MethodologyTagAr",
            table: "SiteHeroSettings");

        migrationBuilder.DropColumn(
            name: "MethodologyTagEn",
            table: "SiteHeroSettings");

        migrationBuilder.DropColumn(
            name: "MethodologyTitleAr",
            table: "SiteHeroSettings");

        migrationBuilder.DropColumn(
            name: "MethodologyTitleEn",
            table: "SiteHeroSettings");

        migrationBuilder.DropColumn(
            name: "MethodologyTitleHighlightAr",
            table: "SiteHeroSettings");

        migrationBuilder.DropColumn(
            name: "MethodologyTitleHighlightEn",
            table: "SiteHeroSettings");

        migrationBuilder.DropColumn(
            name: "ProjectsSubtitleAr",
            table: "SiteHeroSettings");

        migrationBuilder.DropColumn(
            name: "ProjectsSubtitleEn",
            table: "SiteHeroSettings");

        migrationBuilder.DropColumn(
            name: "ProjectsTagAr",
            table: "SiteHeroSettings");

        migrationBuilder.DropColumn(
            name: "ProjectsTagEn",
            table: "SiteHeroSettings");

        migrationBuilder.DropColumn(
            name: "ProjectsTitleAr",
            table: "SiteHeroSettings");

        migrationBuilder.DropColumn(
            name: "ProjectsTitleEn",
            table: "SiteHeroSettings");

        migrationBuilder.DropColumn(
            name: "ServicesSubtitleAr",
            table: "SiteHeroSettings");

        migrationBuilder.DropColumn(
            name: "ServicesSubtitleEn",
            table: "SiteHeroSettings");

        migrationBuilder.DropColumn(
            name: "ServicesTagAr",
            table: "SiteHeroSettings");

        migrationBuilder.DropColumn(
            name: "ServicesTagEn",
            table: "SiteHeroSettings");

        migrationBuilder.DropColumn(
            name: "ServicesTitleAr",
            table: "SiteHeroSettings");

        migrationBuilder.DropColumn(
            name: "ServicesTitleEn",
            table: "SiteHeroSettings");

        migrationBuilder.DropColumn(
            name: "ServicesTitleHighlightAr",
            table: "SiteHeroSettings");

        migrationBuilder.DropColumn(
            name: "ServicesTitleHighlightEn",
            table: "SiteHeroSettings");
    }
}
