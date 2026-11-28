using Invox.Domain.Entities;
using Invox.Domain.Enums;
using Xunit;

namespace Invox.UnitTests.Domain.Entities;

public class OutboxEmailTests
{
    [Fact]
    public void Constructor_ShouldInitializePropertiesCorrectly()
    {
        // Act
        var email = new OutboxEmail("mohamedebrahim24556@gmail.com", "New Inquiry", "<p>Content</p>");

        // Assert
        Assert.NotEqual(Guid.Empty, email.Id);
        Assert.Equal("mohamedebrahim24556@gmail.com", email.Recipient);
        Assert.Equal("New Inquiry", email.Subject);
        Assert.Equal("<p>Content</p>", email.Body);
        Assert.Equal(OutboxEmailStatus.Pending, email.Status);
        Assert.Equal(0, email.RetryCount);
        Assert.Null(email.SentAtUtc);
        Assert.Null(email.NextRetryAtUtc);
        Assert.Null(email.ErrorMessage);
    }

    [Fact]
    public void MarkAsProcessing_ShouldTransitionStatusToProcessing()
    {
        // Arrange
        var email = new OutboxEmail("test@invox.local", "Subject", "Body");

        // Act
        email.MarkAsProcessing();

        // Assert
        Assert.Equal(OutboxEmailStatus.Processing, email.Status);
        Assert.NotNull(email.UpdatedAtUtc);
    }

    [Fact]
    public void MarkAsSent_ShouldUpdateStatusAndTimestamp_AndClearError()
    {
        // Arrange
        var email = new OutboxEmail("test@invox.local", "Subject", "Body");
        var sentTime = DateTime.UtcNow;

        // Act
        email.MarkAsSent(sentTime);

        // Assert
        Assert.Equal(OutboxEmailStatus.Sent, email.Status);
        Assert.Equal(sentTime, email.SentAtUtc);
        Assert.Null(email.ErrorMessage);
        Assert.Null(email.NextRetryAtUtc);
    }

    [Fact]
    public void ScheduleRetry_ShouldKeepStatusPending_AndIncrementRetryCount()
    {
        // Arrange
        var email = new OutboxEmail("test@invox.local", "Subject", "Body");
        var nextRetry = DateTime.UtcNow.AddSeconds(30);

        // Act
        email.ScheduleRetry("SMTP connection refused", nextRetry);

        // Assert
        Assert.Equal(OutboxEmailStatus.Pending, email.Status);
        Assert.Equal(1, email.RetryCount);
        Assert.Equal("SMTP connection refused", email.ErrorMessage);
        Assert.Equal(nextRetry, email.NextRetryAtUtc);
    }

    [Fact]
    public void MarkAsPermanentlyFailed_ShouldTransitionStatusToFailed_AndClearNextRetry()
    {
        // Arrange
        var email = new OutboxEmail("test@invox.local", "Subject", "Body");

        // Act
        email.MarkAsPermanentlyFailed("Maximum delivery attempts exhausted");

        // Assert
        Assert.Equal(OutboxEmailStatus.Failed, email.Status);
        Assert.Equal(1, email.RetryCount);
        Assert.Null(email.NextRetryAtUtc);
        Assert.Equal("Maximum delivery attempts exhausted", email.ErrorMessage);
    }

    [Fact]
    public void ResetFromStaleProcessing_ShouldRevertStatusToPending()
    {
        // Arrange
        var email = new OutboxEmail("test@invox.local", "Subject", "Body");
        email.MarkAsProcessing();

        // Act
        email.ResetFromStaleProcessing();

        // Assert
        Assert.Equal(OutboxEmailStatus.Pending, email.Status);
    }
}
