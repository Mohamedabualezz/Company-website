using Invox.Application.Features.Contact.Dtos;

namespace Invox.Application.Features.Contact.Services;

/// <summary>
/// Service interface handling the business logic and persistence for Contact page submissions.
/// </summary>
public interface IContactMessageService
{
    Task<ContactMessageResponseDto> CreateContactMessageAsync(
        CreateContactMessageDto dto,
        CancellationToken cancellationToken = default);
}
