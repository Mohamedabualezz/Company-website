using Invox.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Invox.Infrastructure.Persistence.Configurations;

public class FounderProfileConfiguration : IEntityTypeConfiguration<FounderProfile>
{
    public void Configure(EntityTypeBuilder<FounderProfile> builder)
    {
        builder.ToTable("FounderProfiles");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.NameAr).IsRequired().HasMaxLength(150);
        builder.Property(x => x.NameEn).IsRequired().HasMaxLength(150);
        builder.Property(x => x.RoleAr).IsRequired().HasMaxLength(150);
        builder.Property(x => x.RoleEn).IsRequired().HasMaxLength(150);

        builder.Property(x => x.BioAr).HasMaxLength(1500);
        builder.Property(x => x.BioEn).HasMaxLength(1500);
        builder.Property(x => x.EducationAr).HasMaxLength(600);
        builder.Property(x => x.EducationEn).HasMaxLength(600);

        builder.Property(x => x.PhotoUrl).HasMaxLength(600);
        builder.Property(x => x.PortfolioUrl).HasMaxLength(500);
        builder.Property(x => x.Phone).HasMaxLength(40);
        builder.Property(x => x.Email).HasMaxLength(256);
        builder.Property(x => x.WhatsAppUrl).HasMaxLength(500);
        builder.Property(x => x.LinkedInUrl).HasMaxLength(500);
        builder.Property(x => x.GitHubUrl).HasMaxLength(500);

        builder.Property(x => x.DisplayOrder).IsRequired().HasDefaultValue(0);
        builder.Property(x => x.IsPublished).IsRequired().HasDefaultValue(true);
        builder.Property(x => x.CreatedAtUtc).IsRequired();

        builder.HasIndex(x => x.IsPublished);
        builder.HasIndex(x => x.DisplayOrder);
    }
}
