using System.Net;
using System.Net.Http.Json;
using Invox.Application.Common.Models;
using Invox.Application.Features.Admin.ProjectRequests.Dtos;
using Invox.Domain.Entities;
using Invox.Domain.Enums;
using Microsoft.AspNetCore.Mvc.Testing;
using Xunit;

namespace Invox.IntegrationTests.Admin;

public class AdminProjectRequestsTests : AdminTestBase
{
    public AdminProjectRequestsTests(WebApplicationFactory<Program> factory) : base(factory)
    {
    }

    [Fact]
    public async Task GetProjectRequests_ReturnsPaginatedResults_NewestFirst()
    {
        // Arrange
        var token = await GetFounderTokenAsync(1);
        var client = CreateFounderClient(token);

        // Act
        var response = await client.GetAsync("/api/admin/project-requests?page=1&pageSize=5");

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var result = await response.Content.ReadFromJsonAsync<PagedResult<AdminProjectRequestDto>>(JsonOptions);
        Assert.NotNull(result);
        Assert.True(result.PageSize == 5);
        Assert.True(result.Page == 1);
        Assert.NotNull(result.Items);

        // Ensure sorted descending by CreatedAtUtc
        if (result.Items.Count >= 2)
        {
            Assert.True(result.Items[0].CreatedAtUtc >= result.Items[1].CreatedAtUtc);
        }
    }

    [Fact]
    public async Task GetProjectRequests_WithFilterAndSearch_ReturnsMatchingResults()
    {
        // Arrange - Seed a distinct project request
        using (var db = GetDbContext())
        {
            var uniqueEmail = $"searchtest_{Guid.NewGuid():N}@enterprise.local";
            var request = new ProjectRequest(
                referenceNumber: $"INV-REQ-SRCH-{Guid.NewGuid():N}".Substring(0, 20).ToUpperInvariant(),
                projectType: "saas-platform",
                projectScope: "Searchable Scope Project",
                complexity: ProjectComplexity.Advanced,
                projectDescription: "Distinct search target description",
                selectedFeatures: ["Custom Feature"],
                fullName: "Search Customer",
                email: uniqueEmail,
                phone: "+1 555-9999",
                companyName: "Search Corp");

            db.ProjectRequests.Add(request);
            await db.SaveChangesAsync();
        }

        var token = await GetFounderTokenAsync(1);
        var client = CreateFounderClient(token);

        // Act - Search by customer name
        var response = await client.GetAsync("/api/admin/project-requests?search=Search%20Customer&status=New");

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var result = await response.Content.ReadFromJsonAsync<PagedResult<AdminProjectRequestDto>>(JsonOptions);
        Assert.NotNull(result);
        Assert.Contains(result.Items, r => r.FullName == "Search Customer");
    }

    [Fact]
    public async Task GetProjectRequestById_WhenExists_ReturnsCompleteDetails()
    {
        // Arrange
        Guid requestId;
        string referenceNumber;
        using (var db = GetDbContext())
        {
            var request = new ProjectRequest(
                referenceNumber: $"INV-REQ-ID-{Guid.NewGuid():N}".Substring(0, 19).ToUpperInvariant(),
                projectType: "mobile-app",
                projectScope: "Mobile App Inspection",
                complexity: ProjectComplexity.Intermediate,
                projectDescription: "Detailed inspection testing",
                selectedFeatures: ["Push Notifications", "Biometrics"],
                fullName: "Inspection Tester",
                email: "inspect@tester.local",
                phone: "+1 555-1234",
                companyName: "Tester LLC");

            db.ProjectRequests.Add(request);
            await db.SaveChangesAsync();
            requestId = request.Id;
            referenceNumber = request.ReferenceNumber;
        }

        var token = await GetFounderTokenAsync(1);
        var client = CreateFounderClient(token);

        // Act
        var response = await client.GetAsync($"/api/admin/project-requests/{requestId}");

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var dto = await response.Content.ReadFromJsonAsync<AdminProjectRequestDto>(JsonOptions);
        Assert.NotNull(dto);
        Assert.Equal(requestId, dto.Id);
        Assert.Equal(referenceNumber, dto.ReferenceNumber);
        Assert.Equal("mobile-app", dto.ProjectType);
        Assert.Equal("Intermediate", dto.Complexity);
        Assert.Equal("Inspection Tester", dto.FullName);
        Assert.Equal("New", dto.Status);
    }

