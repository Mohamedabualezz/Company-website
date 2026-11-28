using Invox.Application.Features.Admin.Metrics.Dtos;

namespace Invox.Application.Features.Admin.Metrics.Services;

public interface IAdminMetricsService
{
    Task<DashboardMetricsDto> GetDashboardMetricsAsync(
        Guid founderUserId,
        CancellationToken cancellationToken = default);
}
