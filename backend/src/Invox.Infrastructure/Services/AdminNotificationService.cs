using Invox.Application.Common.Interfaces;
using Invox.Application.Common.Models;
using Invox.Application.Features.Admin.Notifications.Dtos;
using Invox.Application.Features.Admin.Notifications.Services;
using Invox.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Invox.Infrastructure.Services;

public class AdminNotificationService : IAdminNotificationService
{
    private readonly IApplicationDbContext _context;
    private readonly ILogger<AdminNotificationService> _logger;

    public AdminNotificationService(
        IApplicationDbContext context,
        ILogger<AdminNotificationService> logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task<PagedResult<AdminNotificationDto>> GetNotificationsAsync(
        Guid founderUserId,
        NotificationFilterDto filter,
        CancellationToken cancellationToken = default)
    {
        // Join notifications with the specific founder's NotificationRead record (left join)
        var query = from n in _context.Notifications.AsNoTracking()
                    join nr in _context.NotificationReads.AsNoTracking().Where(r => r.FounderUserId == founderUserId)
                        on n.Id equals nr.NotificationId into reads
                    from readRecord in reads.DefaultIfEmpty()
                    select new
                    {
                        Notification = n,
                        IsRead = readRecord != null && readRecord.IsRead,
                        ReadAtUtc = readRecord != null ? readRecord.ReadAtUtc : null
                    };

        // Filter unread only if requested
        if (filter.UnreadOnly.HasValue && filter.UnreadOnly.Value)
        {
            query = query.Where(x => !x.IsRead);
        }

        var totalCount = await query.CountAsync(cancellationToken);

        var items = await query
            .OrderByDescending(x => x.Notification.CreatedAtUtc)
            .ThenByDescending(x => x.Notification.Id)
            .Skip((filter.Page - 1) * filter.PageSize)
            .Take(filter.PageSize)
            .Select(x => new AdminNotificationDto
            {
                Id = x.Notification.Id,
                Title = x.Notification.Title,
                Message = x.Notification.Message,
                NotificationType = x.Notification.NotificationType.ToString(),
                RelatedEntityId = x.Notification.RelatedEntityId,
                CreatedAtUtc = x.Notification.CreatedAtUtc,
                IsRead = x.IsRead,
                ReadAtUtc = x.ReadAtUtc
            })
            .ToListAsync(cancellationToken);

        return new PagedResult<AdminNotificationDto>(items, totalCount, filter.Page, filter.PageSize);
    }

    public async Task<AdminNotificationDto?> MarkAsReadAsync(
        Guid id,
        Guid founderUserId,
        CancellationToken cancellationToken = default)
    {
        var notification = await _context.Notifications
            .AsNoTracking()
            .FirstOrDefaultAsync(n => n.Id == id, cancellationToken);

        if (notification == null)
        {
            return null;
        }

        var now = DateTime.UtcNow;

        var readRecord = await _context.NotificationReads
            .FirstOrDefaultAsync(r => r.NotificationId == id && r.FounderUserId == founderUserId, cancellationToken);

        if (readRecord == null)
        {
            readRecord = new NotificationRead(id, founderUserId, isRead: true, readAtUtc: now);
            _context.NotificationReads.Add(readRecord);
        }
        else
        {
            readRecord.MarkAsRead(now);
        }

        try
        {
            await _context.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateException)
        {
            _logger.LogDebug("Concurrent mark-as-read handled idempotently for Notification {Id} and Founder {FounderId}.", id, founderUserId);
        }

        _logger.LogInformation("Notification {Id} marked as read by Founder {FounderId}.", id, founderUserId);

        return new AdminNotificationDto
        {
            Id = notification.Id,
            Title = notification.Title,
            Message = notification.Message,
            NotificationType = notification.NotificationType.ToString(),
            RelatedEntityId = notification.RelatedEntityId,
            CreatedAtUtc = notification.CreatedAtUtc,
            IsRead = true,
            ReadAtUtc = now
        };
    }

    public async Task<AdminNotificationDto?> MarkAsUnreadAsync(
        Guid id,
        Guid founderUserId,
        CancellationToken cancellationToken = default)
    {
        var notification = await _context.Notifications
            .AsNoTracking()
            .FirstOrDefaultAsync(n => n.Id == id, cancellationToken);

        if (notification == null)
        {
            return null;
        }

        var readRecord = await _context.NotificationReads
            .FirstOrDefaultAsync(r => r.NotificationId == id && r.FounderUserId == founderUserId, cancellationToken);

        if (readRecord != null && readRecord.IsRead)
        {
            readRecord.MarkAsUnread();
            await _context.SaveChangesAsync(cancellationToken);
        }

        _logger.LogInformation("Notification {Id} marked as unread by Founder {FounderId}.", id, founderUserId);

        return new AdminNotificationDto
        {
            Id = notification.Id,
            Title = notification.Title,
            Message = notification.Message,
            NotificationType = notification.NotificationType.ToString(),
            RelatedEntityId = notification.RelatedEntityId,
            CreatedAtUtc = notification.CreatedAtUtc,
            IsRead = false,
            ReadAtUtc = null
        };
    }

    public async Task<int> MarkAllAsReadAsync(
        Guid founderUserId,
        CancellationToken cancellationToken = default)
    {
        var now = DateTime.UtcNow;

        // 1. Flip any existing unread records for this founder directly in SQL
        var existingUnread = await _context.NotificationReads
            .Where(r => r.FounderUserId == founderUserId && !r.IsRead)
            .ToListAsync(cancellationToken);

        var markedCount = 0;
        foreach (var existing in existingUnread)
        {
            existing.MarkAsRead(now);
            markedCount++;
        }

        // 2. Find notifications that have no NotificationRead row for this founder yet using SQL NOT EXISTS
        var missingNotificationIds = await _context.Notifications
            .AsNoTracking()
            .Where(n => !_context.NotificationReads
                .Any(nr => nr.NotificationId == n.Id && nr.FounderUserId == founderUserId))
            .Select(n => n.Id)
            .ToListAsync(cancellationToken);

        foreach (var notifId in missingNotificationIds)
        {
            _context.NotificationReads.Add(new NotificationRead(notifId, founderUserId, isRead: true, readAtUtc: now));
            markedCount++;
        }

        if (markedCount > 0)
        {
            try
            {
                await _context.SaveChangesAsync(cancellationToken);
                _logger.LogInformation("Marked {Count} notifications as read for Founder {FounderId}.", markedCount, founderUserId);
            }
            catch (DbUpdateException)
            {
                _logger.LogDebug("Concurrent mark-all-as-read handled idempotently for Founder {FounderId}.", founderUserId);
            }
        }

        return markedCount;
    }
}
