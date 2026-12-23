using Invox.Domain.Entities;
using Invox.Infrastructure.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Invox.Infrastructure.Persistence.Configurations;

public class UserPushSubscriptionConfiguration : IEntityTypeConfiguration<UserPushSubscription>
{
    public void Configure(EntityTypeBuilder<UserPushSubscription> builder)
    {
        builder.ToTable("PushSubscriptions");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.UserId)
            .IsRequired();

        builder.Property(x => x.AudienceRole)
            .IsRequired()
            .HasMaxLength(32);

        builder.Property(x => x.Endpoint)
            .IsRequired()
            .HasMaxLength(2048);

        builder.Property(x => x.EndpointHash)
            .IsRequired()
            .HasMaxLength(64);

        builder.Property(x => x.P256dh)
            .IsRequired()
            .HasMaxLength(512);

        builder.Property(x => x.Auth)
            .IsRequired()
            .HasMaxLength(512);

        builder.Property(x => x.UserAgent)
            .HasMaxLength(512);

        builder.Property(x => x.CreatedAtUtc)
            .IsRequired();

        // Each browser push endpoint is uniquely tracked by its SHA-256 hash
        builder.HasIndex(x => x.EndpointHash)
            .IsUnique();

        builder.HasIndex(x => new { x.AudienceRole, x.UserId });
        builder.HasIndex(x => x.ClientId);

        builder.HasOne<ApplicationUser>()
            .WithMany()
            .HasForeignKey(x => x.UserId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
