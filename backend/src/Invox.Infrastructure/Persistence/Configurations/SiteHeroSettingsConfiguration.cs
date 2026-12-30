using Invox.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Invox.Infrastructure.Persistence.Configurations;

public class SiteHeroSettingsConfiguration : IEntityTypeConfiguration<SiteHeroSettings>
{
    public void Configure(EntityTypeBuilder<SiteHeroSettings> builder)
    {
        builder.ToTable("SiteHeroSettings");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.BackgroundImageUrl).IsRequired().HasMaxLength(600);
        builder.Property(x => x.BackgroundVideoUrl).HasMaxLength(600);
        builder.Property(x => x.OverlayOpacity).IsRequired();

        builder.Property(x => x.EyebrowAr).IsRequired().HasMaxLength(160);
        builder.Property(x => x.EyebrowEn).IsRequired().HasMaxLength(160);

        builder.Property(x => x.TitleAr).IsRequired().HasMaxLength(200);
        builder.Property(x => x.TitleEn).IsRequired().HasMaxLength(200);

        builder.Property(x => x.SubtitleAr).IsRequired().HasMaxLength(600);
        builder.Property(x => x.SubtitleEn).IsRequired().HasMaxLength(600);

        builder.Property(x => x.PrimaryCtaAr).IsRequired().HasMaxLength(80);
        builder.Property(x => x.PrimaryCtaEn).IsRequired().HasMaxLength(80);

        builder.Property(x => x.SecondaryCtaAr).IsRequired().HasMaxLength(80);
        builder.Property(x => x.SecondaryCtaEn).IsRequired().HasMaxLength(80);

        builder.Property(x => x.Highlight1Ar).IsRequired().HasMaxLength(120);
        builder.Property(x => x.Highlight1En).IsRequired().HasMaxLength(120);
        builder.Property(x => x.Highlight2Ar).IsRequired().HasMaxLength(120);
        builder.Property(x => x.Highlight2En).IsRequired().HasMaxLength(120);
        builder.Property(x => x.Highlight3Ar).IsRequired().HasMaxLength(120);
        builder.Property(x => x.Highlight3En).IsRequired().HasMaxLength(120);
        builder.Property(x => x.Highlight4Ar).IsRequired().HasMaxLength(120);
        builder.Property(x => x.Highlight4En).IsRequired().HasMaxLength(120);

        builder.Property(x => x.ServicesTagAr).IsRequired().HasMaxLength(120).HasDefaultValue(SiteHeroSettings.DefaultServicesTagAr);
        builder.Property(x => x.ServicesTagEn).IsRequired().HasMaxLength(120).HasDefaultValue(SiteHeroSettings.DefaultServicesTagEn);
        builder.Property(x => x.ServicesTitleAr).IsRequired().HasMaxLength(200).HasDefaultValue(SiteHeroSettings.DefaultServicesTitleAr);
        builder.Property(x => x.ServicesTitleEn).IsRequired().HasMaxLength(200).HasDefaultValue(SiteHeroSettings.DefaultServicesTitleEn);
        builder.Property(x => x.ServicesTitleHighlightAr).IsRequired().HasMaxLength(120).HasDefaultValue(SiteHeroSettings.DefaultServicesTitleHighlightAr);
        builder.Property(x => x.ServicesTitleHighlightEn).IsRequired().HasMaxLength(120).HasDefaultValue(SiteHeroSettings.DefaultServicesTitleHighlightEn);
        builder.Property(x => x.ServicesSubtitleAr).IsRequired().HasMaxLength(500).HasDefaultValue(SiteHeroSettings.DefaultServicesSubtitleAr);
        builder.Property(x => x.ServicesSubtitleEn).IsRequired().HasMaxLength(500).HasDefaultValue(SiteHeroSettings.DefaultServicesSubtitleEn);

        builder.Property(x => x.MethodologyTagAr).IsRequired().HasMaxLength(120).HasDefaultValue(SiteHeroSettings.DefaultMethodologyTagAr);
        builder.Property(x => x.MethodologyTagEn).IsRequired().HasMaxLength(120).HasDefaultValue(SiteHeroSettings.DefaultMethodologyTagEn);
        builder.Property(x => x.MethodologyTitleAr).IsRequired().HasMaxLength(200).HasDefaultValue(SiteHeroSettings.DefaultMethodologyTitleAr);
        builder.Property(x => x.MethodologyTitleEn).IsRequired().HasMaxLength(200).HasDefaultValue(SiteHeroSettings.DefaultMethodologyTitleEn);
        builder.Property(x => x.MethodologyTitleHighlightAr).IsRequired().HasMaxLength(120).HasDefaultValue(SiteHeroSettings.DefaultMethodologyTitleHighlightAr);
        builder.Property(x => x.MethodologyTitleHighlightEn).IsRequired().HasMaxLength(120).HasDefaultValue(SiteHeroSettings.DefaultMethodologyTitleHighlightEn);
        builder.Property(x => x.MethodologySubtitleAr).IsRequired().HasMaxLength(500).HasDefaultValue(SiteHeroSettings.DefaultMethodologySubtitleAr);
        builder.Property(x => x.MethodologySubtitleEn).IsRequired().HasMaxLength(500).HasDefaultValue(SiteHeroSettings.DefaultMethodologySubtitleEn);

