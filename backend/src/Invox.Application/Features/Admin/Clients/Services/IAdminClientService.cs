using Invox.Application.Common.Models;
using Invox.Application.Features.Admin.Clients.Dtos;
using Invox.Application.Features.ClientPortal.Dtos;

namespace Invox.Application.Features.Admin.Clients.Services;

public interface IAdminClientService
{
    Task<PagedResult<AdminClientListDto>> GetClientsAsync(
        ClientFilterDto filter,
        CancellationToken cancellationToken = default);

    Task<AdminClientDetailDto?> GetClientByIdAsync(
        Guid id,
        CancellationToken cancellationToken = default);

    Task<AdminClientListDto?> GetClientSummaryAsync(
        Guid id,
        CancellationToken cancellationToken = default);

    Task<AdminClientNoteDto?> AddNoteAsync(
        Guid clientId,
        CreateClientNoteDto dto,
        string? authorEmail,
        CancellationToken cancellationToken = default);

    Task<AdminClientDetailDto?> UpdateClientAsync(
        Guid id,
        UpdateClientDto dto,
        CancellationToken cancellationToken = default);

    Task<bool> DeleteClientAsync(
        Guid id,
        CancellationToken cancellationToken = default);

    Task<AdminClientDetailDto?> MergeClientsAsync(
        Guid sourceClientId,
        Guid targetClientId,
        CancellationToken cancellationToken = default);

    Task<ClientMessageDto?> ReplyToClientAsync(
        Guid clientId,
        SendClientMessageDto dto,
        string? adminName,
        CancellationToken cancellationToken = default);
}
