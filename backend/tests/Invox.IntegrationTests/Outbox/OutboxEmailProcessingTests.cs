using System.Net.Http.Json;
using Invox.Application.Common.Interfaces;
using Invox.Application.Common.Models;
using Invox.Application.Features.Contact.Dtos;
using Invox.Application.Features.ProjectRequests.Dtos;
using Invox.Domain.Entities;
using Invox.Domain.Enums;
using Invox.Infrastructure.BackgroundJobs;
using Invox.Infrastructure.Persistence;
using Invox.IntegrationTests.Mocks;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;
using Xunit;

namespace Invox.IntegrationTests.Outbox;

public class OutboxEmailProcessingTests : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly WebApplicationFactory<Program> _factory;
    private readonly HttpClient _client;

    public OutboxEmailProcessingTests(WebApplicationFactory<Program> factory)
    {
        _factory = factory;
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task ProjectRequest_QueuesOutboxEmail_AddressedToConfiguredCompanyEmail()
    {
        // Arrange
        var dto = new CreateProjectRequestDto
        {
            ProjectType = "custom-software",
            ProjectScope = "High-Frequency Trading Engine",
            Complexity = "Advanced",
            ProjectDescription = "Custom proprietary distributed algorithm engine with low-latency requirements.",
            SelectedFeatures = new List<string> { "Real-time WebSocket / Chat" },
            FullName = "Gordon Gekko",
            CompanyName = "Wall Street Partners",
            Email = "gordon@gekko.local",
            Phone = "+1 555-0199"
        };

        // Act
        var response = await _client.PostAsJsonAsync("/api/project-requests", dto);
        response.EnsureSuccessStatusCode();

        var responseDto = await response.Content.ReadFromJsonAsync<ProjectRequestResponseDto>();
        Assert.NotNull(responseDto);

        // Assert - OutboxEmail queued in SQL Server
        using var scope = _factory.Services.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

        var outboxEmail = await context.OutboxEmails
            .OrderByDescending(e => e.CreatedAtUtc)
            .FirstOrDefaultAsync(e => e.Subject.Contains(responseDto.ReferenceNumber));

        Assert.NotNull(outboxEmail);
        Assert.Equal("mohamedebrahim24556@gmail.com", outboxEmail.Recipient);
        Assert.Contains(responseDto.ReferenceNumber, outboxEmail.Subject);
        Assert.Contains("Gordon Gekko", outboxEmail.Subject);
        Assert.Equal(OutboxEmailStatus.Pending, outboxEmail.Status);
        Assert.Equal(0, outboxEmail.RetryCount);
        Assert.Contains("High-Frequency Trading Engine", outboxEmail.Body);
    }

    [Fact]
    public async Task ContactMessage_QueuesOutboxEmail_AddressedToConfiguredCompanyEmail()
    {
        // Arrange
        var dto = new CreateContactMessageDto
        {
            FullName = "Diana Prince",
            Email = "diana@themyscira.gov",
            Subject = "Government Modernization RFP",
            Message = "Seeking proposals for modernization of legacy governmental records system.",
            Phone = "+1 555-0177"
        };

        // Act
        var response = await _client.PostAsJsonAsync("/api/contact", dto);
        response.EnsureSuccessStatusCode();

        var responseDto = await response.Content.ReadFromJsonAsync<ContactMessageResponseDto>();
        Assert.NotNull(responseDto);

        // Assert - OutboxEmail queued in SQL Server
        using var scope = _factory.Services.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

        var outboxEmail = await context.OutboxEmails
            .OrderByDescending(e => e.CreatedAtUtc)
            .FirstOrDefaultAsync(e => e.Subject.Contains("Government Modernization RFP"));

        Assert.NotNull(outboxEmail);
        Assert.Equal("mohamedebrahim24556@gmail.com", outboxEmail.Recipient);
        Assert.Contains("Diana Prince", outboxEmail.Subject);
        Assert.Equal(OutboxEmailStatus.Pending, outboxEmail.Status);
        Assert.Contains("modernization of legacy governmental records", outboxEmail.Body);
    }

    [Fact]
    public async Task ProcessPendingEmails_WhenEmailSenderSucceeds_MarksEmailAsSent()
    {
        // Arrange - Clean table & insert a dedicated pending outbox email
        using var scope = _factory.Services.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        await context.OutboxEmails.ExecuteDeleteAsync();

        var testEmail = new OutboxEmail(
            recipient: "mohamedebrahim24556@gmail.com",
            subject: "Integration Test Delivery Success " + Guid.NewGuid(),
            body: "<p>Success Test</p>");

        context.OutboxEmails.Add(testEmail);
        await context.SaveChangesAsync();

        // Create worker with TestEmailSender configured to succeed
        var fakeSender = new TestEmailSender { ShouldFail = false };
        var options = Options.Create(new EmailOptions
        {
            CompanyEmail = "mohamedebrahim24556@gmail.com",
            BatchSize = 10,
            PollingIntervalSeconds = 1,
            MaxRetryAttempts = 5
        });

        var customFactory = _factory.WithWebHostBuilder(builder =>
        {
            builder.ConfigureServices(services =>
            {
                // Remove automatic background service so tests execute worker cycles deterministically
                var hostedService = services.FirstOrDefault(d => d.ImplementationType == typeof(OutboxEmailBackgroundWorker));
                if (hostedService != null)
                {
                    services.Remove(hostedService);
                }

                services.AddScoped<IEmailSender>(_ => fakeSender);
            });
        });

        var worker = new OutboxEmailBackgroundWorker(
            customFactory.Services.GetRequiredService<IServiceScopeFactory>(),
            options,
            NullLogger<OutboxEmailBackgroundWorker>.Instance);

        // Act - Run a single processing pass
        await worker.ProcessPendingEmailsAsync();

        // Assert - Database record updated to Sent
        using var verifyScope = customFactory.Services.CreateScope();
        var verifyContext = verifyScope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

        var updated = await verifyContext.OutboxEmails.FirstAsync(e => e.Id == testEmail.Id);
        Assert.Equal(OutboxEmailStatus.Sent, updated.Status);
        Assert.NotNull(updated.SentAtUtc);
        Assert.Null(updated.ErrorMessage);
        Assert.Contains(fakeSender.SentEmails, m => m.Recipient == "mohamedebrahim24556@gmail.com" && m.Subject == testEmail.Subject);
    }

    [Fact]
    public async Task ProcessPendingEmails_WhenEmailSenderFails_SchedulesRetryWithExponentialBackoff()
    {
        // Arrange - Clean table & insert a dedicated pending outbox email
        using var scope = _factory.Services.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        await context.OutboxEmails.ExecuteDeleteAsync();

        var testEmail = new OutboxEmail(
            recipient: "mohamedebrahim24556@gmail.com",
            subject: "Integration Test Retry Scheduling " + Guid.NewGuid(),
            body: "<p>Failure Test</p>");

        context.OutboxEmails.Add(testEmail);
        await context.SaveChangesAsync();

        // Configure fake sender to throw error
        var failingSender = new TestEmailSender
        {
            ShouldFail = true,
            FailureMessage = "550 Relay Access Denied (Simulated)"
        };

        var options = Options.Create(new EmailOptions
        {
            CompanyEmail = "mohamedebrahim24556@gmail.com",
            BatchSize = 10,
            PollingIntervalSeconds = 1,
            MaxRetryAttempts = 5,
            BaseRetryDelaySeconds = 20
        });

        var customFactory = _factory.WithWebHostBuilder(builder =>
        {
            builder.ConfigureServices(services =>
            {
                var hostedService = services.FirstOrDefault(d => d.ImplementationType == typeof(OutboxEmailBackgroundWorker));
                if (hostedService != null)
                {
                    services.Remove(hostedService);
                }

                services.AddScoped<IEmailSender>(_ => failingSender);
            });
        });

        var worker = new OutboxEmailBackgroundWorker(
            customFactory.Services.GetRequiredService<IServiceScopeFactory>(),
            options,
            NullLogger<OutboxEmailBackgroundWorker>.Instance);

        // Act
        await worker.ProcessPendingEmailsAsync();

        // Assert - Status remains Pending for next retry, RetryCount incremented, NextRetryAtUtc scheduled
        using var verifyScope = customFactory.Services.CreateScope();
        var verifyContext = verifyScope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

        var updated = await verifyContext.OutboxEmails.FirstAsync(e => e.Id == testEmail.Id);
        Assert.Equal(OutboxEmailStatus.Pending, updated.Status);
        Assert.Equal(1, updated.RetryCount);
        Assert.NotNull(updated.NextRetryAtUtc);
        Assert.True(updated.NextRetryAtUtc > DateTime.UtcNow);
        Assert.Contains("Relay Access Denied", updated.ErrorMessage);
    }

    [Fact]
    public async Task ProcessPendingEmails_WhenMaxRetriesExhausted_MarksEmailAsPermanentlyFailed()
    {
        // Arrange - Clean table & insert email that has already failed 4 times (where max is 5)
        using var scope = _factory.Services.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        await context.OutboxEmails.ExecuteDeleteAsync();

        var testEmail = new OutboxEmail(
            recipient: "mohamedebrahim24556@gmail.com",
            subject: "Integration Test Max Retries " + Guid.NewGuid(),
            body: "<p>Max Retries Test</p>");

        // Advance retry count to 4
        testEmail.ScheduleRetry("Attempt 1", DateTime.UtcNow.AddMinutes(-5));
        testEmail.ScheduleRetry("Attempt 2", DateTime.UtcNow.AddMinutes(-4));
        testEmail.ScheduleRetry("Attempt 3", DateTime.UtcNow.AddMinutes(-3));
        testEmail.ScheduleRetry("Attempt 4", DateTime.UtcNow.AddMinutes(-1));

        context.OutboxEmails.Add(testEmail);
        await context.SaveChangesAsync();

        var failingSender = new TestEmailSender { ShouldFail = true };
        var options = Options.Create(new EmailOptions
        {
            CompanyEmail = "mohamedebrahim24556@gmail.com",
            MaxRetryAttempts = 5
        });

        var customFactory = _factory.WithWebHostBuilder(builder =>
        {
            builder.ConfigureServices(services =>
            {
                var hostedService = services.FirstOrDefault(d => d.ImplementationType == typeof(OutboxEmailBackgroundWorker));
                if (hostedService != null)
                {
                    services.Remove(hostedService);
                }

                services.AddScoped<IEmailSender>(_ => failingSender);
            });
        });

        var worker = new OutboxEmailBackgroundWorker(
            customFactory.Services.GetRequiredService<IServiceScopeFactory>(),
            options,
            NullLogger<OutboxEmailBackgroundWorker>.Instance);

        // Act - 5th attempt fails -> should transition to Failed
        await worker.ProcessPendingEmailsAsync();

        // Assert
        using var verifyScope = customFactory.Services.CreateScope();
        var verifyContext = verifyScope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

        var updated = await verifyContext.OutboxEmails.FirstAsync(e => e.Id == testEmail.Id);
        Assert.Equal(OutboxEmailStatus.Failed, updated.Status);
        Assert.Equal(5, updated.RetryCount);
        Assert.Null(updated.NextRetryAtUtc);
    }

    [Fact]
    public async Task ConcurrentWorkerProtection_AllowsOnlySingleClaim_PerPendingEmail()
    {
        // Arrange
        using var scope = _factory.Services.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

        var testEmail = new OutboxEmail(
            recipient: "mohamedebrahim24556@gmail.com",
            subject: "Concurrency Lock Test " + Guid.NewGuid(),
            body: "<p>Concurrency</p>");

        context.OutboxEmails.Add(testEmail);
        await context.SaveChangesAsync();

        // Act - Simulate 2 concurrent workers attempting to claim the exact same pending email simultaneously
        var now = DateTime.UtcNow;

        var claimTask1 = context.OutboxEmails
            .Where(e => e.Id == testEmail.Id && e.Status == OutboxEmailStatus.Pending)
            .ExecuteUpdateAsync(s => s
                .SetProperty(e => e.Status, OutboxEmailStatus.Processing)
                .SetProperty(e => e.UpdatedAtUtc, now));

        // Use a second separate context instance to simulate a second worker process
        using var secondScope = _factory.Services.CreateScope();
        var secondContext = secondScope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

        var claimTask2 = secondContext.OutboxEmails
            .Where(e => e.Id == testEmail.Id && e.Status == OutboxEmailStatus.Pending)
            .ExecuteUpdateAsync(s => s
                .SetProperty(e => e.Status, OutboxEmailStatus.Processing)
                .SetProperty(e => e.UpdatedAtUtc, now));

        var results = await Task.WhenAll(claimTask1, claimTask2);

        // Assert - Exactly ONE claim succeeded (count = 1) and ONE failed (count = 0)
        var totalClaimed = results.Sum();
        Assert.Equal(1, totalClaimed);
        Assert.Contains(1, results);
        Assert.Contains(0, results);
    }

    [Fact]
    public async Task StaleClaimRecovery_ResetsAbandonedProcessingToPending()
    {
        // Arrange - Clean table & insert email left in Processing state for 10 minutes (e.g. crashed process)
        using var scope = _factory.Services.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        await context.OutboxEmails.ExecuteDeleteAsync();

        var staleEmail = new OutboxEmail(
            recipient: "mohamedebrahim24556@gmail.com",
            subject: "Stale Claim Test " + Guid.NewGuid(),
            body: "<p>Stale</p>");

        staleEmail.MarkAsProcessing();

        context.OutboxEmails.Add(staleEmail);
        await context.SaveChangesAsync();

        // Artificially update UpdatedAtUtc to 10 minutes ago
        var tenMinutesAgo = DateTime.UtcNow.AddMinutes(-10);
        await context.OutboxEmails
            .Where(e => e.Id == staleEmail.Id)
            .ExecuteUpdateAsync(s => s.SetProperty(e => e.UpdatedAtUtc, tenMinutesAgo));

        var fakeSender = new TestEmailSender { ShouldFail = false };
        var customFactory = _factory.WithWebHostBuilder(builder =>
        {
            builder.ConfigureServices(services =>
            {
                // Remove automatic background service so tests execute worker cycles deterministically
                var hostedService = services.FirstOrDefault(d => d.ImplementationType == typeof(OutboxEmailBackgroundWorker));
                if (hostedService != null)
                {
                    services.Remove(hostedService);
                }

                services.AddScoped<IEmailSender>(_ => fakeSender);
            });
        });

        var options = Options.Create(new EmailOptions
        {
            CompanyEmail = "mohamedebrahim24556@gmail.com",
            BatchSize = 10
        });

        var worker = new OutboxEmailBackgroundWorker(
            customFactory.Services.GetRequiredService<IServiceScopeFactory>(),
            options,
            NullLogger<OutboxEmailBackgroundWorker>.Instance);

        // Act - Running worker cycle should recover stale claim and process it
        await worker.ProcessPendingEmailsAsync();

        // Assert - Status is Sent
        using var verifyScope = customFactory.Services.CreateScope();
        var verifyContext = verifyScope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

        var updated = await verifyContext.OutboxEmails.FirstAsync(e => e.Id == staleEmail.Id);
        Assert.Equal(OutboxEmailStatus.Sent, updated.Status);
    }

    [Fact]
    public async Task OutboxWorker_WithPickupDirectory_WritesEmlFileAndMarksStatusSent()
    {
        var tempPickup = Path.Combine(Path.GetTempPath(), "InvoxPickupWorker_" + Guid.NewGuid().ToString("N"));
        try
        {
            var options = Options.Create(new EmailOptions
            {
                CompanyEmail = "mohamedebrahim24556@gmail.com",
                BatchSize = 10,
                PickupDirectory = tempPickup,
                FromAddress = "noreply@invox.local",
                FromName = "INVOX Software Company"
            });

            var emailSender = new Invox.Infrastructure.Services.SmtpEmailSender(options, NullLogger<Invox.Infrastructure.Services.SmtpEmailSender>.Instance);

            var customFactory = _factory.WithWebHostBuilder(builder =>
            {
                builder.ConfigureServices(services =>
                {
                    var hostedService = services.FirstOrDefault(d => d.ImplementationType == typeof(OutboxEmailBackgroundWorker));
                    if (hostedService != null)
                    {
                        services.Remove(hostedService);
                    }
                    services.AddScoped<IEmailSender>(_ => emailSender);
                });
            });

            using var scope = customFactory.Services.CreateScope();
            var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

            var pendingEmail = new OutboxEmail(
                recipient: "mohamedebrahim24556@gmail.com",
                subject: "[INVOX Inquiry] E2E Pickup Verification",
                body: "<h1>Verification Body</h1>");

            context.OutboxEmails.Add(pendingEmail);
            await context.SaveChangesAsync();

            var worker = new OutboxEmailBackgroundWorker(
                customFactory.Services.GetRequiredService<IServiceScopeFactory>(),
                options,
                NullLogger<OutboxEmailBackgroundWorker>.Instance);

            // Act
            await worker.ProcessPendingEmailsAsync();

            // Assert
            using var verifyScope = customFactory.Services.CreateScope();
            var verifyContext = verifyScope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

            var processed = await verifyContext.OutboxEmails.FirstAsync(e => e.Id == pendingEmail.Id);
            Assert.Equal(OutboxEmailStatus.Sent, processed.Status);
            Assert.NotNull(processed.SentAtUtc);

            var files = Directory.GetFiles(tempPickup, "*.eml");
            Assert.NotEmpty(files);
            Assert.Contains(files, f => File.ReadAllText(f).Contains("E2E Pickup Verification"));
        }
        finally
        {
            if (Directory.Exists(tempPickup))
            {
                Directory.Delete(tempPickup, true);
            }
        }
    }
}
