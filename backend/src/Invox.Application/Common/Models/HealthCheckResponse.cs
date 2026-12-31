namespace Invox.Application.Common.Models;

/// <summary>
/// Health check response payload returned by the health endpoint.
/// </summary>
public class HealthCheckResponse
{
    public string Status { get; set; } = "Healthy";
    public string Service { get; set; } = "INVOX Backend API";
    public string Version { get; set; } = "1.0.0";
    public string Environment { get; set; } = string.Empty;
    public DateTime TimestampUtc { get; set; }
    public string Uptime { get; set; } = string.Empty;
    public bool? DatabaseConnected { get; set; }
    public int? PendingEmailsCount { get; set; }
    public int? FailedEmailsCount { get; set; }
}
