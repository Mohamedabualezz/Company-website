using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using Microsoft.AspNetCore.Mvc;

namespace Invox.API.Controllers;

/// <summary>
/// Base API controller defining standard routing and API controller conventions.
/// </summary>
[ApiController]
[Route("api/[controller]")]
public abstract class ApiControllerBase : ControllerBase
{
    /// <summary>
    /// Safely extracts the authenticated founder user ID from validated JWT claims.
    /// Never trusts client-supplied query/body parameters for founder identity.
    /// </summary>
    protected Guid? GetCurrentFounderId()
    {
        var userIdStr = User.FindFirstValue(ClaimTypes.NameIdentifier) 
            ?? User.FindFirstValue(JwtRegisteredClaimNames.Sub);

        return Guid.TryParse(userIdStr, out var id) ? id : null;
    }
}
