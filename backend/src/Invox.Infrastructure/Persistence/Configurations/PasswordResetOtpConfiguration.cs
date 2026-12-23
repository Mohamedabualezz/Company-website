using Invox.Domain.Entities;
using Invox.Infrastructure.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Invox.Infrastructure.Persistence.Configurations;

public class PasswordResetOtpConfiguration : IEntityTypeConfiguration<PasswordResetOtp>
{
    public void Configure(EntityTypeBuilder<PasswordResetOtp> builder)
    {
        builder.ToTable("PasswordResetOtps");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.UserId).IsRequired();
        builder.Property(x => x.EmailHash).IsRequired().HasMaxLength(64);
        builder.Property(x => x.OtpSalt).IsRequired().HasMaxLength(64);
        builder.Property(x => x.OtpHash).IsRequired().HasMaxLength(64);
        builder.Property(x => x.ExpiresAtUtc).IsRequired();
        builder.Property(x => x.AttemptCount).IsRequired();
        builder.Property(x => x.LastSentAtUtc).IsRequired();
        builder.Property(x => x.ResetTokenHash).HasMaxLength(64);
        builder.Property(x => x.RequestedIpHash).HasMaxLength(64);
        builder.Property(x => x.CreatedAtUtc).IsRequired();

        builder.HasIndex(x => new { x.EmailHash, x.CreatedAtUtc });
        builder.HasIndex(x => x.ResetTokenHash).IsUnique().HasFilter("[ResetTokenHash] IS NOT NULL");
        builder.HasIndex(x => x.ExpiresAtUtc);

        builder.HasOne<ApplicationUser>()
            .WithMany()
            .HasForeignKey(x => x.UserId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
