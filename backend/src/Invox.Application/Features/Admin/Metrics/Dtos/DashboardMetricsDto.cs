using Invox.Application.Features.Admin.ContactMessages.Dtos;
using Invox.Application.Features.Admin.ProjectRequests.Dtos;

namespace Invox.Application.Features.Admin.Metrics.Dtos;

public class DashboardMetricsDto
{
    public int TotalProjectRequests { get; init; }
    public int NewProjectRequests { get; init; }
    public int InReviewProjectRequests { get; init; }
    public int TotalContactMessages { get; init; }
    public int UnreadContactMessages { get; init; }
    public int UnreadClientMessages { get; init; }
    public int PublishedProjects { get; init; }
    public int UnreadNotifications { get; init; }
    public IReadOnlyList<AdminProjectRequestDto> RecentProjectRequests { get; init; } = [];
    public IReadOnlyList<AdminContactMessageDto> RecentContactMessages { get; init; } = [];
}
