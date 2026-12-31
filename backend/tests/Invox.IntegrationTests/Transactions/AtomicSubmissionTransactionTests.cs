using System.Net.Http.Json;
using Invox.Application.Features.Contact.Dtos;
using Invox.Application.Features.ProjectRequests.Dtos;
using Invox.Domain.Entities;
using Invox.Domain.Enums;
using Invox.Infrastructure.Persistence;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace Invox.IntegrationTests.Transactions;

public class AtomicSubmissionTransactionTests : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly WebApplicationFactory<Program> _factory;
    private readonly HttpClient _client;

    public AtomicSubmissionTransactionTests(WebApplicationFactory<Program> factory)
    {
        _factory = factory;
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task ProjectRequestSubmission_CommitsAllThreeRecords_Atomically()
    {
        // Arrange
        var dto = new CreateProjectRequestDto
        {
            ProjectType = "corporate-website",
            ProjectScope = "10–25 Pages Enterprise Portal",
            Complexity = "Basic",
            ProjectDescription = "Complete corporate redesign with custom team directories and career portal.",
            SelectedFeatures = new List<string> { "Role-Based Access Control (RBAC)" },
            FullName = "Thomas Anderson",
            CompanyName = "Metacortex Corp",
            Email = "neo@metacortex.com",
            Phone = "+1 555-0101"
        };

        // Act
        var response = await _client.PostAsJsonAsync("/api/project-requests", dto);
        response.EnsureSuccessStatusCode();

        var responseDto = await response.Content.ReadFromJsonAsync<ProjectRequestResponseDto>();
        Assert.NotNull(responseDto);

        // Assert - All 3 records exist in SQL Server
        using var scope = _factory.Services.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

        var request = await context.ProjectRequests
            .FirstOrDefaultAsync(r => r.ReferenceNumber == responseDto.ReferenceNumber);
        Assert.NotNull(request);

        var notification = await context.Notifications
            .FirstOrDefaultAsync(n => n.RelatedEntityId == responseDto.ReferenceNumber);
        Assert.NotNull(notification);

        var outboxEmail = await context.OutboxEmails
            .FirstOrDefaultAsync(e => e.Subject.Contains(responseDto.ReferenceNumber));
        Assert.NotNull(outboxEmail);

        Assert.Equal("mohamedebrahim24556@gmail.com", outboxEmail.Recipient);
        Assert.True(outboxEmail.Status == OutboxEmailStatus.Pending || 
                    outboxEmail.Status == OutboxEmailStatus.Processing || 
                    outboxEmail.Status == OutboxEmailStatus.Sent);
    }

    [Fact]
    public async Task ContactMessageSubmission_CommitsAllThreeRecords_Atomically()
    {
        // Arrange
        var dto = new CreateContactMessageDto
        {
            FullName = "Trinity Moss",
            Email = "trinity@zion.net",
            Subject = "Network Architecture Consultation",
            Message = "Need specialized consultation on distributed network resilience.",
            Phone = "+1 555-0102"
        };

        // Act
        var response = await _client.PostAsJsonAsync("/api/contact", dto);
        response.EnsureSuccessStatusCode();

        var responseDto = await response.Content.ReadFromJsonAsync<ContactMessageResponseDto>();
        Assert.NotNull(responseDto);

        // Assert - All 3 records exist in SQL Server
        using var scope = _factory.Services.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

        var message = await context.ContactMessages
            .FirstOrDefaultAsync(m => m.Id == responseDto.Id);
        Assert.NotNull(message);

        var notification = await context.Notifications
            .FirstOrDefaultAsync(n => n.RelatedEntityId == message.Id.ToString());
        Assert.NotNull(notification);

        var outboxEmail = await context.OutboxEmails
            .OrderByDescending(e => e.CreatedAtUtc)
            .FirstOrDefaultAsync(e => e.Subject.Contains("Network Architecture Consultation"));
        Assert.NotNull(outboxEmail);

        Assert.Equal("mohamedebrahim24556@gmail.com", outboxEmail.Recipient);
        Assert.True(outboxEmail.Status == OutboxEmailStatus.Pending || 
                    outboxEmail.Status == OutboxEmailStatus.Processing || 
                    outboxEmail.Status == OutboxEmailStatus.Sent);
    }

    [Fact]
    public async Task TransactionRollback_WhenFailureOccurs_LeavesNoOrphanRecords()
    {
        // Arrange - Simulate a service attempting to save all 3, but a collision or error occurs
        using var scope = _factory.Services.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

        var testRef = "INV-REQ-20261118-FAIL";

        // Pre-insert an entity with testRef to create a duplicate reference number constraint violation
        var existing = new ProjectRequest(
            referenceNumber: testRef,
            projectType: "saas-platform",
            projectScope: "Existing",
            complexity: ProjectComplexity.Basic,
            projectDescription: "Existing request to cause collision.",
            selectedFeatures: new[] { "Test" },
            fullName: "Collision Dummy",
            email: "dummy@collision.com",
            phone: "+1 555-0100");

        context.ProjectRequests.Add(existing);
        await context.SaveChangesAsync();

        // Now attempt to add a new request with the exact same ReferenceNumber, plus notification, plus outbox email
        var duplicateRequest = new ProjectRequest(
            referenceNumber: testRef, // Collides with unique index!
            projectType: "saas-platform",
            projectScope: "Collision Test",
            complexity: ProjectComplexity.Basic,
            projectDescription: "Should trigger constraint failure and roll back.",
            selectedFeatures: new[] { "Test" },
            fullName: "Rollback User",
            email: "rollback@test.com",
            phone: "+1 555-0199");

        var doomedNotification = new Notification(
            title: "Doomed Notification",
            message: "Should not be persisted",
            notificationType: NotificationType.ProjectRequestReceived,
            relatedEntityId: "DOOMED_ID_123");

        var doomedOutboxEmail = new OutboxEmail(
            recipient: "mohamedebrahim24556@gmail.com",
            subject: "Doomed Outbox Email",
            body: "<p>Should not exist</p>");

        context.ProjectRequests.Add(duplicateRequest);
        context.Notifications.Add(doomedNotification);
        context.OutboxEmails.Add(doomedOutboxEmail);

        // Act & Assert - SaveChangesAsync throws DbUpdateException
        await Assert.ThrowsAsync<DbUpdateException>(async () =>
        {
            await context.SaveChangesAsync();
        });

        // Verify that neither the doomed notification nor outbox email were committed
        using var verifyScope = _factory.Services.CreateScope();
        var verifyContext = verifyScope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

        var notifExists = await verifyContext.Notifications.AnyAsync(n => n.RelatedEntityId == "DOOMED_ID_123");
        var emailExists = await verifyContext.OutboxEmails.AnyAsync(e => e.Subject == "Doomed Outbox Email");

        Assert.False(notifExists);
        Assert.False(emailExists);

        // Cleanup dummy
        verifyContext.ProjectRequests.Remove(existing);
        await verifyContext.SaveChangesAsync();
    }
}
