using System.Text.RegularExpressions;
using Invox.Application.Common.Interfaces;
using Invox.Domain.Entities;
using Invox.Domain.Enums;
using Invox.Infrastructure.Persistence;
using Invox.Infrastructure.Services;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace Invox.UnitTests.Services;

public class ReferenceNumberGeneratorTests
{
    private class FixedDateTimeProvider : IDateTimeProvider
    {
        public DateTime UtcNow => new(2026, 11, 18, 12, 0, 0, DateTimeKind.Utc);
    }

    private static ApplicationDbContext CreateDbContext()
    {
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;
        return new ApplicationDbContext(options);
    }

    [Fact]
    public async Task GenerateReferenceNumberAsync_ShouldMatchExpectedFormat()
    {
        // Arrange
        using var context = CreateDbContext();
        var dateTimeProvider = new FixedDateTimeProvider();
        var generator = new ReferenceNumberGenerator(context, dateTimeProvider);

        // Act
        var referenceNumber = await generator.GenerateReferenceNumberAsync();

        // Assert
        Assert.NotNull(referenceNumber);
        Assert.StartsWith("INV-REQ-20261118-", referenceNumber);
        Assert.Matches(@"^INV-REQ-20261118-[2-9A-Z]{4}$", referenceNumber);
    }

    [Fact]
    public async Task GenerateReferenceNumberAsync_ShouldGenerateGuaranteedUniqueNumbers()
    {
        // Arrange
        using var context = CreateDbContext();
        var dateTimeProvider = new FixedDateTimeProvider();
        var generator = new ReferenceNumberGenerator(context, dateTimeProvider);

        // Pre-populate an existing reference number
        var existingRef = "INV-REQ-20261118-TEST";
        var existingRequest = new ProjectRequest(
            referenceNumber: existingRef,
            projectType: "saas-platform",
            projectScope: "MVP",
            complexity: ProjectComplexity.Basic,
            projectDescription: "Existing test request description with enough length.",
            selectedFeatures: new[] { "Auth" },
            fullName: "Existing User",
            email: "user@test.com",
            phone: "+1 555-0100");

        context.ProjectRequests.Add(existingRequest);
        await context.SaveChangesAsync();

        // Act
        var generatedNumbers = new HashSet<string>();
        for (int i = 0; i < 20; i++)
        {
            var refNum = await generator.GenerateReferenceNumberAsync();
            generatedNumbers.Add(refNum);
        }

        // Assert
        Assert.Equal(20, generatedNumbers.Count);
        Assert.DoesNotContain(existingRef, generatedNumbers);
    }
}
