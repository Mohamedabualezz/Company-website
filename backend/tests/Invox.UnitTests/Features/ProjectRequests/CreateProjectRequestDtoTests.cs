using System.ComponentModel.DataAnnotations;
using Invox.Application.Features.ProjectRequests.Dtos;
using Xunit;

namespace Invox.UnitTests.Features.ProjectRequests;

public class CreateProjectRequestDtoTests
{
    private static IList<ValidationResult> ValidateModel(object model)
    {
        var validationResults = new List<ValidationResult>();
        var ctx = new ValidationContext(model, null, null);
        Validator.TryValidateObject(model, ctx, validationResults, true);
        return validationResults;
    }

    private static CreateProjectRequestDto CreateValidDto() => new()
    {
        ProjectType = "saas-platform",
        ProjectScope = "Production Multi-Tenant SaaS",
        Complexity = "Intermediate",
        ProjectDescription = "Enterprise multi-tenant billing and operations management software platform.",
        SelectedFeatures = new List<string> { "Multi-Tenant Architecture", "Real-time WebSocket / Chat" },
        FullName = "Sarah Connor",
        CompanyName = "Cyberdyne Systems",
        Email = "sarah@cyberdyne.com",
        Phone = "+1 555-0199"
    };

    [Fact]
    public void ValidDto_ShouldPassValidation()
    {
        // Arrange
        var dto = CreateValidDto();

        // Act
        var results = ValidateModel(dto);

        // Assert
        Assert.Empty(results);
    }

    [Theory]
    [InlineData("corporate-website")]
    [InlineData("landing-page")]
    [InlineData("ecommerce-store")]
    [InlineData("mobile-app")]
    [InlineData("saas-platform")]
    [InlineData("erp-system")]
    [InlineData("custom-software")]
    [InlineData("other")]
    public void ValidProjectTypes_ShouldPassValidation(string projectType)
    {
        // Arrange
        var dto = CreateValidDto();
        dto.ProjectType = projectType;

        // Act
        var results = ValidateModel(dto);

        // Assert
        Assert.Empty(results);
    }

    [Theory]
    [InlineData("SaaS Platform", "saas-platform")]
    [InlineData("saas-platform", "saas-platform")]
    [InlineData("saas", "saas-platform")]
    [InlineData("منصة سحابية كخدمة (SaaS)", "saas-platform")]
    [InlineData("منصة سحابية", "saas-platform")]
    [InlineData("ERP System", "erp-system")]
    [InlineData("ERP / Business System", "erp-system")]
    [InlineData("أنظمة إدارة الأعمال المركزية (ERP)", "erp-system")]
    [InlineData("Corporate Website", "corporate-website")]
    [InlineData("موقع مؤسسي وهوية رقمية", "corporate-website")]
    [InlineData("Mobile Application", "mobile-app")]
    [InlineData("تطبيق هواتف ذكية (iOS و Android)", "mobile-app")]
    [InlineData("Custom Software", "custom-software")]
    [InlineData("AI Solutions & Custom Software", "custom-software")]
    [InlineData("حلول ذكاء اصطناعي وبرمجيات مخصصة", "custom-software")]
    [InlineData("E-commerce Platform", "ecommerce-store")]
    [InlineData("منصة تجارة إلكترونية متكاملة", "ecommerce-store")]
    [InlineData("Something else", "other")]
    [InlineData("something-else", "other")]
    [InlineData("خدمة أخرى", "other")]
    [InlineData("شيء آخر", "other")]
    public void DisplayLabelsAndAliases_ShouldBeNormalizedToCanonical(string inputType, string expectedCanonical)
    {
        // Arrange
        var dto = CreateValidDto();
        dto.ProjectType = inputType;

        // Act
        var results = ValidateModel(dto);

        // Assert
        Assert.Empty(results);
        Assert.Equal(expectedCanonical, dto.ProjectType);
    }

    [Fact]
    public void InvalidProjectType_ShouldFailValidation()
    {
        // Arrange
        var dto = CreateValidDto();
        dto.ProjectType = "unsupported-blockchain-vr";

        // Act
        var results = ValidateModel(dto);

        // Assert
        var error = Assert.Single(results, r => r.MemberNames.Contains(nameof(CreateProjectRequestDto.ProjectType)));
        Assert.Contains("Invalid project type 'unsupported-blockchain-vr'", error.ErrorMessage);
        Assert.Contains("Supported types are: corporate-website, landing-page, ecommerce-store, mobile-app, saas-platform, erp-system, custom-software", error.ErrorMessage);
    }

    [Theory]
    [InlineData("Basic")]
    [InlineData("Intermediate")]
    [InlineData("Advanced")]
    [InlineData("basic")]
    [InlineData("intermediate")]
    [InlineData("advanced")]
    public void ValidComplexities_ShouldPassValidation(string complexity)
    {
        // Arrange
        var dto = CreateValidDto();
        dto.Complexity = complexity;

        // Act
        var results = ValidateModel(dto);

        // Assert
        Assert.Empty(results);
    }

    [Fact]
    public void InvalidComplexity_ShouldFailValidation()
    {
        // Arrange
        var dto = CreateValidDto();
        dto.Complexity = "UltraExpert";

        // Act
        var results = ValidateModel(dto);

        // Assert
        Assert.Contains(results, r => r.MemberNames.Contains(nameof(CreateProjectRequestDto.Complexity)));
    }

    [Fact]
    public void ProjectDescription_LessThan15Chars_ShouldFailValidation()
    {
        // Arrange
        var dto = CreateValidDto();
        dto.ProjectDescription = "Too short";

        // Act
        var results = ValidateModel(dto);

        // Assert
        Assert.Contains(results, r => r.MemberNames.Contains(nameof(CreateProjectRequestDto.ProjectDescription)));
    }

    [Fact]
    public void InvalidEmail_ShouldFailValidation()
    {
        // Arrange
        var dto = CreateValidDto();
        dto.Email = "not-an-email";

        // Act
        var results = ValidateModel(dto);

        // Assert
        Assert.Contains(results, r => r.MemberNames.Contains(nameof(CreateProjectRequestDto.Email)));
    }

    [Fact]
    public void InvalidPhone_ShouldFailValidation()
    {
        // Arrange
        var dto = CreateValidDto();
        dto.Phone = "invalid-phone-abc";

        // Act
        var results = ValidateModel(dto);

        // Assert
        Assert.Contains(results, r => r.MemberNames.Contains(nameof(CreateProjectRequestDto.Phone)));
    }
}
