using Invox.Application.Common.Interfaces;
using Invox.Application.Common.Models;
using Invox.Application.Features.Admin.Clients.Dtos;
using Invox.Application.Features.Admin.Clients.Services;
using Invox.Application.Features.ClientPortal.Dtos;
using Invox.Domain.Entities;
using Invox.Infrastructure.Identity;
using Invox.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Invox.Infrastructure.Services;

public class AdminClientService : IAdminClientService
{
    private readonly IApplicationDbContext _context;
    private readonly ApplicationDbContext _dbContext;
    private readonly IWebPushService _webPushService;
    private readonly ILogger<AdminClientService> _logger;

    public AdminClientService(
        IApplicationDbContext context,
        ApplicationDbContext dbContext,
        IWebPushService webPushService,
        ILogger<AdminClientService> logger)
    {
        _context = context;
        _dbContext = dbContext;
        _webPushService = webPushService;
        _logger = logger;
    }

    public async Task<PagedResult<AdminClientListDto>> GetClientsAsync(
        ClientFilterDto filter,
        CancellationToken cancellationToken = default)
    {
        var query = _context.Clients.AsNoTracking();

        // 1. Keyword search (Name, Email, Phone, Company)
        if (!string.IsNullOrWhiteSpace(filter.Search))
        {
            var search = filter.Search.Trim().ToLower();
            query = query.Where(c =>
                c.FullName.ToLower().Contains(search) ||
                c.Email.ToLower().Contains(search) ||
                c.Phone.ToLower().Contains(search) ||
                (c.CompanyName != null && c.CompanyName.ToLower().Contains(search)));
        }

        // 2. Client type filter (New vs Returning)
        if (!string.IsNullOrWhiteSpace(filter.ClientType) && !string.Equals(filter.ClientType.Trim(), "All", StringComparison.OrdinalIgnoreCase))
        {
            var type = filter.ClientType.Trim();
            if (string.Equals(type, "New", StringComparison.OrdinalIgnoreCase) || string.Equals(type, "New Client", StringComparison.OrdinalIgnoreCase))
            {
                query = query.Where(c => c.ProjectRequests.Count() <= 1);
            }
            else if (string.Equals(type, "Returning", StringComparison.OrdinalIgnoreCase) || string.Equals(type, "Returning Client", StringComparison.OrdinalIgnoreCase))
            {
                query = query.Where(c => c.ProjectRequests.Count() > 1);
            }
        }

        // 3. Count
        var totalCount = await query.CountAsync(cancellationToken);

        // 4. Sorting
        query = string.Equals(filter.SortOrder, "asc", StringComparison.OrdinalIgnoreCase)
            ? query.OrderBy(c => c.CreatedAtUtc).ThenBy(c => c.Id)
            : query.OrderByDescending(c => c.CreatedAtUtc).ThenByDescending(c => c.Id);

        // 5. Pagination
        var items = await query
            .Skip((filter.Page - 1) * filter.PageSize)
            .Take(filter.PageSize)
            .Select(c => new AdminClientListDto
            {
                Id = c.Id,
                FullName = c.FullName,
                Email = c.Email,
                Phone = c.Phone,
                CompanyName = c.CompanyName,
                AvatarUrl = c.AvatarUrl,
                TotalRequests = c.ProjectRequests.Count(),
                UnreadMessagesCount = c.Messages.Count(m => m.SenderRole == "Client" && !m.IsReadByAdmin),
                IsReturning = c.ProjectRequests.Count() > 1,
                CreatedAtUtc = c.CreatedAtUtc,
                LastRequestDateUtc = c.ProjectRequests
                    .OrderByDescending(r => r.CreatedAtUtc)
                    .Select(r => (DateTime?)r.CreatedAtUtc)
                    .FirstOrDefault()
            })
            .ToListAsync(cancellationToken);

        return new PagedResult<AdminClientListDto>(items, totalCount, filter.Page, filter.PageSize);
    }

    public async Task<AdminClientListDto?> GetClientSummaryAsync(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        return await _context.Clients
            .AsNoTracking()
            .Where(c => c.Id == id)
            .Select(c => new AdminClientListDto
            {
                Id = c.Id,
                FullName = c.FullName,
                Email = c.Email,
                Phone = c.Phone,
                CompanyName = c.CompanyName,
                AvatarUrl = c.AvatarUrl,
                TotalRequests = c.ProjectRequests.Count(),
                UnreadMessagesCount = c.Messages.Count(m => m.SenderRole == "Client" && !m.IsReadByAdmin),
                IsReturning = c.ProjectRequests.Count() > 1,
                CreatedAtUtc = c.CreatedAtUtc,
                LastRequestDateUtc = c.ProjectRequests
                    .OrderByDescending(r => r.CreatedAtUtc)
                    .Select(r => (DateTime?)r.CreatedAtUtc)
                    .FirstOrDefault()
            })
            .FirstOrDefaultAsync(cancellationToken);
    }

