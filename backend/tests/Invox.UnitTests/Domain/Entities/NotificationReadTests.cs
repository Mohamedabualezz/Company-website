using Invox.Domain.Entities;
using Xunit;

namespace Invox.UnitTests.Domain.Entities;

public class NotificationReadTests
{
    [Fact]
    public void Constructor_ShouldInitializePropertiesCorrectly()
    {
        // Arrange
        var notificationId = Guid.NewGuid();
        var founderUserId = Guid.NewGuid();

        // Act
        var readStatus = new NotificationRead(notificationId, founderUserId, isRead: false);

        // Assert
        Assert.NotEqual(Guid.Empty, readStatus.Id);
        Assert.Equal(notificationId, readStatus.NotificationId);
        Assert.Equal(founderUserId, readStatus.FounderUserId);
        Assert.False(readStatus.IsRead);
        Assert.Null(readStatus.ReadAtUtc);
        Assert.True(readStatus.CreatedAtUtc <= DateTime.UtcNow);
    }

    [Fact]
    public void MarkAsRead_ShouldSetIsReadTrueAndTimestamp()
    {
        // Arrange
        var readStatus = new NotificationRead(Guid.NewGuid(), Guid.NewGuid(), isRead: false);
        var readTime = DateTime.UtcNow;

        // Act
        readStatus.MarkAsRead(readTime);

        // Assert
        Assert.True(readStatus.IsRead);
        Assert.NotNull(readStatus.ReadAtUtc);
        Assert.Equal(readTime, readStatus.ReadAtUtc);
        Assert.NotNull(readStatus.UpdatedAtUtc);
    }

    [Fact]
    public void MarkAsUnread_ShouldSetIsReadFalseAndClearTimestamp()
    {
        // Arrange
        var readStatus = new NotificationRead(Guid.NewGuid(), Guid.NewGuid(), isRead: true);

        // Act
        readStatus.MarkAsUnread();

        // Assert
        Assert.False(readStatus.IsRead);
        Assert.Null(readStatus.ReadAtUtc);
        Assert.NotNull(readStatus.UpdatedAtUtc);
    }
}
