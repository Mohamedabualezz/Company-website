using System.Net;
using System.Net.Http.Json;
using Invox.Application.Common.Models;
using Invox.Application.Features.Admin.Clients.Dtos;
using Invox.Application.Features.Admin.ProjectRequests.Dtos;
using Invox.Application.Features.ProjectRequests.Dtos;
using Invox.Domain.Entities;
using Invox.Domain.Enums;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace Invox.IntegrationTests.Admin;

public class ClientManagementAndRequestLinkingTests : AdminTestBase
{
    public ClientManagementAndRequestLinkingTests(WebApplicationFactory<Program> factory) : base(factory)
    {
    }

    [Fact]
    public async Task CompleteClientLifecycle_AllElevenScenarios_SucceedDeterministically()
    {
        // -------------------------------------------------------------------------
        // SCENARIO 1 & 7: New Client submits a request -> Client record is created & New Client notification generated
        // -------------------------------------------------------------------------
        var testRunId = Guid.NewGuid().ToString("N")[..8];
        var uniqueEmail = $"john.client.{testRunId}@enterprise.local";
        var clientPhone = $"+1 555-{Random.Shared.Next(100000, 999999)}";
        var clientName = $"John Enterprise {testRunId}";
        var companyName = $"Enterprise Global {testRunId}";

        var requestDto1 = new CreateProjectRequestDto
        {
            ProjectType = "saas-platform",
            ProjectScope = "Enterprise Cloud SaaS MVP",
            Complexity = "Intermediate",
            ProjectDescription = "First project inquiry from a new prospective client organization.",
            SelectedFeatures = ["Multi-Tenant", "Stripe Billing"],
            FullName = clientName,
            CompanyName = companyName,
            Email = uniqueEmail,
            Phone = clientPhone
        };

        // Submit first request
        var postResponse1 = await Client.PostAsJsonAsync("/api/project-requests", requestDto1);
        Assert.Equal(HttpStatusCode.Created, postResponse1.StatusCode);

        var result1 = await postResponse1.Content.ReadFromJsonAsync<ProjectRequestResponseDto>(JsonOptions);
        Assert.NotNull(result1);
        Assert.StartsWith("INV-REQ-", result1.ReferenceNumber);

        // Verify in Database: Client was created and ProjectRequest was linked
        Guid clientId;
        Guid request1Id;
        using (var db = GetDbContext())
        {
            var savedClient = await db.Clients
                .Include(c => c.ProjectRequests)
                .FirstOrDefaultAsync(c => c.Email == uniqueEmail.ToLowerInvariant());

            Assert.NotNull(savedClient);
            clientId = savedClient.Id;
            Assert.Equal(clientName, savedClient.FullName);
            Assert.Equal(clientPhone, savedClient.Phone);
            Assert.Equal(companyName, savedClient.CompanyName);

            var savedRequest1 = await db.ProjectRequests.FirstOrDefaultAsync(r => r.ReferenceNumber == result1.ReferenceNumber);
            Assert.NotNull(savedRequest1);
            request1Id = savedRequest1.Id;
            Assert.Equal(clientId, savedRequest1.ClientId);
            Assert.False(savedRequest1.IsReturningClient, "First request must be marked as New Client (not returning).");

            // SCENARIO 7: Notification for New Client
            var notif1 = await db.Notifications.FirstOrDefaultAsync(n => n.RelatedEntityId == result1.ReferenceNumber);
            Assert.NotNull(notif1);
            Assert.Equal(NotificationType.ProjectRequestReceived, notif1.NotificationType);
            Assert.Contains("[New Client]", notif1.Title);
            Assert.Contains("[New Client]", notif1.Message);
            Assert.Contains(clientName, notif1.Message);
            Assert.Contains("saas-platform", notif1.Message);
        }

        // -------------------------------------------------------------------------
        // SCENARIO 2 & 8: The same client submits another request -> Client is reused & marked Returning Client
        // -------------------------------------------------------------------------
        var requestDto2 = new CreateProjectRequestDto
        {
            ProjectType = "mobile-app",
            ProjectScope = "iOS and Android Companion App",
            Complexity = "Advanced",
            ProjectDescription = "Second project inquiry submitted next month by the same returning client.",
            SelectedFeatures = ["Push Notifications", "Biometrics"],
            FullName = clientName,
            CompanyName = companyName,
            Email = uniqueEmail, // Identical email
            Phone = clientPhone
        };

        var postResponse2 = await Client.PostAsJsonAsync("/api/project-requests", requestDto2);
        Assert.Equal(HttpStatusCode.Created, postResponse2.StatusCode);

        var result2 = await postResponse2.Content.ReadFromJsonAsync<ProjectRequestResponseDto>(JsonOptions);
        Assert.NotNull(result2);
        Assert.StartsWith("INV-REQ-", result2.ReferenceNumber);
        Assert.NotEqual(result1.ReferenceNumber, result2.ReferenceNumber);

        // Verify in Database: Client was reused (no duplicate), request2 linked & marked Returning Client
        Guid request2Id;
        using (var db = GetDbContext())
        {
            var allMatchingClients = await db.Clients
                .Where(c => c.Email == uniqueEmail.ToLowerInvariant())
                .ToListAsync();

            Assert.Single(allMatchingClients); // Zero duplicate clients!
            Assert.Equal(clientId, allMatchingClients[0].Id);

            var savedRequest2 = await db.ProjectRequests.FirstOrDefaultAsync(r => r.ReferenceNumber == result2.ReferenceNumber);
            Assert.NotNull(savedRequest2);
            request2Id = savedRequest2.Id;
            Assert.Equal(clientId, savedRequest2.ClientId);
            Assert.True(savedRequest2.IsReturningClient, "Second request must be marked as Returning Client.");

            // SCENARIO 8: Notification for Returning Client
            var notif2 = await db.Notifications.FirstOrDefaultAsync(n => n.RelatedEntityId == result2.ReferenceNumber);
            Assert.NotNull(notif2);
            Assert.Equal(NotificationType.ProjectRequestReceived, notif2.NotificationType);
            Assert.Contains("[Returning Client]", notif2.Title);
            Assert.Contains("[Returning Client]", notif2.Message);
            Assert.Contains(clientName, notif2.Message);
            Assert.Contains("mobile-app", notif2.Message);
        }

        // -------------------------------------------------------------------------
        // SCENARIO 3: Both requests appear separately in Project Requests
        // -------------------------------------------------------------------------
        var founderToken = await GetFounderTokenAsync(1);
        var adminClient = CreateFounderClient(founderToken);

        var listResponse = await adminClient.GetAsync($"/api/admin/project-requests?search={Uri.EscapeDataString(uniqueEmail)}");
        Assert.Equal(HttpStatusCode.OK, listResponse.StatusCode);

        var pagedRequests = await listResponse.Content.ReadFromJsonAsync<PagedResult<AdminProjectRequestDto>>(JsonOptions);
        Assert.NotNull(pagedRequests);
        Assert.True(pagedRequests.Items.Count >= 2);

        var req1InList = pagedRequests.Items.FirstOrDefault(r => r.ReferenceNumber == result1.ReferenceNumber);
        var req2InList = pagedRequests.Items.FirstOrDefault(r => r.ReferenceNumber == result2.ReferenceNumber);

        Assert.NotNull(req1InList);
        Assert.NotNull(req2InList);
        Assert.False(req1InList.IsReturningClient);
        Assert.True(req2InList.IsReturningClient);
        Assert.NotEqual(req1InList.Id, req2InList.Id);

        // -------------------------------------------------------------------------
        // SCENARIO 4: Opening the first request displays only its details
        // -------------------------------------------------------------------------
        var detail1Response = await adminClient.GetAsync($"/api/admin/project-requests/{request1Id}");
        Assert.Equal(HttpStatusCode.OK, detail1Response.StatusCode);

        var req1Detail = await detail1Response.Content.ReadFromJsonAsync<AdminProjectRequestDto>(JsonOptions);
        Assert.NotNull(req1Detail);
        Assert.Equal(result1.ReferenceNumber, req1Detail.ReferenceNumber);
        Assert.Equal("saas-platform", req1Detail.ProjectType);
        Assert.False(req1Detail.IsReturningClient);

        // -------------------------------------------------------------------------
        // SCENARIO 5: Opening the second request displays only its details
        // -------------------------------------------------------------------------
        var detail2Response = await adminClient.GetAsync($"/api/admin/project-requests/{request2Id}");
        Assert.Equal(HttpStatusCode.OK, detail2Response.StatusCode);

        var req2Detail = await detail2Response.Content.ReadFromJsonAsync<AdminProjectRequestDto>(JsonOptions);
        Assert.NotNull(req2Detail);
        Assert.Equal(result2.ReferenceNumber, req2Detail.ReferenceNumber);
        Assert.Equal("mobile-app", req2Detail.ProjectType);
        Assert.True(req2Detail.IsReturningClient);

        // -------------------------------------------------------------------------
        // SCENARIO 6: Opening the Client profile displays both requests in their history
        // -------------------------------------------------------------------------
        var clientProfileResponse = await adminClient.GetAsync($"/api/admin/clients/{clientId}");
        Assert.Equal(HttpStatusCode.OK, clientProfileResponse.StatusCode);

        var clientDetail = await clientProfileResponse.Content.ReadFromJsonAsync<AdminClientDetailDto>(JsonOptions);
        Assert.NotNull(clientDetail);
        Assert.Equal(clientId, clientDetail.Id);
        Assert.Equal(clientName, clientDetail.FullName);
        Assert.Equal(uniqueEmail.ToLowerInvariant(), clientDetail.Email);
        Assert.Equal(2, clientDetail.TotalRequests);
        Assert.True(clientDetail.IsReturning);
        Assert.Equal("Returning Client", clientDetail.ClientType);

        Assert.Equal(2, clientDetail.Requests.Count);
        Assert.Contains(clientDetail.Requests, r => r.ReferenceNumber == result1.ReferenceNumber);
        Assert.Contains(clientDetail.Requests, r => r.ReferenceNumber == result2.ReferenceNumber);

        // -------------------------------------------------------------------------
        // SCENARIO 9: Clicking notification opens the correct newly submitted request
        // -------------------------------------------------------------------------
        var byRefResponse = await adminClient.GetAsync($"/api/admin/project-requests/by-ref/{result2.ReferenceNumber}");
        Assert.Equal(HttpStatusCode.OK, byRefResponse.StatusCode);

        var fetchedFromNotif = await byRefResponse.Content.ReadFromJsonAsync<AdminProjectRequestDto>(JsonOptions);
        Assert.NotNull(fetchedFromNotif);
        Assert.Equal(request2Id, fetchedFromNotif.Id);
        Assert.Equal(result2.ReferenceNumber, fetchedFromNotif.ReferenceNumber);
        Assert.Equal("mobile-app", fetchedFromNotif.ProjectType);

        // -------------------------------------------------------------------------
        // SCENARIO 10: Admin can add multiple internal notes to a client
        // -------------------------------------------------------------------------
        var note1Content = "First internal payment note: Client agreed to $12,000 Milestone 1 payment.";
        var note2Content = "Second internal delivery note: Deliver initial wireframes within 10 business days.";

        var addNote1Response = await adminClient.PostAsJsonAsync(
            $"/api/admin/clients/{clientId}/notes",
            new CreateClientNoteDto { Content = note1Content });
        Assert.Equal(HttpStatusCode.Created, addNote1Response.StatusCode);

        var note1Result = await addNote1Response.Content.ReadFromJsonAsync<AdminClientNoteDto>(JsonOptions);
        Assert.NotNull(note1Result);
        Assert.Equal(note1Content, note1Result.Content);
        Assert.Equal(clientId, note1Result.ClientId);

        var addNote2Response = await adminClient.PostAsJsonAsync(
            $"/api/admin/clients/{clientId}/notes",
            new CreateClientNoteDto { Content = note2Content });
        Assert.Equal(HttpStatusCode.Created, addNote2Response.StatusCode);

        // Inspect profile again to verify notes are listed with timestamp and author
        var updatedProfileResponse = await adminClient.GetAsync($"/api/admin/clients/{clientId}");
        Assert.Equal(HttpStatusCode.OK, updatedProfileResponse.StatusCode);

        var updatedDetail = await updatedProfileResponse.Content.ReadFromJsonAsync<AdminClientDetailDto>(JsonOptions);
        Assert.NotNull(updatedDetail);
        Assert.Equal(2, updatedDetail.Notes.Count);
        Assert.Contains(updatedDetail.Notes, n => n.Content == note1Content);
        Assert.Contains(updatedDetail.Notes, n => n.Content == note2Content);

        // -------------------------------------------------------------------------
        // SCENARIO 11: Existing functionality continues to work (status update, client list filters)
        // -------------------------------------------------------------------------
        var patchStatusResponse = await adminClient.PatchAsJsonAsync(
            $"/api/admin/project-requests/{request1Id}/status",
            new UpdateProjectRequestStatusDto { Status = "InReview" });
        Assert.Equal(HttpStatusCode.OK, patchStatusResponse.StatusCode);

        var clientsListResponse = await adminClient.GetAsync("/api/admin/clients?clientType=Returning");
        Assert.Equal(HttpStatusCode.OK, clientsListResponse.StatusCode);

        var clientsPaged = await clientsListResponse.Content.ReadFromJsonAsync<PagedResult<AdminClientListDto>>(JsonOptions);
        Assert.NotNull(clientsPaged);
        Assert.Contains(clientsPaged.Items, c => c.Id == clientId);
    }

