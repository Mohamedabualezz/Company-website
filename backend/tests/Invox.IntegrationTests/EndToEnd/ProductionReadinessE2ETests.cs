using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using Invox.Application.Common.Models;
using Invox.Application.Features.Admin.ContactMessages.Dtos;
using Invox.Application.Features.Admin.Metrics.Dtos;
using Invox.Application.Features.Admin.Notifications.Dtos;
using Invox.Application.Features.Admin.Portfolio.Dtos;
using Invox.Application.Features.Admin.ProjectRequests.Dtos;
using Invox.Application.Features.Contact.Dtos;
using Invox.Application.Features.Portfolio.Dtos;
using Invox.Application.Features.ProjectRequests.Dtos;
using Invox.Domain.Entities;
using Invox.Domain.Enums;
using Invox.Infrastructure.Persistence;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.SignalR.Client;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace Invox.IntegrationTests.EndToEnd;

public class ProductionReadinessE2ETests : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly WebApplicationFactory<Program> _factory;
    private readonly HttpClient _client;
    private static readonly JsonSerializerOptions JsonOptions = new() { PropertyNameCaseInsensitive = true };

    public ProductionReadinessE2ETests(WebApplicationFactory<Program> factory)
    {
        _factory = factory;
        _client = factory.CreateClient();

        using var scope = _factory.Services.CreateScope();
        var dbContext = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        Invox.IntegrationTests.Helpers.TestPortfolioSeeder.SeedAsync(dbContext).GetAwaiter().GetResult();
    }

    [Fact]
    public async Task PublicWebsite_EndToEnd_Workflow_ExecutesSuccessfully()
    {
        // 1. Submit a Contact Message
        var contactDto = new CreateContactMessageDto
        {
            FullName = "Elena Rostova",
            Email = "elena.rostova@techcorp.local",
            Phone = "+15551234567",
            Subject = "Enterprise Cloud Migration",
            Message = "We require full engineering assessment for multi-tenant microservices architecture."
        };

        var contactResponse = await _client.PostAsJsonAsync("/api/contact", contactDto);
        Assert.Equal(HttpStatusCode.Created, contactResponse.StatusCode);
        var contactResult = await contactResponse.Content.ReadFromJsonAsync<ContactMessageResponseDto>(JsonOptions);
        Assert.NotNull(contactResult);
        Assert.NotEqual(Guid.Empty, contactResult.Id);
        Assert.Equal("Unread", contactResult.Status);

        // 2. Submit a Project Builder request
        var projectRequestDto = new CreateProjectRequestDto
        {
            ProjectType = "custom-software",
            ProjectScope = "Enterprise",
            Complexity = "Advanced",
            ProjectDescription = "Custom multi-region distribution system with live proctoring and real-time telemetry.",
            SelectedFeatures = ["Authentication & RBAC", "Real-time Notifications", "Audit Logging"],
            FullName = "Alexander Wright",
            CompanyName = "Wright Aeronautics",
            Email = "alex.wright@wrightaero.local",
            Phone = "+15559876543"
        };

        var projectRequestResponse = await _client.PostAsJsonAsync("/api/project-requests", projectRequestDto);
        Assert.Equal(HttpStatusCode.Created, projectRequestResponse.StatusCode);

        // 3. Receive server-generated Reference Number
        var projectRequestResult = await projectRequestResponse.Content.ReadFromJsonAsync<ProjectRequestResponseDto>(JsonOptions);
        Assert.NotNull(projectRequestResult);
        Assert.StartsWith("INV-REQ-", projectRequestResult.ReferenceNumber);
        Assert.Equal("New", projectRequestResult.Status);

        // 4. Browse published portfolio projects
        var projectsResponse = await _client.GetAsync("/api/projects");
        Assert.Equal(HttpStatusCode.OK, projectsResponse.StatusCode);
        var projects = await projectsResponse.Content.ReadFromJsonAsync<IReadOnlyList<PortfolioProjectDto>>(JsonOptions);
        Assert.NotNull(projects);
        Assert.NotEmpty(projects);

        // 5. Open a project detail page
        var firstSlug = projects[0].Slug;
        var detailResponse = await _client.GetAsync($"/api/projects/{firstSlug}");
        Assert.Equal(HttpStatusCode.OK, detailResponse.StatusCode);
        var detail = await detailResponse.Content.ReadFromJsonAsync<PortfolioProjectDto>(JsonOptions);
        Assert.NotNull(detail);
        Assert.Equal(firstSlug, detail.Slug);
    }

    [Fact]
    public async Task AdminDashboard_EndToEnd_Workflow_ExecutesSuccessfully()
    {
        // 1. Log in as Founder 1 (Ali)
        var token = await GetTokenAsync("ali@gmail.com", "123456");

        using var adminClient = _factory.CreateClient();
        adminClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

        // 2. Review dashboard metrics
        var metricsResponse = await adminClient.GetAsync("/api/admin/metrics");
        Assert.Equal(HttpStatusCode.OK, metricsResponse.StatusCode);
        var metrics = await metricsResponse.Content.ReadFromJsonAsync<DashboardMetricsDto>(JsonOptions);
        Assert.NotNull(metrics);
        Assert.True(metrics.TotalProjectRequests >= 0);

        // 3. Open and update a Project Request status
        var requestsListResponse = await adminClient.GetAsync("/api/admin/project-requests?page=1&pageSize=5");
        Assert.Equal(HttpStatusCode.OK, requestsListResponse.StatusCode);
        var requestsResult = await requestsListResponse.Content.ReadFromJsonAsync<PagedResult<AdminProjectRequestDto>>(JsonOptions);
        Assert.NotNull(requestsResult);

        if (requestsResult.Items.Count > 0)
        {
            var targetRequest = requestsResult.Items[0];
            var updateStatusResponse = await adminClient.PatchAsJsonAsync(
                $"/api/admin/project-requests/{targetRequest.Id}/status",
                new UpdateProjectRequestStatusDto { Status = "InReview" });
            Assert.Equal(HttpStatusCode.OK, updateStatusResponse.StatusCode);
        }

        // 4. Open and update a Contact Message status
        var messagesListResponse = await adminClient.GetAsync("/api/admin/contact-messages?page=1&pageSize=5");
        Assert.Equal(HttpStatusCode.OK, messagesListResponse.StatusCode);
        var messagesResult = await messagesListResponse.Content.ReadFromJsonAsync<PagedResult<AdminContactMessageDto>>(JsonOptions);
        Assert.NotNull(messagesResult);

        if (messagesResult.Items.Count > 0)
        {
            var targetMsg = messagesResult.Items[0];
            var updateMsgResponse = await adminClient.PatchAsJsonAsync(
                $"/api/admin/contact-messages/{targetMsg.Id}/status",
                new UpdateContactMessageStatusDto { Status = "Replied" });
            Assert.Equal(HttpStatusCode.OK, updateMsgResponse.StatusCode);
        }

        // 5. Create, Edit, Unpublish and Re-publish a Portfolio Project
        var uniqueSlug = $"e2e-project-{Guid.NewGuid():N}";
        var createDto = new CreatePortfolioProjectDto
        {
            Title = "E2E Automated Case Study",
            Slug = uniqueSlug,
            ShortDescription = "Automated end-to-end integration test deliverable.",
            Description = "Engineered strictly for production quality assurance testing.",
            Category = "Web",
            Technologies = ["Angular 22", "ASP.NET Core", "SQL Server"],
            ThumbnailUrl = "https://images.unsplash.com/photo-test",
            IsFeatured = false,
            DisplayOrder = 99,
            IsPublished = false // Start as draft (unpublished)
        };

        // Create
        var createProjResponse = await adminClient.PostAsJsonAsync("/api/admin/projects", createDto);
        Assert.Equal(HttpStatusCode.Created, createProjResponse.StatusCode);
        var createdProj = await createProjResponse.Content.ReadFromJsonAsync<AdminPortfolioProjectDto>(JsonOptions);
        Assert.NotNull(createdProj);

        // 6. Verify unpublished project is NOT publicly accessible
        var publicDraftResponse = await _client.GetAsync($"/api/projects/{uniqueSlug}");
        Assert.Equal(HttpStatusCode.NotFound, publicDraftResponse.StatusCode);

        // 7. Publish project
        var updateDto = new UpdatePortfolioProjectDto
        {
            Title = createdProj.Title,
            Slug = createdProj.Slug,
            ShortDescription = createdProj.ShortDescription,
            Description = createdProj.Description,
            Category = createdProj.Category,
            Technologies = [.. createdProj.Technologies],
            ThumbnailUrl = createdProj.ThumbnailUrl,
            IsFeatured = true,
            DisplayOrder = createdProj.DisplayOrder,
            IsPublished = true // Now published
        };

        var publishResponse = await adminClient.PutAsJsonAsync($"/api/admin/projects/{createdProj.Id}", updateDto);
        Assert.Equal(HttpStatusCode.OK, publishResponse.StatusCode);

        // 8. Verify published project IS now publicly accessible
        var publicPublishedResponse = await _client.GetAsync($"/api/projects/{uniqueSlug}");
        Assert.Equal(HttpStatusCode.OK, publicPublishedResponse.StatusCode);

        // Cleanup project
        var deleteResponse = await adminClient.DeleteAsync($"/api/admin/projects/{createdProj.Id}");
        Assert.Equal(HttpStatusCode.NoContent, deleteResponse.StatusCode);
    }

    [Fact]
    public async Task ThreeFounder_Isolation_Workflow_ExecutesSuccessfully()
    {
        // 1. Authenticate all three founders
        var founder1Token = await GetTokenAsync("ali@gmail.com", "123456");
        var founder2Token = await GetTokenAsync("mohamed@gmail.com", "123456");
        var founder3Token = await GetTokenAsync("ezz@gmail.com", "123456");

        using var client1 = CreateAuthenticatedClient(founder1Token);
        using var client2 = CreateAuthenticatedClient(founder2Token);
        using var client3 = CreateAuthenticatedClient(founder3Token);

        // 2. Verify all founders can access /api/auth/me and have role "Founder"
        var me1 = await (await client1.GetAsync("/api/auth/me")).Content.ReadFromJsonAsync<UserInfo>(JsonOptions);
        var me2 = await (await client2.GetAsync("/api/auth/me")).Content.ReadFromJsonAsync<UserInfo>(JsonOptions);
        var me3 = await (await client3.GetAsync("/api/auth/me")).Content.ReadFromJsonAsync<UserInfo>(JsonOptions);

        Assert.NotNull(me1);
        Assert.NotNull(me2);
        Assert.NotNull(me3);
        Assert.Equal("Founder", me1.Role);
        Assert.Equal("Founder", me2.Role);
        Assert.Equal("Founder", me3.Role);
        Assert.NotEqual(me1.Id, me2.Id);
        Assert.NotEqual(me2.Id, me3.Id);

        // 3. Generate a fresh notification
        Guid notificationId;
        using (var scope = _factory.Services.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
            var notif = new Notification(
                title: "Production E2E Alert",
                message: "Validating three founder isolated read tracking.",
                notificationType: NotificationType.ProjectRequestReceived,
                relatedEntityId: Guid.NewGuid().ToString());
            db.Notifications.Add(notif);
            await db.SaveChangesAsync();
            notificationId = notif.Id;
        }

        // 4. Initial state: Notification is unread for all 3 founders
        var list1 = await (await client1.GetAsync("/api/admin/notifications?page=1&pageSize=50")).Content.ReadFromJsonAsync<PagedResult<AdminNotificationDto>>(JsonOptions);
        var list2 = await (await client2.GetAsync("/api/admin/notifications?page=1&pageSize=50")).Content.ReadFromJsonAsync<PagedResult<AdminNotificationDto>>(JsonOptions);
        var list3 = await (await client3.GetAsync("/api/admin/notifications?page=1&pageSize=50")).Content.ReadFromJsonAsync<PagedResult<AdminNotificationDto>>(JsonOptions);

        var n1 = list1!.Items.First(x => x.Id == notificationId);
        var n2 = list2!.Items.First(x => x.Id == notificationId);
        var n3 = list3!.Items.First(x => x.Id == notificationId);

        Assert.False(n1.IsRead);
        Assert.False(n2.IsRead);
        Assert.False(n3.IsRead);

        // 5. Mark as read as Founder 1
        var markReadRes1 = await client1.PatchAsync($"/api/admin/notifications/{notificationId}/read", null);
        Assert.Equal(HttpStatusCode.OK, markReadRes1.StatusCode);

        // 6. Verify Founder 1 sees it as read, but Founder 2 and 3 still see it as unread
        var n1After = (await (await client1.GetAsync("/api/admin/notifications?page=1&pageSize=50")).Content.ReadFromJsonAsync<PagedResult<AdminNotificationDto>>(JsonOptions))!.Items.First(x => x.Id == notificationId);
        var n2After = (await (await client2.GetAsync("/api/admin/notifications?page=1&pageSize=50")).Content.ReadFromJsonAsync<PagedResult<AdminNotificationDto>>(JsonOptions))!.Items.First(x => x.Id == notificationId);
        var n3After = (await (await client3.GetAsync("/api/admin/notifications?page=1&pageSize=50")).Content.ReadFromJsonAsync<PagedResult<AdminNotificationDto>>(JsonOptions))!.Items.First(x => x.Id == notificationId);

        Assert.True(n1After.IsRead);
        Assert.False(n2After.IsRead);
        Assert.False(n3After.IsRead);

        // 7. Founder 2 marks it as read independently
        var markReadRes2 = await client2.PatchAsync($"/api/admin/notifications/{notificationId}/read", null);
        Assert.Equal(HttpStatusCode.OK, markReadRes2.StatusCode);

        var n2Final = (await (await client2.GetAsync("/api/admin/notifications?page=1&pageSize=50")).Content.ReadFromJsonAsync<PagedResult<AdminNotificationDto>>(JsonOptions))!.Items.First(x => x.Id == notificationId);
        var n3Final = (await (await client3.GetAsync("/api/admin/notifications?page=1&pageSize=50")).Content.ReadFromJsonAsync<PagedResult<AdminNotificationDto>>(JsonOptions))!.Items.First(x => x.Id == notificationId);

        Assert.True(n2Final.IsRead);
        Assert.False(n3Final.IsRead); // Founder 3 remains unread

        // 8. Founder 1 marks it as unread -> Founder 1 becomes unread, Founder 2 remains read
        var markUnreadRes1 = await client1.PatchAsync($"/api/admin/notifications/{notificationId}/unread", null);
        Assert.Equal(HttpStatusCode.OK, markUnreadRes1.StatusCode);

        var n1Unread = (await (await client1.GetAsync("/api/admin/notifications?page=1&pageSize=50")).Content.ReadFromJsonAsync<PagedResult<AdminNotificationDto>>(JsonOptions))!.Items.First(x => x.Id == notificationId);
        var n2StillRead = (await (await client2.GetAsync("/api/admin/notifications?page=1&pageSize=50")).Content.ReadFromJsonAsync<PagedResult<AdminNotificationDto>>(JsonOptions))!.Items.First(x => x.Id == notificationId);

        Assert.False(n1Unread.IsRead);
        Assert.True(n2StillRead.IsRead);
    }

    [Fact]
    public async Task SignalR_LiveConnection_Workflow_ExecutesSuccessfully()
    {
        // Obtain Founder JWT
        var token = await GetTokenAsync("ali@gmail.com", "123456");

        var server = _factory.Server;
        var hubConnection = new HubConnectionBuilder()
            .WithUrl(
                new Uri(server.BaseAddress, "hubs/dashboard"),
                options =>
                {
                    options.HttpMessageHandlerFactory = _ => server.CreateHandler();
                    options.AccessTokenProvider = () => Task.FromResult<string?>(token);
                })
            .Build();

        await hubConnection.StartAsync();
        Assert.Equal(HubConnectionState.Connected, hubConnection.State);

        await hubConnection.StopAsync();
        Assert.Equal(HubConnectionState.Disconnected, hubConnection.State);
    }

    [Fact]
    public async Task Phase11_CompleteWorkflow_AllProjectTypes_And_NotificationsIsolation_And_Portfolio()
    {
        // 1. Submit Project Requests for all 5 requested project types + display names
        var projectTypesToTest = new[]
        {
            "corporate-website",
            "mobile-app",
            "saas-platform",
            "erp-system",
            "custom-software",
            "SaaS Platform",
            "ERP System",
            "Custom Software"
        };

        foreach (var pType in projectTypesToTest)
        {
            var reqDto = new CreateProjectRequestDto
            {
                ProjectType = pType,
                ProjectScope = "Enterprise Core Deliverable",
                Complexity = "Intermediate",
                ProjectDescription = $"Verification specification for {pType} full software engineering lifecycle.",
                SelectedFeatures = ["Multi-Tenant Architecture", "Real-time Telemetry"],
                FullName = $"Client for {pType}",
                CompanyName = "Acme Global",
                Email = $"acme-{Guid.NewGuid():N}@enterprise.com",
                Phone = "+1 555-0199"
            };

            var reqRes = await _client.PostAsJsonAsync("/api/project-requests", reqDto);
            Assert.Equal(HttpStatusCode.Created, reqRes.StatusCode);

            var reqResult = await reqRes.Content.ReadFromJsonAsync<ProjectRequestResponseDto>(JsonOptions);
            Assert.NotNull(reqResult);
            Assert.StartsWith("INV-REQ-", reqResult.ReferenceNumber);
        }

        // 2. Submit a Contact Message
        var contactDto = new CreateContactMessageDto
        {
            FullName = "David Kim",
            Email = "david.kim@fintech-ventures.com",
            Phone = "+1 555-4321",
            Subject = "High Frequency Architecture Inquiry",
            Message = "Looking for high performance distributed financial ledger architecture."
        };

        var contactRes = await _client.PostAsJsonAsync("/api/contact", contactDto);
        Assert.Equal(HttpStatusCode.Created, contactRes.StatusCode);
        var contactResult = await contactRes.Content.ReadFromJsonAsync<ContactMessageResponseDto>(JsonOptions);
        Assert.NotNull(contactResult);

        // 3. Authenticate as Ali, Mohamed, and Ezz
        var aliToken = await GetTokenAsync("ali@gmail.com", "123456");
        var mohamedToken = await GetTokenAsync("mohamed@gmail.com", "123456");
        var ezzToken = await GetTokenAsync("ezz@gmail.com", "123456");

        using var aliClient = CreateAuthenticatedClient(aliToken);
        using var mohamedClient = CreateAuthenticatedClient(mohamedToken);
        using var ezzClient = CreateAuthenticatedClient(ezzToken);

        // Verify all 3 founders receive the contact notification
        var aliNotifs = await (await aliClient.GetAsync("/api/admin/notifications?page=1&pageSize=50")).Content.ReadFromJsonAsync<PagedResult<AdminNotificationDto>>(JsonOptions);
        var mohamedNotifs = await (await mohamedClient.GetAsync("/api/admin/notifications?page=1&pageSize=50")).Content.ReadFromJsonAsync<PagedResult<AdminNotificationDto>>(JsonOptions);
        var ezzNotifs = await (await ezzClient.GetAsync("/api/admin/notifications?page=1&pageSize=50")).Content.ReadFromJsonAsync<PagedResult<AdminNotificationDto>>(JsonOptions);

        Assert.NotNull(aliNotifs);
        Assert.NotNull(mohamedNotifs);
        Assert.NotNull(ezzNotifs);

        var contactNotifAli = aliNotifs.Items.FirstOrDefault(n => n.RelatedEntityId == contactResult.Id.ToString());
        Assert.NotNull(contactNotifAli);
        Assert.False(contactNotifAli.IsRead);

        var contactNotifMohamed = mohamedNotifs.Items.FirstOrDefault(n => n.RelatedEntityId == contactResult.Id.ToString());
        Assert.NotNull(contactNotifMohamed);
        Assert.False(contactNotifMohamed.IsRead);

        var contactNotifEzz = ezzNotifs.Items.FirstOrDefault(n => n.RelatedEntityId == contactResult.Id.ToString());
        Assert.NotNull(contactNotifEzz);
        Assert.False(contactNotifEzz.IsRead);

        // 4. Ali marks as Read -> Ali is Read, Mohamed & Ezz remain Unread
        var patchAli = await aliClient.PatchAsync($"/api/admin/notifications/{contactNotifAli.Id}/read", null);
        Assert.Equal(HttpStatusCode.OK, patchAli.StatusCode);

        var aliNotifsAfter = (await (await aliClient.GetAsync("/api/admin/notifications?page=1&pageSize=50")).Content.ReadFromJsonAsync<PagedResult<AdminNotificationDto>>(JsonOptions))!.Items.First(n => n.Id == contactNotifAli.Id);
        var mohamedNotifsAfter = (await (await mohamedClient.GetAsync("/api/admin/notifications?page=1&pageSize=50")).Content.ReadFromJsonAsync<PagedResult<AdminNotificationDto>>(JsonOptions))!.Items.First(n => n.Id == contactNotifAli.Id);
        var ezzNotifsAfter = (await (await ezzClient.GetAsync("/api/admin/notifications?page=1&pageSize=50")).Content.ReadFromJsonAsync<PagedResult<AdminNotificationDto>>(JsonOptions))!.Items.First(n => n.Id == contactNotifAli.Id);

        Assert.True(aliNotifsAfter.IsRead);
        Assert.False(mohamedNotifsAfter.IsRead);
        Assert.False(ezzNotifsAfter.IsRead);

        // 5. Mohamed marks as Read -> Mohamed is Read, Ezz still remains Unread
        var patchMohamed = await mohamedClient.PatchAsync($"/api/admin/notifications/{contactNotifAli.Id}/read", null);
        Assert.Equal(HttpStatusCode.OK, patchMohamed.StatusCode);

        var mohamedNotifsFinal = (await (await mohamedClient.GetAsync("/api/admin/notifications?page=1&pageSize=50")).Content.ReadFromJsonAsync<PagedResult<AdminNotificationDto>>(JsonOptions))!.Items.First(n => n.Id == contactNotifAli.Id);
        var ezzNotifsFinal = (await (await ezzClient.GetAsync("/api/admin/notifications?page=1&pageSize=50")).Content.ReadFromJsonAsync<PagedResult<AdminNotificationDto>>(JsonOptions))!.Items.First(n => n.Id == contactNotifAli.Id);

        Assert.True(mohamedNotifsFinal.IsRead);
        Assert.False(ezzNotifsFinal.IsRead);

        // 6. Portfolio: Create a project with thumbnail and live URL
        var projSlug = $"p11-portfolio-{Guid.NewGuid():N}";
        var createProjDto = new CreatePortfolioProjectDto
        {
            Title = "Quantum Cryptography Pipeline",
            Slug = projSlug,
            ShortDescription = "Quantum-resistant encryption pipeline for banking networks.",
            Description = "Full architectural breakdown with zero-knowledge verification algorithms.",
            Category = "SaaS",
            Technologies = ["C# .NET", "Angular", "SQL Server"],
            ThumbnailUrl = "https://images.unsplash.com/photo-quantum-demo",
            ProjectUrl = "https://quantum.invox.dev/live",
            IsFeatured = true,
            DisplayOrder = 1,
            IsPublished = true
        };

        var createRes = await aliClient.PostAsJsonAsync("/api/admin/projects", createProjDto);
        Assert.Equal(HttpStatusCode.Created, createRes.StatusCode);
        var createdProj = await createRes.Content.ReadFromJsonAsync<AdminPortfolioProjectDto>(JsonOptions);
        Assert.NotNull(createdProj);
        Assert.Equal("https://quantum.invox.dev/live", createdProj.ProjectUrl);
        Assert.Equal("https://images.unsplash.com/photo-quantum-demo", createdProj.ThumbnailUrl);

        // Verify public API returns ThumbnailUrl and ProjectUrl
        var publicRes = await _client.GetAsync($"/api/projects/{projSlug}");
        Assert.Equal(HttpStatusCode.OK, publicRes.StatusCode);
        var publicProj = await publicRes.Content.ReadFromJsonAsync<PortfolioProjectDto>(JsonOptions);
        Assert.NotNull(publicProj);
        Assert.Equal("https://quantum.invox.dev/live", publicProj.ProjectUrl);
        Assert.Equal("https://images.unsplash.com/photo-quantum-demo", publicProj.ThumbnailUrl);

        // Clean up
        var deleteRes = await aliClient.DeleteAsync($"/api/admin/projects/{createdProj.Id}");
        Assert.Equal(HttpStatusCode.NoContent, deleteRes.StatusCode);
    }

    private async Task<string> GetTokenAsync(string email, string password)
    {
        var response = await _client.PostAsJsonAsync("/api/auth/login", new LoginRequest
        {
            Email = email,
            Password = password
        });

        if (!response.IsSuccessStatusCode)
        {
            var fallbackEmail = email switch
            {
                "ali@gmail.com" => "founder1@invox.local",
                "mohamed@gmail.com" => "founder2@invox.local",
                "ezz@gmail.com" => "founder3@invox.local",
                _ => email
            };
            response = await _client.PostAsJsonAsync("/api/auth/login", new LoginRequest
            {
                Email = fallbackEmail,
                Password = password
            });
        }

        response.EnsureSuccessStatusCode();
        var auth = await response.Content.ReadFromJsonAsync<AuthResponse>(JsonOptions);
        return auth!.AccessToken;
    }

    private HttpClient CreateAuthenticatedClient(string token)
    {
        var client = _factory.CreateClient();
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
        return client;
    }
}
