using Invox.Application.Common.Interfaces;
using Invox.Domain.Entities;
using Invox.Infrastructure.Identity;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace Invox.Infrastructure.Persistence;

/// <summary>
/// Entity Framework Core database context for the INVOX platform, incorporating ASP.NET Core Identity.
/// </summary>
public class ApplicationDbContext : IdentityDbContext<ApplicationUser, IdentityRole<Guid>, Guid>, IApplicationDbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    public DbSet<Client> Clients => Set<Client>();
    public DbSet<ClientNote> ClientNotes => Set<ClientNote>();
    public DbSet<ClientMessage> ClientMessages => Set<ClientMessage>();
    public DbSet<ShowcaseClient> ShowcaseClients => Set<ShowcaseClient>();
    public DbSet<Partner> Partners => Set<Partner>();
    public DbSet<FounderProfile> FounderProfiles => Set<FounderProfile>();
    public DbSet<ProjectRequest> ProjectRequests => Set<ProjectRequest>();
    public DbSet<ContactMessage> ContactMessages => Set<ContactMessage>();
    public DbSet<PortfolioProject> PortfolioProjects => Set<PortfolioProject>();
    public DbSet<SiteContactSettings> SiteContactSettings => Set<SiteContactSettings>();
    public DbSet<SiteHeroSettings> SiteHeroSettings => Set<SiteHeroSettings>();
    public DbSet<Notification> Notifications => Set<Notification>();
    public DbSet<NotificationRead> NotificationReads => Set<NotificationRead>();
    public DbSet<UserPushSubscription> PushSubscriptions => Set<UserPushSubscription>();
    public DbSet<OAuthAuthTransaction> OAuthAuthTransactions => Set<OAuthAuthTransaction>();
    public DbSet<OAuthExchangeCode> OAuthExchangeCodes => Set<OAuthExchangeCode>();
    public DbSet<PasswordResetOtp> PasswordResetOtps => Set<PasswordResetOtp>();
    public DbSet<OutboxEmail> OutboxEmails => Set<OutboxEmail>();
    public DbSet<AuditLog> AuditLogs => Set<AuditLog>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Apply all entity type configurations in this assembly
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(ApplicationDbContext).Assembly);
    }
}
