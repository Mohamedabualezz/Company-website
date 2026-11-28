using System.Net;
using System.Net.Http.Json;
using Invox.Application.Features.Admin.Metrics.Dtos;
using Invox.Domain.Entities;
using Invox.Domain.Enums;
using Microsoft.AspNetCore.Mvc.Testing;
using Xunit;

namespace Invox.IntegrationTests.Admin;

public class AdminMetricsTests : AdminTestBase
{
    public AdminMetricsTests(WebApplicationFactory<Program> factory) : base(factory)
    {
    }

    [Fact]
    public async Task GetMetrics_ReturnsAggregatedTotalsAndRecentActivity()
    {
        // Arrange
        var token = await GetFounderTokenAsync(1);
        var client = CreateFounderClient(token);

        // Act
        var response = await client.GetAsync("/api/admin/metrics");

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var metrics = await response.Content.ReadFromJsonAsync<DashboardMetricsDto>(JsonOptions);
        Assert.NotNull(metrics);
        Assert.True(metrics.TotalProjectRequests >= 0);
        Assert.True(metrics.NewProjectRequests >= 0);
        Assert.True(metrics.InReviewProjectRequests >= 0);
        Assert.True(metrics.TotalContactMessages >= 0);
        Assert.True(metrics.UnreadContactMessages >= 0);
        Assert.True(metrics.PublishedProjects >= 0);
        Assert.True(metrics.UnreadNotifications >= 0);
        Assert.NotNull(metrics.RecentProjectRequests);
        Assert.True(metrics.RecentProjectRequests.Count <= 5);
        Assert.NotNull(metrics.RecentContactMessages);
        Assert.True(metrics.RecentContactMessages.Count <= 5);
    }

    [Fact]
    public async Task GetMetrics_UnreadNotificationCount_IsCalculatedPerFounderIndividually()
    {
        // Arrange - Seed a new notification
        Guid notificationId;
        using (var db = GetDbContext())
        {
            var notif = new Notification(
                title: "Metrics Test Notification",
                message: "Verifying individual unread notification aggregation.",
                notificationType: NotificationType.System);

            db.Notifications.Add(notif);
            await db.SaveChangesAsync();
            notificationId = notif.Id;
        }

        var token1 = await GetFounderTokenAsync(1);
        var token2 = await GetFounderTokenAsync(2);

        var client1 = CreateFounderClient(token1);
        var client2 = CreateFounderClient(token2);

        // Get initial metrics for both founders
        var metrics1Before = await client1.GetFromJsonAsync<DashboardMetricsDto>("/api/admin/metrics", JsonOptions);
        var metrics2Before = await client2.GetFromJsonAsync<DashboardMetricsDto>("/api/admin/metrics", JsonOptions);

        Assert.NotNull(metrics1Before);
        Assert.NotNull(metrics2Before);

        // Act - Founder 1 marks the notification as READ
        var readRes = await client1.PatchAsync($"/api/admin/notifications/{notificationId}/read", null);
        Assert.Equal(HttpStatusCode.OK, readRes.StatusCode);

        // Assert - Founder 1's unread notifications decreased by 1
        var metrics1After = await client1.GetFromJsonAsync<DashboardMetricsDto>("/api/admin/metrics", JsonOptions);
        Assert.NotNull(metrics1After);
        Assert.Equal(metrics1Before.UnreadNotifications - 1, metrics1After.UnreadNotifications);

        // Assert - Founder 2's unread notifications DID NOT DECREASE (strictly isolated)
        var metrics2After = await client2.GetFromJsonAsync<DashboardMetricsDto>("/api/admin/metrics", JsonOptions);
        Assert.NotNull(metrics2After);
        Assert.Equal(metrics2Before.UnreadNotifications, metrics2After.UnreadNotifications);
    }
}