    public async Task<AdminClientDetailDto?> GetClientByIdAsync(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        var client = await _context.Clients
            .AsSplitQuery()
            .Include(c => c.ProjectRequests)
            .Include(c => c.Notes)
            .Include(c => c.Messages)
            .FirstOrDefaultAsync(c => c.Id == id, cancellationToken);

        if (client == null)
        {
            return null;
        }

        // Mark unread messages from this client as read by admin when inspecting profile
        var unreadClientMessages = client.Messages
            .Where(m => m.SenderRole == "Client" && !m.IsReadByAdmin)
            .ToList();
        if (unreadClientMessages.Count > 0)
        {
            foreach (var msg in unreadClientMessages)
            {
                msg.MarkReadByAdmin();
            }
            await _context.SaveChangesAsync(cancellationToken);
        }

        var totalRequests = client.ProjectRequests.Count;
        var isReturning = totalRequests > 1;

        var requests = client.ProjectRequests
            .OrderByDescending(r => r.CreatedAtUtc)
            .Select(r => new AdminClientRequestSummaryDto
            {
                Id = r.Id,
                ReferenceNumber = r.ReferenceNumber,
                ProjectType = r.ProjectType,
                ProjectScope = r.ProjectScope,
                Complexity = r.Complexity.ToString(),
                Status = r.Status.ToString(),
                IsReturningClient = r.IsReturningClient,
                CreatedAtUtc = r.CreatedAtUtc
            })
            .ToList();

        var notes = client.Notes
            .OrderByDescending(n => n.CreatedAtUtc)
            .Select(n => new AdminClientNoteDto
            {
                Id = n.Id,
                ClientId = n.ClientId,
                Content = n.Content,
                AuthorEmail = n.AuthorEmail,
                CreatedAtUtc = n.CreatedAtUtc
            })
            .ToList();

        var messages = client.Messages
            .OrderBy(m => m.CreatedAtUtc)
            .Select(m => new ClientMessageDto
            {
                Id = m.Id,
                ClientId = m.ClientId,
                ProjectRequestId = m.ProjectRequestId,
                SenderRole = m.SenderRole,
                SenderName = m.SenderName,
                Subject = m.Subject,
                Body = m.Body,
                IsReadByAdmin = m.IsReadByAdmin,
                IsReadByClient = m.IsReadByClient,
                CreatedAtUtc = m.CreatedAtUtc
            })
            .ToList();

        return new AdminClientDetailDto
        {
            Id = client.Id,
            FullName = client.FullName,
            Email = client.Email,
            Phone = client.Phone,
            CompanyName = client.CompanyName,
            AvatarUrl = client.AvatarUrl,
            TotalRequests = totalRequests,
            UnreadMessagesCount = 0,
            IsReturning = isReturning,
            CreatedAtUtc = client.CreatedAtUtc,
            Requests = requests,
            Notes = notes,
            Messages = messages
        };
    }

    public async Task<AdminClientNoteDto?> AddNoteAsync(
        Guid clientId,
        CreateClientNoteDto dto,
        string? authorEmail,
        CancellationToken cancellationToken = default)
    {
        var client = await _context.Clients
            .FirstOrDefaultAsync(c => c.Id == clientId, cancellationToken);

        if (client == null)
        {
            return null;
        }

        var note = new ClientNote(clientId, dto.Content, authorEmail);
        _context.ClientNotes.Add(note);
        await _context.SaveChangesAsync(cancellationToken);

        _logger.LogInformation("Added internal note {NoteId} to Client {ClientId} by {Author}.",
            note.Id, clientId, authorEmail ?? "System");

        return new AdminClientNoteDto
        {
            Id = note.Id,
            ClientId = note.ClientId,
            Content = note.Content,
            AuthorEmail = note.AuthorEmail,
            CreatedAtUtc = note.CreatedAtUtc
        };
    }

