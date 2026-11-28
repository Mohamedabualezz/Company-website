namespace Invox.Application.Common.Models;

/// <summary>
/// Successful authentication response containing JWT bearer token and public user profile.
/// </summary>
public class AuthResponse
{
    public string AccessToken { get; set; } = string.Empty;
    public string TokenType { get; set; } = "Bearer";
    public DateTime ExpiresAtUtc { get; set; }
    public UserInfo User { get; set; } = new();
}
