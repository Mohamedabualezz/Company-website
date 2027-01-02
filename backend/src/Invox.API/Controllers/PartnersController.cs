using Invox.Application.Features.Partners.Dtos;
using Invox.Application.Features.Partners.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Invox.API.Controllers;

/// <summary>
/// Public read-only endpoint for the home page "Our Partners" 3D showcase.
/// </summary>
[Route("api/partners")]
public class PartnersController : ApiControllerBase
{
    private readonly IPartnerService _service;

    public PartnersController(IPartnerService service)
    {
        _service = service;
    }

    [HttpGet]
    [AllowAnonymous]
    [ProducesResponseType(typeof(IReadOnlyList<PartnerDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetPublishedPartners(CancellationToken cancellationToken)
    {
        Response.Headers.CacheControl = "no-store, no-cache, must-revalidate";
        var list = await _service.GetPublishedAsync(cancellationToken);
        return Ok(list);
    }
}
