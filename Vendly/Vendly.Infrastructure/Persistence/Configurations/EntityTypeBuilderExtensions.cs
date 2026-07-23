using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Vendly.Domain.Common.Interfaces;

namespace Vendly.Infrastructure.Persistence.Configurations;

internal static class EntityTypeBuilderExtensions
{
    public static void ConfigureAuditing<TEntity>(this EntityTypeBuilder<TEntity> builder)
        where TEntity : class, IAuditable, ISoftDeletable, IConcurrencyTrackable
    {
        builder.Property(entity => entity.CreatedAt).IsRequired().HasDefaultValueSql("SYSUTCDATETIME()");
        builder.Property(entity => entity.CreatedBy).HasMaxLength(450);
        builder.Property(entity => entity.ModifiedBy).HasMaxLength(450);
        builder.Property(entity => entity.RowVersion).IsRowVersion();
        builder.HasQueryFilter(entity => !entity.IsDeleted);
    }
}
