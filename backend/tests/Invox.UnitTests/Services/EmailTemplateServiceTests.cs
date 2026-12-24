using Invox.Domain.Entities;
using Invox.Domain.Enums;
using Invox.Infrastructure.Services;
using Xunit;

namespace Invox.UnitTests.Services;

public class EmailTemplateServiceTests
{
    private readonly EmailTemplateService _service = new();

    [Fact]
    public void RenderProjectRequestEmail_ShouldContainAllRequiredFields_AndEscapeHtmlInjection()
    {
        // Arrange
        var request = new ProjectRequest(
            referenceNumber: "INV-REQ-20261118-8A3F",
            projectType: "saas-platform",
            projectScope: "Production Multi-Tenant SaaS",
            complexity: ProjectComplexity.Advanced,
            projectDescription: "Looking to build a system with <script>alert('xss')</script> and <b>bold text</b>.",
            selectedFeatures: new[] { "Multi-Tenant Architecture", "<img src=x onerror=alert(1)>" },
            fullName: "John <Evil> Doe",
            email: "john@example.com",
            phone: "+1 555-0199",
            companyName: "Acme & Sons <Co>");

        // Act
        var (html, plainText) = _service.RenderProjectRequestEmail(request);

        // Assert - HTML format and content
        Assert.False(string.IsNullOrWhiteSpace(html));
        Assert.Contains("INV-REQ-20261118-8A3F", html);
        Assert.Contains("saas-platform", html);
        Assert.Contains("Production Multi-Tenant SaaS", html);
        Assert.Contains("Advanced", html);
        Assert.Contains("+1 555-0199", html);
        Assert.Contains("john@example.com", html);

        // Assert - HTML injection is safely escaped
        Assert.DoesNotContain("<script>", html);
        Assert.Contains("&lt;script&gt;", html);
        Assert.DoesNotContain("<img src=x", html);
        Assert.Contains("&lt;img", html);
        Assert.Contains("John &lt;Evil&gt; Doe", html);
        Assert.Contains("Acme &amp; Sons &lt;Co&gt;", html);

        // Assert - Plain text content
        Assert.False(string.IsNullOrWhiteSpace(plainText));
        Assert.Contains("INV-REQ-20261118-8A3F", plainText);
        Assert.Contains("Multi-Tenant Architecture", plainText);
        Assert.Contains("John <Evil> Doe", plainText);
        Assert.DoesNotContain("* * ", plainText);
    }

    [Fact]
    public void RenderProjectRequestEmail_ShouldUseConfiguredAdminDashboardBaseUrl()
    {
        var options = Microsoft.Extensions.Options.Options.Create(new Invox.Application.Common.Models.EmailOptions
        {
            AdminDashboardBaseUrl = "https://invox.doasp.net/"
        });
        var customService = new EmailTemplateService(options);
        var request = new ProjectRequest(
            referenceNumber: "INV-REQ-20261222-ABCD",
            projectType: "web",
            projectScope: "Portal",
            complexity: ProjectComplexity.Intermediate,
            projectDescription: "Custom dashboard URL test description.",
            selectedFeatures: new[] { "Auth", "Reports" },
            fullName: "Jane Doe",
            email: "jane@example.com",
            phone: "+201001234567",
            companyName: null);

        var (html, plainText) = customService.RenderProjectRequestEmail(request);

        Assert.Contains("https://invox.doasp.net/admin/project-requests?referenceNumber=INV-REQ-20261222-ABCD", html);
        Assert.Contains("https://invox.doasp.net/admin/project-requests?referenceNumber=INV-REQ-20261222-ABCD", plainText);
        Assert.DoesNotContain("localhost:4200", html);
        Assert.DoesNotContain("* * ", plainText);
    }

    [Fact]
    public void RenderContactMessageEmail_ShouldContainAllRequiredFields_AndEscapeHtmlInjection()
    {
        // Arrange
        var message = new ContactMessage(
            fullName: "Alice <alert> Wonder",
            email: "alice@wonder.local",
            subject: "Security Audit <svg/onload=alert(1)>",
            message: "Hello team, let's talk about <iframe src='evil.com'></iframe> penetration testing.",
            phone: "+44 20 7946 0991");

        // Act
        var (html, plainText) = _service.RenderContactMessageEmail(message);

        // Assert
        Assert.False(string.IsNullOrWhiteSpace(html));
        Assert.Contains("alice@wonder.local", html);
        Assert.Contains("+44 20 7946 0991", html);

        // Assert - HTML injection is safely escaped
        Assert.DoesNotContain("<svg/onload", html);
        Assert.Contains("&lt;svg/onload=alert(1)&gt;", html);
        Assert.DoesNotContain("<iframe", html);
        Assert.Contains("&lt;iframe", html);
        Assert.Contains("Alice &lt;alert&gt; Wonder", html);

        // Assert - Plain text content
        Assert.False(string.IsNullOrWhiteSpace(plainText));
        Assert.Contains("Alice <alert> Wonder", plainText);
        Assert.Contains("alice@wonder.local", plainText);
        Assert.Contains("+44 20 7946 0991", plainText);
        Assert.Contains("Security Audit <svg/onload=alert(1)>", plainText);
    }

