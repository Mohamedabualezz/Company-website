using System.ComponentModel.DataAnnotations;
using Invox.Application.Features.Contact.Dtos;
using Xunit;

namespace Invox.UnitTests.Features.Contact;

public class CreateContactMessageDtoTests
{
    private static IList<ValidationResult> ValidateModel(object model)
    {
        var validationResults = new List<ValidationResult>();
        var ctx = new ValidationContext(model, null, null);
        Validator.TryValidateObject(model, ctx, validationResults, true);
        return validationResults;
    }

    private static CreateContactMessageDto CreateValidDto() => new()
    {
        FullName = "Alex Mercer",
        Email = "alex.mercer@gentek.com",
        Phone = "+1 555-0144",
        Subject = "Partnership Inquiry",
        Message = "We are interested in discussing an enterprise software engineering engagement."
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

    [Fact]
    public void ValidDto_WithoutPhone_ShouldPassValidation()
    {
        // Arrange
        var dto = CreateValidDto();
        dto.Phone = null;

        // Act
        var results = ValidateModel(dto);

        // Assert
        Assert.Empty(results);
    }

    [Fact]
    public void MissingFullName_ShouldFailValidation()
    {
        // Arrange
        var dto = CreateValidDto();
        dto.FullName = "";

        // Act
        var results = ValidateModel(dto);

        // Assert
        Assert.Contains(results, r => r.MemberNames.Contains(nameof(CreateContactMessageDto.FullName)));
    }

    [Fact]
    public void InvalidEmail_ShouldFailValidation()
    {
        // Arrange
        var dto = CreateValidDto();
        dto.Email = "invalid-email-address";

        // Act
        var results = ValidateModel(dto);

        // Assert
        Assert.Contains(results, r => r.MemberNames.Contains(nameof(CreateContactMessageDto.Email)));
    }

    [Theory]
    [InlineData("abc")]
    [InlineData("123")] // Too short (< 7 chars)
    [InlineData("+1 23456789012345678901234567890123")] // Too long (> 32 chars)
    public void InvalidPhonePattern_ShouldFailValidation(string phone)
    {
        // Arrange
        var dto = CreateValidDto();
        dto.Phone = phone;

        // Act
        var results = ValidateModel(dto);

        // Assert
        Assert.Contains(results, r => r.MemberNames.Contains(nameof(CreateContactMessageDto.Phone)));
    }

    [Theory]
    [InlineData("+1 555 123 4567")]
    [InlineData("0712345678")]
    [InlineData("+44-20-7946-0958")]
    [InlineData("555-0199")]
    public void ValidPhonePatterns_ShouldPassValidation(string phone)
    {
        // Arrange
        var dto = CreateValidDto();
        dto.Phone = phone;

        // Act
        var results = ValidateModel(dto);

        // Assert
        Assert.Empty(results);
    }

    [Fact]
    public void Message_LessThan10Chars_ShouldFailValidation()
    {
        // Arrange
        var dto = CreateValidDto();
        dto.Message = "Short";

        // Act
        var results = ValidateModel(dto);

        // Assert
        Assert.Contains(results, r => r.MemberNames.Contains(nameof(CreateContactMessageDto.Message)));
    }

    [Fact]
    public void Subject_LessThan3Chars_ShouldFailValidation()
    {
        // Arrange
        var dto = CreateValidDto();
        dto.Subject = "Hi";

        // Act
        var results = ValidateModel(dto);

        // Assert
        Assert.Contains(results, r => r.MemberNames.Contains(nameof(CreateContactMessageDto.Subject)));
    }
}
