using System.Collections.Concurrent;
using System.Security.Claims;
using Invox.Application.Common.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;
using Microsoft.Extensions.Logging;

namespace Invox.Infrastructure.Hubs;

/// <summary>
/// Authenticated SignalR Hub broadcasting real-time notification events to connected founders.
/// Strictly requires authentication and the Founder role, and tracks active connections per user
/// so disabled/deleted accounts can be disconnected immediately.
/// </summary>
[Authorize(Policy = "FounderPolicy")]
public class DashboardHub : Hub<IDashboardClient>
{
    public const string FoundersGroup = "Founders";
    private static readonly ConcurrentDictionary<string, ConcurrentDictionary<string, byte>> UserConnections = new(StringComparer.Ordinal);
    private readonly ILogger<DashboardHub> _logger;

    public DashboardHub(ILogger<DashboardHub> logger)
    {
        _logger = logger;
    }

    public override async Task OnConnectedAsync()
    {
        await Groups.AddToGroupAsync(Context.ConnectionId, FoundersGroup);

        var userId = Context.User?.FindFirstValue(ClaimTypes.NameIdentifier);
        if (!string.IsNullOrEmpty(userId))
        {
            var conns = UserConnections.GetOrAdd(userId, _ => new ConcurrentDictionary<string, byte>(StringComparer.Ordinal));
            conns.TryAdd(Context.ConnectionId, 0);
        }

        var email = Context.User?.FindFirst(ClaimTypes.Email)?.Value ?? "Unknown";
        _logger.LogInformation("Founder connected to DashboardHub: {Email} (Connection: {ConnectionId})", email, Context.ConnectionId);
        await base.OnConnectedAsync();
    }

    public override async Task OnDisconnectedAsync(Exception? exception)
    {
        await Groups.RemoveFromGroupAsync(Context.ConnectionId, FoundersGroup);

        var userId = Context.User?.FindFirstValue(ClaimTypes.NameIdentifier);
        if (!string.IsNullOrEmpty(userId) && UserConnections.TryGetValue(userId, out var conns))
        {
            conns.TryRemove(Context.ConnectionId, out _);
            if (conns.IsEmpty)
            {
                UserConnections.TryRemove(userId, out _);
            }
        }

        _logger.LogInformation("Founder disconnected from DashboardHub (Connection: {ConnectionId})", Context.ConnectionId);
        await base.OnDisconnectedAsync(exception);
    }

    public static async Task RevokeUserConnectionsAsync(
        IHubContext<DashboardHub, IDashboardClient> hubContext,
        Guid userId,
        string reason = "session_revoked")
    {
        var key = userId.ToString();
        if (!UserConnections.TryRemove(key, out var conns) || conns.IsEmpty)
        {
            return;
        }

        var connectionIds = conns.Keys.ToList();
        await hubContext.Clients.Clients(connectionIds).ForceDisconnect(reason);
        foreach (var connId in connectionIds)
        {
            await hubContext.Groups.RemoveFromGroupAsync(connId, FoundersGroup);
        }
    }
}
