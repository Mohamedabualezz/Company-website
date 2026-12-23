using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Invox.Application.Common.Constants;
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
        var secretKey = DependencyInjection.ResolveFirstNonEmpty(_configuration, "SESSION_SECRET", "Jwt:SecretKey");
        if (string.IsNullOrWhiteSpace(secretKey) || secretKey.Length < 32)
        {
            throw new InvalidOperationException(
                "Missing required secret 'SESSION_SECRET' (or 'Jwt:SecretKey'). It must be at least 32 characters.");
        }

        var isDev = string.Equals(_configuration["ASPNETCORE_ENVIRONMENT"], "Development", StringComparison.OrdinalIgnoreCase);
        var issuer = DependencyInjection.ResolveFirstNonEmpty(_configuration, "API_URL", "App:ApiUrl", "Jwt:Issuer")?.TrimEnd('/')
            ?? AppConfig.Urls.GetApiUrl(isProduction: !isDev);
        var audience = DependencyInjection.ResolveFirstNonEmpty(_configuration, "APP_URL", "App:FrontendUrl", "Jwt:Audience")?.TrimEnd('/')
            ?? AppConfig.Urls.GetFrontendUrl(isProduction: !isDev);

        var now = _dateTimeProvider.UtcNow;
        var expiresAtUtc = now.AddMinutes(AppConfig.Auth.AccessTokenExpirationMinutes);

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
