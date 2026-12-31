using Invox.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Invox.Application.Common.Interfaces;

/// <summary>
/// Abstraction for database context operations, enabling Clean Architecture separation.
/// </summary>
public interface IApplicationDbContext
{
    DbSet<Client> Clients { get; }
    DbSet<ClientNote> ClientNotes { get; }
    DbSet<ClientMessage> ClientMessages { get; }
    DbSet<ShowcaseClient> ShowcaseClients { get; }
    DbSet<Partner> Partners { get; }
    DbSet<FounderProfile> FounderProfiles { get; }
    DbSet<SiteContactSettings> SiteContactSettings { get; }
    DbSet<SiteHeroSettings> SiteHeroSettings { get; }
    DbSet<ProjectRequest> ProjectRequests { get; }
    DbSet<ContactMessage> ContactMessages { get; }
    DbSet<PortfolioProject> PortfolioProjects { get; }
    DbSet<Notification> Notifications { get; }
    DbSet<NotificationRead> NotificationReads { get; }
    DbSet<UserPushSubscription> PushSubscriptions { get; }
    DbSet<OAuthAuthTransaction> OAuthAuthTransactions { get; }
    DbSet<OAuthExchangeCode> OAuthExchangeCodes { get; }
    DbSet<PasswordResetOtp> PasswordResetOtps { get; }
    DbSet<OutboxEmail> OutboxEmails { get; }
    DbSet<AuditLog> AuditLogs { get; }

    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
