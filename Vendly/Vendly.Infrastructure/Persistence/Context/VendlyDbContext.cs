using Microsoft.EntityFrameworkCore;
using Vendly.Domain.Entities.Identity;

namespace Vendly.Infrastructure.Persistence.Context;

public sealed class VendlyDbContext : Microsoft.AspNetCore.Identity.EntityFrameworkCore.IdentityDbContext<
    Vendly.Domain.Entities.Identity.ApplicationUser,
    Vendly.Domain.Entities.Identity.ApplicationRole,
    Guid,
    Vendly.Domain.Entities.Identity.ApplicationUserClaim,
    Vendly.Domain.Entities.Identity.ApplicationUserRole,
    Vendly.Domain.Entities.Identity.ApplicationUserLogin,
    Vendly.Domain.Entities.Identity.ApplicationRoleClaim,
    Vendly.Domain.Entities.Identity.ApplicationUserToken>
{
    public VendlyDbContext(DbContextOptions<VendlyDbContext> options)
        : base(options)
    {
    }

    public DbSet<Address> Addresses => Set<Address>();

    public DbSet<RefreshToken> RefreshTokens => Set<RefreshToken>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);
        builder.ApplyConfigurationsFromAssembly(typeof(VendlyDbContext).Assembly);
    }
}
