using Invox.Application.Features.ClientPortal.Dtos;

namespace Invox.Application.Features.Admin.Clients.Dtos;

public class AdminClientDetailDto
{
    public Guid Id { get; init; }
    public string FullName { get; init; } = string.Empty;
    public string Email { get; init; } = string.Empty;
    public string Phone { get; init; } = string.Empty;
    public string? CompanyName { get; init; }
    public string? AvatarUrl { get; init; }
    public int TotalRequests { get; init; }
    public int UnreadMessagesCount { get; init; }
    public bool IsReturning { get; init; }
    public string ClientType => IsReturning ? "Returning Client" : "New Client";
    public DateTime CreatedAtUtc { get; init; }
    public IReadOnlyList<AdminClientRequestSummaryDto> Requests { get; init; } = [];
    public IReadOnlyList<AdminClientNoteDto> Notes { get; init; } = [];
    public IReadOnlyList<ClientMessageDto> Messages { get; init; } = [];
}
