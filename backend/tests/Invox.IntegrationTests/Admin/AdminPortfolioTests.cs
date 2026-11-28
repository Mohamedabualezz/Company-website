using System.Net;
using System.Net.Http.Json;
using Invox.Application.Common.Models;
using Invox.Application.Features.Admin.Portfolio.Dtos;
using Invox.Application.Features.Portfolio.Dtos;
using Microsoft.AspNetCore.Mvc.Testing;
using Xunit;

namespace Invox.IntegrationTests.Admin;

public class AdminPortfolioTests : AdminTestBase
{
    public AdminPortfolioTests(WebApplicationFactory<Program> factory) : base(factory)
    {
    }

    [Fact]
    public async Task Portfolio_FullLifecycle_CreateReadUpdateDeleteAndPublishControl()
    {
        var token = await GetFounderTokenAsync(1);
        var adminClient = CreateFounderClient(token);

        var uniqueSlug = $"test-project-{Guid.NewGuid():N}".Substring(0, 24);

        // 1. Create unpublished project
        var createDto = new CreatePortfolioProjectDto
        {
            Title = "Autonomous Robotics Fleet Manager",
            Slug = uniqueSlug,
            ShortDescription = "Centralized mission control for autonomous AGV units.",
            Description = "Full case study details of real-time robotic fleet coordination.",
            Category = "AI",
            Technologies = ["C#", "ROS", "WebSockets", "Angular"],
            ThumbnailUrl = "https://cdn.invox.local/fleet.png",
            ProjectUrl = "https://fleet.invox.local",
            IsFeatured = true,
            DisplayOrder = 10,
            IsPublished = false // Initially UNPUBLISHED
        };

        var createResponse = await adminClient.PostAsJsonAsync("/api/admin/projects", createDto);
        Assert.Equal(HttpStatusCode.Created, createResponse.StatusCode);
        Assert.NotNull(createResponse.Headers.Location);

        var createdDto = await createResponse.Content.ReadFromJsonAsync<AdminPortfolioProjectDto>(JsonOptions);
        Assert.NotNull(createdDto);
        Assert.Equal(uniqueSlug, createdDto.Slug);
        Assert.False(createdDto.IsPublished);
        var projectId = createdDto.Id;

        // 2. Verify Admin can see it
        var getAdminResponse = await adminClient.GetAsync($"/api/admin/projects/{projectId}");
        Assert.Equal(HttpStatusCode.OK, getAdminResponse.StatusCode);

        // 3. Verify Public API does NOT see unpublished project
        var publicListResponse = await Client.GetAsync("/api/projects");
        var publicProjects = await publicListResponse.Content.ReadFromJsonAsync<List<PortfolioProjectDto>>(JsonOptions);
        Assert.NotNull(publicProjects);
        Assert.DoesNotContain(publicProjects, p => p.Slug == uniqueSlug);

        var publicDetailResponse = await Client.GetAsync($"/api/projects/{uniqueSlug}");
        Assert.Equal(HttpStatusCode.NotFound, publicDetailResponse.StatusCode);

        // 4. Update project to PUBLISHED
        var updateDto = new UpdatePortfolioProjectDto
        {
            Title = "Autonomous Robotics Fleet Manager - Live",
            Slug = uniqueSlug,
            ShortDescription = "Updated live description for robotic fleet coordination.",
            Description = "Full case study details with production metrics.",
            Category = "AI",
            Technologies = ["C#", "ROS2", "SignalR"],
            ThumbnailUrl = "https://cdn.invox.local/fleet-v2.png",
            ProjectUrl = "https://fleet.invox.local",
            IsFeatured = true,
            DisplayOrder = 5,
            IsPublished = true // NOW PUBLISHED
        };

        var updateResponse = await adminClient.PutAsJsonAsync($"/api/admin/projects/{projectId}", updateDto);
        Assert.Equal(HttpStatusCode.OK, updateResponse.StatusCode);
        var updatedDto = await updateResponse.Content.ReadFromJsonAsync<AdminPortfolioProjectDto>(JsonOptions);
        Assert.NotNull(updatedDto);
        Assert.True(updatedDto.IsPublished);
        Assert.Equal("Autonomous Robotics Fleet Manager - Live", updatedDto.Title);

        // 5. Verify Public API NOW sees the project
        var publicDetailResponse2 = await Client.GetAsync($"/api/projects/{uniqueSlug}");
        Assert.Equal(HttpStatusCode.OK, publicDetailResponse2.StatusCode);
        var publicDetail = await publicDetailResponse2.Content.ReadFromJsonAsync<PortfolioProjectDto>(JsonOptions);
        Assert.NotNull(publicDetail);
        Assert.Equal("Autonomous Robotics Fleet Manager - Live", publicDetail.Title);

        // 6. Delete project
        var deleteResponse = await adminClient.DeleteAsync($"/api/admin/projects/{projectId}");
        Assert.Equal(HttpStatusCode.NoContent, deleteResponse.StatusCode);

        // 7. Verify deletion
        var getAdminAfterDelete = await adminClient.GetAsync($"/api/admin/projects/{projectId}");
        Assert.Equal(HttpStatusCode.NotFound, getAdminAfterDelete.StatusCode);

        var getPublicAfterDelete = await Client.GetAsync($"/api/projects/{uniqueSlug}");
        Assert.Equal(HttpStatusCode.NotFound, getPublicAfterDelete.StatusCode);
    }

