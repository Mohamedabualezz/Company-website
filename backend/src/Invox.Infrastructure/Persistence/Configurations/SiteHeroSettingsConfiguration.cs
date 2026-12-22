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

        builder.Property(x => x.CreatedAtUtc).IsRequired();
    }
}
