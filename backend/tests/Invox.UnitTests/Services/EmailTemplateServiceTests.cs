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
            AdminDashboardBaseUrl = "https://invox-solutions.runasp.net/"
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

        Assert.Contains("https://invox-solutions.runasp.net/admin/project-requests?referenceNumber=INV-REQ-20261222-ABCD", html);
        Assert.Contains("https://invox-solutions.runasp.net/admin/project-requests?referenceNumber=INV-REQ-20261222-ABCD", plainText);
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
}
