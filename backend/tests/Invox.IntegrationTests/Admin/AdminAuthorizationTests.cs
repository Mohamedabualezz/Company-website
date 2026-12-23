using System.Net;
using System.Net.Http.Headers;
using Microsoft.AspNetCore.Mvc.Testing;
using Xunit;

namespace Invox.IntegrationTests.Admin;

public class AdminAuthorizationTests : AdminTestBase
{
    public AdminAuthorizationTests(WebApplicationFactory<Program> factory) : base(factory)
    {
    }

    [Theory]
    [InlineData("/api/admin/project-requests")]
    [InlineData("/api/admin/contact-messages")]
    [InlineData("/api/admin/notifications")]
    [InlineData("/api/admin/projects")]
    [InlineData("/api/admin/metrics")]
    public async Task AdminEndpoints_WhenUnauthenticated_Return401Unauthorized(string endpoint)
    {
        // Act - Call admin endpoint with no Authorization header
        var response = await Client.GetAsync(endpoint);

        // Assert
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Theory]
    [InlineData("/api/admin/project-requests")]
    [InlineData("/api/admin/contact-messages")]
    [InlineData("/api/admin/notifications")]
    [InlineData("/api/admin/projects")]
    [InlineData("/api/admin/metrics")]
    public async Task AdminEndpoints_WhenNonFounderToken_Return403Forbidden(string endpoint)
    {
        // Arrange
        var nonFounderToken = await GetNonFounderTokenAsync();
        var client = Factory.CreateClient();
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", nonFounderToken);

        // Act
        var response = await client.GetAsync(endpoint);

        // Assert
        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
    }

    [Theory]
    [InlineData(1)]
    [InlineData(2)]
    [InlineData(3)]
    public async Task AdminMetrics_AllThreeFounders_HaveIdenticalAccess(int founderNumber)
    {
        // Arrange - Get token for each of the 3 founders
        var token = await GetFounderTokenAsync(founderNumber);
        var client = CreateFounderClient(token);

        // Act
        var response = await client.GetAsync("/api/admin/metrics");

        // Assert - All 3 founders are authorized to access the same administrative APIs
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }
}
