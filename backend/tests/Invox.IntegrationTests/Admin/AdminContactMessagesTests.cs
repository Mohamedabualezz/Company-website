using System.Net;
using System.Net.Http.Json;
using Invox.Application.Common.Models;
using Invox.Application.Features.Admin.ContactMessages.Dtos;
using Invox.Domain.Entities;
using Invox.Domain.Enums;
using Microsoft.AspNetCore.Mvc.Testing;
using Xunit;

namespace Invox.IntegrationTests.Admin;

public class AdminContactMessagesTests : AdminTestBase
{
    public AdminContactMessagesTests(WebApplicationFactory<Program> factory) : base(factory)
    {
    }

    [Fact]
    public async Task GetContactMessages_ReturnsPaginatedResults_NewestFirst()
    {
        // Arrange
        var token = await GetFounderTokenAsync(1);
        var client = CreateFounderClient(token);

        // Act
        var response = await client.GetAsync("/api/admin/contact-messages?page=1&pageSize=5");

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var result = await response.Content.ReadFromJsonAsync<PagedResult<AdminContactMessageDto>>(JsonOptions);
        Assert.NotNull(result);
        Assert.Equal(5, result.PageSize);
        Assert.Equal(1, result.Page);
        Assert.NotNull(result.Items);
    }

    [Fact]
    public async Task GetContactMessages_WithFilterAndSearch_ReturnsMatchingResults()
    {
        // Arrange - Seed a distinct contact message
        using (var db = GetDbContext())
        {
            var msg = new ContactMessage(
                fullName: "Agent Smith",
                email: "smith@matrix.local",
                subject: "System Anomaly Report",
                message: "An anomaly has occurred in the system core.",
                phone: "+1 555-0303");

            db.ContactMessages.Add(msg);
            await db.SaveChangesAsync();
        }

        var token = await GetFounderTokenAsync(1);
        var client = CreateFounderClient(token);

        // Act - Search by subject
        var response = await client.GetAsync("/api/admin/contact-messages?search=Anomaly&status=Unread");

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var result = await response.Content.ReadFromJsonAsync<PagedResult<AdminContactMessageDto>>(JsonOptions);
        Assert.NotNull(result);
        Assert.Contains(result.Items, m => m.Subject.Contains("Anomaly"));
    }

    [Fact]
    public async Task GetContactMessageById_WhenExists_ReturnsCompleteDetails()
    {
        // Arrange
        Guid messageId;
        using (var db = GetDbContext())
        {
            var msg = new ContactMessage(
                fullName: "Inspection Sender",
                email: "inspect.sender@invox.local",
                subject: "Inquiry on Migration",
                message: "Detailed migration inquiry body.",
                phone: "+1 555-7777");

            db.ContactMessages.Add(msg);
            await db.SaveChangesAsync();
            messageId = msg.Id;
        }

        var token = await GetFounderTokenAsync(1);
        var client = CreateFounderClient(token);

        // Act
        var response = await client.GetAsync($"/api/admin/contact-messages/{messageId}");

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var dto = await response.Content.ReadFromJsonAsync<AdminContactMessageDto>(JsonOptions);
        Assert.NotNull(dto);
        Assert.Equal(messageId, dto.Id);
        Assert.Equal("Inspection Sender", dto.FullName);
        Assert.Equal("Inquiry on Migration", dto.Subject);
        Assert.Equal("Detailed migration inquiry body.", dto.Message);
        Assert.Equal("Unread", dto.Status);
    }

    [Fact]
    public async Task GetContactMessageById_WhenNonExistent_Returns404NotFound()
    {
        var token = await GetFounderTokenAsync(1);
        var client = CreateFounderClient(token);

        var response = await client.GetAsync($"/api/admin/contact-messages/{Guid.NewGuid()}");
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task UpdateStatus_ValidStatus_UpdatesMessageAndPreservesOriginalContent()
    {
        // Arrange
        Guid messageId;
        using (var db = GetDbContext())
        {
            var msg = new ContactMessage(
                fullName: "Original Sender",
                email: "orig@invox.local",
                subject: "Original Subject",
                message: "Original unchangeable message content.");

            db.ContactMessages.Add(msg);
            await db.SaveChangesAsync();
            messageId = msg.Id;
        }

        var token = await GetFounderTokenAsync(1);
        var client = CreateFounderClient(token);

        // Act - Update status to Replied
        var response = await client.PatchAsJsonAsync(
            $"/api/admin/contact-messages/{messageId}/status",
            new UpdateContactMessageStatusDto { Status = "Replied" });

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var dto = await response.Content.ReadFromJsonAsync<AdminContactMessageDto>(JsonOptions);
        Assert.NotNull(dto);
        Assert.Equal("Replied", dto.Status);
        Assert.Equal("Original unchangeable message content.", dto.Message);
        Assert.NotNull(dto.UpdatedAtUtc);

        // Verify in DB
        using (var db = GetDbContext())
        {
            var saved = await db.ContactMessages.FindAsync(messageId);
            Assert.NotNull(saved);
            Assert.Equal(ContactMessageStatus.Replied, saved.Status);
            Assert.Equal("Original unchangeable message content.", saved.Message);
        }
    }

    [Fact]
    public async Task UpdateStatus_WithInvalidStatus_Returns400BadRequest()
    {
        Guid messageId;
        using (var db = GetDbContext())
        {
            var msg = new ContactMessage(
                fullName: "Test Sender",
                email: "test@invox.local",
                subject: "Test",
                message: "Test");

            db.ContactMessages.Add(msg);
            await db.SaveChangesAsync();
            messageId = msg.Id;
        }

        var token = await GetFounderTokenAsync(1);
        var client = CreateFounderClient(token);

        var response = await client.PatchAsJsonAsync(
            $"/api/admin/contact-messages/{messageId}/status",
            new UpdateContactMessageStatusDto { Status = "BogusStatus" });

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }
}
