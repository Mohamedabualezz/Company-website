using System.ComponentModel.DataAnnotations;

namespace Invox.Application.Common.Models;

/// <summary>
/// Credential payload submitted to authenticate a founder administrator.
/// </summary>
public class LoginRequest
{
    [Required]
    [EmailAddress]
    public string Email { get; set; } = string.Empty;

    [Required]
    public string Password { get; set; } = string.Empty;
}
