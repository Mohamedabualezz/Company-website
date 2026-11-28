using System.Diagnostics;
using Invox.Application.Common.Interfaces;
using Invox.Application.Common.Models;

namespace Invox.Application.Common.Services;

/// <summary>
/// Default implementation of the health check application service.
/// </summary>
public class HealthCheckService : IHealthCheckService
{
    private static readonly DateTime StartTimeUtc = DateTime.UtcNow;
    private readonly IDateTimeProvider _dateTimeProvider;

    public HealthCheckService(IDateTimeProvider dateTimeProvider)
    {
        _dateTimeProvider = dateTimeProvider;
    }

    public Task<HealthCheckResponse> GetHealthStatusAsync(string environmentName, CancellationToken cancellationToken = default)
    {
        var now = _dateTimeProvider.UtcNow;
        var uptime = now - StartTimeUtc;

        var response = new HealthCheckResponse
        {
            Status = "Healthy",
            Service = "INVOX Backend API",
            Version = "1.0.0",
            Environment = environmentName,
            TimestampUtc = now,
            Uptime = uptime.ToString(@"d\.hh\:mm\:ss")
        };

        return Task.FromResult(response);
    }
}
