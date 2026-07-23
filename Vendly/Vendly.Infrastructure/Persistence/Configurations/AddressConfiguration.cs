using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Vendly.Domain.Entities.Identity;

namespace Vendly.Infrastructure.Persistence.Configurations;

public sealed class AddressConfiguration : IEntityTypeConfiguration<Address>
{
    public void Configure(EntityTypeBuilder<Address> builder)
    {
        builder.ToTable("Addresses");
        builder.HasKey(address => address.Id);
        builder.Property(address => address.RecipientName).HasMaxLength(200).IsRequired();
        builder.Property(address => address.AddressLine1).HasMaxLength(250).IsRequired();
        builder.Property(address => address.AddressLine2).HasMaxLength(250);
        builder.Property(address => address.City).HasMaxLength(100).IsRequired();
        builder.Property(address => address.StateOrProvince).HasMaxLength(100).IsRequired();
        builder.Property(address => address.PostalCode).HasMaxLength(20).IsRequired();
        builder.Property(address => address.Country).HasMaxLength(100).IsRequired();
        builder.Property(address => address.PhoneNumber).HasMaxLength(30);
        builder.HasIndex(address => new { address.UserId, address.IsDefaultShipping });
        builder.HasIndex(address => new { address.UserId, address.IsDefaultBilling });
        builder.HasOne(address => address.User).WithMany(user => user.Addresses).HasForeignKey(address => address.UserId).OnDelete(DeleteBehavior.Cascade);
    }
}