    [Fact]
    public async Task CreateProject_WithDuplicateSlug_Returns409Conflict()
    {
        var token = await GetFounderTokenAsync(1);
        var adminClient = CreateFounderClient(token);

        var duplicateSlug = $"duplicate-slug-{Guid.NewGuid():N}".Substring(0, 24);

        var dto1 = new CreatePortfolioProjectDto
        {
            Title = "Project Alpha",
            Slug = duplicateSlug,
            ShortDescription = "Alpha description",
            Description = "Alpha full description",
            Category = "Web",
            Technologies = [".NET"],
            ThumbnailUrl = "https://cdn.invox.local/alpha.png"
        };

        var res1 = await adminClient.PostAsJsonAsync("/api/admin/projects", dto1);
        Assert.Equal(HttpStatusCode.Created, res1.StatusCode);

        // Attempt second creation with identical slug
        var dto2 = new CreatePortfolioProjectDto
        {
            Title = "Project Beta",
            Slug = duplicateSlug,
            ShortDescription = "Beta description",
            Description = "Beta full description",
            Category = "SaaS",
            Technologies = ["Angular"],
            ThumbnailUrl = "https://cdn.invox.local/beta.png"
        };

        var res2 = await adminClient.PostAsJsonAsync("/api/admin/projects", dto2);
        Assert.Equal(HttpStatusCode.Conflict, res2.StatusCode);
    }

    [Fact]
    public async Task UpdateProject_WhenNonExistent_Returns404NotFound()
    {
        var token = await GetFounderTokenAsync(1);
        var adminClient = CreateFounderClient(token);

        var updateDto = new UpdatePortfolioProjectDto
        {
            Title = "NonExistent Project",
            Slug = "non-existent-project",
            ShortDescription = "Description",
            Description = "Full description",
            Category = "Web",
            Technologies = ["C#"],
            ThumbnailUrl = "https://cdn.invox.local/img.png"
        };

        var response = await adminClient.PutAsJsonAsync($"/api/admin/projects/{Guid.NewGuid()}", updateDto);
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task DeleteProject_WhenNonExistent_Returns404NotFound()
    {
        var token = await GetFounderTokenAsync(1);
        var adminClient = CreateFounderClient(token);

        var response = await adminClient.DeleteAsync($"/api/admin/projects/{Guid.NewGuid()}");
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }
}
