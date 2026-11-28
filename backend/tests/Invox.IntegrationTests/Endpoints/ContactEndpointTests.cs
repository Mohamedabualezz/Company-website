using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Invox.Application.Features.Contact.Dtos;
using Invox.Domain.Enums;
using Invox.Infrastructure.Persistence;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace Invox.IntegrationTests.Endpoints;

public class ContactEndpointTests : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly WebApplicationFactory<Program> _factory;
    private readonly HttpClient _client;
    private static readonly JsonSerializerOptions JsonOptions = new() { PropertyNameCaseInsensitive = true };

    public ContactEndpointTests(WebApplicationFactory<Program> factory)
    {
        _factory = factory;
        _client = factory.CreateClient();
    }

    private static CreateContactMessageDto CreateSampleDto() => new()
    {
        FullName = "Eleanor Shellstrop",
        Email = "eleanor@goodplace.org",
        Phone = "+1 555-0133",
        Subject = "Cloud Architecture Consulting",
        Message = "We need an assessment of our current cloud workloads and automated deployment pipelines."
    };

    [Fact]
    public async Task PostContact_WithValidData_Returns201Created_AndPersistsToSqlServerWithNotification()
    {
        // Arrange
        var dto = CreateSampleDto();

        // Act
        var response = await _client.PostAsJsonAsync("/api/contact", dto);

        // Assert HTTP response
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);

        var responseDto = await response.Content.ReadFromJsonAsync<ContactMessageResponseDto>(JsonOptions);
        Assert.NotNull(responseDto);
        Assert.NotEqual(Guid.Empty, responseDto.Id);
        Assert.Equal("Unread", responseDto.Status);
        Assert.True(responseDto.CreatedAtUtc <= DateTime.UtcNow);

        // Assert database persistence
        using var scope = _factory.Services.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

        var savedMessage = await context.ContactMessages.FirstOrDefaultAsync(m => m.Id == responseDto.Id);
        Assert.NotNull(savedMessage);
        Assert.Equal(dto.FullName, savedMessage.FullName);
        Assert.Equal(dto.Email.ToLowerInvariant(), savedMessage.Email);
        Assert.Equal(dto.Phone, savedMessage.Phone);
        Assert.Equal(dto.Subject, savedMessage.Subject);
        Assert.Equal(dto.Message, savedMessage.Message);
        Assert.Equal(ContactMessageStatus.Unread, savedMessage.Status);

        // Assert atomic notification creation
        var notification = await context.Notifications
            .FirstOrDefaultAsync(n => n.RelatedEntityId == savedMessage.Id.ToString());

        Assert.NotNull(notification);
        Assert.Equal(NotificationType.ContactMessageReceived, notification.NotificationType);
        Assert.Contains(dto.Subject, notification.Title);
        Assert.Contains(dto.FullName, notification.Message);

        // Assert unread for all founders by default
        var readCount = await context.NotificationReads
            .CountAsync(nr => nr.NotificationId == notification.Id);
        Assert.Equal(0, readCount);
    }

    [Fact]
    public async Task PostContact_WithoutOptionalPhone_PersistsNullPhoneSuccessfully()
    {
        // Arrange
        var dto = CreateSampleDto();
        dto.Phone = null;

        // Act
        var response = await _client.PostAsJsonAsync("/api/contact", dto);

        // Assert
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);

        var responseDto = await response.Content.ReadFromJsonAsync<ContactMessageResponseDto>(JsonOptions);
        Assert.NotNull(responseDto);

        using var scope = _factory.Services.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

        var savedMessage = await context.ContactMessages.FirstOrDefaultAsync(m => m.Id == responseDto.Id);
        Assert.NotNull(savedMessage);
        Assert.Null(savedMessage.Phone);
    }

    [Fact]
    public async Task PostContact_WithInvalidEmail_Returns400BadRequest()
    {
        // Arrange
        var dto = CreateSampleDto();
        dto.Email = "not-a-valid-email";

        // Act
        var response = await _client.PostAsJsonAsync("/api/contact", dto);

        // Assert
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task PostContact_WithInvalidPhone_Returns400BadRequest()
    {
        // Arrange
        var dto = CreateSampleDto();
        dto.Phone = "letters-not-allowed";

        // Act
        var response = await _client.PostAsJsonAsync("/api/contact", dto);

        // Assert
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task PostContact_WithMissingRequiredFields_Returns400BadRequest()
    {
        // Arrange
        var invalidDto = new CreateContactMessageDto
        {
            FullName = "",
            Email = "",
            Subject = "",
            Message = "Short"
        };

        // Act
        var response = await _client.PostAsJsonAsync("/api/contact", invalidDto);

        // Assert
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }
}