    [Fact]
    public async Task DifferentEmailsWithSamePhone_ShouldKeepSeparateClients_AndRepairLegacyMislinkedRequests()
    {
        var suffix = Random.Shared.Next(10000000, 99999999).ToString();
        var internationalPhone = $"+2010{suffix}";
        var localPhone = $"010{suffix}";
        var email1 = $"ahmed1.{suffix}@example.local";
        var email2 = $"ahmed2.{suffix}@example.local";

        var dto1 = new CreateProjectRequestDto
        {
            ProjectType = "corporate-website",
            ProjectScope = "Web Development",
            Complexity = "Intermediate",
            ProjectDescription = "First inquiry submitted with international Egyptian phone format.",
            SelectedFeatures = [],
            FullName = "Ahmed Test One",
            CompanyName = "Cairo Tech",
            Email = email1,
            Phone = internationalPhone
        };

        var res1 = await Client.PostAsJsonAsync("/api/project-requests", dto1);
        Assert.Equal(HttpStatusCode.Created, res1.StatusCode);
        var created1 = await res1.Content.ReadFromJsonAsync<ProjectRequestResponseDto>(JsonOptions);
        Assert.NotNull(created1);

        var dto2 = new CreateProjectRequestDto
        {
            ProjectType = "mobile-app",
            ProjectScope = "Mobile Applications",
            Complexity = "Intermediate",
            ProjectDescription = "Second inquiry submitted with local Egyptian 010 format and different email.",
            SelectedFeatures = [],
            FullName = "Ahmed Test Two",
            CompanyName = "Cairo Tech",
            Email = email2,
            Phone = localPhone
        };

        var res2 = await Client.PostAsJsonAsync("/api/project-requests", dto2);
        Assert.Equal(HttpStatusCode.Created, res2.StatusCode);
        var created2 = await res2.Content.ReadFromJsonAsync<ProjectRequestResponseDto>(JsonOptions);
        Assert.NotNull(created2);

        // 1. Each email must own its own Client record and request (never hijacked by matching phone)
        Guid client1Id;
        using (var db = GetDbContext())
        {
            var client1 = await db.Clients.Include(c => c.ProjectRequests).FirstOrDefaultAsync(c => c.Email == email1);
            var client2 = await db.Clients.Include(c => c.ProjectRequests).FirstOrDefaultAsync(c => c.Email == email2);

            Assert.NotNull(client1);
            Assert.NotNull(client2);
            Assert.NotEqual(client1.Id, client2.Id);
            client1Id = client1.Id;

            Assert.Single(client1.ProjectRequests);
            Assert.Equal(created1.ReferenceNumber, client1.ProjectRequests.First().ReferenceNumber);

            Assert.Single(client2.ProjectRequests);
            Assert.Equal(created2.ReferenceNumber, client2.ProjectRequests.First().ReferenceNumber);

            // Simulate the legacy phone-match bug: mislink request 2 onto client 1
            var req2 = await db.ProjectRequests.FirstAsync(r => r.ReferenceNumber == created2.ReferenceNumber);
            req2.LinkToClient(client1Id, isReturningClient: true);
            await db.SaveChangesAsync();
        }

        // 2. When email2 registers and opens their portal, the mislinked request is repaired and shown ONLY to email2
        var reg2Resp = await Client.PostAsJsonAsync("/api/client-auth/register", new Invox.Application.Features.ClientPortal.Dtos.ClientRegisterRequest
        {
            FullName = "Ahmed Test Two",
            Email = email2,
            Phone = localPhone,
            Password = "Password123!"
        });
        Assert.Equal(HttpStatusCode.Created, reg2Resp.StatusCode);
        var auth2 = await reg2Resp.Content.ReadFromJsonAsync<Invox.Application.Features.ClientPortal.Dtos.ClientAuthResponse>(JsonOptions);
        Assert.NotNull(auth2);

        using var client2Http = Factory.CreateClient();
        client2Http.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", auth2.AccessToken);

        // Unconfirmed registration must NOT reveal past guest requests before email verification
        var preVerify2 = await client2Http.GetFromJsonAsync<List<Invox.Application.Features.ClientPortal.Dtos.ClientProjectSummaryDto>>(
            "/api/client-portal/projects", JsonOptions);
        Assert.NotNull(preVerify2);
        Assert.Empty(preVerify2);

        // Confirm email2 ownership, then re-login to receive the linked ClientId claim
        using (var scope = Factory.Services.CreateScope())
        {
            var userManager = scope.ServiceProvider.GetRequiredService<Microsoft.AspNetCore.Identity.UserManager<Invox.Infrastructure.Identity.ApplicationUser>>();
            var user2 = await userManager.FindByEmailAsync(email2);
            Assert.NotNull(user2);
            user2!.EmailConfirmed = true;
            await userManager.UpdateAsync(user2);
        }

        var login2Resp = await Client.PostAsJsonAsync("/api/client-auth/login", new Invox.Application.Features.ClientPortal.Dtos.ClientLoginRequest
        {
            Email = email2,
            Password = "Password123!"
        });
        Assert.Equal(HttpStatusCode.OK, login2Resp.StatusCode);
        var verifiedAuth2 = await login2Resp.Content.ReadFromJsonAsync<Invox.Application.Features.ClientPortal.Dtos.ClientAuthResponse>(JsonOptions);
        client2Http.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", verifiedAuth2!.AccessToken);

        var projects2 = await client2Http.GetFromJsonAsync<List<Invox.Application.Features.ClientPortal.Dtos.ClientProjectSummaryDto>>(
            "/api/client-portal/projects", JsonOptions);
        Assert.NotNull(projects2);
        Assert.Single(projects2);
        Assert.Equal(created2.ReferenceNumber, projects2[0].ReferenceNumber);

        // 3. Registering email1 (with a different phone so uniqueness allows both accounts) sees ONLY request 1 after email verification
        var reg1Resp = await Client.PostAsJsonAsync("/api/client-auth/register", new Invox.Application.Features.ClientPortal.Dtos.ClientRegisterRequest
        {
            FullName = "Ahmed Test One",
            Email = email1,
            Phone = $"+2011{suffix}",
            Password = "Password123!"
        });
        Assert.Equal(HttpStatusCode.Created, reg1Resp.StatusCode);
        var auth1 = await reg1Resp.Content.ReadFromJsonAsync<Invox.Application.Features.ClientPortal.Dtos.ClientAuthResponse>(JsonOptions);
        Assert.NotNull(auth1);

        using (var scope = Factory.Services.CreateScope())
        {
            var userManager = scope.ServiceProvider.GetRequiredService<Microsoft.AspNetCore.Identity.UserManager<Invox.Infrastructure.Identity.ApplicationUser>>();
            var user1 = await userManager.FindByEmailAsync(email1);
            Assert.NotNull(user1);
            user1!.EmailConfirmed = true;
            await userManager.UpdateAsync(user1);
        }

        var login1Resp = await Client.PostAsJsonAsync("/api/client-auth/login", new Invox.Application.Features.ClientPortal.Dtos.ClientLoginRequest
        {
            Email = email1,
            Password = "Password123!"
        });
        Assert.Equal(HttpStatusCode.OK, login1Resp.StatusCode);
        var verifiedAuth1 = await login1Resp.Content.ReadFromJsonAsync<Invox.Application.Features.ClientPortal.Dtos.ClientAuthResponse>(JsonOptions);

        using var client1Http = Factory.CreateClient();
        client1Http.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", verifiedAuth1!.AccessToken);
        var projects1 = await client1Http.GetFromJsonAsync<List<Invox.Application.Features.ClientPortal.Dtos.ClientProjectSummaryDto>>(
            "/api/client-portal/projects", JsonOptions);
        Assert.NotNull(projects1);
        Assert.Single(projects1);
        Assert.Equal(created1.ReferenceNumber, projects1[0].ReferenceNumber);
    }
}