    public async Task<AdminClientDetailDto?> UpdateClientAsync(
        Guid id,
        UpdateClientDto dto,
        CancellationToken cancellationToken = default)
    {
        var client = await _context.Clients
            .FirstOrDefaultAsync(c => c.Id == id, cancellationToken);

        if (client == null)
        {
            return null;
        }

        var linkedUsers = await _dbContext.Users
            .Where(u => u.ClientId == id)
            .ToListAsync(cancellationToken);

        var trimmedPhone = dto.Phone?.Trim() ?? string.Empty;
        if (!string.IsNullOrWhiteSpace(trimmedPhone) && !PhoneIdentifierHelper.IsValidPhoneInput(trimmedPhone))
        {
            throw new ArgumentException("Please enter a valid phone number.");
        }

        if (linkedUsers.Count > 0 && !string.IsNullOrWhiteSpace(trimmedPhone))
        {
            var targetDigits = ProjectRequestService.NormalizePhoneDigits(trimmedPhone);
            if (targetDigits.Length >= 7)
            {
                var linkedUserIds = linkedUsers.Select(u => u.Id).ToHashSet();

                var otherUserPhones = await _dbContext.Users
                    .AsNoTracking()
                    .Where(u => !linkedUserIds.Contains(u.Id) && u.PhoneNumber != null && u.PhoneNumber != "")
                    .Select(u => u.PhoneNumber)
                    .ToListAsync(cancellationToken);

                var duplicateInUsers = otherUserPhones.Any(p => ProjectRequestService.NormalizePhoneDigits(p) == targetDigits);

                var duplicateInClients = false;
                if (!duplicateInUsers)
                {
                    var otherLinkedClientIds = await _dbContext.Users
                        .AsNoTracking()
                        .Where(u => u.ClientId.HasValue && u.ClientId.Value != id && !linkedUserIds.Contains(u.Id))
                        .Select(u => u.ClientId!.Value)
                        .Distinct()
                        .ToListAsync(cancellationToken);

                    if (otherLinkedClientIds.Count > 0)
                    {
                        var otherClientPhones = await _context.Clients
                            .AsNoTracking()
                            .Where(c => otherLinkedClientIds.Contains(c.Id) && c.Phone != null && c.Phone != "")
                            .Select(c => c.Phone)
                            .ToListAsync(cancellationToken);

                        duplicateInClients = otherClientPhones.Any(p => ProjectRequestService.NormalizePhoneDigits(p) == targetDigits);
                    }
                }

                if (duplicateInUsers || duplicateInClients)
                {
                    throw new InvalidOperationException("This phone number is already associated with another account.");
                }
            }

            foreach (var linkedUser in linkedUsers)
            {
                linkedUser.PhoneNumber = trimmedPhone;
            }
        }

        client.UpdateDetails(dto.FullName, trimmedPhone, string.IsNullOrWhiteSpace(dto.CompanyName) ? null : dto.CompanyName.Trim());
        await _context.SaveChangesAsync(cancellationToken);
        if (!ReferenceEquals(_context, _dbContext))
        {
            await _dbContext.SaveChangesAsync(cancellationToken);
        }

        _logger.LogInformation("Updated client {ClientId} details.", id);
        return await GetClientByIdAsync(id, cancellationToken);
    }

    public async Task<bool> DeleteClientAsync(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        var client = await _context.Clients
            .Include(c => c.ProjectRequests)
            .FirstOrDefaultAsync(c => c.Id == id, cancellationToken);

        if (client == null)
        {
            return false;
        }

        // Prevent dangling ClientId references on Identity user accounts
        var linkedUsers = await _dbContext.Users
            .Where(u => u.ClientId == id)
            .ToListAsync(cancellationToken);
        foreach (var user in linkedUsers)
        {
            user.ClientId = null;
        }

        _context.Clients.Remove(client);
        await _context.SaveChangesAsync(cancellationToken);

        _logger.LogInformation("Deleted client {ClientId} ({Email}).", id, client.Email);
        return true;
    }

