using System.ComponentModel.DataAnnotations;
using Invox.Application.Common.Models;

namespace Invox.Application.Features.ClientPortal.Dtos;

public class ClientAuthConfigDto
{
    public bool GoogleEnabled { get; init; }
    public string? GoogleClientId { get; init; }
}

public class ClientRegisterRequest
{
    [Required(ErrorMessage = "Full name is required.")]
    [MinLength(2)]
    [MaxLength(150)]
    public string FullName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Email address is required.")]
    [EmailAddress(ErrorMessage = "Please enter a valid email address.")]
    [MaxLength(256)]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "Phone number is required.")]
    [MinLength(7)]
    [MaxLength(32)]
    public string Phone { get; set; } = string.Empty;

    [MaxLength(150)]
    public string? CompanyName { get; set; }

    [Required(ErrorMessage = "Password is required.")]
    [MinLength(6, ErrorMessage = "Password must be at least 6 characters.")]
    [MaxLength(100)]
    public string Password { get; set; } = string.Empty;
}

public class ClientLoginRequest
{
    /// <summary>
    /// Email address or registered phone number.
    /// </summary>
    public string? Identifier { get; set; }

    /// <summary>
    /// Legacy alias for Identifier kept for backward compatibility.
    /// </summary>
    public string? Email { get; set; }

    [Required(ErrorMessage = "Password is required.")]
    [MaxLength(128)]
    public string Password { get; set; } = string.Empty;

    public string ResolveIdentifier()
        => !string.IsNullOrWhiteSpace(Identifier) ? Identifier.Trim() : (Email?.Trim() ?? string.Empty);
}

public class ClientGoogleAuthRequest
{
    [Required(ErrorMessage = "Google ID token is required.")]
    public string IdToken { get; set; } = string.Empty;
}

public class ClientProfileDto
{
    public Guid ClientId { get; init; }
    public Guid UserId { get; init; }
    public string FullName { get; init; } = string.Empty;
    public string Email { get; init; } = string.Empty;
    public string Phone { get; init; } = string.Empty;
    public string? CompanyName { get; init; }
    public string? AvatarUrl { get; init; }
    public bool HasPassword { get; init; }
    public bool EmailConfirmed { get; init; }
    public bool HasPendingHistoryLink { get; init; }
    public int UnreadMessagesCount { get; init; }
    public DateTime CreatedAtUtc { get; init; }
}

public class ClientAuthResponse
{
    public string AccessToken { get; init; } = string.Empty;
    public string TokenType { get; init; } = "Bearer";
    public DateTime ExpiresAtUtc { get; init; }
    public ClientProfileDto Profile { get; init; } = new();
}

public class UnifiedLoginResponse
{
    public string AccountType { get; init; } = "Client";
    public AuthResponse? FounderAuth { get; init; }
    public ClientAuthResponse? ClientAuth { get; init; }
}

public class UpdateClientProfileDto
{
    [Required(ErrorMessage = "Full name is required.")]
    [MinLength(2)]
    [MaxLength(150)]
    public string FullName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Phone number is required.")]
    [MinLength(7)]
    [MaxLength(32)]
    public string Phone { get; set; } = string.Empty;

    [MaxLength(150)]
    public string? CompanyName { get; set; }
}

public class ClientChangePasswordRequest
{
    public string? CurrentPassword { get; set; }

    [Required(ErrorMessage = "New password is required.")]
    [MinLength(6, ErrorMessage = "Password must be at least 6 characters.")]
    [MaxLength(100)]
    public string NewPassword { get; set; } = string.Empty;
}

public class ClientProjectSummaryDto
{
    public Guid Id { get; init; }
    public string ReferenceNumber { get; init; } = string.Empty;
    public string ProjectType { get; init; } = string.Empty;
    public string ProjectScope { get; init; } = string.Empty;
    public string Complexity { get; init; } = string.Empty;
    public string ProjectDescription { get; init; } = string.Empty;
    public IReadOnlyList<string> SelectedFeatures { get; init; } = [];
    public string Status { get; init; } = string.Empty;
    public DateTime CreatedAtUtc { get; init; }
    public DateTime? UpdatedAtUtc { get; init; }
}

public class CreateClientProjectRequestDto
{
    [Required(ErrorMessage = "Project type is required.")]
    [MaxLength(64)]
    public string ProjectType { get; set; } = string.Empty;

    [MaxLength(128)]
    public string? ProjectScope { get; set; }

    [MaxLength(32)]
    public string? Complexity { get; set; }

    [MaxLength(4000)]
    public string? ProjectDescription { get; set; }

    [MaxLength(200)]
    public string? CustomServiceTitle { get; set; }

    public List<string> SelectedFeatures { get; set; } = [];

    [MaxLength(32)]
    public string? Phone { get; set; }
}

public class ClientMessageDto
{
    public Guid Id { get; init; }
    public Guid ClientId { get; init; }
    public Guid? ProjectRequestId { get; init; }
    public string SenderRole { get; init; } = string.Empty;
    public string SenderName { get; init; } = string.Empty;
    public string? Subject { get; init; }
    public string Body { get; init; } = string.Empty;
    public bool IsReadByAdmin { get; init; }
    public bool IsReadByClient { get; init; }
    public DateTime CreatedAtUtc { get; init; }
}

public class SendClientMessageDto
{
    [MaxLength(200)]
    public string? Subject { get; set; }

    [Required(ErrorMessage = "Message body is required.")]
    [MinLength(2, ErrorMessage = "Message is too short.")]
    [MaxLength(4000)]
    public string Body { get; set; } = string.Empty;

    public Guid? ProjectRequestId { get; set; }
}
