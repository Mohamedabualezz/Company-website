using Invox.Application.Features.ClientPortal.Dtos;
using Invox.Application.Features.ProjectRequests.Dtos;

namespace Invox.Application.Features.ClientPortal.Services;

public interface IClientPortalService
{
    Task<ClientProfileDto?> GetProfileAsync(
        Guid clientId,
        Guid userId,
        bool hasPassword,
        CancellationToken cancellationToken = default);

    Task<ClientProfileDto?> UpdateProfileAsync(
        Guid clientId,
        Guid userId,
        bool hasPassword,
        UpdateClientProfileDto dto,
        CancellationToken cancellationToken = default);

    Task<string?> UpdateAvatarAsync(
        Guid clientId,
        string? avatarUrl,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<ClientProjectSummaryDto>> GetProjectsAsync(
        Guid clientId,
        CancellationToken cancellationToken = default);

    Task<ProjectRequestResponseDto> CreateProjectRequestAsync(
        Guid clientId,
        CreateClientProjectRequestDto dto,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<ClientMessageDto>> GetMessagesAsync(
        Guid clientId,
        bool markAdminRepliesAsRead = true,
        CancellationToken cancellationToken = default);

    Task<ClientMessageDto> SendMessageAsync(
        Guid clientId,
        SendClientMessageDto dto,
        CancellationToken cancellationToken = default);
}
