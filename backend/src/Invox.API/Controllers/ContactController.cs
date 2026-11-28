using Invox.Application.Features.Contact.Dtos;
using Invox.Application.Features.Contact.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace Invox.API.Controllers;

/// <summary>
/// Public endpoint for direct visitor communications submitted through the Contact page form.
/// </summary>
[Route("api/contact")]
public class ContactController : ApiControllerBase
{
    private readonly IContactMessageService _contactMessageService;
    private readonly ILogger<ContactController> _logger;

    public ContactController(
        IContactMessageService contactMessageService,
        ILogger<ContactController> logger)
    {
        _contactMessageService = contactMessageService;
        _logger = logger;
    }

    /// <summary>
    /// Submits a contact inquiry message.
    /// </summary>
    /// <param name="dto">Contact message payload including sender details, subject, and message content.</param>
    /// <param name="cancellationToken">Request cancellation token.</param>
    /// <returns>Created response confirming receipt of the message.</returns>
    [HttpPost]
    [AllowAnonymous]
    [EnableRateLimiting("public-submissions")]
    [ProducesResponseType(typeof(ContactMessageResponseDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status429TooManyRequests)]
    public async Task<IActionResult> CreateContactMessage(
        [FromBody] CreateContactMessageDto dto,
        CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        var result = await _contactMessageService.CreateContactMessageAsync(dto, cancellationToken);

        _logger.LogInformation("Public ContactMessage created with Id {Id}", result.Id);

        return StatusCode(StatusCodes.Status201Created, result);
    }
}
