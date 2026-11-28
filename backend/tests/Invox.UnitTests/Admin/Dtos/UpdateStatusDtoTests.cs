using System.ComponentModel.DataAnnotations;
using Invox.Application.Features.Admin.ContactMessages.Dtos;
using Invox.Application.Features.Admin.ProjectRequests.Dtos;
using Xunit;

namespace Invox.UnitTests.Admin.Dtos;

public class UpdateStatusDtoTests
{
    private static IList<ValidationResult> ValidateModel(object model)
    {
        var validationResults = new List<ValidationResult>();
        var ctx = new ValidationContext(model, null, null);
        Validator.TryValidateObject(model, ctx, validationResults, true);
        return validationResults;
    }

    [Fact]
    public void ProjectRequestStatusDto_WhenStatusEmpty_FailsValidation()
    {
        var dto = new UpdateProjectRequestStatusDto { Status = "" };
        var errors = ValidateModel(dto);
        Assert.NotEmpty(errors);
    }

    [Fact]
    public void ContactMessageStatusDto_WhenStatusEmpty_FailsValidation()
    {
        var dto = new UpdateContactMessageStatusDto { Status = "" };
        var errors = ValidateModel(dto);
        Assert.NotEmpty(errors);
    }
}
