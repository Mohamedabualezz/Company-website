using Invox.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Invox.Infrastructure.Persistence.Configurations;

public class OAuthAuthTransactionConfiguration : IEntityTypeConfiguration<OAuthAuthTransaction>
{
    public void Configure(EntityTypeBuilder<OAuthAuthTransaction> builder)
    {
        builder.ToTable("OAuthAuthTransactions");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Provider).IsRequired().HasMaxLength(32);
        builder.Property(x => x.StateHash).IsRequired().HasMaxLength(64);
        builder.Property(x => x.NonceHash).IsRequired().HasMaxLength(64);
        builder.Property(x => x.ProtectedCodeVerifier).IsRequired().HasMaxLength(1024);
        builder.Property(x => x.ReturnUrl).IsRequired().HasMaxLength(512);
        builder.Property(x => x.Language).IsRequired().HasMaxLength(8);
        builder.Property(x => x.ExpiresAtUtc).IsRequired();
        builder.Property(x => x.CreatedAtUtc).IsRequired();

        builder.HasIndex(x => x.StateHash).IsUnique();
        builder.HasIndex(x => x.ExpiresAtUtc);
    }
}
