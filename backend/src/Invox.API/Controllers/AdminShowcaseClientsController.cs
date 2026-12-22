using Invox.Application.Features.ShowcaseClients.Dtos;
using Invox.Application.Features.ShowcaseClients.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Invox.API.Controllers;

/// <summary>
/// Founder administrative endpoints for managing the public "Our Clients" showcase page.
/// </summary>
[Route("api/admin/showcase-clients")]
[Authorize(Policy = "FounderPolicy")]
public class AdminShowcaseClientsController : ApiControllerBase
{
    private readonly IShowcaseClientService _service;
    private readonly IWebHostEnvironment _environment;

    public AdminShowcaseClientsController(
        IShowcaseClientService service,
        IWebHostEnvironment environment)
    {
        _service = service;
        _environment = environment;
    }

    [HttpPost("upload-logo")]
    [Consumes("multipart/form-data")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> UploadLogo(IFormFile file, CancellationToken cancellationToken)
    {
        if (file == null || file.Length == 0)
        {
            return BadRequest(new { message = "No logo file was provided." });
        }

        const long maxFileSize = 5 * 1024 * 1024;
        if (file.Length > maxFileSize)
        {
            return BadRequest(new { message = "Logo file size exceeds the 5 MB limit." });
        }

        var ext = Path.GetExtension(file.FileName).ToLowerInvariant();
        var allowedExtensions = new[] { ".jpg", ".jpeg", ".png", ".webp", ".svg" };
        if (!allowedExtensions.Contains(ext))
        {
            return BadRequest(new { message = $"Invalid file format '{ext}'. Allowed formats: JPG, PNG, WEBP, SVG." });
        }

        if (ext != ".svg")
        {
            var allowedMimes = new[] { "image/jpeg", "image/jpg", "image/png", "image/x-png", "image/webp" };
            if (!string.IsNullOrWhiteSpace(file.ContentType) && !allowedMimes.Contains(file.ContentType.ToLowerInvariant()))
            {
                return BadRequest(new { message = "Invalid content type. Must be JPG, PNG, WEBP, or SVG." });
            }

            using var stream = file.OpenReadStream();
            var header = new byte[12];
            var bytesRead = await stream.ReadAsync(header, 0, header.Length, cancellationToken);
            if (bytesRead < 4 || !IsValidImageHeader(header, ext))
            {
                return BadRequest(new { message = "File content signature does not match a valid image." });
            }
        }
        else
        {
            using var reader = new StreamReader(file.OpenReadStream());
            var svgSnippet = await reader.ReadToEndAsync(cancellationToken);
            if (!svgSnippet.Contains("<svg", StringComparison.OrdinalIgnoreCase) ||
                svgSnippet.Contains("<script", StringComparison.OrdinalIgnoreCase))
            {
                return BadRequest(new { message = "Invalid or unsafe SVG logo file." });
            }
        }

        var webRoot = _environment.WebRootPath ?? Path.Combine(Directory.GetCurrentDirectory(), "wwwroot");
        var uploadsDir = Path.Combine(webRoot, "uploads", "clients");
        Directory.CreateDirectory(uploadsDir);

        var safeFileName = $"client_{DateTime.UtcNow:yyyyMMdd_HHmmss}_{Guid.NewGuid():N}{ext}";
        var destinationPath = Path.Combine(uploadsDir, safeFileName);

        await using (var destStream = new FileStream(destinationPath, FileMode.Create))
        {
            await file.CopyToAsync(destStream, cancellationToken);
        }

        var relativeUrl = $"/uploads/clients/{safeFileName}";
        var request = HttpContext.Request;
        var fullUrl = $"{request.Scheme}://{request.Host}{relativeUrl}";

        return Ok(new { logoUrl = fullUrl, relativeUrl, fileName = safeFileName });
    }

    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyList<ShowcaseClientDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAll(CancellationToken cancellationToken)
    {
        return Ok(await _service.GetAllAdminAsync(cancellationToken));
    }

    [HttpPost]
    [ProducesResponseType(typeof(ShowcaseClientDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Create([FromBody] UpsertShowcaseClientDto dto, CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        var created = await _service.CreateAsync(dto, cancellationToken);
        return StatusCode(StatusCodes.Status201Created, created);
    }

    [HttpPut("{id:guid}")]
    [ProducesResponseType(typeof(ShowcaseClientDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Update(Guid id, [FromBody] UpsertShowcaseClientDto dto, CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        var updated = await _service.UpdateAsync(id, dto, cancellationToken);
        return updated == null ? NotFound() : Ok(updated);
    }

    [HttpDelete("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken)
    {
        var deleted = await _service.DeleteAsync(id, cancellationToken);
        return deleted ? NoContent() : NotFound();
    }

    private static bool IsValidImageHeader(byte[] header, string ext)
    {
        if (header.Length < 4) return false;
        if (ext is ".jpg" or ".jpeg") return header[0] == 0xFF && header[1] == 0xD8 && header[2] == 0xFF;
        if (ext == ".png") return header[0] == 0x89 && header[1] == 0x50 && header[2] == 0x4E && header[3] == 0x47;
        if (ext == ".webp")
        {
            return header.Length >= 12 &&
                   header[0] == 0x52 && header[1] == 0x49 && header[2] == 0x46 && header[3] == 0x46 &&
                   header[8] == 0x57 && header[9] == 0x45 && header[10] == 0x42 && header[11] == 0x50;
        }
        return false;
    }
}
