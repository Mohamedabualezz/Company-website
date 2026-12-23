using Invox.Domain.Common;

namespace Invox.Domain.Entities;

/// <summary>
/// Short-lived, single-use exchange code returned after successful OAuth callback
/// so JWT access tokens are never exposed in redirect URLs or browser history.
/// </summary>
public class OAuthExchangeCode : BaseEntity, IAggregateRoot
{
    public Guid UserId { get; private set; }
    public string CodeHash { get; private set; } = string.Empty;
    public string ReturnUrl { get; private set; } = "/portal";
    public DateTime ExpiresAtUtc { get; private set; }
    public DateTime? ConsumedAtUtc { get; private set; }

    // Required for EF Core
    private OAuthExchangeCode() { }

    public OAuthExchangeCode(
        Guid userId,
        string codeHash,
        string returnUrl,
        DateTime expiresAtUtc)
    {
        UserId = userId;
        CodeHash = codeHash;
        ReturnUrl = returnUrl;
        ExpiresAtUtc = expiresAtUtc;
        CreatedAtUtc = DateTime.UtcNow;
    }

    public bool IsUsable(DateTime utcNow) => ConsumedAtUtc == null && ExpiresAtUtc > utcNow;

    public void MarkConsumed(DateTime utcNow)
    {
        ConsumedAtUtc = utcNow;
        UpdatedAtUtc = utcNow;
    }
}
