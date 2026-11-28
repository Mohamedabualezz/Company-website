namespace Invox.Application.Common.Interfaces;

/// <summary>
/// Provides an abstraction over system time for deterministic testing and consistent UTC timestamps.
/// </summary>
public interface IDateTimeProvider
{
    DateTime UtcNow { get; }
}
