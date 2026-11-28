using Invox.Application.Common.Interfaces;

namespace Invox.Infrastructure.Services;

/// <summary>
/// Infrastructure implementation of the system UTC time provider.
/// </summary>
public class DateTimeProvider : IDateTimeProvider
{
    public DateTime UtcNow => DateTime.UtcNow;
}
