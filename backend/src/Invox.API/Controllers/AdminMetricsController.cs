using Invox.Application.Features.Admin.Metrics.Dtos;
using Invox.Application.Features.Admin.Metrics.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Invox.API.Controllers;

/// <summary>
/// Founder administrative endpoint for aggregate dashboard metrics and operational overview.
/// </summary>
[Route("api/admin/metrics")]
[Authorize(Policy = "FounderPolicy")]
public class AdminMetricsController : ApiControllerBase
{
    private readonly IAdminMetricsService _metricsService;

    public AdminMetricsController(IAdminMetricsService metricsService)
    {
        _metricsService = metricsService;
    }

    /// <summary>
    /// Retrieves aggregate business metrics including project requests, contact messages, published projects,
    /// founder-specific unread notifications, and recent activity streams.
    /// </summary>
    [HttpGet]
    [ProducesResponseType(typeof(DashboardMetricsDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> GetMetrics(CancellationToken cancellationToken)
    {
        var founderId = GetCurrentFounderId();
        if (!founderId.HasValue)
        {
            return Unauthorized();
        }

        var result = await _metricsService.GetDashboardMetricsAsync(founderId.Value, cancellationToken);
        return Ok(result);
    }
}
