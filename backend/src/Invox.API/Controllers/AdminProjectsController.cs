using Invox.Application.Common.Models;
using Invox.Application.Features.Admin.Portfolio.Dtos;
using Invox.Application.Features.Admin.Portfolio.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Invox.API.Controllers;

/// <summary>
/// Founder administrative endpoints for creating, inspecting, updating, and deleting portfolio case studies.
/// </summary>
[Route("api/admin/projects")]
[Authorize(Policy = "FounderPolicy")]
public class AdminProjectsController : ApiControllerBase
{
    private readonly IAdminPortfolioService _portfolioService;
    private readonly IWebHostEnvironment _environment;
    private readonly ILogger<AdminProjectsController> _logger;

    public AdminProjectsController(
        IAdminPortfolioService portfolioService,
        IWebHostEnvironment environment,
        ILogger<AdminProjectsController> logger)
    {
        _portfolioService = portfolioService;
        _environment = environment;
        _logger = logger;
    }

    /// <summary>
    /// Uploads a project thumbnail image file directly to secure server storage.
    /// Supports JPG, JPEG, PNG, and WEBP formats with size validation up to 10 MB.
    /// </summary>
    [HttpPost("upload-image")]
    [Consumes("multipart/form-data")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> UploadImage(
        IFormFile file,
        CancellationToken cancellationToken)
    {
        if (file == null || file.Length == 0)
        {
            return BadRequest(new { message = "No image file was provided for upload." });
        }

        // 1. Max size: 10 MB
        const long maxFileSize = 10 * 1024 * 1024;
        if (file.Length > maxFileSize)
        {
            return BadRequest(new { message = "File size exceeds the 10 MB maximum allowed limit." });
        }

        // 2. Extension check
        var ext = Path.GetExtension(file.FileName ?? string.Empty).ToLowerInvariant();
        var allowedExtensions = new[] { ".jpg", ".jpeg", ".png", ".webp" };
        if (!allowedExtensions.Contains(ext))
        {
            return BadRequest(new { message = $"Invalid file format '{ext}'. Allowed formats are: JPG, PNG, WEBP." });
        }

        // 3. MIME type check
        var allowedMimes = new[] { "image/jpeg", "image/png", "image/webp" };
        var contentType = (file.ContentType ?? string.Empty).ToLowerInvariant();
        if (!allowedMimes.Contains(contentType))
        {
            return BadRequest(new { message = "Invalid content type. File must be a valid JPG, PNG, or WEBP image." });
        }

        // 4. Magic bytes signature verification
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
                return BadRequest(new { message = "File content signature does not match a valid image format." });
            }
        }

        // 5. Ensure storage directory exists
        var webRoot = _environment.WebRootPath ?? Path.Combine(Directory.GetCurrentDirectory(), "wwwroot");
        var uploadsDir = Path.Combine(webRoot, "uploads", "portfolio");
        Directory.CreateDirectory(uploadsDir);

        // 6. Generate sanitized unique file name
        var safeFileName = $"proj_{DateTime.UtcNow:yyyyMMdd_HHmmss}_{Guid.NewGuid():N}{ext}";
        var destinationPath = Path.Combine(uploadsDir, safeFileName);

        using (var destStream = new FileStream(destinationPath, FileMode.Create))
        {
            await file.CopyToAsync(destStream, cancellationToken);
        }

        // 7. Build public URL
        var relativeUrl = $"/uploads/portfolio/{safeFileName}";
        var request = HttpContext.Request;
        var fullUrl = $"{request.Scheme}://{request.Host}{relativeUrl}";

        _logger.LogInformation("Successfully uploaded project image: {FileName} ({Bytes} bytes)",
            safeFileName, file.Length);

