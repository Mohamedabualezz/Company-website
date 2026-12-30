using System.Net;
using System.Net.Http.Json;
using Invox.Application.Features.Partners.Dtos;
using Microsoft.AspNetCore.Mvc.Testing;
using Xunit;

namespace Invox.IntegrationTests.Admin;

public class PartnersTests : AdminTestBase
{
    public PartnersTests(WebApplicationFactory<Program> factory) : base(factory)
    {
    }

    [Fact]
    public async Task Partners_AdminCrud_And_PublicVisibility_WorkCorrectly()
    {
        var token = await GetFounderTokenAsync(1);
        var adminClient = CreateFounderClient(token);

        var unauthResp = await Client.PostAsJsonAsync("/api/admin/partners", new UpsertPartnerDto
        {
            Name = "Unauthorized Partner",
            LogoUrl = "https://example.com/logo.png"
        });
        Assert.Equal(HttpStatusCode.Unauthorized, unauthResp.StatusCode);

        var uniqueName = $"Nexus Partner {Guid.NewGuid():N}"[..20];
        var createResp = await adminClient.PostAsJsonAsync("/api/admin/partners", new UpsertPartnerDto
        {
            Name = uniqueName,
            TagAr = "شريك استراتيجي",
            TagEn = "Strategic Partner",
            Description = "Enterprise cloud and AI partnership",
            LogoUrl = "/uploads/partners/nexus.svg",
            DisplayOrder = 1,
            IsPublished = true
        });
        Assert.Equal(HttpStatusCode.Created, createResp.StatusCode);
        var created = await createResp.Content.ReadFromJsonAsync<PartnerDto>(JsonOptions);
        Assert.NotNull(created);
        Assert.Equal("شريك استراتيجي", created.TagAr);
        Assert.Equal("Strategic Partner", created.TagEn);

        var publicListResp = await Client.GetAsync("/api/partners");
        Assert.Equal(HttpStatusCode.OK, publicListResp.StatusCode);
        var publicList = await publicListResp.Content.ReadFromJsonAsync<List<PartnerDto>>(JsonOptions);
        Assert.NotNull(publicList);
        Assert.Contains(publicList, p => p.Id == created.Id && p.Name == uniqueName);

        // Reject unsafe logo URL
        var badLogoResp = await adminClient.PostAsJsonAsync("/api/admin/partners", new UpsertPartnerDto
        {
            Name = "Bad Logo Partner",
            LogoUrl = "javascript:alert(1)"
        });
        Assert.Equal(HttpStatusCode.BadRequest, badLogoResp.StatusCode);

        // Hide from public
        var updateResp = await adminClient.PutAsJsonAsync($"/api/admin/partners/{created.Id}", new UpsertPartnerDto
        {
            Name = uniqueName + " Updated",
            TagAr = "شريك تقني",
            TagEn = "Tech Partner",
            LogoUrl = "/uploads/partners/nexus-v2.svg",
            DisplayOrder = 2,
            IsPublished = false
        });
        Assert.Equal(HttpStatusCode.OK, updateResp.StatusCode);

        var publicListAfterHide = await (await Client.GetAsync("/api/partners")).Content.ReadFromJsonAsync<List<PartnerDto>>(JsonOptions);
        Assert.NotNull(publicListAfterHide);
        Assert.DoesNotContain(publicListAfterHide, p => p.Id == created.Id);

        // Delete
        var deleteResp = await adminClient.DeleteAsync($"/api/admin/partners/{created.Id}");
        Assert.Equal(HttpStatusCode.NoContent, deleteResp.StatusCode);
    }

    [Fact]
    public async Task Partners_CreateWithoutLogo_And_SvgUploadValidation_WorkCorrectly()
    {
        var token = await GetFounderTokenAsync(1);
        var adminClient = CreateFounderClient(token);

        var nameWithoutLogo = $"NoLogo P {Guid.NewGuid():N}"[..18];
        var createResp = await adminClient.PostAsJsonAsync("/api/admin/partners", new UpsertPartnerDto
        {
            Name = nameWithoutLogo,
            Description = "Partner without logo",
            LogoUrl = null,
            DisplayOrder = 5,
            IsPublished = true
        });
        Assert.Equal(HttpStatusCode.Created, createResp.StatusCode);
        var created = await createResp.Content.ReadFromJsonAsync<PartnerDto>(JsonOptions);
        Assert.NotNull(created);
        Assert.Equal(string.Empty, created.LogoUrl);

        // Safe SVG upload succeeds
        using var form = new MultipartFormDataContent();
        var svgBytes = System.Text.Encoding.UTF8.GetBytes("<svg xmlns=\"http://www.w3.org/2000/svg\" width=\"64\" height=\"64\"><circle cx=\"32\" cy=\"32\" r=\"24\"/></svg>");
        var svgContent = new ByteArrayContent(svgBytes);
        svgContent.Headers.ContentType = new System.Net.Http.Headers.MediaTypeHeaderValue("image/svg+xml");
        form.Add(svgContent, "file", "partner-logo.svg");

        var uploadResp = await adminClient.PostAsync("/api/admin/partners/upload-logo", form);
        Assert.Equal(HttpStatusCode.OK, uploadResp.StatusCode);

        // Malicious SVG upload rejected
        using var badForm = new MultipartFormDataContent();
        var badSvgBytes = System.Text.Encoding.UTF8.GetBytes("<svg><script>alert(1)</script></svg>");
        var badSvgContent = new ByteArrayContent(badSvgBytes);
        badSvgContent.Headers.ContentType = new System.Net.Http.Headers.MediaTypeHeaderValue("image/svg+xml");
        badForm.Add(badSvgContent, "file", "xss.svg");

        var badUploadResp = await adminClient.PostAsync("/api/admin/partners/upload-logo", badForm);
        Assert.Equal(HttpStatusCode.BadRequest, badUploadResp.StatusCode);

        await adminClient.DeleteAsync($"/api/admin/partners/{created.Id}");
    }
}
