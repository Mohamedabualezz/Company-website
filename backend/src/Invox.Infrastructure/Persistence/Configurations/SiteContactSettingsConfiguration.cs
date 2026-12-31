using Invox.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Invox.Infrastructure.Persistence.Configurations;

public class SiteContactSettingsConfiguration : IEntityTypeConfiguration<SiteContactSettings>
{
    public void Configure(EntityTypeBuilder<SiteContactSettings> builder)
    {
        builder.ToTable("SiteContactSettings");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Email)
            .IsRequired()
            .HasMaxLength(256);

        builder.Property(x => x.Phone)
            .IsRequired()
            .HasMaxLength(40);

        builder.Property(x => x.WorkingHoursAr)
            .IsRequired()
            .HasMaxLength(200);

        builder.Property(x => x.WorkingHoursEn)
            .IsRequired()
            .HasMaxLength(200);

        builder.Property(x => x.WhatsAppUrl)
            .HasMaxLength(500);

        builder.Property(x => x.FacebookUrl)
            .HasMaxLength(500);

        builder.Property(x => x.InstagramUrl)
            .HasMaxLength(500);

        builder.Property(x => x.EmailsJson).HasMaxLength(8000);
        builder.Property(x => x.PhonesJson).HasMaxLength(4000);
        builder.Property(x => x.WhatsAppUrlsJson).HasMaxLength(8000);
        builder.Property(x => x.FacebookUrlsJson).HasMaxLength(8000);
        builder.Property(x => x.InstagramUrlsJson).HasMaxLength(8000);

        builder.Property(x => x.CreatedAtUtc)
            .IsRequired();
    }
}
