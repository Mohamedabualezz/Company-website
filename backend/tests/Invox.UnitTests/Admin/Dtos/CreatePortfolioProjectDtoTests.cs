using System.ComponentModel.DataAnnotations;
using Invox.Application.Features.Admin.Portfolio.Dtos;
using Xunit;

namespace Invox.UnitTests.Admin.Dtos;

public class CreatePortfolioProjectDtoTests
{
    private static IList<ValidationResult> ValidateModel(object model)
    {
        var validationResults = new List<ValidationResult>();
        var ctx = new ValidationContext(model, null, null);
        Validator.TryValidateObject(model, ctx, validationResults, true);
        return validationResults;
    }

    [Fact]
    public void ValidDto_PassesValidation()
    {
        var dto = new CreatePortfolioProjectDto
        {
            Title = "Enterprise Cloud Core",
            Slug = "enterprise-cloud-core",
            ShortDescription = "Scalable multi-tenant cloud application.",
            Description = "Full description of enterprise cloud infrastructure.",
            Category = "SaaS",
            Technologies = ["C#", ".NET 10", "SQL Server"],
            ThumbnailUrl = "https://cdn.invox.local/projects/cloud.png",
            ProjectUrl = "https://invox.local/demo",
            IsFeatured = true,
            DisplayOrder = 1,
            IsPublished = true
        };

        var errors = ValidateModel(dto);
        Assert.Empty(errors);
    }

    [Theory]
    [InlineData("Invalid Slug With Spaces")]
    [InlineData("slug_with_underscores")]
    [InlineData("-leading-hyphen")]
    [InlineData("trailing-hyphen-")]
    [InlineData("double--hyphens")]
    [InlineData("UPPERCASE-SLUG")]
    public void InvalidSlug_FailsValidation(string invalidSlug)
    {
        var dto = new CreatePortfolioProjectDto
        {
            Title = "Valid Title",
            Slug = invalidSlug,
            ShortDescription = "Valid short description",
            Description = "Valid full description",
            Category = "Web",
            Technologies = [".NET"],
            ThumbnailUrl = "https://cdn.invox.local/img.png"
        };

        var errors = ValidateModel(dto);
        Assert.Contains(errors, e => e.MemberNames.Contains(nameof(CreatePortfolioProjectDto.Slug)));
    }

    [Fact]
    public void MissingRequiredFields_FailsValidation()
    {
        var dto = new CreatePortfolioProjectDto();

        var errors = ValidateModel(dto);
        Assert.Contains(errors, e => e.MemberNames.Contains(nameof(CreatePortfolioProjectDto.Title)));
        Assert.Contains(errors, e => e.MemberNames.Contains(nameof(CreatePortfolioProjectDto.Slug)));
        Assert.Contains(errors, e => e.MemberNames.Contains(nameof(CreatePortfolioProjectDto.ShortDescription)));
        Assert.Contains(errors, e => e.MemberNames.Contains(nameof(CreatePortfolioProjectDto.Description)));
        Assert.Contains(errors, e => e.MemberNames.Contains(nameof(CreatePortfolioProjectDto.Category)));
        Assert.Contains(errors, e => e.MemberNames.Contains(nameof(CreatePortfolioProjectDto.ThumbnailUrl)));
    }

    [Fact]
    public void EmptyTechnologiesList_FailsValidation()
    {
        var dto = new CreatePortfolioProjectDto
        {
            Title = "Valid Title",
            Slug = "valid-slug",
            ShortDescription = "Short description",
            Description = "Full description",
            Category = "Web",
            Technologies = [], // Empty list
            ThumbnailUrl = "https://cdn.invox.local/thumb.png"
        };

        var errors = ValidateModel(dto);
        Assert.Contains(errors, e => e.MemberNames.Contains(nameof(CreatePortfolioProjectDto.Technologies)));
    }
}
