using Invox.Application.Common.Models;
using Invox.Application.Features.Admin.ContactMessages.Dtos;

namespace Invox.Application.Features.Admin.ContactMessages.Services;

public interface IAdminContactMessageService
{
    Task<PagedResult<AdminContactMessageDto>> GetContactMessagesAsync(
        ContactMessageFilterDto filter,
        CancellationToken cancellationToken = default);

    Task<AdminContactMessageDto?> GetContactMessageByIdAsync(
        Guid id,
        CancellationToken cancellationToken = default);

    Task<AdminContactMessageDto?> UpdateStatusAsync(
        Guid id,
        string newStatus,
        CancellationToken cancellationToken = default);
}
