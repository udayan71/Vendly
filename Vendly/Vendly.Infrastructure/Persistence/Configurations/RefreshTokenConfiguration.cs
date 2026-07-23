using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Vendly.Domain.Entities.Identity;

namespace Vendly.Infrastructure.Persistence.Configurations;

public sealed class RefreshTokenConfiguration : IEntityTypeConfiguration<RefreshToken>
{
    public void Configure(EntityTypeBuilder<RefreshToken> builder)
    {
        builder.ToTable("RefreshTokens");
        builder.HasKey(token => token.Id);
        builder.Property(token => token.Token).HasMaxLength(512).IsRequired();
        builder.HasIndex(token => token.Token).IsUnique();
        builder.Property(token => token.CreatedByIp).HasMaxLength(45);
        builder.Property(token => token.RevokedByIp).HasMaxLength(45);
        builder.Property(token => token.ReplacedByToken).HasMaxLength(512);
        builder.HasOne(token => token.User).WithMany(user => user.RefreshTokens).HasForeignKey(token => token.UserId).OnDelete(DeleteBehavior.Cascade);
    }
}
