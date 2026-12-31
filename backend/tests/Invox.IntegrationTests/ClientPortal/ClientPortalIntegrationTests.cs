using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using Invox.Application.Features.Admin.Clients.Dtos;
using Invox.Application.Features.ClientPortal.Dtos;
using Invox.Application.Features.ProjectRequests.Dtos;
using Invox.IntegrationTests.Admin;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace Invox.IntegrationTests.ClientPortal;

public class ClientPortalIntegrationTests : AdminTestBase
{
    public ClientPortalIntegrationTests(WebApplicationFactory<Program> factory) : base(factory)
    {
    }

    [Fact]
    public async Task ClientPortal_FullLifecycle_RegisterLinksPastRequests_IsolatesClients_AndTwoWayMessagesWork()
    {
        var suffixA = Guid.NewGuid().ToString("N")[..8];
        var emailA = $"client.a.{suffixA}@example.com";
        var phoneA = $"+20101{Random.Shared.Next(1000000, 9999999)}";

        var suffixB = Guid.NewGuid().ToString("N")[..8];
        var emailB = $"client.b.{suffixB}@example.com";
        var phoneB = $"+20102{Random.Shared.Next(1000000, 9999999)}";

        // 1. Client A submits a guest project request BEFORE creating an account
        var guestReqResp = await Client.PostAsJsonAsync("/api/project-requests", new CreateProjectRequestDto
        {
            ProjectType = "saas-platform",
            ProjectScope = "MVP",
            Complexity = "Intermediate",
            ProjectDescription = "Pre-registration SaaS project inquiry from guest user.",
            SelectedFeatures = ["Authentication"],
            FullName = "Client Alpha",
            Email = emailA,
            Phone = phoneA,
            CompanyName = "Alpha Co"
        });
        Assert.Equal(HttpStatusCode.Created, guestReqResp.StatusCode);
        var guestReq = await guestReqResp.Content.ReadFromJsonAsync<ProjectRequestResponseDto>(JsonOptions);
        Assert.NotNull(guestReq);

        // 2. Client A registers -> automatically links past guest request
        var regAResp = await Client.PostAsJsonAsync("/api/client-auth/register", new ClientRegisterRequest
        {
            FullName = "Client Alpha",
            Email = emailA,
            Phone = phoneA,
            CompanyName = "Alpha Co",
            Password = "Password123!"
        });
        Assert.Equal(HttpStatusCode.Created, regAResp.StatusCode);
        var authA = await regAResp.Content.ReadFromJsonAsync<ClientAuthResponse>(JsonOptions);
        Assert.NotNull(authA);
        Assert.NotEmpty(authA.AccessToken);

        using var clientAHttp = Factory.CreateClient();
        clientAHttp.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", authA.AccessToken);

        // 3. Client B registers separately and creates their own project request
        var regBResp = await Client.PostAsJsonAsync("/api/client-auth/register", new ClientRegisterRequest
        {
            FullName = "Client Beta",
            Email = emailB,
            Phone = phoneB,
            Password = "Password123!"
        });
        Assert.Equal(HttpStatusCode.Created, regBResp.StatusCode);
        var authB = await regBResp.Content.ReadFromJsonAsync<ClientAuthResponse>(JsonOptions);
        Assert.NotNull(authB);

        using var clientBHttp = Factory.CreateClient();
        clientBHttp.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", authB.AccessToken);

        var projBResp = await clientBHttp.PostAsJsonAsync("/api/client-portal/projects", new CreateClientProjectRequestDto
        {
            ProjectType = "other",
            CustomServiceTitle = "Custom Logistics Tracker",
            Phone = phoneB
        });
        Assert.Equal(HttpStatusCode.Created, projBResp.StatusCode);
        var projB = await projBResp.Content.ReadFromJsonAsync<ProjectRequestResponseDto>(JsonOptions);
        Assert.NotNull(projB);

        // 4. Verify Pre-Hijacking gate: unconfirmed Client A sees NO past guest requests yet
        var preVerifyProjectsResp = await clientAHttp.GetAsync("/api/client-portal/projects");
        Assert.Equal(HttpStatusCode.OK, preVerifyProjectsResp.StatusCode);
        var preVerifyProjects = await preVerifyProjectsResp.Content.ReadFromJsonAsync<List<ClientProjectSummaryDto>>(JsonOptions);
        Assert.NotNull(preVerifyProjects);
        Assert.Empty(preVerifyProjects);

        // Confirm Client A email ownership (simulating successful 6-digit OTP verification)
        using (var scope = Factory.Services.CreateScope())
        {
            var userManager = scope.ServiceProvider.GetRequiredService<Microsoft.AspNetCore.Identity.UserManager<Invox.Infrastructure.Identity.ApplicationUser>>();
            var userA = await userManager.FindByEmailAsync(emailA);
            Assert.NotNull(userA);
            userA!.EmailConfirmed = true;
            await userManager.UpdateAsync(userA);
        }

        // Log in after confirmation so the fresh token carries the linked ClientId
        var loginAResp = await Client.PostAsJsonAsync("/api/client-auth/login", new ClientLoginRequest
        {
            Email = emailA,
            Password = "Password123!"
        });
        Assert.Equal(HttpStatusCode.OK, loginAResp.StatusCode);
        var verifiedAuthA = await loginAResp.Content.ReadFromJsonAsync<ClientAuthResponse>(JsonOptions);
        clientAHttp.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", verifiedAuthA!.AccessToken);

        // 4b. Verify Isolation: Client A sees ONLY guestReq (NOT Client B's project) and cannot access /api/admin/clients
        var projectsAResp = await clientAHttp.GetAsync("/api/client-portal/projects");
        Assert.Equal(HttpStatusCode.OK, projectsAResp.StatusCode);
        var projectsA = await projectsAResp.Content.ReadFromJsonAsync<List<ClientProjectSummaryDto>>(JsonOptions);
        Assert.NotNull(projectsA);
        Assert.Single(projectsA);
        Assert.Equal(guestReq.ReferenceNumber, projectsA[0].ReferenceNumber);

        var forbiddenAdminResp = await clientAHttp.GetAsync("/api/admin/clients");
        Assert.Equal(HttpStatusCode.Forbidden, forbiddenAdminResp.StatusCode);

        // 5. Verify Founder token cannot access client portal endpoints
        var founderToken = await GetFounderTokenAsync(1);
        using var founderHttp = CreateFounderClient(founderToken);
        var forbiddenPortalResp = await founderHttp.GetAsync("/api/client-portal/projects");
        Assert.Equal(HttpStatusCode.Forbidden, forbiddenPortalResp.StatusCode);

        // 6. Client A sends a portal message -> Admin reads & replies -> Client A receives reply
        var sendMsgResp = await clientAHttp.PostAsJsonAsync("/api/client-portal/messages", new SendClientMessageDto
        {
            Subject = "Timeline inquiry",
            Body = "Hello team, when can we schedule a scoping call?",
            ProjectRequestId = projectsA[0].Id
        });
        Assert.Equal(HttpStatusCode.Created, sendMsgResp.StatusCode);

        var adminClientResp = await founderHttp.GetAsync($"/api/admin/clients/{verifiedAuthA.Profile.ClientId}");
        Assert.Equal(HttpStatusCode.OK, adminClientResp.StatusCode);
        var adminClientDetail = await adminClientResp.Content.ReadFromJsonAsync<AdminClientDetailDto>(JsonOptions);
        Assert.NotNull(adminClientDetail);
        Assert.Contains(adminClientDetail.Messages, m => m.Body.Contains("scoping call") && m.SenderRole == "Client");

        var adminReplyResp = await founderHttp.PostAsJsonAsync(
            $"/api/admin/clients/{verifiedAuthA.Profile.ClientId}/messages",
            new SendClientMessageDto { Subject = "Re: Timeline inquiry", Body = "Let's meet tomorrow at 2 PM." });
        Assert.Equal(HttpStatusCode.Created, adminReplyResp.StatusCode);

        var msgsAResp = await clientAHttp.GetAsync("/api/client-portal/messages");
        Assert.Equal(HttpStatusCode.OK, msgsAResp.StatusCode);
        var msgsA = await msgsAResp.Content.ReadFromJsonAsync<List<ClientMessageDto>>(JsonOptions);
        Assert.NotNull(msgsA);
        Assert.Equal(2, msgsA.Count);
        Assert.Contains(msgsA, m => m.SenderRole == "Admin" && m.Body.Contains("2 PM"));

        // Client B sees zero messages from Client A
        var msgsBResp = await clientBHttp.GetAsync("/api/client-portal/messages");
        Assert.Equal(HttpStatusCode.OK, msgsBResp.StatusCode);
        var msgsB = await msgsBResp.Content.ReadFromJsonAsync<List<ClientMessageDto>>(JsonOptions);
        Assert.NotNull(msgsB);
        Assert.Empty(msgsB);

        // 7. Client A updates profile and changes password, then logs in with new password
        var updateProfResp = await clientAHttp.PutAsJsonAsync("/api/client-portal/profile", new UpdateClientProfileDto
        {
            FullName = "Client Alpha Updated",
            Phone = phoneA,
            CompanyName = "Alpha Tech"
        });
        Assert.Equal(HttpStatusCode.OK, updateProfResp.StatusCode);

        var changePwResp = await clientAHttp.PostAsJsonAsync("/api/client-auth/change-password", new ClientChangePasswordRequest
        {
            CurrentPassword = "Password123!",
            NewPassword = "NewPassword456!"
        });
        Assert.Equal(HttpStatusCode.OK, changePwResp.StatusCode);

        var loginNewResp = await Client.PostAsJsonAsync("/api/client-auth/login", new ClientLoginRequest
        {
            Email = emailA,
            Password = "NewPassword456!"
        });
        Assert.Equal(HttpStatusCode.OK, loginNewResp.StatusCode);

        // 8. Unified login works for BOTH Client and Founder Admin from the same endpoint
        var unifiedClientResp = await Client.PostAsJsonAsync("/api/client-auth/unified-login", new ClientLoginRequest
        {
            Email = emailA,
            Password = "NewPassword456!"
        });
        Assert.Equal(HttpStatusCode.OK, unifiedClientResp.StatusCode);
        var unifiedClient = await unifiedClientResp.Content.ReadFromJsonAsync<UnifiedLoginResponse>(JsonOptions);
        Assert.NotNull(unifiedClient);
        Assert.Equal("Client", unifiedClient.AccountType);
        Assert.NotNull(unifiedClient.ClientAuth);

        var unifiedFounderResp = await Client.PostAsJsonAsync("/api/client-auth/unified-login", new ClientLoginRequest
        {
            Email = "ali@gmail.com",
            Password = "123456"
        });
        Assert.Equal(HttpStatusCode.OK, unifiedFounderResp.StatusCode);
        var unifiedFounder = await unifiedFounderResp.Content.ReadFromJsonAsync<UnifiedLoginResponse>(JsonOptions);
        Assert.NotNull(unifiedFounder);
        Assert.Equal("Founder", unifiedFounder.AccountType);
        Assert.NotNull(unifiedFounder.FounderAuth);

        // 9. Client A can also sign in with their registered phone number across Egyptian local/international formats
        var localPhoneA = "0" + phoneA.TrimStart('+')[2..]; // +20101... -> 0101...
        var phoneLoginResp = await Client.PostAsJsonAsync("/api/client-auth/unified-login", new ClientLoginRequest
        {
            Identifier = localPhoneA,
            Password = "NewPassword456!"
        });
        Assert.Equal(HttpStatusCode.OK, phoneLoginResp.StatusCode);
        var unifiedPhoneClient = await phoneLoginResp.Content.ReadFromJsonAsync<UnifiedLoginResponse>(JsonOptions);
        Assert.NotNull(unifiedPhoneClient);
        Assert.Equal("Client", unifiedPhoneClient.AccountType);
        Assert.Equal(emailA, unifiedPhoneClient.ClientAuth?.Profile.Email);

        // 10. Registering another account with the same phone number (in different format) is rejected with 409 Conflict
        var dupRegResp = await Client.PostAsJsonAsync("/api/client-auth/register", new ClientRegisterRequest
        {
            FullName = "Duplicate Phone User",
            Email = $"dup.{suffixA}@example.com",
            Phone = localPhoneA,
            Password = "Password123!"
        });
        Assert.Equal(HttpStatusCode.Conflict, dupRegResp.StatusCode);
    }
}
