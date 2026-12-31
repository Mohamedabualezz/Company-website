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
    [ResponseCache(Duration = 60)]
    [ProducesResponseType(typeof(IReadOnlyList<PartnerDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetPublishedPartners(CancellationToken cancellationToken)
    {
        var list = await _service.GetPublishedAsync(cancellationToken);
        return Ok(list);
    }
}