    [Fact]
    public async Task GetProjectRequestById_WhenNonExistent_Returns404NotFound()
    {
        var token = await GetFounderTokenAsync(1);
        var client = CreateFounderClient(token);

        var response = await client.GetAsync($"/api/admin/project-requests/{Guid.NewGuid()}");
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task UpdateStatus_ValidStatus_UpdatesRequestAndPreservesCustomerData()
    {
        // Arrange
        Guid requestId;
        string originalRef;
        using (var db = GetDbContext())
        {
            var request = new ProjectRequest(
                referenceNumber: $"INV-REQ-STAT-{Guid.NewGuid():N}".Substring(0, 20).ToUpperInvariant(),
                projectType: "ecommerce-store",
                projectScope: "Status Update Scope",
                complexity: ProjectComplexity.Basic,
                projectDescription: "Status transition test",
                selectedFeatures: ["Shopping Cart"],
                fullName: "Status Tester",
                email: "status@tester.local",
                phone: "+1 555-5555");

            db.ProjectRequests.Add(request);
            await db.SaveChangesAsync();
            requestId = request.Id;
            originalRef = request.ReferenceNumber;
        }

        var token = await GetFounderTokenAsync(1);
        var client = CreateFounderClient(token);

        // Act - Transition status from New -> InReview
        var patchResponse = await client.PatchAsJsonAsync(
            $"/api/admin/project-requests/{requestId}/status",
            new UpdateProjectRequestStatusDto { Status = "InReview" });

        // Assert
        Assert.Equal(HttpStatusCode.OK, patchResponse.StatusCode);
        var updatedDto = await patchResponse.Content.ReadFromJsonAsync<AdminProjectRequestDto>(JsonOptions);
        Assert.NotNull(updatedDto);
        Assert.Equal("InReview", updatedDto.Status);
        Assert.Equal(originalRef, updatedDto.ReferenceNumber);
        Assert.Equal("Status Tester", updatedDto.FullName);
        Assert.NotNull(updatedDto.UpdatedAtUtc);

        // Verify in database
        using (var db = GetDbContext())
        {
            var saved = await db.ProjectRequests.FindAsync(requestId);
            Assert.NotNull(saved);
            Assert.Equal(ProjectRequestStatus.InReview, saved.Status);
            Assert.Equal(originalRef, saved.ReferenceNumber);
        }
    }

    [Fact]
    public async Task UpdateStatus_WithInvalidStatus_Returns400BadRequest()
    {
        // Arrange
        Guid requestId;
        using (var db = GetDbContext())
        {
            var request = new ProjectRequest(
                referenceNumber: $"INV-REQ-INV-{Guid.NewGuid():N}".Substring(0, 19).ToUpperInvariant(),
                projectType: "corporate-website",
                projectScope: "Invalid Status Scope",
                complexity: ProjectComplexity.Basic,
                projectDescription: "Invalid status test",
                selectedFeatures: [],
                fullName: "Invalid Tester",
                email: "invalid@tester.local",
                phone: "+1 555-0000");

            db.ProjectRequests.Add(request);
            await db.SaveChangesAsync();
            requestId = request.Id;
        }

        var token = await GetFounderTokenAsync(1);
        var client = CreateFounderClient(token);

        // Act
        var patchResponse = await client.PatchAsJsonAsync(
            $"/api/admin/project-requests/{requestId}/status",
            new UpdateProjectRequestStatusDto { Status = "NonExistentStatus" });

        // Assert
        Assert.Equal(HttpStatusCode.BadRequest, patchResponse.StatusCode);
    }
}
