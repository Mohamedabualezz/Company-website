namespace Invox.Application.Common.Interfaces;

/// <summary>
/// Idempotent seeder that populates initial public portfolio projects into the database if empty.
/// </summary>
public interface IPortfolioDataSeeder
{
    Task SeedAsync(CancellationToken cancellationToken = default);
}
