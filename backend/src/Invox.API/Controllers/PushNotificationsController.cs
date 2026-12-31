using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using Invox.Application.Common.Interfaces;
using Invox.Application.Common.Models;
using Invox.Infrastructure.Identity;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace Invox.API.Controllers;

/// <summary>
/// Manages browser Web Push (VAPID) subscriptions for both authenticated Founders and Clients.
/// </summary>
[Route("api/push")]
public class PushNotificationsController : ApiControllerBase
{
    private readonly IWebPushService _webPushService;
    private readonly UserManager<ApplicationUser> _userManager;

    public PushNotificationsController(
        IWebPushService webPushService,
        UserManager<ApplicationUser> userManager)
    {
        _webPushService = webPushService;
        _userManager = userManager;
    }

    /// <summary>
    /// Returns the public VAPID key required by browsers to register a Web Push subscription.
    /// </summary>
    [HttpGet("public-key")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(PushPublicKeyResponseDto), StatusCodes.Status200OK)]
    public IActionResult GetPublicKey()
    {
        return Ok(new PushPublicKeyResponseDto
        {
            Enabled = _webPushService.IsConfigured,
            PublicKey = _webPushService.PublicKey
        });
    }

    /// <summary>
    /// Returns Web Push subscription status for the currently authenticated founder or client.
    /// </summary>
    [HttpGet("status")]
    [Authorize]
    [ProducesResponseType(typeof(PushStatusResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> GetStatus(
        [FromQuery] string? endpoint,
        CancellationToken cancellationToken)
    {
        var user = await ResolveAuthenticatedUserAsync();
        if (user == null)
        {
            return Unauthorized();
        }

        var status = await _webPushService.GetStatusAsync(user.Id, endpoint, cancellationToken);
        return Ok(status);
    }

    /// <summary>
    /// Saves or refreshes a browser Web Push subscription bound to the authenticated user.
    /// </summary>
    [HttpPost("subscribe")]
    [Authorize]
    [EnableRateLimiting("auth-login")]
    [ProducesResponseType(typeof(PushStatusResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> Subscribe(
        [FromBody] PushSubscriptionRequestDto dto,
        CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        if (!_webPushService.IsConfigured)
        {
            return BadRequest(new { message = "Web Push notifications are not configured on the server yet." });
        }

        var user = await ResolveAuthenticatedUserAsync();
        if (user == null)
        {
            return Unauthorized();
        }

        var audienceRole = await ResolveAudienceRoleAsync(user);
        if (audienceRole == null)
        {
            return Forbid();
        }

        Guid? clientId = audienceRole == "Client" ? user.ClientId : null;
        if (audienceRole == "Client" && !clientId.HasValue)
        {
            return BadRequest(new { message = "Client profile is not linked to this account." });
        }

        try
        {
            await _webPushService.SaveSubscriptionAsync(
                userId: user.Id,
                clientId: clientId,
                audienceRole: audienceRole,
                dto: dto,
                userAgent: Request.Headers.UserAgent.ToString(),
                cancellationToken: cancellationToken);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message });
        }

        var status = await _webPushService.GetStatusAsync(user.Id, dto.Endpoint, cancellationToken);
        return Ok(status);
    }

    /// <summary>
    /// Removes a browser Web Push subscription belonging to the authenticated user.
    /// </summary>
    [HttpPost("unsubscribe")]
    [Authorize]
    [ProducesResponseType(typeof(PushStatusResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> Unsubscribe(
        [FromBody] PushUnsubscribeRequestDto dto,
        CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        var user = await ResolveAuthenticatedUserAsync();
        if (user == null)
        {
            return Unauthorized();
        }

        await _webPushService.RemoveSubscriptionAsync(user.Id, dto.Endpoint, cancellationToken);
        var status = await _webPushService.GetStatusAsync(user.Id, dto.Endpoint, cancellationToken);
        return Ok(status);
    }

    /// <summary>
    /// Sends a test Web Push notification to all devices subscribed by the currently authenticated user.
    /// </summary>
    [HttpPost("test")]
    [Authorize]
    [EnableRateLimiting("auth-login")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> SendTest(CancellationToken cancellationToken)
    {
        if (!_webPushService.IsConfigured)
        {
            return BadRequest(new { message = "Web Push notifications are not configured on the server yet." });
        }

        var user = await ResolveAuthenticatedUserAsync();
        if (user == null)
        {
            return Unauthorized();
        }

        var audienceRole = await ResolveAudienceRoleAsync(user);
        var targetUrl = audienceRole == "Founder" ? "/admin/notifications" : "/portal?tab=settings";

        var delivered = await _webPushService.SendToUserAsync(
            user.Id,
            new WebPushPayload
            {
                Title = "INVOX Notifications Active",
                Body = "Web Push notifications are working on this device.",
                Url = targetUrl,
                Tag = "invox-push-test",
                Type = "test",
                CreatedAtUtc = DateTime.UtcNow
            },
            cancellationToken);

        return Ok(new { delivered });
    }

    private async Task<ApplicationUser?> ResolveAuthenticatedUserAsync()
    {
        var userIdStr = User.FindFirstValue(ClaimTypes.NameIdentifier)
            ?? User.FindFirstValue(JwtRegisteredClaimNames.Sub);

        if (string.IsNullOrEmpty(userIdStr) || !Guid.TryParse(userIdStr, out var userId))
        {
            return null;
        }

        var user = await _userManager.FindByIdAsync(userId.ToString());
        return user is { IsActive: true } ? user : null;
    }

    private async Task<string?> ResolveAudienceRoleAsync(ApplicationUser user)
    {
        if (await _userManager.IsInRoleAsync(user, "Founder"))
        {
            return "Founder";
        }

        if (await _userManager.IsInRoleAsync(user, ClientAuthController.ClientRoleName))
        {
            return "Client";
        }

        return null;
    }
}
