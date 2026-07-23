using Microsoft.AspNetCore.Identity;
using Vendly.Domain.Common.Interfaces;

namespace Vendly.Domain.Entities.Identity;

public sealed class ApplicationUserRole : IdentityUserRole<Guid>, IAuditable, ISoftDeletable, IConcurrencyTrackable
{
    public ApplicationUser User { get; private set; } = default!;
    public ApplicationRole Role { get; private set; } = default!;
    public DateTime CreatedAt { get; set; }
    public string? CreatedBy { get; set; }
    public DateTime? ModifiedAt { get; set; }
    public string? ModifiedBy { get; set; }
    public bool IsDeleted { get; set; }
    public byte[] RowVersion { get; set; } = Array.Empty<byte>();
}
