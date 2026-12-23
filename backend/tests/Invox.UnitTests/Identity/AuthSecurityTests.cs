using Invox.Domain.Entities;
using Invox.Infrastructure.Identity;
using Invox.Infrastructure.Services;
using Microsoft.AspNetCore.Identity;
using Xunit;

namespace Invox.UnitTests.Identity;

public class AuthSecurityTests
{
    [Theory]
    [InlineData("123456", false)]
    [InlineData("987654321", false)]
    [InlineData("      ", false)]
    [InlineData("abc123", true)]
    [InlineData("12345a", true)]
    [InlineData("Secret9", true)]
    [InlineData("كلمة12", true)]
    public async Task RequireLetterPasswordValidator_ValidatesExpectedPasswords(string password, bool shouldSucceed)
    {
        var validator = new RequireLetterPasswordValidator();
        var user = new ApplicationUser { Id = Guid.NewGuid(), Email = "user@example.com", UserName = "user@example.com" };

        var result = await validator.ValidateAsync(null!, user, password);

        Assert.Equal(shouldSucceed, result.Succeeded);
    }

    [Fact]
    public void GooglePkceS256_MatchesRfc7636Vector()
    {
        // RFC 7636 Appendix B test vector
        const string verifier = "dBjftJeZ4CVP-mB92K27uhbUJU1p1r_wW1gFWFOEjXk";
        const string expectedChallenge = "E9Melhoa2OwvFrEMTJguCHaoeK1t8URWbuGJSstw-cM";

        var challenge = GoogleOAuthService.ComputePkceS256Challenge(verifier);

        Assert.Equal(expectedChallenge, challenge);
    }

    [Theory]
    [InlineData(null, "/portal")]
    [InlineData("", "/portal")]
    [InlineData("https://evil.com/phish", "/portal")]
    [InlineData("//evil.com/phish", "/portal")]
    [InlineData("/admin", "/portal")]
    [InlineData("/portal\\evil", "/portal")]
    [InlineData("/portal", "/portal")]
    [InlineData("/portal?tab=messages", "/portal?tab=messages")]
    public void SanitizeReturnUrl_PreventsOpenRedirects(string? input, string expected)
    {
        Assert.Equal(expected, GoogleOAuthService.SanitizeReturnUrl(input));
    }

    [Fact]
    public void PasswordResetOtp_EnforcesExpiryMaxAttemptsAndSingleUse()
    {
        var now = DateTime.UtcNow;
        var otp = new PasswordResetOtp(
            userId: Guid.NewGuid(),
            emailHash: "email-hash",
            otpSalt: "salt",
            otpHash: "hash",
            expiresAtUtc: now.AddMinutes(10),
            sentAtUtc: now);

        Assert.True(otp.IsOtpActive(now.AddMinutes(5), maxAttempts: 5));
        Assert.False(otp.IsOtpActive(now.AddMinutes(11), maxAttempts: 5));

        for (var i = 0; i < 5; i++)
        {
            otp.IncrementAttempt(now);
        }
        Assert.False(otp.IsOtpActive(now.AddMinutes(1), maxAttempts: 5));

        otp.MarkOtpVerifiedAndIssueResetToken("reset-hash", now.AddMinutes(10), now);
        Assert.True(otp.IsResetTokenActive(now.AddMinutes(5)));
        Assert.False(otp.IsResetTokenActive(now.AddMinutes(11)));

        otp.MarkResetTokenConsumed(now);
        Assert.False(otp.IsResetTokenActive(now.AddMinutes(5)));
    }

    [Fact]
    public void EmailTemplateService_RendersBilingualOtpAndAlertTemplates()
    {
        var service = new EmailTemplateService();

        var (arSubj, arHtml, arText) = service.RenderPasswordResetOtpEmail("أحمد", "482910", 10, "ar", isGoogleOnlyAccount: true);
        Assert.Contains("dir=\"rtl\"", arHtml);
        Assert.Contains("482910", arHtml);
        Assert.Contains("482910", arText);
        Assert.Contains("Google", arHtml);
        Assert.NotEmpty(arSubj);

        var (enSubj, enHtml, _) = service.RenderPasswordChangedAlertEmail("Ahmed", DateTime.UtcNow, "en");
        Assert.Contains("dir=\"ltr\"", enHtml);
        Assert.Contains("Password", enSubj);
    }
}
