using Invox.Application.Common.Interfaces;
using Invox.Application.Features.Admin.ContactMessages.Dtos;
using Invox.Application.Features.Admin.Metrics.Dtos;
using Invox.Application.Features.Admin.Metrics.Services;
using Invox.Application.Features.Admin.ProjectRequests.Dtos;
using Invox.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace Invox.Infrastructure.Services;

public class AdminMetricsService : IAdminMetricsService
{
    private readonly IApplicationDbContext _context;

    public AdminMetricsService(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<DashboardMetricsDto> GetDashboardMetricsAsync(
        Guid founderUserId,
        CancellationToken cancellationToken = default)
    {
        // 1. Database-side aggregate counts
        var totalProjectRequests = await _context.ProjectRequests
            .CountAsync(cancellationToken);

        var newProjectRequests = await _context.ProjectRequests
            .Where(r => r.Status == ProjectRequestStatus.New)
            .CountAsync(cancellationToken);

        var inReviewProjectRequests = await _context.ProjectRequests
            .Where(r => r.Status == ProjectRequestStatus.InReview)
            .CountAsync(cancellationToken);

        var totalContactMessages = await _context.ContactMessages
            .CountAsync(cancellationToken);

        var unreadContactMessages = await _context.ContactMessages
            .Where(m => m.Status == ContactMessageStatus.Unread)
            .CountAsync(cancellationToken);

        var unreadClientMessages = await _context.ClientMessages
            .Where(m => m.SenderRole == "Client" && !m.IsReadByAdmin)
            .CountAsync(cancellationToken);

        var publishedProjects = await _context.PortfolioProjects
            .Where(p => p.IsPublished)
            .CountAsync(cancellationToken);

        // 2. Unread notifications for the specific founder (SQL NOT EXISTS / LEFT JOIN)
        var unreadNotifications = await _context.Notifications
            .Where(n => !_context.NotificationReads
                .Any(nr => nr.NotificationId == n.Id && nr.FounderUserId == founderUserId && nr.IsRead))
            .CountAsync(cancellationToken);

        // 3. Top 5 recent project requests
        var recentProjectRequests = await _context.ProjectRequests
            .AsNoTracking()
            .OrderByDescending(r => r.CreatedAtUtc)
            .Take(5)
            .Select(r => new AdminProjectRequestDto
            {
                Id = r.Id,
                ReferenceNumber = r.ReferenceNumber,
                ProjectType = r.ProjectType,
                ProjectScope = r.ProjectScope,
                Complexity = r.Complexity.ToString(),
                ProjectDescription = r.ProjectDescription,
                SelectedFeatures = r.SelectedFeatures,
                FullName = r.FullName,
                CompanyName = r.CompanyName,
                Email = r.Email,
                Phone = r.Phone,
                Status = r.Status.ToString(),
                ClientId = r.ClientId,
                IsReturningClient = r.IsReturningClient,
                CreatedAtUtc = r.CreatedAtUtc,
                UpdatedAtUtc = r.UpdatedAtUtc
            })
            .ToListAsync(cancellationToken);

        // 4. Top 5 recent contact messages
        var recentContactMessages = await _context.ContactMessages
            .AsNoTracking()
            .OrderByDescending(m => m.CreatedAtUtc)
            .Take(5)
            .Select(m => new AdminContactMessageDto
            {
                Id = m.Id,
                FullName = m.FullName,
                Email = m.Email,
                Phone = m.Phone,
                Subject = m.Subject,
                Message = m.Message,
                Status = m.Status.ToString(),
                CreatedAtUtc = m.CreatedAtUtc,
                UpdatedAtUtc = m.UpdatedAtUtc
            })
            .ToListAsync(cancellationToken);

        return new DashboardMetricsDto
        {
            TotalProjectRequests = totalProjectRequests,
            NewProjectRequests = newProjectRequests,
            InReviewProjectRequests = inReviewProjectRequests,
            TotalContactMessages = totalContactMessages,
            UnreadContactMessages = unreadContactMessages,
            UnreadClientMessages = unreadClientMessages,
            PublishedProjects = publishedProjects,
            UnreadNotifications = unreadNotifications,
            RecentProjectRequests = recentProjectRequests,
            RecentContactMessages = recentContactMessages
        };
    }
}
