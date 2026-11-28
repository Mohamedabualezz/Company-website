using Invox.Domain.Entities;
using Xunit;

namespace Invox.UnitTests.Domain.Entities;

public class ClientTests
{
    [Fact]
    public void Constructor_ShouldInitializePropertiesCorrectly()
    {
        // Arrange
        const string name = "Jane Smith";
        const string email = "JANE@EXAMPLE.COM";
        const string phone = "+1 (555) 777-8888";
        const string company = "Acme Corp";

        // Act
        var client = new Client(name, email, phone, company);

        // Assert
        Assert.NotEqual(Guid.Empty, client.Id);
        Assert.Equal("Jane Smith", client.FullName);
        Assert.Equal("jane@example.com", client.Email); // lowercase normalized
        Assert.Equal(phone, client.Phone);
        Assert.Equal(company, client.CompanyName);
        Assert.True(client.CreatedAtUtc <= DateTime.UtcNow);
        Assert.Empty(client.ProjectRequests);
        Assert.Empty(client.Notes);
    }

    [Fact]
    public void UpdateDetails_ShouldUpdateFieldsAndSetUpdatedAtUtc()
    {
        // Arrange
        var client = new Client("Old Name", "test@test.local", "+1 555-1111");

        // Act
        client.UpdateDetails("New Name", "+1 555-2222", "New Corp");

        // Assert
        Assert.Equal("New Name", client.FullName);
        Assert.Equal("+1 555-2222", client.Phone);
        Assert.Equal("New Corp", client.CompanyName);
        Assert.NotNull(client.UpdatedAtUtc);
    }

    [Fact]
    public void ClientNote_Constructor_ShouldInitializePropertiesCorrectly()
    {
        // Arrange
        var clientId = Guid.NewGuid();
        const string content = "Internal billing note: Payment received.";
        const string author = "admin@invox.local";

        // Act
        var note = new ClientNote(clientId, content, author);

        // Assert
        Assert.NotEqual(Guid.Empty, note.Id);
        Assert.Equal(clientId, note.ClientId);
        Assert.Equal(content, note.Content);
        Assert.Equal(author, note.AuthorEmail);
        Assert.True(note.CreatedAtUtc <= DateTime.UtcNow);
    }
}
