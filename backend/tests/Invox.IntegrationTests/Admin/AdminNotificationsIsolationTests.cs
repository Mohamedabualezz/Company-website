using System.Net;
using System.Net.Http.Json;
using Invox.Application.Common.Models;
using Invox.Application.Features.Admin.Notifications.Dtos;
using Invox.Domain.Entities;
using Invox.Domain.Enums;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace Invox.IntegrationTests.Admin;

public class AdminNotificationsIsolationTests : AdminTestBase
{
    public AdminNotificationsIsolationTests(WebApplicationFactory<Program> factory) : base(factory)
    {
    }

    [Fact]
    public async Task NotificationReadStatus_IsCompletelyIsolated_BetweenFounders()
    {
        // Arrange - Seed a brand new distinct notification
        Guid notificationId;
        using (var db = GetDbContext())
        {
            var notification = new Notification(
                title: "Isolation Verification Notification",
                message: "Verifying that read state is strictly isolated per founder.",
                notificationType: NotificationType.System,
                relatedEntityId: "ISO-TEST-001");

            db.Notifications.Add(notification);
            await db.SaveChangesAsync();
            notificationId = notification.Id;
        }

        // Obtain tokens for all 3 founders
        var token1 = await GetFounderTokenAsync(1);
        var token2 = await GetFounderTokenAsync(2);
        var token3 = await GetFounderTokenAsync(3);

        var client1 = CreateFounderClient(token1);
        var client2 = CreateFounderClient(token2);
        var client3 = CreateFounderClient(token3);

        // Act 1: Initially, all 3 founders must see the notification as UNREAD
        var list1Before = await client1.GetFromJsonAsync<PagedResult<AdminNotificationDto>>("/api/admin/notifications?page=1&pageSize=50", JsonOptions);
        var notif1Before = list1Before!.Items.First(n => n.Id == notificationId);
        Assert.False(notif1Before.IsRead);
        Assert.Null(notif1Before.ReadAtUtc);

        var list2Before = await client2.GetFromJsonAsync<PagedResult<AdminNotificationDto>>("/api/admin/notifications?page=1&pageSize=50", JsonOptions);
        var notif2Before = list2Before!.Items.First(n => n.Id == notificationId);
        Assert.False(notif2Before.IsRead);

        var list3Before = await client3.GetFromJsonAsync<PagedResult<AdminNotificationDto>>("/api/admin/notifications?page=1&pageSize=50", JsonOptions);
        var notif3Before = list3Before!.Items.First(n => n.Id == notificationId);
        Assert.False(notif3Before.IsRead);

        // Act 2: Founder 1 marks the notification as READ
        var patch1 = await client1.PatchAsync($"/api/admin/notifications/{notificationId}/read", null);
        Assert.Equal(HttpStatusCode.OK, patch1.StatusCode);
        var patch1Dto = await patch1.Content.ReadFromJsonAsync<AdminNotificationDto>(JsonOptions);
        Assert.NotNull(patch1Dto);
        Assert.True(patch1Dto.IsRead);
        Assert.NotNull(patch1Dto.ReadAtUtc);

        // Assert 2: Founder 1 now sees it as READ
        var list1After = await client1.GetFromJsonAsync<PagedResult<AdminNotificationDto>>("/api/admin/notifications?page=1&pageSize=50", JsonOptions);
        var notif1After = list1After!.Items.First(n => n.Id == notificationId);
        Assert.True(notif1After.IsRead);
        Assert.NotNull(notif1After.ReadAtUtc);

        // CRITICAL ISOLATION CHECK: Founders 2 and 3 MUST STILL SEE IT AS UNREAD!
        var list2After = await client2.GetFromJsonAsync<PagedResult<AdminNotificationDto>>("/api/admin/notifications?page=1&pageSize=50", JsonOptions);
        var notif2After = list2After!.Items.First(n => n.Id == notificationId);
        Assert.False(notif2After.IsRead, "Founder 2 must see the notification as UNREAD even though Founder 1 marked it as read.");
        Assert.Null(notif2After.ReadAtUtc);

        var list3After = await client3.GetFromJsonAsync<PagedResult<AdminNotificationDto>>("/api/admin/notifications?page=1&pageSize=50", JsonOptions);
        var notif3After = list3After!.Items.First(n => n.Id == notificationId);
        Assert.False(notif3After.IsRead, "Founder 3 must see the notification as UNREAD even though Founder 1 marked it as read.");
        Assert.Null(notif3After.ReadAtUtc);

        // Act 3: Founder 1 marks the notification back as UNREAD
        var unreadPatch = await client1.PatchAsync($"/api/admin/notifications/{notificationId}/unread", null);
        Assert.Equal(HttpStatusCode.OK, unreadPatch.StatusCode);
        var unreadDto = await unreadPatch.Content.ReadFromJsonAsync<AdminNotificationDto>(JsonOptions);
        Assert.NotNull(unreadDto);
        Assert.False(unreadDto.IsRead);

        // Assert 3: Founder 1 now sees it as unread again
        var list1Unread = await client1.GetFromJsonAsync<PagedResult<AdminNotificationDto>>("/api/admin/notifications?page=1&pageSize=50", JsonOptions);
        var notif1Unread = list1Unread!.Items.First(n => n.Id == notificationId);
        Assert.False(notif1Unread.IsRead);
    }

