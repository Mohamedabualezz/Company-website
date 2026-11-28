using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Invox.Application.Features.ProjectRequests.Dtos;
using Invox.Domain.Entities;
using Invox.Domain.Enums;
using Invox.Infrastructure.Persistence;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace Invox.IntegrationTests.Endpoints;

public class ProjectRequestsEndpointTests : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly WebApplicationFactory<Program> _factory;
    private readonly HttpClient _client;
    private static readonly JsonSerializerOptions JsonOptions = new() { PropertyNameCaseInsensitive = true };

    public ProjectRequestsEndpointTests(WebApplicationFactory<Program> factory)
    {
        _factory = factory;
        _client = factory.CreateClient();
    }

    private static CreateProjectRequestDto CreateSampleDto() => new()
    {
        ProjectType = "saas-platform",
        ProjectScope = "Production Multi-Tenant SaaS",
        Complexity = "Intermediate",
        ProjectDescription = "Enterprise multi-tenant billing and operations management software platform.",
        SelectedFeatures = new List<string> { "Multi-Tenant Architecture", "Payment Gateway Integration" },
        FullName = "Robert Ford",
        CompanyName = "Delos Inc.",
        Email = "ford@delos.com",
        Phone = "+1 555-0188"
    };

    [Fact]
    public async Task PostProjectRequest_WithValidData_Returns201Created_AndPersistsToSqlServerWithNotification()
    {
        // Arrange
        var dto = CreateSampleDto();

        // Act
        var response = await _client.PostAsJsonAsync("/api/project-requests", dto);

        // Assert HTTP response
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);

        var responseDto = await response.Content.ReadFromJsonAsync<ProjectRequestResponseDto>(JsonOptions);
        Assert.NotNull(responseDto);
        Assert.StartsWith("INV-REQ-", responseDto.ReferenceNumber);
        Assert.Equal("New", responseDto.Status);
        Assert.True(responseDto.SubmittedAtUtc <= DateTime.UtcNow);

        // Assert database persistence in SQL Server
        using var scope = _factory.Services.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

        var savedRequest = await context.ProjectRequests
            .FirstOrDefaultAsync(r => r.ReferenceNumber == responseDto.ReferenceNumber);

        Assert.NotNull(savedRequest);
        Assert.Equal(dto.ProjectType.ToLowerInvariant(), savedRequest.ProjectType);
        Assert.Equal(dto.ProjectScope, savedRequest.ProjectScope);
        Assert.Equal(ProjectComplexity.Intermediate, savedRequest.Complexity);
        Assert.Equal(dto.FullName, savedRequest.FullName);
        Assert.Equal(dto.CompanyName, savedRequest.CompanyName);
        Assert.Equal(dto.Email.ToLowerInvariant(), savedRequest.Email);
        Assert.Equal(dto.Phone, savedRequest.Phone);
        Assert.Equal(ProjectRequestStatus.New, savedRequest.Status);
        Assert.Equal(2, savedRequest.SelectedFeatures.Count);

        // Assert atomic notification creation
        var notification = await context.Notifications
            .FirstOrDefaultAsync(n => n.RelatedEntityId == responseDto.ReferenceNumber);

        Assert.NotNull(notification);
        Assert.Equal(NotificationType.ProjectRequestReceived, notification.NotificationType);
        Assert.Contains(responseDto.ReferenceNumber, notification.Title);
        Assert.Contains(savedRequest.FullName, notification.Message);

        // Assert no NotificationRead records created (unread for all founders by default)
        var readCount = await context.NotificationReads
            .CountAsync(nr => nr.NotificationId == notification.Id);
        Assert.Equal(0, readCount);
    }

    [Fact]
    public async Task PostProjectRequest_WithInvalidProjectType_Returns400BadRequest()
    {
        // Arrange
        var dto = CreateSampleDto();
        dto.ProjectType = "unsupported-web3-blockchain";

        // Act
        var response = await _client.PostAsJsonAsync("/api/project-requests", dto);

        // Assert
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Theory]
    [InlineData("SaaS Platform", "saas-platform")]
    [InlineData("ERP System", "erp-system")]
    [InlineData("Custom Software", "custom-software")]
    [InlineData("Corporate Website", "corporate-website")]
    [InlineData("Mobile Application", "mobile-app")]
    public async Task PostProjectRequest_WithDisplayLabel_NormalizesAndPersistsSuccessfully(string inputType, string expectedCanonical)
    {
        // Arrange
        var dto = CreateSampleDto();
        dto.ProjectType = inputType;
        dto.Email = $"test-{Guid.NewGuid():N}@delos.com";

        // Act
        var response = await _client.PostAsJsonAsync("/api/project-requests", dto);

        // Assert
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);

        var responseDto = await response.Content.ReadFromJsonAsync<ProjectRequestResponseDto>(JsonOptions);
        Assert.NotNull(responseDto);

        using var scope = _factory.Services.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

        var saved = await context.ProjectRequests
            .FirstOrDefaultAsync(r => r.ReferenceNumber == responseDto.ReferenceNumber);

        Assert.NotNull(saved);
        Assert.Equal(expectedCanonical, saved.ProjectType);
    }

    [Fact]
    public async Task PostProjectRequest_WithInvalidComplexity_Returns400BadRequest()
    {
        // Arrange
        var dto = CreateSampleDto();
        dto.Complexity = "SuperComplex";

        // Act
        var response = await _client.PostAsJsonAsync("/api/project-requests", dto);

        // Assert
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task PostProjectRequest_WithMissingRequiredFields_Returns400BadRequest()
    {
        // Arrange
        var invalidDto = new CreateProjectRequestDto
        {
            ProjectType = "",
            FullName = "",
            Email = "invalid-email",
            Phone = "123" // Too short
        };

        // Act
        var response = await _client.PostAsJsonAsync("/api/project-requests", invalidDto);

        // Assert
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }
}
