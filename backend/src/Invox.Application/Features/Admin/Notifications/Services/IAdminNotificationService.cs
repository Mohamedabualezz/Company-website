using Invox.Application.Common.Models;
using Invox.Application.Features.Admin.Notifications.Dtos;

namespace Invox.Application.Features.Admin.Notifications.Services;

public interface IAdminNotificationService
{
    Task<PagedResult<AdminNotificationDto>> GetNotificationsAsync(
        Guid founderUserId,
        NotificationFilterDto filter,
        CancellationToken cancellationToken = default);

    Task<AdminNotificationDto?> MarkAsReadAsync(
        Guid id,
        Guid founderUserId,
        CancellationToken cancellationToken = default);

    Task<AdminNotificationDto?> MarkAsUnreadAsync(
        Guid id,
        Guid founderUserId,
        CancellationToken cancellationToken = default);

    Task<int> MarkAllAsReadAsync(
        Guid founderUserId,
        CancellationToken cancellationToken = default);
}
