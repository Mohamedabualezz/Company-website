using Invox.Domain.Entities;
using Invox.Domain.Enums;
using Invox.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace Invox.IntegrationTests.Persistence;

public class SqlServerIntegrationTests
{
    private const string ConnectionString = "Server=localhost;Database=InvoxIntegrationTestDb;Integrated Security=True;TrustServerCertificate=True;";

    private ApplicationDbContext CreateRealDbContext()
    {
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseSqlServer(ConnectionString)
            .Options;

        return new ApplicationDbContext(options);
    }

    [Fact]
    public async Task CanConnectToSqlServerDatabase()
    {
        // Arrange
        await using var context = CreateRealDbContext();

        // Act
        var canConnect = await context.Database.CanConnectAsync();

        // Assert
        Assert.True(canConnect, "Expected to successfully connect to local SQL Server database 'InvoxIntegrationTestDb'.");
    }

    [Fact]
    public async Task CanInsertAndRetrieveProjectRequest_WithJsonCollection()
    {
        // Arrange
        await using var context = CreateRealDbContext();
        var uniqueRef = $"TEST-{Guid.NewGuid():N}"[..20];
        var features = new List<string> { "AI / LLM Integration", "Real-time WebSocket / Chat" };

        var request = new ProjectRequest(
            uniqueRef,
            "saas-platform",
            "Multi-Tenant SaaS",
            ProjectComplexity.Advanced,
            "Integration test project description for verified SQL Server testing.",
            features,
            "Integration Tester",
            "test@invox.dev",
            "+1 555-0199",
            "INVOX QA");

        // Act: Save
        await context.ProjectRequests.AddAsync(request);
        await context.SaveChangesAsync();

        // Act: Retrieve in fresh context
        await using var queryContext = CreateRealDbContext();
        var retrieved = await queryContext.ProjectRequests.FirstOrDefaultAsync(r => r.ReferenceNumber == uniqueRef);

        // Assert
        Assert.NotNull(retrieved);
        Assert.Equal(uniqueRef, retrieved.ReferenceNumber);
        Assert.Equal("saas-platform", retrieved.ProjectType);
        Assert.Equal(ProjectComplexity.Advanced, retrieved.Complexity);
        Assert.Equal(2, retrieved.SelectedFeatures.Count);
        Assert.Contains("AI / LLM Integration", retrieved.SelectedFeatures);
        Assert.Contains("Real-time WebSocket / Chat", retrieved.SelectedFeatures);

        // Cleanup test record
        queryContext.ProjectRequests.Remove(retrieved);
        await queryContext.SaveChangesAsync();
    }

    [Fact]
    public async Task UniqueReferenceNumber_ShouldThrowException_OnDuplicateInsert()
    {
        // Arrange
        await using var context = CreateRealDbContext();
        var duplicateRef = $"DUP-{Guid.NewGuid():N}"[..20];

        var request1 = new ProjectRequest(
            duplicateRef, "web-app", "MVP", ProjectComplexity.Basic,
            "First record description", [], "User One", "user1@test.com", "+1 555-1111");

        var request2 = new ProjectRequest(
            duplicateRef, "mobile-app", "V1", ProjectComplexity.Intermediate,
            "Second record description", [], "User Two", "user2@test.com", "+1 555-2222");

        await context.ProjectRequests.AddAsync(request1);
        await context.SaveChangesAsync();

        try
        {
            // Act & Assert
            await using var duplicateContext = CreateRealDbContext();
            await duplicateContext.ProjectRequests.AddAsync(request2);

            await Assert.ThrowsAsync<DbUpdateException>(async () =>
            {
                await duplicateContext.SaveChangesAsync();
            });
        }
        finally
        {
            // Cleanup
            await using var cleanupContext = CreateRealDbContext();
            var record = await cleanupContext.ProjectRequests.FirstOrDefaultAsync(r => r.ReferenceNumber == duplicateRef);
            if (record != null)
            {
                cleanupContext.ProjectRequests.Remove(record);
                await cleanupContext.SaveChangesAsync();
            }
        }
    }
}
