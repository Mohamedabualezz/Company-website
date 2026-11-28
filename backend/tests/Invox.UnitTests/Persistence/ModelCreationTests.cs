using Invox.Domain.Entities;
using Invox.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace Invox.UnitTests.Persistence;

public class ModelCreationTests
{
    private ApplicationDbContext CreateDbContext()
    {
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;

        return new ApplicationDbContext(options);
    }

    [Fact]
    public void Model_ShouldConfigureAllExpectedEntityTables()
    {
        // Arrange
        using var context = CreateDbContext();
        var model = context.Model;

        // Assert tables exist in model
        var projectRequestType = model.FindEntityType(typeof(ProjectRequest));
        var contactMessageType = model.FindEntityType(typeof(ContactMessage));
        var portfolioProjectType = model.FindEntityType(typeof(PortfolioProject));
        var notificationType = model.FindEntityType(typeof(Notification));
        var notificationReadType = model.FindEntityType(typeof(NotificationRead));
        var outboxEmailType = model.FindEntityType(typeof(OutboxEmail));
        var applicationUserType = model.FindEntityType(typeof(Invox.Infrastructure.Identity.ApplicationUser));
        var clientType = model.FindEntityType(typeof(Client));
        var clientNoteType = model.FindEntityType(typeof(ClientNote));

        Assert.NotNull(projectRequestType);
        Assert.NotNull(contactMessageType);
        Assert.NotNull(portfolioProjectType);
        Assert.NotNull(notificationType);
        Assert.NotNull(notificationReadType);
        Assert.NotNull(outboxEmailType);
        Assert.NotNull(applicationUserType);
        Assert.NotNull(clientType);
        Assert.NotNull(clientNoteType);

        Assert.Equal("ProjectRequests", projectRequestType.GetTableName());
        Assert.Equal("ContactMessages", contactMessageType.GetTableName());
        Assert.Equal("PortfolioProjects", portfolioProjectType.GetTableName());
        Assert.Equal("Notifications", notificationType.GetTableName());
        Assert.Equal("NotificationReads", notificationReadType.GetTableName());
        Assert.Equal("OutboxEmails", outboxEmailType.GetTableName());
        Assert.Equal("AspNetUsers", applicationUserType.GetTableName());
        Assert.Equal("Clients", clientType.GetTableName());
        Assert.Equal("ClientNotes", clientNoteType.GetTableName());

        // Assert Notification entity no longer has shared IsRead property
        var isReadProp = notificationType.FindProperty("IsRead");
        Assert.Null(isReadProp);
    }

    [Fact]
    public void Model_ShouldConfigureUniqueIndexesAndConstraints()
    {
        // Arrange
        using var context = CreateDbContext();
        var model = context.Model;

        // ProjectRequest: Unique index on ReferenceNumber
        var projectRequest = model.FindEntityType(typeof(ProjectRequest))!;
        var refIndex = projectRequest.GetIndexes().FirstOrDefault(i => i.Properties.Any(p => p.Name == nameof(ProjectRequest.ReferenceNumber)));
        Assert.NotNull(refIndex);
        Assert.True(refIndex.IsUnique);

        var refProp = projectRequest.FindProperty(nameof(ProjectRequest.ReferenceNumber))!;
        Assert.False(refProp.IsNullable);
        Assert.Equal(32, refProp.GetMaxLength());

        // PortfolioProject: Unique index on Slug
        var portfolioProject = model.FindEntityType(typeof(PortfolioProject))!;
        var slugIndex = portfolioProject.GetIndexes().FirstOrDefault(i => i.Properties.Any(p => p.Name == nameof(PortfolioProject.Slug)));
        Assert.NotNull(slugIndex);
        Assert.True(slugIndex.IsUnique);

        var slugProp = portfolioProject.FindProperty(nameof(PortfolioProject.Slug))!;
        Assert.False(slugProp.IsNullable);
        Assert.Equal(200, slugProp.GetMaxLength());

        // NotificationRead: Unique composite index on (NotificationId, FounderUserId)
        var notificationRead = model.FindEntityType(typeof(NotificationRead))!;
        var compositeIndex = notificationRead.GetIndexes().FirstOrDefault(i =>
            i.Properties.Count == 2 &&
            i.Properties.Any(p => p.Name == nameof(NotificationRead.NotificationId)) &&
            i.Properties.Any(p => p.Name == nameof(NotificationRead.FounderUserId)));
        Assert.NotNull(compositeIndex);
        Assert.True(compositeIndex.IsUnique);
    }
}
