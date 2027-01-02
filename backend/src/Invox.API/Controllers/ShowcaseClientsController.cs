using Invox.Application.Features.ShowcaseClients.Dtos;
using Invox.Application.Features.ShowcaseClients.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Invox.API.Controllers;

/// <summary>
/// Public read-only endpoint for the "Our Clients" showcase page.
/// </summary>
[Route("api/clients")]
public class ShowcaseClientsController : ApiControllerBase
{
    private readonly IShowcaseClientService _service;

    public ShowcaseClientsController(IShowcaseClientService service)
    {
        _service = service;
    }

    [HttpGet]
    [AllowAnonymous]
    [ProducesResponseType(typeof(IReadOnlyList<ShowcaseClientDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetPublishedClients(CancellationToken cancellationToken)
    {
        Response.Headers.CacheControl = "no-store, no-cache, must-revalidate";
        var list = await _service.GetPublishedAsync(cancellationToken);
        return Ok(list);
    }
}
