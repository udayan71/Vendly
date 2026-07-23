using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Vendly.Domain.Entities.Identity;

namespace Vendly.Infrastructure.Persistence.Configurations;

public sealed class ApplicationUserClaimConfiguration : IEntityTypeConfiguration<ApplicationUserClaim>
{
    public void Configure(EntityTypeBuilder<ApplicationUserClaim> builder)
    {
        builder.HasOne(claim => claim.User).WithMany(user => user.Claims).HasForeignKey(claim => claim.UserId).IsRequired();
        builder.ConfigureAuditing();
    }
}
