using Invox.Domain.Common;

namespace Invox.Domain.Entities;

/// <summary>
/// Tracks an in-flight OAuth 2.0 Authorization Code + PKCE transaction.
/// Only hashed state and nonce values plus Data Protection-encrypted code_verifier are persisted.
/// </summary>
public class OAuthAuthTransaction : BaseEntity, IAggregateRoot
{
    public string Provider { get; private set; } = "Google";
    public string StateHash { get; private set; } = string.Empty;
    public string NonceHash { get; private set; } = string.Empty;
    public string ProtectedCodeVerifier { get; private set; } = string.Empty;
    public string ReturnUrl { get; private set; } = "/portal";
    public string Language { get; private set; } = "en";
    public DateTime ExpiresAtUtc { get; private set; }
    public DateTime? ConsumedAtUtc { get; private set; }

    // Required for EF Core
    private OAuthAuthTransaction() { }

    public OAuthAuthTransaction(
        string provider,
        string stateHash,
        string nonceHash,
        string protectedCodeVerifier,
        string returnUrl,
        string language,
        DateTime expiresAtUtc)
    {
        Provider = provider;
        StateHash = stateHash;
        NonceHash = nonceHash;
        ProtectedCodeVerifier = protectedCodeVerifier;
        ReturnUrl = returnUrl;
        Language = string.Equals(language, "ar", StringComparison.OrdinalIgnoreCase) ? "ar" : "en";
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
