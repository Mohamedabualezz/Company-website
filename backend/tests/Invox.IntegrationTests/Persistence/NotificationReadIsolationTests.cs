using Invox.Domain.Entities;
using Invox.Domain.Enums;
using Invox.Infrastructure.Identity;
using Invox.Infrastructure.Persistence;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace Invox.IntegrationTests.Persistence;

public class NotificationReadIsolationTests : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly WebApplicationFactory<Program> _factory;

    public NotificationReadIsolationTests(WebApplicationFactory<Program> factory)
    {
        _factory = factory;
    }

    [Fact]
    public async Task NotificationRead_MaintainsIndependentStatus_ForEachFounder()
    {
        // Arrange
        using var scope = _factory.Services.CreateScope();
        var dbContext = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();

        var founder1 = await userManager.FindByEmailAsync("ali@gmail.com") 
            ?? await userManager.FindByEmailAsync("founder1@invox.local");
        var founder2 = await userManager.FindByEmailAsync("mohamed@gmail.com") 
            ?? await userManager.FindByEmailAsync("founder2@invox.local");
        Assert.NotNull(founder1);
        Assert.NotNull(founder2);

        var notification = new Notification(
            title: "New Project Builder Submission",
            message: "A customer submitted a request for Web Platform.",
            notificationType: NotificationType.ProjectRequestReceived,
            relatedEntityId: "REQ-20261118-001");

        dbContext.Notifications.Add(notification);
        await dbContext.SaveChangesAsync();

        // Act - Founder 1 marks notification as read
        var readStatus1 = new NotificationRead(notification.Id, founder1.Id, isRead: true, readAtUtc: DateTime.UtcNow);
        dbContext.NotificationReads.Add(readStatus1);
        await dbContext.SaveChangesAsync();

        // Assert - Founder 1's read record is true
        var f1Status = await dbContext.NotificationReads
            .FirstOrDefaultAsync(nr => nr.NotificationId == notification.Id && nr.FounderUserId == founder1.Id);
        Assert.NotNull(f1Status);
        Assert.True(f1Status.IsRead);

        // Founder 2 has no read record (isolated per-founder status)
        var f2Status = await dbContext.NotificationReads
            .FirstOrDefaultAsync(nr => nr.NotificationId == notification.Id && nr.FounderUserId == founder2.Id);
        Assert.Null(f2Status);

        // Cleanup
        dbContext.Notifications.Remove(notification);
        await dbContext.SaveChangesAsync();
    }

    [Fact]
    public async Task NotificationRead_EnforcesUniqueCompositeConstraint_OnNotificationAndFounder()
    {
        // Arrange
        using var scope = _factory.Services.CreateScope();
        var dbContext = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();

        var founder1 = await userManager.FindByEmailAsync("ali@gmail.com")
            ?? await userManager.FindByEmailAsync("founder1@invox.local");
        Assert.NotNull(founder1);

        var notification = new Notification(
            title: "Test Unique Constraint",
            message: "Constraint verification message.",
            notificationType: NotificationType.System);

        dbContext.Notifications.Add(notification);
        await dbContext.SaveChangesAsync();

        var read1 = new NotificationRead(notification.Id, founder1.Id, isRead: true);
        dbContext.NotificationReads.Add(read1);
        await dbContext.SaveChangesAsync();

        // Act & Assert - Attempting to insert a second read status for the same founder & notification
        var duplicateRead = new NotificationRead(notification.Id, founder1.Id, isRead: true);
        dbContext.NotificationReads.Add(duplicateRead);

        await Assert.ThrowsAsync<DbUpdateException>(async () =>
        {
            await dbContext.SaveChangesAsync();
        });

        // Cleanup: detach failed entry and remove test notification
        dbContext.Entry(duplicateRead).State = EntityState.Detached;
        dbContext.Notifications.Remove(notification);
        await dbContext.SaveChangesAsync();
    }
}