    [Fact]
    public void RenderPasswordResetEmails_ShouldIncludeBrandLinks_SupportEmail_AndEscapeName()
    {
        var options = Microsoft.Extensions.Options.Options.Create(new Invox.Application.Common.Models.EmailOptions
        {
            AdminDashboardBaseUrl = "https://invox.doasp.net/",
            CompanyEmail = "support@invox.example"
        });
        var service = new EmailTemplateService(options);

        var (otpSubj, otpHtml, otpText) = service.RenderPasswordResetOtpEmail(
            fullName: "Ali <script>alert(1)</script>",
            otpCode: "739204",
            expiryMinutes: 10,
            language: "ar",
            isGoogleOnlyAccount: false);

        Assert.Contains("739204", otpSubj);
        Assert.Contains("739204", otpHtml);
        Assert.Contains("739204", otpText);
        Assert.DoesNotContain("<script>", otpHtml);
        Assert.Contains("&lt;script&gt;", otpHtml);
        Assert.Contains("https://invox.doasp.net/portal/forgot-password", otpHtml);
        Assert.Contains("support@invox.example", otpHtml);
        Assert.Contains("support@invox.example", otpText);

        var (alertSubj, alertHtml, alertText) = service.RenderPasswordChangedAlertEmail(
            fullName: "Ali <b>Admin</b>",
            changedAtUtc: new DateTime(2026, 12, 24, 10, 30, 0, DateTimeKind.Utc),
            language: "ar");

        Assert.Contains("كلمة المرور", alertSubj);
        Assert.DoesNotContain("<b>Admin</b>", alertHtml);
        Assert.Contains("https://invox.doasp.net/portal/login", alertHtml);
        Assert.Contains("support@invox.example", alertHtml);
        Assert.Contains("2026-12-24 10:30 UTC", alertText);
    }

    [Fact]
    public void RenderProjectStatusUpdateEmail_And_CustomClientEmail_ShouldEscapeHtml_AndSupportBilingual()
    {
        var options = Microsoft.Extensions.Options.Options.Create(new Invox.Application.Common.Models.EmailOptions
        {
            AdminDashboardBaseUrl = "https://invox.doasp.net",
            CompanyEmail = "invox.solutions@gmail.com"
        });
        var service = new EmailTemplateService(options);
        var request = new ProjectRequest(
            referenceNumber: "INV-REQ-20261224-0001",
            projectType: "web",
            projectScope: "Corporate Website",
            complexity: ProjectComplexity.Intermediate,
            projectDescription: "Website build",
            selectedFeatures: new[] { "CMS" },
            fullName: "Omar",
            email: "omar@example.com",
            phone: "+201001234567",
            companyName: null);
        request.UpdateStatus(ProjectRequestStatus.InReview);

        var (stSubj, stHtml, stText) = service.RenderProjectStatusUpdateEmail(request, "ملاحظة <script>x</script>", "ar");
        Assert.Contains("INV-REQ-20261224-0001", stSubj);
        Assert.Contains("قيد المراجعة", stSubj);
        Assert.Contains("dir=\"rtl\"", stHtml);
        Assert.DoesNotContain("<script>", stHtml);
        Assert.Contains("&lt;script&gt;", stHtml);
        Assert.Contains("https://invox.doasp.net/portal?tab=projects", stHtml);
        Assert.Contains("invox.solutions@gmail.com", stText);

        var (cuSubj, cuHtml, cuText) = service.RenderCustomClientEmail("Omar", "Proposal <img src=x>", "Hello <b>Omar</b>\nLine 2", "en");
        Assert.Contains("dir=\"ltr\"", cuHtml);
        Assert.DoesNotContain("<b>Omar</b>", cuHtml);
        Assert.Contains("&lt;b&gt;Omar&lt;/b&gt;", cuHtml);
        Assert.Contains("https://invox.doasp.net/portal?tab=messages", cuHtml);
        Assert.Contains("Line 2", cuText);
        Assert.Equal("Proposal <img src=x>", cuSubj);
    }
}
