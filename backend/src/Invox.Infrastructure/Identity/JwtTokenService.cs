using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Invox.Application.Common.Interfaces;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;

namespace Invox.Infrastructure.Identity;

public class JwtTokenService : IJwtTokenService
{
    private readonly IConfiguration _configuration;
    private readonly IDateTimeProvider _dateTimeProvider;

    public JwtTokenService(IConfiguration configuration, IDateTimeProvider dateTimeProvider)
    {
        _configuration = configuration;
        _dateTimeProvider = dateTimeProvider;
    }

    public (string Token, DateTime ExpiresAtUtc) GenerateToken(
        Guid userId,
        string email,
        string fullName,
        string role,
        bool mustChangePassword = false,
        string? securityStamp = null)
    {
        var secretKey = _configuration["Jwt:SecretKey"];
        if (string.IsNullOrWhiteSpace(secretKey))
        {
            secretKey = _configuration["SESSION_SECRET"];
        }
        if (string.IsNullOrWhiteSpace(secretKey) || secretKey.Length < 32)
        {
            throw new InvalidOperationException(
                "JWT signing key 'Jwt:SecretKey' (or 'SESSION_SECRET') is missing or too short. It must be at least 32 characters (256 bits).");
        }

        var issuer = _configuration["Jwt:Issuer"] ?? "https://localhost:7140";
        var audience = _configuration["Jwt:Audience"] ?? "http://localhost:4200";

        var expirationMinutesStr = _configuration["Jwt:AccessTokenExpirationMinutes"];
        var expirationMinutes = int.TryParse(expirationMinutesStr, out var parsedMinutes) && parsedMinutes > 0
            ? parsedMinutes
            : 60;

        var now = _dateTimeProvider.UtcNow;
        var expiresAtUtc = now.AddMinutes(expirationMinutes);

        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secretKey));
        var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var claims = new List<Claim>
        {
            new(JwtRegisteredClaimNames.Sub, userId.ToString()),
            new(ClaimTypes.NameIdentifier, userId.ToString()),
            new(JwtRegisteredClaimNames.Email, email),
            new(ClaimTypes.Email, email),
            new(ClaimTypes.Name, fullName),
            new(ClaimTypes.Role, role),
            new("must_change_password", mustChangePassword ? "true" : "false"),
            new(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
        };

        if (!string.IsNullOrWhiteSpace(securityStamp))
        {
            claims.Add(new Claim("sec_stamp", securityStamp));
        }

        var tokenDescriptor = new SecurityTokenDescriptor
        {
            Subject = new ClaimsIdentity(claims),
            NotBefore = now,
            IssuedAt = now,
            Expires = expiresAtUtc,
            Issuer = issuer,
            Audience = audience,
            SigningCredentials = credentials
        };

        var tokenHandler = new JwtSecurityTokenHandler();
        var securityToken = tokenHandler.CreateToken(tokenDescriptor);
        var tokenString = tokenHandler.WriteToken(securityToken);

        return (tokenString, expiresAtUtc);
    }
}
