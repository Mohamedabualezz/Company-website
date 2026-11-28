using Invox.Application.Common.Interfaces;
using Invox.Application.Common.Services;
using Xunit;

namespace Invox.UnitTests.Health;

public class HealthCheckServiceTests
{
    private class TestDateTimeProvider : IDateTimeProvider
    {
        public DateTime UtcNow { get; set; } = new(2026, 11, 18, 12, 0, 0, DateTimeKind.Utc);
    }

    [Fact]
    public async Task GetHealthStatusAsync_ShouldReturnHealthyStatus_WithExpectedMetadata()
    {
        // Arrange
        var expectedTime = new DateTime(2026, 11, 18, 12, 0, 0, DateTimeKind.Utc);
        var timeProvider = new TestDateTimeProvider { UtcNow = expectedTime };
        var service = new HealthCheckService(timeProvider);
        const string environment = "Testing";

        // Act
        var result = await service.GetHealthStatusAsync(environment, CancellationToken.None);

        // Assert
        Assert.NotNull(result);
        Assert.Equal("Healthy", result.Status);
        Assert.Equal("INVOX Backend API", result.Service);
        Assert.Equal("1.0.0", result.Version);
        Assert.Equal(environment, result.Environment);
        Assert.Equal(expectedTime, result.TimestampUtc);
        Assert.False(string.IsNullOrWhiteSpace(result.Uptime));
    }
}
