using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Invox.Application.Common.Interfaces;
using Invox.Infrastructure.Identity;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using Xunit;

namespace Invox.UnitTests.Identity;

public class JwtTokenServiceTests
{
    private const string TestSecretKey = "SuperSecretKeyForTestingJwtTokenGenerationMustBeLongEnough123!";
    private const string TestIssuer = "TestInvoxIssuer";
    private const string TestAudience = "TestInvoxAudience";

    private class TestDateTimeProvider : IDateTimeProvider
    {
        public DateTime UtcNow { get; set; } = DateTime.UtcNow;
    }

    private IConfiguration CreateConfiguration(string? secret = TestSecretKey, string? expiration = "60")
    {
        var settings = new Dictionary<string, string?>
        {
            ["Jwt:SecretKey"] = secret,
            ["Jwt:Issuer"] = TestIssuer,
            ["Jwt:Audience"] = TestAudience,
            ["Jwt:AccessTokenExpirationMinutes"] = expiration
        };

        return new ConfigurationBuilder()
            .AddInMemoryCollection(settings)
            .Build();
    }

    [Fact]
    public void GenerateToken_ShouldReturnValidSignedJwtWithExpectedClaims()
    {
        // Arrange
        var config = CreateConfiguration();
        var dateTimeProvider = new TestDateTimeProvider();
        var service = new JwtTokenService(config, dateTimeProvider);

        var userId = Guid.NewGuid();
        var email = "founder@invox.local";
        var fullName = "Lead Founder";
        var role = "Founder";

        // Act
        var result = service.GenerateToken(userId, email, fullName, role);

        // Assert
        Assert.False(string.IsNullOrWhiteSpace(result.Token));
        Assert.Equal(dateTimeProvider.UtcNow.AddMinutes(60), result.ExpiresAtUtc);

        var handler = new JwtSecurityTokenHandler();
        Assert.True(handler.CanReadToken(result.Token));

        // Validate token cryptographic signature and claims
        var validationParameters = new TokenValidationParameters
        {
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(TestSecretKey)),
            ValidateIssuer = true,
            ValidIssuer = TestIssuer,
            ValidateAudience = true,
            ValidAudience = TestAudience,
            ValidateLifetime = true,
            ClockSkew = TimeSpan.Zero
        };

        var principal = handler.ValidateToken(result.Token, validationParameters, out var validatedToken);
        Assert.NotNull(validatedToken);

        // Verify claims
        var nameIdClaim = principal.FindFirst(ClaimTypes.NameIdentifier);
        var emailClaim = principal.FindFirst(ClaimTypes.Email);
        var nameClaim = principal.FindFirst(ClaimTypes.Name);
        var roleClaim = principal.FindFirst(ClaimTypes.Role);

        Assert.NotNull(nameIdClaim);
        Assert.Equal(userId.ToString(), nameIdClaim.Value);

        Assert.NotNull(emailClaim);
        Assert.Equal(email, emailClaim.Value);

        Assert.NotNull(nameClaim);
        Assert.Equal(fullName, nameClaim.Value);

        Assert.NotNull(roleClaim);
        Assert.Equal("Founder", roleClaim.Value);
    }

    [Fact]
    public void GenerateToken_ShouldThrow_WhenSecretKeyMissing()
    {
        // Arrange
        var settings = new Dictionary<string, string?>
        {
            ["Jwt:Issuer"] = TestIssuer,
            ["Jwt:Audience"] = TestAudience
        };
        var config = new ConfigurationBuilder().AddInMemoryCollection(settings).Build();
        var dateTimeProvider = new TestDateTimeProvider();
        var service = new JwtTokenService(config, dateTimeProvider);

        // Act & Assert
        Assert.Throws<InvalidOperationException>(() =>
            service.GenerateToken(Guid.NewGuid(), "test@invox.local", "Test", "Founder"));
    }

    [Fact]
    public void GenerateToken_ShouldThrow_WhenSecretKeyTooShort()
    {
        // Arrange
        var config = CreateConfiguration(secret: "too-short-key");
        var dateTimeProvider = new TestDateTimeProvider();
        var service = new JwtTokenService(config, dateTimeProvider);

        // Act & Assert
        Assert.Throws<InvalidOperationException>(() =>
            service.GenerateToken(Guid.NewGuid(), "test@invox.local", "Test", "Founder"));
    }

    [Fact]
    public void GenerateToken_ShouldIncludeSecurityStampClaim_WhenProvided()
    {
        var config = CreateConfiguration();
        var dateTimeProvider = new TestDateTimeProvider();
        var service = new JwtTokenService(config, dateTimeProvider);

        var result = service.GenerateToken(Guid.NewGuid(), "test@invox.local", "Test", "Founder", securityStamp: "stamp-xyz-123");
        var handler = new JwtSecurityTokenHandler();
        var jwt = handler.ReadJwtToken(result.Token);

        Assert.Equal("stamp-xyz-123", jwt.Claims.FirstOrDefault(c => c.Type == "sec_stamp")?.Value);
    }
}
