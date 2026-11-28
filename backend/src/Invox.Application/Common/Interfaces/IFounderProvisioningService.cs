namespace Invox.Application.Common.Interfaces;

/// <summary>
/// Idempotent service responsible for bootstrapping the three initial founder accounts at startup.
/// </summary>
public interface IFounderProvisioningService
{
    Task ProvisionFoundersAsync(CancellationToken cancellationToken = default);
}
