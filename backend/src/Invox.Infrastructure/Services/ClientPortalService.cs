using Invox.Application.Common.Interfaces;
using Invox.Application.Features.ClientPortal.Dtos;
using Invox.Application.Features.ClientPortal.Services;
using Invox.Application.Features.ProjectRequests.Dtos;
using Invox.Application.Features.ProjectRequests.Services;
using Invox.Domain.Entities;
using Invox.Domain.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Invox.Infrastructure.Services;

public class ClientPortalService : IClientPortalService
{
    private readonly IApplicationDbContext _context;
    private readonly IProjectRequestService _projectRequestService;
    private readonly INotificationDispatcher _notificationDispatcher;
    private readonly ILogger<ClientPortalService> _logger;

    public ClientPortalService(
        IApplicationDbContext context,
        IProjectRequestService projectRequestService,
        INotificationDispatcher notificationDispatcher,
        ILogger<ClientPortalService> logger)
    {
        _context = context;
        _projectRequestService = projectRequestService;
        _notificationDispatcher = notificationDispatcher;
        _logger = logger;
    }

    public async Task<ClientProfileDto?> GetProfileAsync(
        Guid clientId,
        Guid userId,
        bool hasPassword,
        CancellationToken cancellationToken = default)
    {
        var client = await _context.Clients
            .AsNoTracking()
            .FirstOrDefaultAsync(c => c.Id == clientId, cancellationToken);

        if (client == null)
        {
            return null;
        }

        var unreadCount = await _context.ClientMessages
            .CountAsync(m => m.ClientId == clientId && m.SenderRole == "Admin" && !m.IsReadByClient, cancellationToken);

        return new ClientProfileDto
        {
            ClientId = client.Id,
            UserId = userId,
            FullName = client.FullName,
            Email = client.Email,
            Phone = client.Phone,
            CompanyName = client.CompanyName,
            AvatarUrl = client.AvatarUrl,
            HasPassword = hasPassword,
            UnreadMessagesCount = unreadCount,
            CreatedAtUtc = client.CreatedAtUtc
        };
    }

    public async Task<ClientProfileDto?> UpdateProfileAsync(
        Guid clientId,
        Guid userId,
        bool hasPassword,
        UpdateClientProfileDto dto,
        CancellationToken cancellationToken = default)
    {
        var client = await _context.Clients
            .FirstOrDefaultAsync(c => c.Id == clientId, cancellationToken);

        if (client == null)
        {
            return null;
        }

        client.UpdateDetails(dto.FullName, dto.Phone, dto.CompanyName ?? string.Empty);
        await _context.SaveChangesAsync(cancellationToken);

        return await GetProfileAsync(clientId, userId, hasPassword, cancellationToken);
    }

    public async Task<string?> UpdateAvatarAsync(
        Guid clientId,
        string? avatarUrl,
        CancellationToken cancellationToken = default)
    {
        var client = await _context.Clients
            .FirstOrDefaultAsync(c => c.Id == clientId, cancellationToken);

        if (client == null)
        {
            return null;
        }

        var oldAvatar = client.AvatarUrl;
        client.UpdateAvatar(avatarUrl);
        await _context.SaveChangesAsync(cancellationToken);

        return oldAvatar;
    }

    public async Task<IReadOnlyList<ClientProjectSummaryDto>> GetProjectsAsync(
        Guid clientId,
        CancellationToken cancellationToken = default)
    {
        var client = await _context.Clients
            .AsNoTracking()
            .FirstOrDefaultAsync(c => c.Id == clientId, cancellationToken);

        var normalizedEmail = client?.Email?.Trim().ToLowerInvariant() ?? string.Empty;

        return await _context.ProjectRequests
            .AsNoTracking()
            .Where(r => r.ClientId == clientId
                || (!string.IsNullOrEmpty(normalizedEmail) && r.Email.ToLower() == normalizedEmail))
            .OrderByDescending(r => r.CreatedAtUtc)
            .Select(r => new ClientProjectSummaryDto
            {
                Id = r.Id,
                ReferenceNumber = r.ReferenceNumber,
                ProjectType = r.ProjectType,
                ProjectScope = r.ProjectScope,
                Complexity = r.Complexity.ToString(),
                ProjectDescription = r.ProjectDescription,
                SelectedFeatures = r.SelectedFeatures,
                Status = r.Status.ToString(),
                CreatedAtUtc = r.CreatedAtUtc,
                UpdatedAtUtc = r.UpdatedAtUtc
            })
            .ToListAsync(cancellationToken);
    }

