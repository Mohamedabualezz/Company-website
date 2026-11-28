using Invox.Domain.Entities;
using Invox.Domain.Enums;
using Xunit;

namespace Invox.UnitTests.Domain.Entities;

public class ContactMessageTests
{
    [Fact]
    public void Constructor_ShouldInitializePropertiesCorrectly()
    {
        // Arrange
        const string name = "Alex Morgan";
        const string email = "alex@company.com";
        const string subject = "Inquiring about Custom ERP";
        const string message = "We need an integrated warehouse and supply chain management system.";
        const string phone = "+1 (555) 987-6543";

        // Act
        var contact = new ContactMessage(name, email, subject, message, phone);

        // Assert
        Assert.NotEqual(Guid.Empty, contact.Id);
        Assert.Equal(name, contact.FullName);
        Assert.Equal(email, contact.Email);
        Assert.Equal(subject, contact.Subject);
        Assert.Equal(message, contact.Message);
        Assert.Equal(phone, contact.Phone);
        Assert.Equal(ContactMessageStatus.Unread, contact.Status);
        Assert.True(contact.CreatedAtUtc <= DateTime.UtcNow);
        Assert.Null(contact.UpdatedAtUtc);
    }

    [Fact]
    public void MarkAsRead_ShouldUpdateStatusToRead_WhenUnread()
    {
        // Arrange
        var contact = new ContactMessage("Jane Doe", "jane@example.com", "Test Subject", "Test Message Body");

        // Act
        contact.MarkAsRead();

        // Assert
        Assert.Equal(ContactMessageStatus.Read, contact.Status);
        Assert.NotNull(contact.UpdatedAtUtc);
    }
}