        return Ok(new
        {
            imageUrl = fullUrl,
            relativeUrl = relativeUrl,
            fileName = safeFileName,
            fileSize = file.Length
        });
    }

    private static bool IsValidImageHeader(byte[] header, string ext)
    {
        if (header.Length < 4) return false;

        // JPEG: FF D8 FF
        if (ext is ".jpg" or ".jpeg")
        {
            return header[0] == 0xFF && header[1] == 0xD8 && header[2] == 0xFF;
        }

        // PNG: 89 50 4E 47
        if (ext == ".png")
        {
            return header[0] == 0x89 && header[1] == 0x50 && header[2] == 0x4E && header[3] == 0x47;
        }

        // WEBP: 'RIFF'....'WEBP'
        if (ext == ".webp")
        {
            return header.Length >= 12 &&
                   header[0] == 0x52 && header[1] == 0x49 && header[2] == 0x46 && header[3] == 0x46 && // RIFF
                   header[8] == 0x57 && header[9] == 0x45 && header[10] == 0x42 && header[11] == 0x50; // WEBP
        }

        return false;
    }

    /// <summary>
    /// Retrieves a paginated list of all portfolio projects (including unpublished ones) with optional category and search filters.
    /// </summary>
    [HttpGet]
    [ProducesResponseType(typeof(PagedResult<AdminPortfolioProjectDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> GetProjects(
        [FromQuery] AdminPortfolioFilterDto filter,
        CancellationToken cancellationToken)
    {
        var result = await _portfolioService.GetProjectsAsync(filter, cancellationToken);
        return Ok(result);
    }

    /// <summary>
    /// Retrieves complete administrative details of a portfolio project by its unique identifier.
    /// </summary>
    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(AdminPortfolioProjectDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetProjectById(
        Guid id,
        CancellationToken cancellationToken)
    {
        var result = await _portfolioService.GetProjectByIdAsync(id, cancellationToken);
        if (result == null)
        {
            return NotFound(new { message = $"Portfolio project with ID '{id}' was not found." });
        }

        return Ok(result);
    }

    /// <summary>
    /// Creates a new portfolio project case study.
    /// Rejects duplicate slugs and validates required categorization.
    /// </summary>
    [HttpPost]
    [ProducesResponseType(typeof(AdminPortfolioProjectDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> CreateProject(
        [FromBody] CreatePortfolioProjectDto dto,
        CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        try
        {
            var result = await _portfolioService.CreateProjectAsync(dto, cancellationToken);
            return CreatedAtAction(nameof(GetProjectById), new { id = result.Id }, result);
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(new { message = ex.Message });
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    /// <summary>
    /// Updates an existing portfolio project case study.
    /// Rejects duplicate slugs on other projects and validates categorization.
    /// </summary>
    [HttpPut("{id:guid}")]
    [ProducesResponseType(typeof(AdminPortfolioProjectDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> UpdateProject(
        Guid id,
        [FromBody] UpdatePortfolioProjectDto dto,
        CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        try
        {
            var existing = await _portfolioService.GetProjectByIdAsync(id, cancellationToken);
            var previousImages = CollectProjectImages(existing?.ThumbnailUrl, existing?.GalleryImages);

            var result = await _portfolioService.UpdateProjectAsync(id, dto, cancellationToken);
            if (result == null)
            {
                return NotFound(new { message = $"Portfolio project with ID '{id}' was not found." });
            }

            var currentImages = CollectProjectImages(result.ThumbnailUrl, result.GalleryImages);
            foreach (var oldImg in previousImages.Except(currentImages, StringComparer.OrdinalIgnoreCase))
            {
                TryDeleteLocalUploadedImage(oldImg);
            }

            return Ok(result);
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(new { message = ex.Message });
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    /// <summary>
    /// Permanently deletes a portfolio project case study.
    /// </summary>
    [HttpDelete("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> DeleteProject(
        Guid id,
        CancellationToken cancellationToken)
    {
        var existing = await _portfolioService.GetProjectByIdAsync(id, cancellationToken);
        var deleted = await _portfolioService.DeleteProjectAsync(id, cancellationToken);
        if (!deleted)
        {
            return NotFound(new { message = $"Portfolio project with ID '{id}' was not found." });
        }

        foreach (var img in CollectProjectImages(existing?.ThumbnailUrl, existing?.GalleryImages))
        {
            TryDeleteLocalUploadedImage(img);
        }
        return NoContent();
    }

    private static HashSet<string> CollectProjectImages(string? thumbnailUrl, IReadOnlyList<string>? galleryImages)
    {
        var set = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        if (!string.IsNullOrWhiteSpace(thumbnailUrl)) set.Add(thumbnailUrl.Trim());
        if (galleryImages != null)
        {
            foreach (var img in galleryImages)
            {
                if (!string.IsNullOrWhiteSpace(img)) set.Add(img.Trim());
            }
        }
        return set;
    }

    private void TryDeleteLocalUploadedImage(string? imageUrl)
    {
        if (string.IsNullOrWhiteSpace(imageUrl) || !imageUrl.Contains("/uploads/portfolio/", StringComparison.OrdinalIgnoreCase))
        {
            return;
        }

        try
        {
            var pathPart = Uri.TryCreate(imageUrl, UriKind.Absolute, out var uri) ? uri.AbsolutePath : imageUrl;
            var fileName = Path.GetFileName(pathPart);
            // Only clean up dynamically uploaded proj_* files, never default seed SVGs
            if (!string.IsNullOrWhiteSpace(fileName) && fileName.StartsWith("proj_", StringComparison.OrdinalIgnoreCase))
            {
                var webRoot = _environment.WebRootPath ?? Path.Combine(Directory.GetCurrentDirectory(), "wwwroot");
                var fullPath = Path.Combine(webRoot, "uploads", "portfolio", fileName);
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
}
