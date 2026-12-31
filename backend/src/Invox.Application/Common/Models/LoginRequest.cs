using System.ComponentModel.DataAnnotations;

namespace Invox.Application.Common.Models;

/// <summary>
/// Credential payload submitted to authenticate a founder administrator by email or phone number.
/// </summary>
public class LoginRequest
{
    /// <summary>
    /// Email address or registered phone number.
    /// </summary>
    public string? Identifier { get; set; }

    /// <summary>
    /// Legacy alias for Identifier kept for backward compatibility.
    /// </summary>
    public string? Email { get; set; }

    [Required]
    [MaxLength(128)]
    public string Password { get; set; } = string.Empty;

    public string ResolveIdentifier()
        => !string.IsNullOrWhiteSpace(Identifier) ? Identifier.Trim() : (Email?.Trim() ?? string.Empty);
}
