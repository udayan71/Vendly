using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Vendly.Domain.Entities.Identity;

namespace Vendly.Infrastructure.Persistence.Configurations;

public sealed class ApplicationUserTokenConfiguration : IEntityTypeConfiguration<ApplicationUserToken>
{
    public void Configure(EntityTypeBuilder<ApplicationUserToken> builder)
    {
        builder.HasOne(token => token.User).WithMany(user => user.Tokens).HasForeignKey(token => token.UserId).IsRequired();
        builder.ConfigureAuditing();
    }
}
