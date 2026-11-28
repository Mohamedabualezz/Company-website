using Invox.Application.Common.Models;

namespace Invox.Application.Common.Services;

/// <summary>
/// Application service responsible for inspecting and assembling system health information.
/// </summary>
public interface IHealthCheckService
{
    Task<HealthCheckResponse> GetHealthStatusAsync(string environmentName, CancellationToken cancellationToken = default);
}
