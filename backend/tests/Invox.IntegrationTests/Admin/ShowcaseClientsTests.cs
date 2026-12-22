using System.Net;
using System.Net.Http.Json;
using Invox.Application.Features.ShowcaseClients.Dtos;
using Microsoft.AspNetCore.Mvc.Testing;
using Xunit;

namespace Invox.IntegrationTests.Admin;

public class ShowcaseClientsTests : AdminTestBase
{
    public ShowcaseClientsTests(WebApplicationFactory<Program> factory) : base(factory)
    {
    }

    [Fact]
    public async Task ShowcaseClients_AdminCrud_And_PublicVisibility_WorkCorrectly()
    {
        var token = await GetFounderTokenAsync(1);
        var adminClient = CreateFounderClient(token);

        var unauthResp = await Client.PostAsJsonAsync("/api/admin/showcase-clients", new UpsertShowcaseClientDto
        {
            Name = "Unauthorized Co",
            LogoUrl = "https://example.com/logo.png"
        });
        Assert.Equal(HttpStatusCode.Unauthorized, unauthResp.StatusCode);

        var uniqueName = $"Horizon Co {Guid.NewGuid():N}"[..20];
        var createResp = await adminClient.PostAsJsonAsync("/api/admin/showcase-clients", new UpsertShowcaseClientDto
        {
            Name = uniqueName,
            Description = "Enterprise logistics partner",
            LogoUrl = "/uploads/clients/horizon.png",
            WebsiteUrl = "https://horizon.example.com",
            DisplayOrder = 1,
            IsPublished = true
        });
        Assert.Equal(HttpStatusCode.Created, createResp.StatusCode);
        var created = await createResp.Content.ReadFromJsonAsync<ShowcaseClientDto>(JsonOptions);
        Assert.NotNull(created);

        var publicListResp = await Client.GetAsync("/api/clients");
        Assert.Equal(HttpStatusCode.OK, publicListResp.StatusCode);
        var publicList = await publicListResp.Content.ReadFromJsonAsync<List<ShowcaseClientDto>>(JsonOptions);
        Assert.NotNull(publicList);
        Assert.Contains(publicList, c => c.Id == created.Id && c.Name == uniqueName);

        // Hide from public
        var updateResp = await adminClient.PutAsJsonAsync($"/api/admin/showcase-clients/{created.Id}", new UpsertShowcaseClientDto
        {
            Name = uniqueName + " Updated",
            LogoUrl = "/uploads/clients/horizon-v2.png",
            WebsiteUrl = "https://horizon.example.com",
            DisplayOrder = 2,
            IsPublished = false
        });
        Assert.Equal(HttpStatusCode.OK, updateResp.StatusCode);

        var publicListAfterHide = await (await Client.GetAsync("/api/clients")).Content.ReadFromJsonAsync<List<ShowcaseClientDto>>(JsonOptions);
        Assert.NotNull(publicListAfterHide);
        Assert.DoesNotContain(publicListAfterHide, c => c.Id == created.Id);

        // Delete
        var deleteResp = await adminClient.DeleteAsync($"/api/admin/showcase-clients/{created.Id}");
        Assert.Equal(HttpStatusCode.NoContent, deleteResp.StatusCode);
    }

    [Fact]
    public async Task ShowcaseClients_CreateWithoutLogo_And_SvgUpload_WorkCorrectly()
    {
        var token = await GetFounderTokenAsync(1);
        var adminClient = CreateFounderClient(token);

        var nameWithoutLogo = $"NoLogo Co {Guid.NewGuid():N}"[..20];
        var createResp = await adminClient.PostAsJsonAsync("/api/admin/showcase-clients", new UpsertShowcaseClientDto
        {
            Name = nameWithoutLogo,
            Description = "Client without logo",
            LogoUrl = null,
            WebsiteUrl = "https://nologo.example.com",
            DisplayOrder = 5,
            IsPublished = true
        });
        Assert.Equal(HttpStatusCode.Created, createResp.StatusCode);
        var created = await createResp.Content.ReadFromJsonAsync<ShowcaseClientDto>(JsonOptions);
        Assert.NotNull(created);
        Assert.Equal(string.Empty, created.LogoUrl);

        using var form = new MultipartFormDataContent();
        var svgBytes = System.Text.Encoding.UTF8.GetBytes("<svg xmlns=\"http://www.w3.org/2000/svg\" width=\"64\" height=\"64\"><rect width=\"64\" height=\"64\"/></svg>");
        var svgContent = new ByteArrayContent(svgBytes);
        svgContent.Headers.ContentType = new System.Net.Http.Headers.MediaTypeHeaderValue("image/svg+xml");
        form.Add(svgContent, "file", "brand-logo.svg");

        var uploadResp = await adminClient.PostAsync("/api/admin/showcase-clients/upload-logo", form);
        Assert.Equal(HttpStatusCode.OK, uploadResp.StatusCode);

        using var badForm = new MultipartFormDataContent();
        var badSvgBytes = System.Text.Encoding.UTF8.GetBytes("<svg><script>alert(1)</script></svg>");
        var badSvgContent = new ByteArrayContent(badSvgBytes);
        badSvgContent.Headers.ContentType = new System.Net.Http.Headers.MediaTypeHeaderValue("image/svg+xml");
        badForm.Add(badSvgContent, "file", "xss.svg");

        var badUploadResp = await adminClient.PostAsync("/api/admin/showcase-clients/upload-logo", badForm);
        Assert.Equal(HttpStatusCode.BadRequest, badUploadResp.StatusCode);

        await adminClient.DeleteAsync($"/api/admin/showcase-clients/{created.Id}");
    }
}
