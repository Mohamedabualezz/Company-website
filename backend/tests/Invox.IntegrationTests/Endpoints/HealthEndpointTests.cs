using System.Net;
using System.Net.Http.Json;
using Invox.Application.Common.Models;
using Microsoft.AspNetCore.Mvc.Testing;
using Xunit;

namespace Invox.IntegrationTests.Endpoints;

public class HealthEndpointTests : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly HttpClient _client;

    public HealthEndpointTests(WebApplicationFactory<Program> factory)
    {
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task GetHealth_ReturnsOkStatusCode_AndHealthyPayload()
    {
        // Act
        var response = await _client.GetAsync("/api/health");

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var payload = await response.Content.ReadFromJsonAsync<HealthCheckResponse>();
        Assert.NotNull(payload);
        Assert.Equal("Healthy", payload.Status);
        Assert.Equal("INVOX Backend API", payload.Service);
        Assert.Equal("1.0.0", payload.Version);
        Assert.False(string.IsNullOrWhiteSpace(payload.Environment));
        Assert.True(payload.TimestampUtc <= DateTime.UtcNow);
    }
}