        builder.Property(x => x.ProjectsTagAr).IsRequired().HasMaxLength(120).HasDefaultValue(SiteHeroSettings.DefaultProjectsTagAr);
        builder.Property(x => x.ProjectsTagEn).IsRequired().HasMaxLength(120).HasDefaultValue(SiteHeroSettings.DefaultProjectsTagEn);
        builder.Property(x => x.ProjectsTitleAr).IsRequired().HasMaxLength(200).HasDefaultValue(SiteHeroSettings.DefaultProjectsTitleAr);
        builder.Property(x => x.ProjectsTitleEn).IsRequired().HasMaxLength(200).HasDefaultValue(SiteHeroSettings.DefaultProjectsTitleEn);
        builder.Property(x => x.ProjectsSubtitleAr).IsRequired().HasMaxLength(500).HasDefaultValue(SiteHeroSettings.DefaultProjectsSubtitleAr);
        builder.Property(x => x.ProjectsSubtitleEn).IsRequired().HasMaxLength(500).HasDefaultValue(SiteHeroSettings.DefaultProjectsSubtitleEn);

        builder.Property(x => x.AboutTagAr).IsRequired().HasMaxLength(120).HasDefaultValue(SiteHeroSettings.DefaultAboutTagAr);
        builder.Property(x => x.AboutTagEn).IsRequired().HasMaxLength(120).HasDefaultValue(SiteHeroSettings.DefaultAboutTagEn);
        builder.Property(x => x.AboutTitleAr).IsRequired().HasMaxLength(200).HasDefaultValue(SiteHeroSettings.DefaultAboutTitleAr);
        builder.Property(x => x.AboutTitleEn).IsRequired().HasMaxLength(200).HasDefaultValue(SiteHeroSettings.DefaultAboutTitleEn);
        builder.Property(x => x.AboutSubtitleAr).IsRequired().HasMaxLength(600).HasDefaultValue(SiteHeroSettings.DefaultAboutSubtitleAr);
        builder.Property(x => x.AboutSubtitleEn).IsRequired().HasMaxLength(600).HasDefaultValue(SiteHeroSettings.DefaultAboutSubtitleEn);

        builder.Property(x => x.CtaTitleAr).IsRequired().HasMaxLength(200).HasDefaultValue(SiteHeroSettings.DefaultCtaTitleAr);
        builder.Property(x => x.CtaTitleEn).IsRequired().HasMaxLength(200).HasDefaultValue(SiteHeroSettings.DefaultCtaTitleEn);
        builder.Property(x => x.CtaSubtitleAr).IsRequired().HasMaxLength(500).HasDefaultValue(SiteHeroSettings.DefaultCtaSubtitleAr);
        builder.Property(x => x.CtaSubtitleEn).IsRequired().HasMaxLength(500).HasDefaultValue(SiteHeroSettings.DefaultCtaSubtitleEn);
        builder.Property(x => x.CtaButtonAr).IsRequired().HasMaxLength(80).HasDefaultValue(SiteHeroSettings.DefaultCtaButtonAr);
        builder.Property(x => x.CtaButtonEn).IsRequired().HasMaxLength(80).HasDefaultValue(SiteHeroSettings.DefaultCtaButtonEn);

        builder.Property(x => x.ShowServices).IsRequired().HasDefaultValue(true);
        builder.Property(x => x.ShowProjects).IsRequired().HasDefaultValue(true);
        builder.Property(x => x.ShowClients).IsRequired().HasDefaultValue(true);
        builder.Property(x => x.ShowPartners).IsRequired().HasDefaultValue(true);
        builder.Property(x => x.ShowFounders).IsRequired().HasDefaultValue(true);
        builder.Property(x => x.ShowContact).IsRequired().HasDefaultValue(true);
        builder.Property(x => x.HomeSectionsJson).HasColumnType("nvarchar(max)");

        builder.Property(x => x.CreatedAtUtc).IsRequired();
    }
}