    public async Task<AdminClientDetailDto?> MergeClientsAsync(
        Guid sourceClientId,
        Guid targetClientId,
        CancellationToken cancellationToken = default)
    {
        if (sourceClientId == targetClientId)
        {
            throw new ArgumentException("Source and target clients must be different.");
        }

        var source = await _context.Clients
            .Include(c => c.ProjectRequests)
            .Include(c => c.Notes)
            .Include(c => c.Messages)
            .FirstOrDefaultAsync(c => c.Id == sourceClientId, cancellationToken);

        var target = await _context.Clients
            .Include(c => c.ProjectRequests)
            .FirstOrDefaultAsync(c => c.Id == targetClientId, cancellationToken);

        if (source == null || target == null)
        {
            return null;
        }

        var linkedSourceUsers = await _dbContext.Users
            .Where(u => u.ClientId == sourceClientId)
            .ToListAsync(cancellationToken);

        var linkedTargetUsers = await _dbContext.Users
            .Where(u => u.ClientId == targetClientId)
            .ToListAsync(cancellationToken);

        if (linkedSourceUsers.Count > 0 && linkedTargetUsers.Count > 0)
        {
            throw new InvalidOperationException(
                "Cannot merge two client profiles that both have separate portal login accounts. Please deactivate or delete one login account first.");
        }

        await using var transaction = _dbContext.Database.IsRelational()
            ? await _dbContext.Database.BeginTransactionAsync(cancellationToken)
            : null;

        // Re-link all requests from source to target and recompute chronological IsReturningClient flags
        foreach (var req in source.ProjectRequests.ToList())
        {
            req.LinkToClient(target.Id, isReturningClient: true);
        }

        var allCombinedRequests = target.ProjectRequests
            .Concat(source.ProjectRequests)
            .DistinctBy(r => r.Id)
            .OrderBy(r => r.CreatedAtUtc)
            .ToList();

        for (var i = 0; i < allCombinedRequests.Count; i++)
        {
            allCombinedRequests[i].LinkToClient(target.Id, isReturningClient: i > 0);
        }

        // Preserve missing contact details & avatar from source when target is blank
        var fillPhone = string.IsNullOrWhiteSpace(target.Phone) && !string.IsNullOrWhiteSpace(source.Phone)
            ? source.Phone
            : null;
        var fillCompany = string.IsNullOrWhiteSpace(target.CompanyName) && !string.IsNullOrWhiteSpace(source.CompanyName)
            ? source.CompanyName
            : null;
        if (fillPhone != null || fillCompany != null)
        {
            target.UpdateDetails(target.FullName, fillPhone, fillCompany);
        }

        if (string.IsNullOrWhiteSpace(target.AvatarUrl) && !string.IsNullOrWhiteSpace(source.AvatarUrl))
        {
            target.UpdateAvatar(source.AvatarUrl);
        }

        // Preserve internal notes and original CreatedAtUtc onto target client
        foreach (var note in source.Notes.ToList())
        {
            note.ReassignToClient(target.Id);
        }

        // Preserve client portal message history onto target client before cascade-deleting source
        foreach (var msg in source.Messages.ToList())
        {
            msg.ReassignToClient(target.Id);
        }

        // Re-link Identity user account(s) pointing to source client when target has none
        foreach (var user in linkedSourceUsers)
        {
            user.ClientId = target.Id;
        }

        _context.Clients.Remove(source);
        await _context.SaveChangesAsync(cancellationToken);
        if (!ReferenceEquals(_context, _dbContext))
        {
            await _dbContext.SaveChangesAsync(cancellationToken);
        }

        if (transaction != null)
        {
            await transaction.CommitAsync(cancellationToken);
        }

        _logger.LogInformation("Merged duplicate client {SourceId} into {TargetId}.", sourceClientId, targetClientId);
        return await GetClientByIdAsync(targetClientId, cancellationToken);
    }

    public async Task<ClientMessageDto?> ReplyToClientAsync(
        Guid clientId,
        SendClientMessageDto dto,
        string? adminName,
        CancellationToken cancellationToken = default)
    {
        var client = await _context.Clients
            .FirstOrDefaultAsync(c => c.Id == clientId, cancellationToken);

        if (client == null)
        {
            return null;
        }

        Guid? validatedProjectId = null;
        if (dto.ProjectRequestId.HasValue)
        {
            var ownsProject = await _context.ProjectRequests
                .AnyAsync(r => r.Id == dto.ProjectRequestId.Value && r.ClientId == clientId, cancellationToken);

            if (!ownsProject)
            {
                throw new ArgumentException("The referenced project request does not belong to this client.");
            }

            validatedProjectId = dto.ProjectRequestId.Value;
        }

        var message = new ClientMessage(
            clientId: clientId,
            senderRole: "Admin",
            senderName: string.IsNullOrWhiteSpace(adminName) ? "INVOX Team" : adminName,
            body: dto.Body,
            subject: dto.Subject,
            projectRequestId: validatedProjectId);

        _context.ClientMessages.Add(message);
        await _context.SaveChangesAsync(cancellationToken);

        _logger.LogInformation("Founder replied to Client {ClientId} with message {MessageId}.", clientId, message.Id);

        try
        {
            var preview = message.Body.Trim();
            if (preview.Length > 140)
            {
                preview = preview[..137] + "...";
            }

            var body = string.IsNullOrWhiteSpace(message.Subject)
                ? preview
                : $"{message.Subject.Trim()}: {preview}";

            await _webPushService.SendToClientAsync(clientId, new WebPushPayload
            {
                Title = "New Reply from INVOX",
                Body = body,
                Url = "/portal?tab=messages",
                Tag = $"client-reply-{message.Id}",
                Type = "client-reply",
                EntityId = message.Id.ToString(),
                CreatedAtUtc = message.CreatedAtUtc
            }, cancellationToken);
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Failed to send Web Push notification to Client {ClientId} for reply {MessageId}.", clientId, message.Id);
        }

        return new ClientMessageDto
        {
            Id = message.Id,
            ClientId = message.ClientId,
            ProjectRequestId = message.ProjectRequestId,
            SenderRole = message.SenderRole,
            SenderName = message.SenderName,
            Subject = message.Subject,
            Body = message.Body,
            IsReadByAdmin = message.IsReadByAdmin,
            IsReadByClient = message.IsReadByClient,
            CreatedAtUtc = message.CreatedAtUtc
        };
    }
}
