using Invox.Domain.Entities;
using Invox.Domain.Enums;
using Invox.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Invox.IntegrationTests.Helpers;

/// <summary>
/// Test-only helper that inserts sample portfolio projects into the integration test database.
/// </summary>
public static class TestPortfolioSeeder
{
    public static async Task SeedAsync(ApplicationDbContext context, CancellationToken cancellationToken = default)
    {
        if (await context.PortfolioProjects.AnyAsync(cancellationToken))
        {
            return;
        }

        var seedProjects = new List<PortfolioProject>
        {
            new(
                title: "Enterprise Learning Platform",
                slug: "enterprise-learning-platform",
                shortDescription: "High-throughput educational platform with live proctored examinations and real-time analytics.",
                description: "Engineered as an Angular standalone application with real-time examination proctoring via SignalR and high-concurrency ASP.NET Core micro-monolith backends.",
                category: PortfolioCategory.Web,
                technologies: new[] { "Angular 18", "ASP.NET Core", "SQL Server", "SignalR", "Docker" },
                thumbnailUrl: "/assets/images/portfolio/learning-platform.svg",
                projectUrl: "https://demo.invox.dev/edu-core",
                isFeatured: true,
                displayOrder: 1,
                isPublished: true),

            new(
                title: "OmniSupply Cloud ERP",
                slug: "omnisupply-cloud-erp",
                shortDescription: "Centralized enterprise resource planning solution integrating multi-warehouse inventory, accounting, and automated supplier billing.",
                description: "Streamlined multi-branch operations for supply chain companies, automating invoice reconciliation and inventory transfers with strict ACID compliance.",
                category: PortfolioCategory.ERP,
                technologies: new[] { "C# .NET Core", "Entity Framework Core", "SQL Server", "Angular Admin UI" },
                thumbnailUrl: "/assets/images/portfolio/omnisupply-erp.svg",
                projectUrl: "https://demo.invox.dev/omni-erp",
                isFeatured: true,
                displayOrder: 2,
                isPublished: true),

            new(
                title: "Secure FinTech Gateway",
                slug: "secure-fintech-gateway",
                shortDescription: "PCI-DSS compliant payment processing orchestration API with automated fraud anomaly detection and settlement pipelines.",
                description: "Processed transactions with sub-35ms latency, cryptographic payload verification, and automated webhook event retry queues.",
                category: PortfolioCategory.SaaS,
                technologies: new[] { ".NET 8", "SQL Server", "Redis Caching", "Micro-Monolith" },
                thumbnailUrl: "/assets/images/portfolio/fintech-gateway.svg",
                projectUrl: null,
                isFeatured: true,
                displayOrder: 3,
                isPublished: true)
        };

        context.PortfolioProjects.AddRange(seedProjects);
        await context.SaveChangesAsync(cancellationToken);
    }
}
