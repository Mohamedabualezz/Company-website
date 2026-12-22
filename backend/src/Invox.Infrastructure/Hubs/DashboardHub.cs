using System.Security.Claims;
using Invox.Application.Common.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;
using Microsoft.Extensions.Logging;

namespace Invox.Infrastructure.Hubs;

/// <summary>
/// Authenticated SignalR Hub broadcasting real-time notification events to connected founders.
/// Strictly requires authentication and the Founder role.
/// </summary>
[Authorize(Policy = "FounderPolicy")]
public class DashboardHub : Hub<IDashboardClient>
{
    public const string FoundersGroup = "Founders";
    private readonly ILogger<DashboardHub> _logger;

    public DashboardHub(ILogger<DashboardHub> logger)
    {
        _logger = logger;
    }

    public override async Task OnConnectedAsync()
    {
        await Groups.AddToGroupAsync(Context.ConnectionId, FoundersGroup);
        var email = Context.User?.FindFirst(ClaimTypes.Email)?.Value ?? "Unknown";
        _logger.LogInformation("Founder connected to DashboardHub: {Email} (Connection: {ConnectionId})", email, Context.ConnectionId);
        await base.OnConnectedAsync();
    }

    public override async Task OnDisconnectedAsync(Exception? exception)
    {
        await Groups.RemoveFromGroupAsync(Context.ConnectionId, FoundersGroup);
        _logger.LogInformation("Founder disconnected from DashboardHub (Connection: {ConnectionId})", Context.ConnectionId);
        await base.OnDisconnectedAsync(exception);
    }
}
