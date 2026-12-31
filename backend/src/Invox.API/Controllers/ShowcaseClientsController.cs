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
    [ResponseCache(Duration = 60)]
    [ProducesResponseType(typeof(IReadOnlyList<ShowcaseClientDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetPublishedClients(CancellationToken cancellationToken)
    {
        var list = await _service.GetPublishedAsync(cancellationToken);
        return Ok(list);
    }
}
