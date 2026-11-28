namespace Invox.Application.Features.Admin.Clients.Dtos;

public class AdminClientRequestSummaryDto
{
    public Guid Id { get; init; }
    public string ReferenceNumber { get; init; } = string.Empty;
    public string ProjectType { get; init; } = string.Empty;
    public string ProjectScope { get; init; } = string.Empty;
    public string Complexity { get; init; } = string.Empty;
    public string Status { get; init; } = string.Empty;
    public bool IsReturningClient { get; init; }
    public DateTime CreatedAtUtc { get; init; }
}
