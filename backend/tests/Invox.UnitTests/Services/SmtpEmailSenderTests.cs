using Invox.Application.Common.Models;
using Invox.Infrastructure.Services;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;
using Xunit;

namespace Invox.UnitTests.Services;

public class SmtpEmailSenderTests
{
    [Fact]
    public void IsConfigured_ShouldBeFalse_WhenOptionsAreEmpty()
    {
        // Arrange
        var options = Options.Create(new EmailOptions
        {
            SmtpHost = "",
            Username = "",
            Password = "",
            PickupDirectory = null
        });
        var sender = new SmtpEmailSender(options, NullLogger<SmtpEmailSender>.Instance);

        // Act & Assert
        Assert.False(sender.IsConfigured);
    }

    [Fact]
    public void IsConfigured_ShouldBeTrue_WhenSmtpHostAndCredentialsAreSet()
    {
        // Arrange
        var options = Options.Create(new EmailOptions
        {
            FromAddress = "noreply@invox.local",
            SmtpHost = "smtp.gmail.com",
            Username = "user@gmail.com",
            Password = "app-password",
            PickupDirectory = null
        });
        var sender = new SmtpEmailSender(options, NullLogger<SmtpEmailSender>.Instance);

        // Act & Assert
        Assert.True(sender.IsConfigured);
    }

    [Fact]
    public void IsConfigured_ShouldBeTrue_WhenPickupDirectoryIsSet()
    {
        // Arrange
        var options = Options.Create(new EmailOptions
        {
            FromAddress = "noreply@invox.local",
            SmtpHost = "",
            Username = "",
            Password = "",
            PickupDirectory = "EmailDrop"
        });
        var sender = new SmtpEmailSender(options, NullLogger<SmtpEmailSender>.Instance);

        // Act & Assert
        Assert.True(sender.IsConfigured);
    }

    [Fact]
    public void IsConfigured_ShouldBeTrue_WhenLocalhostWithoutAuth()
    {
        // Arrange
        var options = Options.Create(new EmailOptions
        {
            FromAddress = "noreply@invox.local",
            SmtpHost = "localhost",
            Username = "",
            Password = ""
        });
        var sender = new SmtpEmailSender(options, NullLogger<SmtpEmailSender>.Instance);

        // Act & Assert
        Assert.True(sender.IsConfigured);
    }

    [Fact]
    public async Task SendEmailAsync_WritesEmlToPickupDirectory_WhenConfigured()
    {
        // Arrange
        var tempPickup = Path.Combine(Path.GetTempPath(), "InvoxTestPickup_" + Guid.NewGuid().ToString("N"));
        try
        {
            var options = Options.Create(new EmailOptions
            {
                SmtpHost = "",
                PickupDirectory = tempPickup,
                FromAddress = "noreply@invox.local",
                FromName = "INVOX Test"
            });
            var sender = new SmtpEmailSender(options, NullLogger<SmtpEmailSender>.Instance);

            // Act
            await sender.SendEmailAsync(
                recipient: "founder@invox.local",
                subject: "Test Subject",
                htmlBody: "<h1>Test Body</h1>",
                plainTextBody: "Test Body");

            // Assert
            Assert.True(Directory.Exists(tempPickup));
            var emlFiles = Directory.GetFiles(tempPickup, "*.eml");
            Assert.Single(emlFiles);

            var content = await File.ReadAllTextAsync(emlFiles[0]);
            Assert.Contains("founder@invox.local", content);
            Assert.Contains("Test Subject", content);
        }
        finally
        {
            if (Directory.Exists(tempPickup))
            {
                Directory.Delete(tempPickup, true);
            }
        }
    }
}
