using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Vendly.Domain.Entities.Identity;

namespace Vendly.Infrastructure.Persistence.Configurations;

public sealed class ApplicationUserConfiguration : IEntityTypeConfiguration<ApplicationUser>
{
    public void Configure(EntityTypeBuilder<ApplicationUser> builder)
    {
        builder.Property(user => user.FirstName).HasMaxLength(100).IsRequired();
        builder.Property(user => user.LastName).HasMaxLength(100).IsRequired();
        builder.Ignore(user => user.FullName);
        builder.Property(user => user.ProfileImageUrl).HasMaxLength(2_048);
        builder.Property(user => user.DateOfBirth).HasColumnType("date");
        builder.Property(user => user.Gender).HasConversion<int?>();
        builder.Property(user => user.IsActive).HasDefaultValue(true);
        builder.ConfigureAuditing();
    }
}
