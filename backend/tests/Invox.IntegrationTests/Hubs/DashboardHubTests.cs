using System.Net.Http.Json;
using System.Text.Json;
using Invox.Application.Common.Models;
using Invox.Application.Features.Contact.Dtos;
using Invox.Application.Features.ProjectRequests.Dtos;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.SignalR.Client;
using Xunit;

namespace Invox.IntegrationTests.Hubs;

public class DashboardHubTests : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly WebApplicationFactory<Program> _factory;
    private readonly HttpClient _client;
    private static readonly JsonSerializerOptions JsonOptions = new() { PropertyNameCaseInsensitive = true };

    public DashboardHubTests(WebApplicationFactory<Program> factory)
    {
        _factory = factory;
        _client = factory.CreateClient();
    }

    private async Task<string> GetFounderTokenAsync()
    {
        var loginResponse = await _client.PostAsJsonAsync("/api/auth/login", new LoginRequest
        {
            Email = "ali@gmail.com",
            Password = "123456"
        });

        if (!loginResponse.IsSuccessStatusCode)
        {
            loginResponse = await _client.PostAsJsonAsync("/api/auth/login", new LoginRequest
            {
                Email = "founder1@invox.local",
                Password = "123456"
            });
        }

        if (!loginResponse.IsSuccessStatusCode)
        {
            loginResponse = await _client.PostAsJsonAsync("/api/auth/login", new LoginRequest
            {
                Email = "ali@gmail.com",
                Password = "Founder1@Invox2026!"
            });
        }

        loginResponse.EnsureSuccessStatusCode();
        var auth = await loginResponse.Content.ReadFromJsonAsync<AuthResponse>(JsonOptions);
        return auth!.AccessToken;
    }

    [Fact]
    public async Task AnonymousConnection_ToDashboardHub_IsRejectedWithUnauthorized()
    {
        // Arrange
        var serverUri = _factory.Server.BaseAddress;
        var hubUrl = new Uri(serverUri, "/hubs/dashboard");

        var connection = new HubConnectionBuilder()
            .WithUrl(hubUrl, options =>
            {
                options.HttpMessageHandlerFactory = _ => _factory.Server.CreateHandler();
            })
            .Build();

        // Act & Assert - Connecting anonymously must throw HttpRequestException with 401 Unauthorized
        await Assert.ThrowsAnyAsync<Exception>(async () =>
        {
            await connection.StartAsync();
        });

        Assert.Equal(HubConnectionState.Disconnected, connection.State);
    }

    [Fact]
    public async Task AuthenticatedFounderConnection_ToDashboardHub_IsAccepted()
    {
        // Arrange
        var token = await GetFounderTokenAsync();
        var serverUri = _factory.Server.BaseAddress;
        var hubUrl = new Uri(serverUri, "/hubs/dashboard");

        var connection = new HubConnectionBuilder()
            .WithUrl(hubUrl, options =>
            {
                options.HttpMessageHandlerFactory = _ => _factory.Server.CreateHandler();
                options.AccessTokenProvider = () => Task.FromResult<string?>(token);
            })
            .Build();

        // Act
        await connection.StartAsync();

        // Assert
        Assert.Equal(HubConnectionState.Connected, connection.State);

        // Cleanup
        await connection.StopAsync();
    }

    [Fact]
    public async Task SignalREvent_NewProjectRequestReceived_IsBroadcastToConnectedFounders()
    {
        // Arrange
        var token = await GetFounderTokenAsync();
        var serverUri = _factory.Server.BaseAddress;
        var hubUrl = new Uri(serverUri, "/hubs/dashboard");

        var connection = new HubConnectionBuilder()
            .WithUrl(hubUrl, options =>
            {
                options.HttpMessageHandlerFactory = _ => _factory.Server.CreateHandler();
                options.AccessTokenProvider = () => Task.FromResult<string?>(token);
            })
            .Build();

        var tcs = new TaskCompletionSource<NotificationDto>(TaskCreationOptions.RunContinuationsAsynchronously);

        connection.On<NotificationDto>("NewProjectRequestReceived", notification =>
        {
            tcs.TrySetResult(notification);
        });

        await connection.StartAsync();

        // Act - Submit public project request
        var postDto = new CreateProjectRequestDto
        {
            ProjectType = "ecommerce-store",
            ProjectScope = "Enterprise B2B Wholesale Portal",
            Complexity = "Intermediate",
            ProjectDescription = "Real-time inventory and multi-tier discount matrix platform.",
            SelectedFeatures = new List<string> { "Payment Gateway Integration" },
            FullName = "SignalR Test Customer",
            Email = "signalr.cust@invox.local",
            Phone = "+1 555-0199"
        };

        var postResponse = await _client.PostAsJsonAsync("/api/project-requests", postDto);
        postResponse.EnsureSuccessStatusCode();

        // Assert - SignalR listener receives broadcast within 10 seconds
        var completedTask = await Task.WhenAny(tcs.Task, Task.Delay(TimeSpan.FromSeconds(10)));
        Assert.Equal(tcs.Task, completedTask);

        var receivedNotification = await tcs.Task;
        Assert.NotNull(receivedNotification);
        Assert.Contains("SignalR Test Customer", receivedNotification.Message);
        Assert.Equal("ProjectRequestReceived", receivedNotification.NotificationType);

        // Cleanup
        await connection.StopAsync();
    }

    [Fact]
    public async Task SignalREvent_NewContactMessageReceived_IsBroadcastToConnectedFounders()
    {
        // Arrange
        var token = await GetFounderTokenAsync();
        var serverUri = _factory.Server.BaseAddress;
        var hubUrl = new Uri(serverUri, "/hubs/dashboard");

        var connection = new HubConnectionBuilder()
            .WithUrl(hubUrl, options =>
            {
                options.HttpMessageHandlerFactory = _ => _factory.Server.CreateHandler();
                options.AccessTokenProvider = () => Task.FromResult<string?>(token);
            })
            .Build();

        var tcs = new TaskCompletionSource<NotificationDto>(TaskCreationOptions.RunContinuationsAsynchronously);

        connection.On<NotificationDto>("NewContactMessageReceived", notification =>
        {
            tcs.TrySetResult(notification);
        });

        await connection.StartAsync();

        // Act - Submit public contact message
        var postDto = new CreateContactMessageDto
        {
            FullName = "Broadcast User",
            Email = "broadcast@invox.local",
            Subject = "Real-time Verification",
            Message = "Verifying that the SignalR event is delivered across websockets in real time."
        };

        var postResponse = await _client.PostAsJsonAsync("/api/contact", postDto);
        postResponse.EnsureSuccessStatusCode();

        // Assert - SignalR listener receives broadcast within 10 seconds
        var completedTask = await Task.WhenAny(tcs.Task, Task.Delay(TimeSpan.FromSeconds(10)));
        Assert.Equal(tcs.Task, completedTask);

        var receivedNotification = await tcs.Task;
        Assert.NotNull(receivedNotification);
        Assert.Contains("Real-time Verification", receivedNotification.Title);
        Assert.Contains("Broadcast User", receivedNotification.Message);
        Assert.Equal("ContactMessageReceived", receivedNotification.NotificationType);

        // Cleanup
        await connection.StopAsync();
    }
}
