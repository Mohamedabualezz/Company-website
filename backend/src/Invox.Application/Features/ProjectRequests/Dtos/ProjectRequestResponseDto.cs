namespace Invox.Application.Features.ProjectRequests.Dtos;

/// <summary>
/// Confirmation response returned to the client upon successful submission of a Project Builder inquiry.
/// </summary>
public class ProjectRequestResponseDto
{
    public string ReferenceNumber { get; set; } = string.Empty;
    public string Status { get; set; } = "New";
    public DateTime SubmittedAtUtc { get; set; }
    public string Message { get; set; } = "Your project request has been submitted successfully.";
}
