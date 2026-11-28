using Invox.Domain.Entities;
using Invox.Domain.Enums;
using Xunit;

namespace Invox.UnitTests.Domain.Entities;

public class ProjectRequestTests
{
    [Fact]
    public void Constructor_ShouldInitializePropertiesCorrectly()
    {
        // Arrange
        const string refNumber = "INV-REQ-2026-1001";
        const string type = "saas-platform";
        const string scope = "Production Multi-Tenant SaaS";
        const ProjectComplexity complexity = ProjectComplexity.Advanced;
        const string desc = "Enterprise multi-tenant platform with Stripe billing.";
        var features = new List<string> { "Multi-Tenant Architecture", "Payment Gateway Integration" };
        const string name = "Sarah Jenkins";
        const string email = "sarah@acme.com";
        const string phone = "+1 (555) 234-5678";
        const string company = "Acme Innovations";

        // Act
        var request = new ProjectRequest(
            refNumber,
            type,
            scope,
            complexity,
            desc,
            features,
            name,
            email,
            phone,
            company);

        // Assert
        Assert.NotEqual(Guid.Empty, request.Id);
        Assert.Equal(refNumber, request.ReferenceNumber);
        Assert.Equal(type, request.ProjectType);
        Assert.Equal(scope, request.ProjectScope);
        Assert.Equal(complexity, request.Complexity);
        Assert.Equal(desc, request.ProjectDescription);
        Assert.Equal(2, request.SelectedFeatures.Count);
        Assert.Contains("Multi-Tenant Architecture", request.SelectedFeatures);
        Assert.Equal(name, request.FullName);
        Assert.Equal(email, request.Email);
        Assert.Equal(phone, request.Phone);
        Assert.Equal(company, request.CompanyName);
        Assert.Equal(ProjectRequestStatus.New, request.Status);
        Assert.True(request.CreatedAtUtc <= DateTime.UtcNow);
        Assert.Null(request.UpdatedAtUtc);
    }

    [Fact]
    public void UpdateStatus_ShouldChangeStatus_AndSetUpdatedAtUtc()
    {
        // Arrange
        var request = new ProjectRequest(
            "INV-REQ-2026-1002",
            "web-app",
            "MVP",
            ProjectComplexity.Basic,
            "Standard web application description",
            [],
            "John Doe",
            "john@example.com",
            "+1 555-0100");

        // Act
        request.UpdateStatus(ProjectRequestStatus.InReview);

        // Assert
        Assert.Equal(ProjectRequestStatus.InReview, request.Status);
        Assert.NotNull(request.UpdatedAtUtc);
    }
}