    public async Task<ProjectRequestResponseDto> CreateProjectRequestAsync(
        Guid clientId,
        CreateClientProjectRequestDto dto,
        CancellationToken cancellationToken = default)
    {
        var client = await _context.Clients
            .AsNoTracking()
            .FirstOrDefaultAsync(c => c.Id == clientId, cancellationToken)
            ?? throw new InvalidOperationException("Authenticated client record was not found.");

        var effectivePhone = !string.IsNullOrWhiteSpace(dto.Phone)
            ? dto.Phone.Trim()
            : client.Phone?.Trim() ?? string.Empty;

        if (effectivePhone.Length < 7 || !Invox.Infrastructure.Identity.PhoneIdentifierHelper.IsValidPhoneInput(effectivePhone))
        {
            throw new ArgumentException("A valid phone number is required to submit a project request.", nameof(dto.Phone));
        }

        var scopeValue = !string.IsNullOrWhiteSpace(dto.CustomServiceTitle)
            ? dto.CustomServiceTitle.Trim()
            : (!string.IsNullOrWhiteSpace(dto.ProjectScope) ? dto.ProjectScope.Trim() : dto.ProjectType.Trim());

        if (scopeValue.Length < 2)
        {
            scopeValue = "Custom Service";
        }

        var descriptionValue = !string.IsNullOrWhiteSpace(dto.ProjectDescription)
            ? dto.ProjectDescription.Trim()
            : (!string.IsNullOrWhiteSpace(dto.CustomServiceTitle)
                ? $"Client requested custom service: {dto.CustomServiceTitle.Trim()}"
                : $"Client portal request for service: {scopeValue}");

        if (descriptionValue.Length < 15)
        {
            descriptionValue = $"Client portal inquiry: {descriptionValue}".PadRight(15, '.');
        }

        var publicDto = new CreateProjectRequestDto
        {
            ProjectType = dto.ProjectType,
            ProjectScope = scopeValue,
            Complexity = string.IsNullOrWhiteSpace(dto.Complexity) ? "Intermediate" : dto.Complexity.Trim(),
            ProjectDescription = descriptionValue,
            SelectedFeatures = dto.SelectedFeatures ?? [],
            FullName = client.FullName,
            Email = client.Email,
            Phone = effectivePhone,
            CompanyName = client.CompanyName
        };

        return await _projectRequestService.CreateProjectRequestAsync(publicDto, cancellationToken);
    }

    public async Task<IReadOnlyList<ClientMessageDto>> GetMessagesAsync(
        Guid clientId,
        bool markAdminRepliesAsRead = true,
        CancellationToken cancellationToken = default)
    {
        var messages = await _context.ClientMessages
            .Where(m => m.ClientId == clientId)
            .OrderBy(m => m.CreatedAtUtc)
            .ToListAsync(cancellationToken);

        if (markAdminRepliesAsRead)
        {
            var unreadReplies = messages.Where(m => m.SenderRole == "Admin" && !m.IsReadByClient).ToList();
            if (unreadReplies.Count > 0)
            {
                foreach (var reply in unreadReplies)
                {
                    reply.MarkReadByClient();
                }

                await _context.SaveChangesAsync(cancellationToken);
            }
        }

        return messages.Select(m => new ClientMessageDto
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
        }).ToList();
    }

    public async Task<ClientMessageDto> SendMessageAsync(
        Guid clientId,
        SendClientMessageDto dto,
        CancellationToken cancellationToken = default)
    {
        var client = await _context.Clients
            .AsNoTracking()
            .FirstOrDefaultAsync(c => c.Id == clientId, cancellationToken)
            ?? throw new InvalidOperationException("Authenticated client record was not found.");

        Guid? validatedProjectId = null;
        if (dto.ProjectRequestId.HasValue)
        {
            var ownsProject = await _context.ProjectRequests
                .AnyAsync(r => r.Id == dto.ProjectRequestId.Value && r.ClientId == clientId, cancellationToken);

            if (!ownsProject)
            {
                throw new UnauthorizedAccessException("You cannot reference a project request that does not belong to your account.");
            }

            validatedProjectId = dto.ProjectRequestId.Value;
        }

        var message = new ClientMessage(
            clientId: clientId,
            senderRole: "Client",
            senderName: client.FullName,
            body: dto.Body,
            subject: dto.Subject,
            projectRequestId: validatedProjectId);

        var notification = new Notification(
            title: $"Client Portal Message: {client.FullName}",
            message: string.IsNullOrWhiteSpace(dto.Subject)
                ? dto.Body.Trim()[..Math.Min(dto.Body.Trim().Length, 160)]
                : $"{dto.Subject.Trim()}: {dto.Body.Trim()[..Math.Min(dto.Body.Trim().Length, 120)]}",
            notificationType: NotificationType.ClientMessageReceived,
            relatedEntityId: client.Id.ToString());

        _context.ClientMessages.Add(message);
        _context.Notifications.Add(notification);
        await _context.SaveChangesAsync(cancellationToken);

        _logger.LogInformation("Client {ClientId} sent portal message {MessageId}.", clientId, message.Id);

        await _notificationDispatcher.BroadcastContactMessageNotificationAsync(notification, cancellationToken);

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
