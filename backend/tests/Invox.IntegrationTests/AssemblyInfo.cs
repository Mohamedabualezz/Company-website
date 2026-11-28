using System.Runtime.CompilerServices;
using Xunit;

// Disable parallel test execution within the integration test assembly to ensure deterministic, isolated tests against the isolated SQL Server test database.
[assembly: CollectionBehavior(DisableTestParallelization = true)]

namespace Invox.IntegrationTests;

internal static class TestAssemblyInitializer
{
    [ModuleInitializer]
    internal static void Initialize()
    {
        // Enforce the isolated integration test database so test runs never pollute the operational InvoxDb
        Environment.SetEnvironmentVariable("ConnectionStrings__DefaultConnection", "Server=localhost;Database=InvoxIntegrationTestDb;Integrated Security=True;TrustServerCertificate=True;");
    }
}
