using Invox.Application.Common.Interfaces;
using Invox.Infrastructure.Identity;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging.Abstractions;
using Xunit;

namespace Invox.IntegrationTests.Identity;

public class FounderProvisioningTests : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly WebApplicationFactory<Program> _factory;

    public FounderProvisioningTests(WebApplicationFactory<Program> factory)
    {
        _factory = factory;
    }

    [Fact]
    public async Task ProvisionFounders_IsIdempotent_SecondRunDoesNotDuplicateUsersOrThrow()
    {
        // Arrange
        using var scope = _factory.Services.CreateScope();
        var provisioningService = scope.ServiceProvider.GetRequiredService<IFounderProvisioningService>();
        var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();

        // Act - Call provisioning service again (idempotency check)
        await provisioningService.ProvisionFoundersAsync();

        // Assert - Verify that exactly 3 founders exist in role "Founder"
        var foundersInRole = await userManager.GetUsersInRoleAsync("Founder");
        Assert.Equal(3, foundersInRole.Count);

        var emails = foundersInRole.Select(f => f.Email).OrderBy(e => e).ToList();
        Assert.Contains("ali@gmail.com", emails);
        Assert.Contains("mohamed@gmail.com", emails);
        Assert.Contains("ezz@gmail.com", emails);
    }

    [Fact]
    public async Task ProvisionFounders_MissingConfiguration_ThrowsInvalidOperationException()
    {
        // Arrange - Create a service provider with missing founder credentials
        var emptyConfig = new ConfigurationBuilder().AddInMemoryCollection(new Dictionary<string, string?>
        {
            ["INVOX_FOUNDER_1_EMAIL"] = "f1@invox.local"
            // Missing password and name for founder 1, and missing founders 2 & 3
        }).Build();

        using var scope = _factory.Services.CreateScope();
        var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();
        var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole<Guid>>>();

        var incompleteService = new FounderProvisioningService(
            userManager,
            roleManager,
            emptyConfig,
            NullLogger<FounderProvisioningService>.Instance);

        // Act & Assert
        var ex = await Assert.ThrowsAsync<InvalidOperationException>(() => incompleteService.ProvisionFoundersAsync());
        Assert.Contains("missing or incomplete", ex.Message, StringComparison.OrdinalIgnoreCase);
    }
}
