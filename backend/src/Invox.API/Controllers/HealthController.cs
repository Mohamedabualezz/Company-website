using Invox.Application.Common.Models;
using Invox.Application.Common.Services;
using Microsoft.AspNetCore.Mvc;

namespace Invox.API.Controllers;

/// <summary>
/// Health check endpoint providing service heartbeat and runtime metadata.
/// </summary>
public class HealthController : ApiControllerBase
{
    private readonly IHealthCheckService _healthCheckService;
    private readonly IHostEnvironment _environment;

    public HealthController(
        IHealthCheckService healthCheckService,
        IHostEnvironment environment)
    {
        _healthCheckService = healthCheckService;
        _environment = environment;
    }

    /// <summary>
    /// Gets the current health status and basic runtime information of the API.
    /// </summary>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>A 200 OK response with health status details.</returns>
    [HttpGet]
    [ProducesResponseType(typeof(HealthCheckResponse), StatusCodes.Status200OK)]
    public async Task<IActionResult> Get(CancellationToken cancellationToken)
    {
        var result = await _healthCheckService.GetHealthStatusAsync(_environment.EnvironmentName, cancellationToken);
        return Ok(result);
    }
}
