using Invox.Application.Common.Models;
using Invox.Application.Features.Admin.Notifications.Dtos;
using Invox.Application.Features.Admin.Notifications.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Invox.API.Controllers;

/// <summary>
/// Founder administrative endpoints for inspecting and managing notifications with isolated per-founder read state.
/// </summary>
[Route("api/admin/notifications")]
[Authorize(Policy = "FounderPolicy")]
public class AdminNotificationsController : ApiControllerBase
{
    private readonly IAdminNotificationService _notificationService;

    public AdminNotificationsController(IAdminNotificationService notificationService)
    {
        _notificationService = notificationService;
    }

    /// <summary>
    /// Retrieves paginated notifications with read/unread status evaluated specifically for the currently authenticated founder.
    /// </summary>
    [HttpGet]
    [ProducesResponseType(typeof(PagedResult<AdminNotificationDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> GetNotifications(
        [FromQuery] NotificationFilterDto filter,
        CancellationToken cancellationToken)
    {
        var founderId = GetCurrentFounderId();
        if (!founderId.HasValue)
        {
            return Unauthorized();
        }

        var result = await _notificationService.GetNotificationsAsync(founderId.Value, filter, cancellationToken);
        return Ok(result);
    }

    /// <summary>
    /// Marks a notification as read exclusively for the currently authenticated founder.
    /// Does not alter the read status for other founders.
    /// </summary>
    [HttpPatch("{id:guid}/read")]
    [ProducesResponseType(typeof(AdminNotificationDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> MarkAsRead(
        Guid id,
        CancellationToken cancellationToken)
    {
        var founderId = GetCurrentFounderId();
        if (!founderId.HasValue)
        {
            return Unauthorized();
        }

        var result = await _notificationService.MarkAsReadAsync(id, founderId.Value, cancellationToken);
        if (result == null)
        {
            return NotFound(new { message = $"Notification with ID '{id}' was not found." });
        }

        return Ok(result);
    }

    /// <summary>
    /// Marks a notification as unread exclusively for the currently authenticated founder.
    /// Does not alter the read status for other founders.
    /// </summary>
    [HttpPatch("{id:guid}/unread")]
    [ProducesResponseType(typeof(AdminNotificationDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> MarkAsUnread(
        Guid id,
        CancellationToken cancellationToken)
    {
        var founderId = GetCurrentFounderId();
        if (!founderId.HasValue)
        {
            return Unauthorized();
        }

        var result = await _notificationService.MarkAsUnreadAsync(id, founderId.Value, cancellationToken);
        if (result == null)
        {
            return NotFound(new { message = $"Notification with ID '{id}' was not found." });
        }

        return Ok(result);
    }

    /// <summary>
    /// Marks all notifications as read exclusively for the currently authenticated founder.
    /// Does not alter read statuses for other founders.
    /// </summary>
    [HttpPatch("read-all")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> MarkAllAsRead(CancellationToken cancellationToken)
    {
        var founderId = GetCurrentFounderId();
        if (!founderId.HasValue)
        {
            return Unauthorized();
        }

        var markedCount = await _notificationService.MarkAllAsReadAsync(founderId.Value, cancellationToken);
        return Ok(new { markedCount });
    }
}
