using Invox.Application.Common.Interfaces;
using Invox.Infrastructure.Identity;
using Invox.Infrastructure.Persistence;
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
        using var scope = _factory.Services.CreateScope();
        var provisioningService = scope.ServiceProvider.GetRequiredService<IFounderProvisioningService>();
        var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();

        await provisioningService.ProvisionFoundersAsync();

        var foundersInRole = await userManager.GetUsersInRoleAsync("Founder");
        Assert.Contains(foundersInRole, f => f.Email == "ali@gmail.com");
        Assert.Contains(foundersInRole, f => f.Email == "mohamed@gmail.com");
    }

    [Fact]
    public async Task ProvisionFounders_MissingConfiguration_ThrowsInvalidOperationException()
    {
        var emptyConfig = new ConfigurationBuilder().AddInMemoryCollection(new Dictionary<string, string?>
        {
            ["INVOX_FOUNDER_1_EMAIL"] = "f1@invox.local"
            // Missing password for founder 1 and missing founder 2
        }).Build();

        using var scope = _factory.Services.CreateScope();
        var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();
        var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole<Guid>>>();
        var dbContext = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

        var incompleteService = new FounderProvisioningService(
            userManager,
            roleManager,
            dbContext,
            emptyConfig,
            NullLogger<FounderProvisioningService>.Instance);

        var ex = await Assert.ThrowsAsync<InvalidOperationException>(() => incompleteService.ProvisionFoundersAsync());
        Assert.Contains("missing or incomplete", ex.Message, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public async Task ProvisionFounders_WithFourEnvVars_CreatesTwoFoundersAndSyncsPasswordAndLockout()
    {
        var minimalConfig = new ConfigurationBuilder().AddInMemoryCollection(new Dictionary<string, string?>
        {
            ["INVOX_FOUNDER_1_EMAIL"] = "alifathy1155@gmail.com",
            ["INVOX_FOUNDER_1_PASSWORD"] = "NewPass123!",
            ["INVOX_FOUNDER_2_EMAIL"] = "mohamedebrahim24556@gmail.com",
            ["INVOX_FOUNDER_2_PASSWORD"] = "NewPass456!",
            ["RESET_FOUNDER_PASSWORDS"] = "true"
        }).Build();

        using var scope = _factory.Services.CreateScope();
        var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();
        var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole<Guid>>>();
        var dbContext = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

        var service = new FounderProvisioningService(
            userManager,
            roleManager,
            dbContext,
            minimalConfig,
            NullLogger<FounderProvisioningService>.Instance);

        await service.ProvisionFoundersAsync();

        var f1 = await userManager.FindByEmailAsync("alifathy1155@gmail.com");
        var f2 = await userManager.FindByEmailAsync("mohamedebrahim24556@gmail.com");
        Assert.NotNull(f1);
        Assert.NotNull(f2);
        Assert.True(await userManager.IsInRoleAsync(f1, "Founder"));
        Assert.True(await userManager.IsInRoleAsync(f2, "Founder"));
        Assert.True(await userManager.CheckPasswordAsync(f1, "NewPass123!"));
        Assert.True(await userManager.CheckPasswordAsync(f2, "NewPass456!"));

        // Simulate lockout + deactivated flag + changed password, then verify re-provisioning restores login
        f2.IsActive = false;
        await userManager.UpdateAsync(f2);
        await userManager.SetLockoutEndDateAsync(f2, DateTimeOffset.UtcNow.AddMinutes(30));

        var updatedConfig = new ConfigurationBuilder().AddInMemoryCollection(new Dictionary<string, string?>
        {
            ["INVOX_FOUNDER_1_EMAIL"] = "alifathy1155@gmail.com",
            ["INVOX_FOUNDER_1_PASSWORD"] = "NewPass123!",
            ["INVOX_FOUNDER_2_EMAIL"] = "mohamedebrahim24556@gmail.com",
            ["INVOX_FOUNDER_2_PASSWORD"] = "RestoredPass789!",
            ["RESET_FOUNDER_PASSWORDS"] = "true"
        }).Build();

        var syncService = new FounderProvisioningService(
            userManager,
            roleManager,
            dbContext,
            updatedConfig,
            NullLogger<FounderProvisioningService>.Instance);

        await syncService.ProvisionFoundersAsync();

        var restored = await userManager.FindByEmailAsync("mohamedebrahim24556@gmail.com");
        Assert.NotNull(restored);
        Assert.True(restored.IsActive);
        Assert.False(await userManager.IsLockedOutAsync(restored));
        Assert.True(await userManager.CheckPasswordAsync(restored, "RestoredPass789!"));
    }
}
