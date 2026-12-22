using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Invox.Application.Features.Portfolio.Dtos;
using Invox.Domain.Entities;
using Invox.Domain.Enums;
using Invox.Infrastructure.Persistence;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace Invox.IntegrationTests.Endpoints;

public class ProjectsEndpointTests : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly WebApplicationFactory<Program> _factory;
    private readonly HttpClient _client;
    private static readonly JsonSerializerOptions JsonOptions = new() { PropertyNameCaseInsensitive = true };

    public ProjectsEndpointTests(WebApplicationFactory<Program> factory)
    {
        _factory = factory;
        _client = factory.CreateClient();

        using var scope = _factory.Services.CreateScope();
        var dbContext = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        Invox.IntegrationTests.Helpers.TestPortfolioSeeder.SeedAsync(dbContext).GetAwaiter().GetResult();
    }

    [Fact]
    public async Task GetProjects_ReturnsOnlyPublishedProjects_OrderedByDisplayOrder()
    {
        // Act
        var response = await _client.GetAsync("/api/projects");

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var projects = await response.Content.ReadFromJsonAsync<List<PortfolioProjectDto>>(JsonOptions);
        Assert.NotNull(projects);
        Assert.NotEmpty(projects);

        // Verify ordering by DisplayOrder
        for (int i = 0; i < projects.Count - 1; i++)
        {
            Assert.True(projects[i].DisplayOrder <= projects[i + 1].DisplayOrder);
        }
    }

    [Fact]
    public async Task GetProjects_WithCategoryFilter_ReturnsOnlyMatchingCategory()
    {
        // Act
        var response = await _client.GetAsync("/api/projects?category=Web");

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var projects = await response.Content.ReadFromJsonAsync<List<PortfolioProjectDto>>(JsonOptions);
        Assert.NotNull(projects);
        Assert.NotEmpty(projects);
        Assert.All(projects, p => Assert.Equal("Web", p.Category));
    }

    [Fact]
    public async Task GetProjects_WithCategoryAll_ReturnsAllCategories()
    {
        // Act
        var response = await _client.GetAsync("/api/projects?category=All");

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var projects = await response.Content.ReadFromJsonAsync<List<PortfolioProjectDto>>(JsonOptions);
        Assert.NotNull(projects);
        Assert.True(projects.Count >= 2);
    }

    [Fact]
    public async Task GetProjectBySlug_WithValidPublishedSlug_Returns200WithProjectDetails()
    {
        // Arrange
        var targetSlug = "enterprise-learning-platform";

        // Act
        var response = await _client.GetAsync($"/api/projects/{targetSlug}");

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var project = await response.Content.ReadFromJsonAsync<PortfolioProjectDto>(JsonOptions);
        Assert.NotNull(project);
        Assert.Equal(targetSlug, project.Slug);
        Assert.Equal("Enterprise Learning Platform", project.Title);
        Assert.Equal("Web", project.Category);
        Assert.NotEmpty(project.Technologies);
    }

    [Fact]
    public async Task GetProjectBySlug_WithNonExistentSlug_Returns404NotFound()
    {
        // Act
        var response = await _client.GetAsync("/api/projects/completely-non-existent-slug");

        // Assert
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task UnpublishedProject_ShouldNeverBeExposed_InListOrBySlug()
    {
        // Arrange - Insert an unpublished project directly into SQL Server
        using var scope = _factory.Services.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

        var unpublishedSlug = "top-secret-internal-system-" + Guid.NewGuid().ToString("N")[..8];
        var unpublishedProject = new PortfolioProject(
            title: "Top Secret Internal System",
            slug: unpublishedSlug,
            shortDescription: "Classified unreleased internal project.",
            description: "Detailed internal architecture.",
            category: PortfolioCategory.ERP,
            technologies: new[] { "C#", "SQL Server" },
            thumbnailUrl: "/assets/secret.png",
            isPublished: false); // NOT PUBLISHED

        context.PortfolioProjects.Add(unpublishedProject);
        await context.SaveChangesAsync();

        // Act 1 - Check public list endpoint
        var listResponse = await _client.GetAsync("/api/projects");
        var listProjects = await listResponse.Content.ReadFromJsonAsync<List<PortfolioProjectDto>>(JsonOptions);

        // Assert 1 - List must not contain unpublished project
        Assert.NotNull(listProjects);
        Assert.DoesNotContain(listProjects, p => p.Slug == unpublishedSlug);

        // Act 2 - Check direct slug endpoint
        var detailResponse = await _client.GetAsync($"/api/projects/{unpublishedSlug}");

        // Assert 2 - Direct slug lookup must return 404 Not Found
        Assert.Equal(HttpStatusCode.NotFound, detailResponse.StatusCode);

        // Cleanup
        context.PortfolioProjects.Remove(unpublishedProject);
        await context.SaveChangesAsync();
    }
}
