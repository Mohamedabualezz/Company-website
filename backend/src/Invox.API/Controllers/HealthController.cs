using Invox.Application.Common.Models;
using Invox.Application.Common.Services;
using Invox.Domain.Enums;
using Invox.Infrastructure.Persistence;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Invox.API.Controllers;

/// <summary>
/// Health check endpoint providing service heartbeat, database connectivity, and runtime metadata.
/// </summary>
public class HealthController : ApiControllerBase
{
    private readonly IHealthCheckService _healthCheckService;
    private readonly ApplicationDbContext _dbContext;
    private readonly IHostEnvironment _environment;

    public HealthController(
        IHealthCheckService healthCheckService,
        ApplicationDbContext dbContext,
        IHostEnvironment environment)
    {
        _healthCheckService = healthCheckService;
        _dbContext = dbContext;
        _environment = environment;
    }

    /// <summary>
    /// Gets the current health status, database connectivity, and basic runtime information of the API.
    /// </summary>
    [HttpGet]
    [ProducesResponseType(typeof(HealthCheckResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(HealthCheckResponse), StatusCodes.Status503ServiceUnavailable)]
    public async Task<IActionResult> Get(CancellationToken cancellationToken)
    {
        var result = await _healthCheckService.GetHealthStatusAsync(_environment.EnvironmentName, cancellationToken);

        try
        {
            var canConnect = await _dbContext.Database.CanConnectAsync(cancellationToken);
            result.DatabaseConnected = canConnect;

            if (!canConnect)
            {
                result.Status = "Unhealthy";
                return StatusCode(StatusCodes.Status503ServiceUnavailable, result);
            }

            result.PendingEmailsCount = await _dbContext.OutboxEmails
                .CountAsync(e => e.Status == OutboxEmailStatus.Pending || e.Status == OutboxEmailStatus.Processing, cancellationToken);
            result.FailedEmailsCount = await _dbContext.OutboxEmails
                .CountAsync(e => e.Status == OutboxEmailStatus.Failed, cancellationToken);

            if (result.FailedEmailsCount > 0)
            {
                result.Status = "Degraded";
            }
        }
        catch
        {
            result.DatabaseConnected = false;
            result.Status = "Unhealthy";
            return StatusCode(StatusCodes.Status503ServiceUnavailable, result);
        }

        return Ok(result);
    }
}
