namespace Invox.Application.Features.Admin.ProjectRequests.Dtos;

public class AdminProjectRequestDto
{
    public Guid Id { get; init; }
    public string ReferenceNumber { get; init; } = string.Empty;
    public string ProjectType { get; init; } = string.Empty;
    public string ProjectScope { get; init; } = string.Empty;
    public string Complexity { get; init; } = string.Empty;
    public string ProjectDescription { get; init; } = string.Empty;
    public IReadOnlyList<string> SelectedFeatures { get; init; } = [];
    public string FullName { get; init; } = string.Empty;
    public string? CompanyName { get; init; }
    public string Email { get; init; } = string.Empty;
    public string Phone { get; init; } = string.Empty;
    public string Status { get; init; } = string.Empty;
    public Guid? ClientId { get; init; }
    public bool IsReturningClient { get; init; }
    public DateTime CreatedAtUtc { get; init; }
    public DateTime? UpdatedAtUtc { get; init; }
}
