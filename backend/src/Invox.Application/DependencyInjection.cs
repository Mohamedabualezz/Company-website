using Invox.Application.Common.Services;
using Microsoft.Extensions.DependencyInjection;

namespace Invox.Application;

public static class DependencyInjection
{
    /// <summary>
    /// Registers application layer services into the dependency injection container.
    /// </summary>
    public static IServiceCollection AddApplicationServices(this IServiceCollection services)
    {
        services.AddScoped<IHealthCheckService, HealthCheckService>();

        return services;
    }
}
