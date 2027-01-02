using Invox.Application.Features.Founders.Dtos;
using Invox.Application.Features.Founders.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Invox.API.Controllers;

/// <summary>
/// Public endpoint for retrieving published founder profiles shown on the "Founders" page.
/// </summary>
[Route("api/founders")]
[AllowAnonymous]
public class FoundersController : ApiControllerBase
{
    private readonly IFounderProfileService _service;

    public FoundersController(IFounderProfileService service)
    {
        _service = service;
    }

    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyList<FounderProfileDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetPublished(CancellationToken cancellationToken)
    {
        Response.Headers.CacheControl = "no-store, no-cache, must-revalidate";
        return Ok(await _service.GetPublishedAsync(cancellationToken));
    }
}
