using Invox.Application.Common.Interfaces;
using Invox.Infrastructure;
using Invox.Infrastructure.Persistence;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace Invox.UnitTests.Persistence;

public class DbContextRegistrationTests
{
    [Fact]
    public void AddInfrastructureServices_ShouldThrowException_WhenConnectionStringIsMissing()
    {
        // Arrange
        var services = new ServiceCollection();
        var emptyConfig = new ConfigurationBuilder().Build();

        services.AddInfrastructureServices(emptyConfig);
        var serviceProvider = services.BuildServiceProvider();

        // Act & Assert: resolving ApplicationDbContext should throw clear InvalidOperationException
        var exception = Assert.Throws<InvalidOperationException>(() =>
            serviceProvider.GetRequiredService<ApplicationDbContext>());

        Assert.Contains("Database connection string 'DefaultConnection' was not found", exception.Message);
    }

    [Fact]
    public void AddInfrastructureServices_ShouldResolveDbContextAndInterface_WhenConnectionStringIsConfigured()
    {
        // Arrange
        var services = new ServiceCollection();
        var inMemoryConfig = new Dictionary<string, string?>
        {
            ["ConnectionStrings:DefaultConnection"] = "Server=localhost;Database=TestDb;Integrated Security=True;TrustServerCertificate=True;"
        };

        var config = new ConfigurationBuilder()
            .AddInMemoryCollection(inMemoryConfig)
            .Build();

        services.AddInfrastructureServices(config);
        var serviceProvider = services.BuildServiceProvider();

        // Act
        var dbContext = serviceProvider.GetService<ApplicationDbContext>();
        var interfaceContext = serviceProvider.GetService<IApplicationDbContext>();

        // Assert
        Assert.NotNull(dbContext);
        Assert.NotNull(interfaceContext);
        Assert.Same(dbContext, interfaceContext);
    }

    [Fact]
    public void AddInfrastructureServices_ShouldResolveDbContext_WhenInvoxConnectionStringIsConfigured()
    {
        // Arrange
        var services = new ServiceCollection();
        var inMemoryConfig = new Dictionary<string, string?>
        {
            ["ConnectionStrings:DefaultConnection"] = "Server=YOUR_MONSTERASP_DB_SERVER;Database=YOUR_DB_NAME;User Id=YOUR_DB_USER;Password=YOUR_DB_PASSWORD;",
            ["INVOX_CONNECTION_STRING"] = "Server=localhost;Database=TestDb;Integrated Security=True;TrustServerCertificate=True;"
        };

        var config = new ConfigurationBuilder()
            .AddInMemoryCollection(inMemoryConfig)
            .Build();

        services.AddInfrastructureServices(config);
        var serviceProvider = services.BuildServiceProvider();

        // Act
        var dbContext = serviceProvider.GetService<ApplicationDbContext>();
        var interfaceContext = serviceProvider.GetService<IApplicationDbContext>();

        // Assert
        Assert.NotNull(dbContext);
        Assert.NotNull(interfaceContext);
        Assert.Same(dbContext, interfaceContext);
    }
}
