using Invox.Application.Common.Interfaces;
using Invox.Domain.Entities;
using Invox.Domain.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Invox.Infrastructure.Persistence;

public class PortfolioDataSeeder : IPortfolioDataSeeder
{
    private readonly IApplicationDbContext _context;
    private readonly ILogger<PortfolioDataSeeder> _logger;

    public PortfolioDataSeeder(IApplicationDbContext context, ILogger<PortfolioDataSeeder> logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task SeedAsync(CancellationToken cancellationToken = default)
    {
        if (await _context.PortfolioProjects.AnyAsync(cancellationToken))
        {
            return;
        }

        _logger.LogInformation("Seeding initial public portfolio showcase projects...");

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
                isPublished: true),

            new(
                title: "MedSync Mobile Telehealth",
                slug: "medsync-mobile-telehealth",
                shortDescription: "Secure patient-physician mobile application with encrypted end-to-end video consultations, e-prescriptions, and offline vitals tracking.",
                description: "Cross-platform mobile solution built for low-bandwidth environments, featuring HIPAA/GDPR compliant data encryption at rest and in transit.",
                category: PortfolioCategory.Mobile,
                technologies: new[] { "Flutter", "WebRTC", "ASP.NET Core", "PostgreSQL" },
                thumbnailUrl: "/assets/images/portfolio/medsync.svg",
                projectUrl: null,
                isFeatured: false,
                displayOrder: 4,
                isPublished: true),

            new(
                title: "CogniDoc AI Knowledge Engine",
                slug: "cognidoc-ai-knowledge-engine",
                shortDescription: "Enterprise document intelligence engine using retrieval-augmented generation (RAG) to query complex technical manuals in real time.",
                description: "Eliminated manual documentation lookups for field engineers by deploying custom vector embeddings with instant semantic search.",
                category: PortfolioCategory.AI,
                technologies: new[] { "Python", "FastAPI", "Vector DB", "LangChain", "Angular" },
                thumbnailUrl: "/assets/images/portfolio/cognidoc-ai.svg",
                projectUrl: null,
                isFeatured: false,
                displayOrder: 5,
                isPublished: true)
        };

        _context.PortfolioProjects.AddRange(seedProjects);
        await _context.SaveChangesAsync(cancellationToken);

        _logger.LogInformation("Successfully seeded {Count} initial portfolio projects.", seedProjects.Count);
    }
}