    [Fact]
    public async Task MarkingAsRead_MultipleTimes_DoesNotCreateDuplicateNotificationReadRecords()
    {
        // Arrange
        Guid notificationId;
        using (var db = GetDbContext())
        {
            var notification = new Notification(
                title: "Duplicate Prevention Notification",
                message: "Ensuring composite index prevents duplicate read records.",
                notificationType: NotificationType.System);

            db.Notifications.Add(notification);
            await db.SaveChangesAsync();
            notificationId = notification.Id;
        }

        var token1 = await GetFounderTokenAsync(1);
        var founder1Id = await GetFounderUserIdAsync(1);
        var client1 = CreateFounderClient(token1);

        // Act - Mark as read 3 times consecutively
        var res1 = await client1.PatchAsync($"/api/admin/notifications/{notificationId}/read", null);
        var res2 = await client1.PatchAsync($"/api/admin/notifications/{notificationId}/read", null);
        var res3 = await client1.PatchAsync($"/api/admin/notifications/{notificationId}/read", null);

        Assert.Equal(HttpStatusCode.OK, res1.StatusCode);
        Assert.Equal(HttpStatusCode.OK, res2.StatusCode);
        Assert.Equal(HttpStatusCode.OK, res3.StatusCode);

        // Assert - Exactly 1 NotificationRead record exists for (notificationId, founder1Id)
        using (var db = GetDbContext())
        {
            var count = await db.NotificationReads
                .CountAsync(nr => nr.NotificationId == notificationId && nr.FounderUserId == founder1Id);
            Assert.Equal(1, count);
        }
    }

    [Fact]
    public async Task MarkAsRead_WhenNotificationNonExistent_Returns404NotFound()
    {
        var token = await GetFounderTokenAsync(1);
        var client = CreateFounderClient(token);

        var response = await client.PatchAsync($"/api/admin/notifications/{Guid.NewGuid()}/read", null);
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task MarkAllAsRead_MarksOnlyCurrentFounderNotifications_DoesNotAffectOthers()
    {
        var founder1Token = await GetFounderTokenAsync(1);
        var founder2Token = await GetFounderTokenAsync(2);

        Guid n1Id;
        Guid n2Id;
        using (var db = GetDbContext())
        {
            var n1 = new Notification("MarkAll Isolation 1", "Body 1", NotificationType.ProjectRequestReceived, "REF-ALL-1");
            var n2 = new Notification("MarkAll Isolation 2", "Body 2", NotificationType.ContactMessageReceived, "REF-ALL-2");
            db.Notifications.AddRange(n1, n2);
            await db.SaveChangesAsync();
            n1Id = n1.Id;
            n2Id = n2.Id;
        }

        var client1 = CreateFounderClient(founder1Token);
        var client2 = CreateFounderClient(founder2Token);

        var markAllResp = await client1.PatchAsync("/api/admin/notifications/read-all", null);
        Assert.Equal(HttpStatusCode.OK, markAllResp.StatusCode);

        var unread1 = await client1.GetFromJsonAsync<PagedResult<AdminNotificationDto>>("/api/admin/notifications?page=1&pageSize=20&unreadOnly=true", JsonOptions);
        var unread2 = await client2.GetFromJsonAsync<PagedResult<AdminNotificationDto>>("/api/admin/notifications?page=1&pageSize=100&unreadOnly=true", JsonOptions);

        Assert.NotNull(unread1);
        Assert.Equal(0, unread1.TotalCount);

        Assert.NotNull(unread2);
        Assert.Contains(unread2.Items, x => x.Id == n1Id && !x.IsRead);
        Assert.Contains(unread2.Items, x => x.Id == n2Id && !x.IsRead);
    }
}
