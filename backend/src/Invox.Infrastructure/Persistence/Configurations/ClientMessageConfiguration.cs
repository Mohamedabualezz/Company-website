using Invox.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Invox.Infrastructure.Persistence.Configurations;

public class ClientMessageConfiguration : IEntityTypeConfiguration<ClientMessage>
{
    public void Configure(EntityTypeBuilder<ClientMessage> builder)
    {
        builder.ToTable("ClientMessages");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.SenderRole)
            .IsRequired()
            .HasMaxLength(16);

        builder.Property(x => x.SenderName)
            .IsRequired()
            .HasMaxLength(150);

        builder.Property(x => x.Subject)
            .HasMaxLength(200);

        builder.Property(x => x.Body)
            .IsRequired()
            .HasMaxLength(4000);

        builder.Property(x => x.IsReadByAdmin)
            .IsRequired()
            .HasDefaultValue(false);

        builder.Property(x => x.IsReadByClient)
            .IsRequired()
            .HasDefaultValue(false);

        builder.Property(x => x.CreatedAtUtc)
            .IsRequired();

        builder.HasIndex(x => x.ClientId);
        builder.HasIndex(x => x.CreatedAtUtc);
        builder.HasIndex(x => new { x.ClientId, x.IsReadByAdmin });
        builder.HasIndex(x => new { x.ClientId, x.IsReadByClient });

        builder.HasOne(x => x.ProjectRequest)
            .WithMany()
            .HasForeignKey(x => x.ProjectRequestId)
            .OnDelete(DeleteBehavior.SetNull);
    }
}
