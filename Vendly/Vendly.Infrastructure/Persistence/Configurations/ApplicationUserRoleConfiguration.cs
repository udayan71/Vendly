using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Vendly.Domain.Entities.Identity;

namespace Vendly.Infrastructure.Persistence.Configurations;

public sealed class ApplicationUserRoleConfiguration : IEntityTypeConfiguration<ApplicationUserRole>
{
    public void Configure(EntityTypeBuilder<ApplicationUserRole> builder)
    {
        builder.HasOne(item => item.User).WithMany(user => user.UserRoles).HasForeignKey(item => item.UserId).IsRequired();
        builder.HasOne(item => item.Role).WithMany(role => role.UserRoles).HasForeignKey(item => item.RoleId).IsRequired();
        builder.ConfigureAuditing();
    }
}
