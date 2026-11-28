using Invox.Domain.Common;
using Invox.Domain.Enums;

namespace Invox.Domain.Entities;

/// <summary>
/// Represents a customer project inquiry submitted through the interactive Project Builder wizard.
/// </summary>
public class ProjectRequest : BaseEntity, IAggregateRoot
{
    public string ReferenceNumber { get; private set; } = string.Empty;
    public string ProjectType { get; private set; } = string.Empty;
    public string ProjectScope { get; private set; } = string.Empty;
    public ProjectComplexity Complexity { get; private set; } = ProjectComplexity.Intermediate;
    public string ProjectDescription { get; private set; } = string.Empty;
    public List<string> SelectedFeatures { get; private set; } = [];
    public string FullName { get; private set; } = string.Empty;
    public string? CompanyName { get; private set; }
    public string Email { get; private set; } = string.Empty;
    public string Phone { get; private set; } = string.Empty;
    public ProjectRequestStatus Status { get; private set; } = ProjectRequestStatus.New;

    // Client Relationship & Status Tracking
    public Guid? ClientId { get; private set; }
    public Client? Client { get; private set; }
    public bool IsReturningClient { get; private set; }

    // Required for EF Core
    private ProjectRequest() { }

    public ProjectRequest(
        string referenceNumber,
        string projectType,
        string projectScope,
        ProjectComplexity complexity,
        string projectDescription,
        IEnumerable<string> selectedFeatures,
        string fullName,
        string email,
        string phone,
        string? companyName = null,
        Guid? clientId = null,
        bool isReturningClient = false)
    {
        ReferenceNumber = referenceNumber;
        ProjectType = projectType;
        ProjectScope = projectScope;
        Complexity = complexity;
        ProjectDescription = projectDescription;
        SelectedFeatures = selectedFeatures?.ToList() ?? [];
        FullName = fullName;
        Email = email;
        Phone = phone;
        CompanyName = companyName;
        Status = ProjectRequestStatus.New;
        ClientId = clientId;
        IsReturningClient = isReturningClient;
        CreatedAtUtc = DateTime.UtcNow;
    }

    public void UpdateStatus(ProjectRequestStatus newStatus)
    {
        Status = newStatus;
        UpdatedAtUtc = DateTime.UtcNow;
    }

    public void LinkToClient(Guid clientId, bool isReturningClient)
    {
        ClientId = clientId;
        IsReturningClient = isReturningClient;
        UpdatedAtUtc = DateTime.UtcNow;
    }
}
