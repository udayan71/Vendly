using Microsoft.EntityFrameworkCore;

namespace Vendly.Infrastructure.Persistence.Context;

public class VendlyDbContext : DbContext
{
    public VendlyDbContext(DbContextOptions<VendlyDbContext> options)
        : base(options)
    {
    }
}