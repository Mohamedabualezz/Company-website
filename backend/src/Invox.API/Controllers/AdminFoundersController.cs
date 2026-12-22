using Invox.Application.Features.Founders.Dtos;
using Invox.Application.Features.Founders.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Invox.API.Controllers;

/// <summary>
/// Founder administrative endpoints for managing public founder profiles, photos, education, portfolio links, and contacts.
/// </summary>
[Route("api/admin/founders")]
[Authorize(Policy = "FounderPolicy")]
public class AdminFoundersController : ApiControllerBase
{
    private readonly IFounderProfileService _service;
    private readonly IWebHostEnvironment _environment;

    public AdminFoundersController(
        IFounderProfileService service,
        IWebHostEnvironment environment)
    {
        _service = service;
        _environment = environment;
    }

    [HttpPost("upload-photo")]
    [Consumes("multipart/form-data")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> UploadPhoto(IFormFile file, CancellationToken cancellationToken)
    {
        if (file == null || file.Length == 0)
        {
            return BadRequest(new { message = "No photo file was provided." });
        }

        const long maxFileSize = 5 * 1024 * 1024;
        if (file.Length > maxFileSize)
        {
            return BadRequest(new { message = "Photo file size exceeds the 5 MB limit." });
        }

        var ext = Path.GetExtension(file.FileName ?? string.Empty).ToLowerInvariant();
        var allowedExtensions = new[] { ".jpg", ".jpeg", ".png", ".webp" };
        if (!allowedExtensions.Contains(ext))
        {
            return BadRequest(new { message = $"Invalid file format '{ext}'. Allowed formats: JPG, PNG, WEBP." });
        }

        var allowedMimes = new[] { "image/jpeg", "image/jpg", "image/png", "image/x-png", "image/webp" };
        var contentType = (file.ContentType ?? string.Empty).ToLowerInvariant();
        if (!allowedMimes.Contains(contentType))
        {
            return BadRequest(new { message = "Invalid content type. Must be JPG, PNG, or WEBP." });
        }

        using (var stream = file.OpenReadStream())
        {
            var header = new byte[12];
            var totalRead = 0;
            while (totalRead < header.Length)
            {
                var read = await stream.ReadAsync(header.AsMemory(totalRead, header.Length - totalRead), cancellationToken);
                if (read == 0) break;
                totalRead += read;
            }
            if (totalRead < 4 || !IsValidImageHeader(header, ext))
            {
                return BadRequest(new { message = "File content signature does not match a valid image." });
            }
        }

        var webRoot = _environment.WebRootPath ?? Path.Combine(Directory.GetCurrentDirectory(), "wwwroot");
        var uploadsDir = Path.Combine(webRoot, "uploads", "founders");
        Directory.CreateDirectory(uploadsDir);

        var safeFileName = $"founder_{DateTime.UtcNow:yyyyMMdd_HHmmss}_{Guid.NewGuid():N}{ext}";
        var destinationPath = Path.Combine(uploadsDir, safeFileName);

        await using (var destStream = new FileStream(destinationPath, FileMode.Create))
        {
            await file.CopyToAsync(destStream, cancellationToken);
        }

        var relativeUrl = $"/uploads/founders/{safeFileName}";
        var request = HttpContext.Request;
        var fullUrl = $"{request.Scheme}://{request.Host}{relativeUrl}";

        return Ok(new { photoUrl = fullUrl, relativeUrl, fileName = safeFileName });
    }

    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyList<FounderProfileDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAll(CancellationToken cancellationToken)
    {
        return Ok(await _service.GetAllAdminAsync(cancellationToken));
    }

    [HttpPost]
    [ProducesResponseType(typeof(FounderProfileDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Create([FromBody] UpsertFounderProfileDto dto, CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        try
        {
            var created = await _service.CreateAsync(dto, cancellationToken);
            return StatusCode(StatusCodes.Status201Created, created);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpPut("{id:guid}")]
    [ProducesResponseType(typeof(FounderProfileDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Update(Guid id, [FromBody] UpsertFounderProfileDto dto, CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        try
        {
            var existing = await _service.GetByIdAsync(id, cancellationToken);
            var updated = await _service.UpdateAsync(id, dto, cancellationToken);
            if (updated == null)
            {
                return NotFound();
            }

            if (!string.Equals(existing?.PhotoUrl, updated.PhotoUrl, StringComparison.OrdinalIgnoreCase))
            {
                TryDeleteLocalPhoto(existing?.PhotoUrl);
            }

            return Ok(updated);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpDelete("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken)
    {
        var existing = await _service.GetByIdAsync(id, cancellationToken);
        var deleted = await _service.DeleteAsync(id, cancellationToken);
        if (!deleted)
        {
            return NotFound();
        }

        TryDeleteLocalPhoto(existing?.PhotoUrl);
        return NoContent();
    }

    private void TryDeleteLocalPhoto(string? photoUrl)
    {
        if (string.IsNullOrWhiteSpace(photoUrl) || !photoUrl.Contains("/uploads/founders/", StringComparison.OrdinalIgnoreCase))
        {
            return;
        }

        try
        {
            var pathPart = Uri.TryCreate(photoUrl, UriKind.Absolute, out var uri) ? uri.AbsolutePath : photoUrl;
            var fileName = Path.GetFileName(pathPart);
            if (!string.IsNullOrWhiteSpace(fileName) && fileName.StartsWith("founder_", StringComparison.OrdinalIgnoreCase))
            {
                var webRoot = _environment.WebRootPath ?? Path.Combine(Directory.GetCurrentDirectory(), "wwwroot");
                var fullPath = Path.Combine(webRoot, "uploads", "founders", fileName);
                if (System.IO.File.Exists(fullPath))
                {
                    System.IO.File.Delete(fullPath);
                }
            }
        }
        catch
        {
            // Non-fatal cleanup
        }
    }

    private static bool IsValidImageHeader(byte[] header, string ext)
    {
        return ext switch
        {
            ".jpg" or ".jpeg" => header[0] == 0xFF && header[1] == 0xD8 && header[2] == 0xFF,
            ".png" => header[0] == 0x89 && header[1] == 0x50 && header[2] == 0x4E && header[3] == 0x47,
            ".webp" => header.Length >= 12 &&
                       header[0] == 0x52 && header[1] == 0x49 && header[2] == 0x46 && header[3] == 0x46 &&
                       header[8] == 0x57 && header[9] == 0x45 && header[10] == 0x42 && header[11] == 0x50,
            _ => false
        };
    }
}
