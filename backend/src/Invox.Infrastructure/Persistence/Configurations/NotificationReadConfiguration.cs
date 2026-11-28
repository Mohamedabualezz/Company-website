using Invox.Domain.Entities;
using Invox.Infrastructure.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Invox.Infrastructure.Persistence.Configurations;

public class NotificationReadConfiguration : IEntityTypeConfiguration<NotificationRead>
{
    public void Configure(EntityTypeBuilder<NotificationRead> builder)
    {
        builder.ToTable("NotificationReads");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.NotificationId)
            .IsRequired();

        builder.Property(x => x.FounderUserId)
            .IsRequired();

        builder.Property(x => x.IsRead)
            .IsRequired();

        builder.Property(x => x.CreatedAtUtc)
            .IsRequired();

        // Unique composite index: each founder has at most one read status per notification
        builder.HasIndex(x => new { x.NotificationId, x.FounderUserId })
            .IsUnique();

        // Foreign key to Notification (cascade delete when notification is deleted)
        builder.HasOne<Notification>()
            .WithMany()
            .HasForeignKey(x => x.NotificationId)
            .OnDelete(DeleteBehavior.Cascade);

        // Foreign key to ApplicationUser (restrict delete to preserve audit history)
        builder.HasOne<ApplicationUser>()
            .WithMany()
            .HasForeignKey(x => x.FounderUserId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(x => x.FounderUserId);
        builder.HasIndex(x => x.IsRead);
    }
}
