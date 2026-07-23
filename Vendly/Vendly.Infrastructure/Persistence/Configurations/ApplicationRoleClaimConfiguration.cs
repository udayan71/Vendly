using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Vendly.Domain.Entities.Identity;

namespace Vendly.Infrastructure.Persistence.Configurations;

public sealed class ApplicationRoleClaimConfiguration : IEntityTypeConfiguration<ApplicationRoleClaim>
{
    public void Configure(EntityTypeBuilder<ApplicationRoleClaim> builder)
    {
        builder.HasOne(claim => claim.Role).WithMany(role => role.RoleClaims).HasForeignKey(claim => claim.RoleId).IsRequired();
        builder.ConfigureAuditing();
    }
}
