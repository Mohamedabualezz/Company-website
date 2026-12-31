using System.Net.Http.Json;
using Invox.Application.Features.Contact.Dtos;
using Invox.Domain.Entities;
using Invox.Infrastructure.Identity;
using Invox.Infrastructure.Persistence;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace Invox.IntegrationTests.Notifications;

public class NotificationAtomicityTests : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly WebApplicationFactory<Program> _factory;
    private readonly HttpClient _client;

    public NotificationAtomicityTests(WebApplicationFactory<Program> factory)
    {
        _factory = factory;
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task CustomerSubmission_CreatesNotificationAtomically_UnreadForAllFoundersByDefault()
    {
        // Arrange
        var contactDto = new CreateContactMessageDto
        {
            FullName = "Atomicity Verification User",
            Email = "atomicity@invox.local",
            Subject = "Transaction Atomicity Test",
            Message = "Verifying that message and notification are committed atomically."
        };

        // Act
        var response = await _client.PostAsJsonAsync("/api/contact", contactDto);
        response.EnsureSuccessStatusCode();

        var responseDto = await response.Content.ReadFromJsonAsync<ContactMessageResponseDto>();
        Assert.NotNull(responseDto);

        // Assert - Both ContactMessage and Notification exist
        using var scope = _factory.Services.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();

        var message = await context.ContactMessages.FirstOrDefaultAsync(m => m.Id == responseDto.Id);
        Assert.NotNull(message);

        var notification = await context.Notifications
            .FirstOrDefaultAsync(n => n.RelatedEntityId == message.Id.ToString());
        Assert.NotNull(notification);

        // Verify that founders have no NotificationRead record yet (unread for all founders)
        var founders = await userManager.GetUsersInRoleAsync("Founder");
        Assert.True(founders.Count >= 2, $"Expected at least 2 founder accounts, found {founders.Count}.");

        foreach (var founder in founders)
        {
            var readRecord = await context.NotificationReads
                .FirstOrDefaultAsync(nr => nr.NotificationId == notification.Id && nr.FounderUserId == founder.Id);

            Assert.Null(readRecord); // Missing record = unread
        }

        // Act 2 - Founder 1 marks notification as read
        var founder1 = founders.First();
        var f1Read = new NotificationRead(notification.Id, founder1.Id, isRead: true, readAtUtc: DateTime.UtcNow);
        context.NotificationReads.Add(f1Read);
        await context.SaveChangesAsync();

        // Assert 2 - Founder 1 is read; other founders are still unread
        var f1Status = await context.NotificationReads
            .FirstOrDefaultAsync(nr => nr.NotificationId == notification.Id && nr.FounderUserId == founder1.Id);
        Assert.NotNull(f1Status);
        Assert.True(f1Status.IsRead);

        var otherFounders = founders.Where(f => f.Id != founder1.Id).ToList();
        foreach (var other in otherFounders)
        {
            var otherRead = await context.NotificationReads
                .FirstOrDefaultAsync(nr => nr.NotificationId == notification.Id && nr.FounderUserId == other.Id);

            Assert.Null(otherRead); // Still unread for other founders!
        }
    }
}
