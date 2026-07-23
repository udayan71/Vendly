using Vendly.Domain.Common;

namespace Vendly.Domain.Entities.Identity;

public sealed class RefreshToken : BaseEntity
{
    public string Token { get; private set; } = string.Empty;

    public DateTime ExpiresAt { get; private set; }

    public DateTime? RevokedAt { get; private set; }

    public string? ReplacedByToken { get; private set; }

    public string? CreatedByIp { get; private set; }

    public string? RevokedByIp { get; private set; }

    public Guid UserId { get; private set; }

    public ApplicationUser User { get; private set; } = default!;

    public bool IsExpired => DateTime.UtcNow >= ExpiresAt;

    public bool IsRevoked => RevokedAt.HasValue;

    public bool IsActive => !IsExpired && !IsRevoked;

    private RefreshToken()
    {
    }

    public RefreshToken(
        string token,
        DateTime expiresAt,
        Guid userId,
        string? createdByIp)
    {
        Id = Guid.NewGuid();

        Token = token;
        ExpiresAt = expiresAt;
        UserId = userId;
        CreatedByIp = createdByIp;
    }

    public void Revoke(
        string? revokedByIp,
        string? replacedByToken = null)
    {
        RevokedAt = DateTime.UtcNow;
        RevokedByIp = revokedByIp;
        ReplacedByToken = replacedByToken;
    }
}