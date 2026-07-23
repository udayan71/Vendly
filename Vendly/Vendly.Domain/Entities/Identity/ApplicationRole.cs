using Microsoft.AspNetCore.Identity;
using Vendly.Domain.Common;
using Vendly.Domain.Common.Interfaces;

namespace Vendly.Domain.Entities.Identity;

public sealed class ApplicationRole : IdentityRole<Guid>, IAuditable, ISoftDeletable, IConcurrencyTrackable
{
    public string Description { get; private set; } = string.Empty;

    #region Audit

    public DateTime CreatedAt { get; set; }

    public string? CreatedBy { get; set; }

    public DateTime? ModifiedAt { get; set; }

    public string? ModifiedBy { get; set; }

    public bool IsDeleted { get; set; }

    public byte[] RowVersion { get; set; } = Array.Empty<byte>();

    #endregion

    public ICollection<ApplicationUserRole> UserRoles { get; private set; } = new List<ApplicationUserRole>();

    public ICollection<ApplicationRoleClaim> RoleClaims { get; private set; } = new List<ApplicationRoleClaim>();

    private ApplicationRole()
    {
    }

    public ApplicationRole(string roleName, string description)
    {
        Id = Guid.NewGuid();

        Name = roleName;
        NormalizedName = roleName.ToUpperInvariant();

        Description = description;
    }

    public void UpdateDescription(string description)
    {
        Description = description;
    }
}
