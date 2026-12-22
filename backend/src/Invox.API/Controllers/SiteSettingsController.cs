using Invox.Application.Features.SiteSettings.Dtos;
using Invox.Application.Features.SiteSettings.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Invox.API.Controllers;

/// <summary>
/// Public and founder-admin endpoints for managing direct-inquiry contact info, social links, and home hero section.
/// </summary>
[ApiController]
public class SiteSettingsController : ControllerBase
{
    private readonly ISiteContactSettingsService _service;
    private readonly ISiteHeroSettingsService _heroService;
    private readonly IWebHostEnvironment _environment;

    public SiteSettingsController(
        ISiteContactSettingsService service,
        ISiteHeroSettingsService heroService,
        IWebHostEnvironment environment)
    {
        _service = service;
        _heroService = heroService;
        _environment = environment;
    }

    [HttpGet("api/site-settings/contact")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(SiteContactSettingsDto), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetContactSettings(CancellationToken cancellationToken)
    {
        var result = await _service.GetAsync(cancellationToken);
        return Ok(result);
    }

    [HttpPut("api/admin/site-settings/contact")]
    [Authorize(Policy = "FounderPolicy")]
    [ProducesResponseType(typeof(SiteContactSettingsDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> UpdateContactSettings(
        [FromBody] UpdateSiteContactSettingsDto dto,
        CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        try
        {
            var updated = await _service.UpdateAsync(dto, cancellationToken);
            return Ok(updated);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpGet("api/site-settings/hero")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(SiteHeroSettingsDto), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetHeroSettings(CancellationToken cancellationToken)
    {
        var result = await _heroService.GetAsync(cancellationToken);
        return Ok(result);
    }

    [HttpPut("api/admin/site-settings/hero")]
    [Authorize(Policy = "FounderPolicy")]
    [ProducesResponseType(typeof(SiteHeroSettingsDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> UpdateHeroSettings(
        [FromBody] UpdateSiteHeroSettingsDto dto,
        CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        try
        {
            var previous = await _heroService.GetAsync(cancellationToken);
            var updated = await _heroService.UpdateAsync(dto, cancellationToken);

            if (!string.Equals(previous.BackgroundImageUrl, updated.BackgroundImageUrl, StringComparison.OrdinalIgnoreCase))
            {
                TryDeleteLocalHeroImage(previous.BackgroundImageUrl);
            }

            return Ok(updated);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpPost("api/admin/site-settings/hero/upload-background")]
    [Authorize(Policy = "FounderPolicy")]
    [Consumes("multipart/form-data")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> UploadHeroBackground(IFormFile file, CancellationToken cancellationToken)
    {
        if (file == null || file.Length == 0)
        {
            return BadRequest(new { message = "No background image file was provided." });
        }

        const long maxFileSize = 8 * 1024 * 1024;
        if (file.Length > maxFileSize)
        {
            return BadRequest(new { message = "Background image exceeds the 8 MB limit." });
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
        var uploadsDir = Path.Combine(webRoot, "uploads", "hero");
        Directory.CreateDirectory(uploadsDir);

        var safeFileName = $"hero_{DateTime.UtcNow:yyyyMMdd_HHmmss}_{Guid.NewGuid():N}{ext}";
        var destinationPath = Path.Combine(uploadsDir, safeFileName);

        await using (var destStream = new FileStream(destinationPath, FileMode.Create))
        {
            await file.CopyToAsync(destStream, cancellationToken);
        }

        var relativeUrl = $"/uploads/hero/{safeFileName}";
        var request = HttpContext.Request;
        var fullUrl = $"{request.Scheme}://{request.Host}{relativeUrl}";

        return Ok(new { imageUrl = fullUrl, relativeUrl, fileName = safeFileName });
    }

    private void TryDeleteLocalHeroImage(string? imageUrl)
    {
        if (string.IsNullOrWhiteSpace(imageUrl) || !imageUrl.Contains("/uploads/hero/", StringComparison.OrdinalIgnoreCase))
        {
            return;
        }

        try
        {
            var pathPart = Uri.TryCreate(imageUrl, UriKind.Absolute, out var uri) ? uri.AbsolutePath : imageUrl;
            var fileName = Path.GetFileName(pathPart);
            if (!string.IsNullOrWhiteSpace(fileName) && fileName.StartsWith("hero_", StringComparison.OrdinalIgnoreCase))
            {
                var webRoot = _environment.WebRootPath ?? Path.Combine(Directory.GetCurrentDirectory(), "wwwroot");
                var fullPath = Path.Combine(webRoot, "uploads", "hero", fileName);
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
