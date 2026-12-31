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
        const string testDb = "Server=localhost;Database=InvoxIntegrationTestDb;Integrated Security=True;TrustServerCertificate=True;";
        // Enforce the isolated integration test database across BOTH keys so DATABASE_URL can never hijack test runs onto Dev/Prod DB
        Environment.SetEnvironmentVariable("DATABASE_URL", testDb);
        Environment.SetEnvironmentVariable("ConnectionStrings__DefaultConnection", testDb);

        // Provide deterministic test-only secrets (never used outside test execution)
        Environment.SetEnvironmentVariable("SESSION_SECRET", "invox-integration-test-session-secret-key-min-32-chars!");
        Environment.SetEnvironmentVariable("OTP_SECRET", "invox-integration-test-otp-secret-key-min-32-chars!!");
        Environment.SetEnvironmentVariable("APP_URL", "http://localhost:4200");
        Environment.SetEnvironmentVariable("API_URL", "http://localhost:5159");
        Environment.SetEnvironmentVariable("INVOX_FOUNDER_1_EMAIL", "founder1.test@invox.local");
        Environment.SetEnvironmentVariable("INVOX_FOUNDER_1_PASSWORD", "Founder1@Test2026!");
        Environment.SetEnvironmentVariable("INVOX_FOUNDER_2_EMAIL", "founder2.test@invox.local");
        Environment.SetEnvironmentVariable("INVOX_FOUNDER_2_PASSWORD", "Founder2@Test2026!");
        Environment.SetEnvironmentVariable("COMPANY_EMAIL", "mohamedebrahim24556@gmail.com");
    }
}
