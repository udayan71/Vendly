using Vendly.Domain.Common;
using Vendly.Domain.Entities.Identity;

namespace Vendly.Domain.Entities.Cart;

public sealed class Cart : BaseEntity
{
    public Guid UserId { get; private set; }

    public ApplicationUser User { get; private set; } = default!;
}
