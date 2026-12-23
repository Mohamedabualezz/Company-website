using Invox.Application.Common.Models;
using Invox.Domain.Entities;
using Xunit;

namespace Invox.UnitTests.Domain.Entities;

public class UserPushSubscriptionTests
{
    [Fact]
    public void Constructor_SetsFieldsAndDeterministicEndpointHash()
    {
        var userId = Guid.NewGuid();
        var clientId = Guid.NewGuid();
        const string endpoint = "https://fcm.googleapis.com/fcm/send/sample-token-123";

        var sub = new UserPushSubscription(
            userId: userId,
            clientId: clientId,
            audienceRole: "Client",
            endpoint: $"  {endpoint}  ",
            p256dh: " p256dh-key ",
            auth: " auth-secret ",
            userAgent: "Mozilla/5.0");

        Assert.Equal(userId, sub.UserId);
        Assert.Equal(clientId, sub.ClientId);
        Assert.Equal("Client", sub.AudienceRole);
        Assert.Equal(endpoint, sub.Endpoint);
        Assert.Equal("p256dh-key", sub.P256dh);
        Assert.Equal("auth-secret", sub.Auth);
        Assert.Equal("Mozilla/5.0", sub.UserAgent);
        Assert.Equal(64, sub.EndpointHash.Length);
        Assert.Equal(UserPushSubscription.ComputeEndpointHash(endpoint), sub.EndpointHash);
    }

    [Fact]
    public void UpdateBinding_ReassignsUserAndRefreshesKeys()
    {
        var originalUser = Guid.NewGuid();
        var newUser = Guid.NewGuid();
        var sub = new UserPushSubscription(
            originalUser,
            clientId: Guid.NewGuid(),
            audienceRole: "Client",
            endpoint: "https://fcm.googleapis.com/fcm/send/token-abc",
            p256dh: "old-p256dh",
            auth: "old-auth");

        sub.UpdateBinding(newUser, null, "Founder", "new-p256dh", "new-auth", "Edge/120");

        Assert.Equal(newUser, sub.UserId);
        Assert.Null(sub.ClientId);
        Assert.Equal("Founder", sub.AudienceRole);
        Assert.Equal("new-p256dh", sub.P256dh);
        Assert.Equal("new-auth", sub.Auth);
        Assert.Equal("Edge/120", sub.UserAgent);
        Assert.NotNull(sub.UpdatedAtUtc);
    }

    [Fact]
    public void WebPushOptions_IsConfigured_RequiresKeysAndSubjectWhenEnabled()
    {
        var unconfigured = new WebPushOptions();
        Assert.False(unconfigured.IsConfigured);

        var disabled = new WebPushOptions
        {
            Enabled = false,
            Subject = "mailto:test@invox.local",
            PublicKey = "pub",
            PrivateKey = "priv"
        };
        Assert.False(disabled.IsConfigured);

        var configured = new WebPushOptions
        {
            Enabled = true,
            Subject = "mailto:test@invox.local",
            PublicKey = "pub",
            PrivateKey = "priv"
        };
        Assert.True(configured.IsConfigured);
    }
}
