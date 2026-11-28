using Invox.Application.Common.Models;
using Xunit;

namespace Invox.UnitTests.Common;

public class EmailOptionsTests
{
    [Fact]
    public void EmailOptions_ShouldHaveSensibleProductionDefaults()
    {
        // Arrange & Act
        var options = new EmailOptions();

        // Assert
        Assert.Equal("mohamedebrahim24556@gmail.com", options.CompanyEmail);
        Assert.Equal(587, options.SmtpPort);
        Assert.True(options.EnableSsl);
        Assert.Equal("noreply@invox.local", options.FromAddress);
        Assert.Equal("INVOX Software Company", options.FromName);
        Assert.Equal(5, options.PollingIntervalSeconds);
        Assert.Equal(10, options.BatchSize);
        Assert.Equal(5, options.MaxRetryAttempts);
        Assert.Equal(30, options.BaseRetryDelaySeconds);
        Assert.Equal(3600, options.MaxRetryDelaySeconds);
    }
}
