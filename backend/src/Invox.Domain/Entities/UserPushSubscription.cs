using System.Security.Cryptography;
using System.Text;
using Invox.Domain.Common;

namespace Invox.Domain.Entities;

/// <summary>
/// Represents a browser Web Push (VAPID) subscription bound to an authenticated Founder or Client user.
/// Stores a SHA-256 hash of the endpoint for safe unique indexing on SQL Server.
/// </summary>
public class UserPushSubscription : BaseEntity, IAggregateRoot
{
    public Guid UserId { get; private set; }
    public Guid? ClientId { get; private set; }
    public string AudienceRole { get; private set; } = string.Empty;
    public string Endpoint { get; private set; } = string.Empty;
    public string EndpointHash { get; private set; } = string.Empty;
    public string P256dh { get; private set; } = string.Empty;
    public string Auth { get; private set; } = string.Empty;
    public string? UserAgent { get; private set; }
    public DateTime? LastUsedAtUtc { get; private set; }

    // Required for EF Core
    private UserPushSubscription() { }

    public UserPushSubscription(
        Guid userId,
        Guid? clientId,
        string audienceRole,
        string endpoint,
        string p256dh,
        string auth,
        string? userAgent = null)
    {
        UserId = userId;
        ClientId = clientId;
        AudienceRole = audienceRole;
        Endpoint = endpoint.Trim();
        EndpointHash = ComputeEndpointHash(Endpoint);
        P256dh = p256dh.Trim();
        Auth = auth.Trim();
        UserAgent = NormalizeUserAgent(userAgent);
        CreatedAtUtc = DateTime.UtcNow;
    }

    public void UpdateBinding(
        Guid userId,
        Guid? clientId,
        string audienceRole,
        string p256dh,
        string auth,
        string? userAgent = null)
    {
        UserId = userId;
        ClientId = clientId;
        AudienceRole = audienceRole;
        P256dh = p256dh.Trim();
        Auth = auth.Trim();
        UserAgent = NormalizeUserAgent(userAgent);
        UpdatedAtUtc = DateTime.UtcNow;
    }

    public void MarkUsed(DateTime utcNow)
    {
        LastUsedAtUtc = utcNow;
        UpdatedAtUtc = utcNow;
    }

    public static string ComputeEndpointHash(string endpoint)
    {
        var bytes = Encoding.UTF8.GetBytes(endpoint.Trim());
        return Convert.ToHexString(SHA256.HashData(bytes)).ToLowerInvariant();
    }

    private static string? NormalizeUserAgent(string? userAgent)
    {
        if (string.IsNullOrWhiteSpace(userAgent))
        {
            return null;
        }

        var trimmed = userAgent.Trim();
        return trimmed.Length > 512 ? trimmed[..512] : trimmed;
    }
}
