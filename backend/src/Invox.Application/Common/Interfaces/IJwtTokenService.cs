namespace Invox.Application.Common.Interfaces;

/// <summary>
/// Service responsible for minting secure, signed JSON Web Tokens for authenticated users.
/// </summary>
public interface IJwtTokenService
{
    (string Token, DateTime ExpiresAtUtc) GenerateToken(
        Guid userId,
        string email,
        string fullName,
        string role,
        bool mustChangePassword = false,
        string? securityStamp = null);
}
