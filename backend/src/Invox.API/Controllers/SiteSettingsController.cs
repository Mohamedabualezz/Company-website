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
        Response.Headers.CacheControl = "no-store, no-cache, must-revalidate";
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
        Response.Headers.CacheControl = "no-store, no-cache, must-revalidate";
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
                TryDeleteLocalHeroFile(previous.BackgroundImageUrl, "hero_");
            }

            if (!string.Equals(previous.BackgroundVideoUrl, updated.BackgroundVideoUrl, StringComparison.OrdinalIgnoreCase))
            {
                TryDeleteLocalHeroFile(previous.BackgroundVideoUrl, "hero_vid_");
            }

            // Permanently remove any stale/orphan hero images or videos left on disk
            CleanupOrphanHeroFiles(updated.BackgroundImageUrl, updated.BackgroundVideoUrl);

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
        var fullUrl = Invox.API.Utilities.PublicUrlBuilder.BuildAssetUrl(HttpContext, relativeUrl);

        return Ok(new { imageUrl = fullUrl, relativeUrl, fileName = safeFileName });
    }

    [HttpPost("api/admin/site-settings/hero/upload-video")]
    [Authorize(Policy = "FounderPolicy")]
    [Consumes("multipart/form-data")]
    [RequestSizeLimit(40_000_000)]
    [RequestFormLimits(MultipartBodyLengthLimit = 40_000_000)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> UploadHeroVideo(IFormFile file, CancellationToken cancellationToken)
    {
        if (file == null || file.Length == 0)
        {
            return BadRequest(new { message = "No background video file was provided." });
        }

        const long maxFileSize = 35 * 1024 * 1024;
        if (file.Length > maxFileSize)
        {
            return BadRequest(new { message = "Background video exceeds the 35 MB limit." });
        }

        var ext = Path.GetExtension(file.FileName ?? string.Empty).ToLowerInvariant();
        var allowedExtensions = new[] { ".mp4", ".webm" };
        if (!allowedExtensions.Contains(ext))
        {
            return BadRequest(new { message = $"Invalid video format '{ext}'. Allowed formats: MP4, WEBM." });
        }

        var allowedMimes = new[] { "video/mp4", "video/webm" };
        var contentType = (file.ContentType ?? string.Empty).ToLowerInvariant();
        if (!allowedMimes.Contains(contentType))
        {
            return BadRequest(new { message = "Invalid content type. Must be MP4 or WEBM." });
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
            if (totalRead < 8 || !IsValidVideoHeader(header, ext))
            {
                return BadRequest(new { message = "File content signature does not match a valid MP4 or WEBM video." });
            }
        }

        var webRoot = _environment.WebRootPath ?? Path.Combine(Directory.GetCurrentDirectory(), "wwwroot");
        var uploadsDir = Path.Combine(webRoot, "uploads", "hero");
        Directory.CreateDirectory(uploadsDir);

        var safeFileName = $"hero_vid_{DateTime.UtcNow:yyyyMMdd_HHmmss}_{Guid.NewGuid():N}{ext}";
        var rawPath = Path.Combine(uploadsDir, $"raw_{safeFileName}");
        var destinationPath = Path.Combine(uploadsDir, safeFileName);

        await using (var destStream = new FileStream(rawPath, FileMode.Create))
        {
            await file.CopyToAsync(destStream, cancellationToken);
        }

        // Strip audio track losslessly when ffmpeg is available so uploaded hero videos are permanently silent
        var audioStripped = await TryStripAudioTrackAsync(rawPath, destinationPath, ext, cancellationToken);
        if (!audioStripped)
        {
            if (System.IO.File.Exists(destinationPath))
            {
                System.IO.File.Delete(destinationPath);
            }
            System.IO.File.Move(rawPath, destinationPath);
        }
        else if (System.IO.File.Exists(rawPath))
        {
            System.IO.File.Delete(rawPath);
        }

        var relativeUrl = $"/uploads/hero/{safeFileName}";
        var fullUrl = Invox.API.Utilities.PublicUrlBuilder.BuildAssetUrl(HttpContext, relativeUrl);

        return Ok(new { videoUrl = fullUrl, relativeUrl, fileName = safeFileName, audioStripped });
    }

    private static readonly SemaphoreSlim FfmpegGate = new(1, 1);

    private static async Task<bool> TryStripAudioTrackAsync(
        string inputPath,
        string outputPath,
        string ext,
        CancellationToken cancellationToken)
    {
        if (!await FfmpegGate.WaitAsync(TimeSpan.FromSeconds(5), cancellationToken))
        {
            return false;
        }

        try
        {
            var psi = new System.Diagnostics.ProcessStartInfo
            {
                FileName = "ffmpeg",
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                UseShellExecute = false,
                CreateNoWindow = true
            };

            psi.ArgumentList.Add("-y");
            psi.ArgumentList.Add("-i");
            psi.ArgumentList.Add(inputPath);
            psi.ArgumentList.Add("-c:v");
            psi.ArgumentList.Add("copy");
            psi.ArgumentList.Add("-an");
            if (string.Equals(ext, ".mp4", StringComparison.OrdinalIgnoreCase))
            {
                psi.ArgumentList.Add("-movflags");
                psi.ArgumentList.Add("+faststart");
            }
            psi.ArgumentList.Add(outputPath);

            using var process = System.Diagnostics.Process.Start(psi);
            if (process == null)
            {
                return false;
            }

            using var timeoutCts = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
            timeoutCts.CancelAfter(TimeSpan.FromSeconds(30));

            var stdOutTask = process.StandardOutput.ReadToEndAsync(timeoutCts.Token);
            var stdErrTask = process.StandardError.ReadToEndAsync(timeoutCts.Token);
            try
            {
                await process.WaitForExitAsync(timeoutCts.Token);
                await Task.WhenAll(stdOutTask, stdErrTask);
            }
            catch
            {
                try { process.Kill(entireProcessTree: true); } catch { }
                return false;
            }

            return process.ExitCode == 0
                   && System.IO.File.Exists(outputPath)
                   && new FileInfo(outputPath).Length > 0;
        }
        catch
        {
            // ffmpeg not installed on host or timed out — fall back to browser-side strict mute
            return false;
        }
        finally
        {
            FfmpegGate.Release();
        }
    }

    private void TryDeleteLocalHeroFile(string? mediaUrl, string requiredPrefix)
    {
        if (string.IsNullOrWhiteSpace(mediaUrl) || !mediaUrl.Contains("/uploads/hero/", StringComparison.OrdinalIgnoreCase))
        {
            return;
        }

        try
        {
            var pathPart = Uri.TryCreate(mediaUrl, UriKind.Absolute, out var uri) ? uri.AbsolutePath : mediaUrl;
            var fileName = Path.GetFileName(pathPart);
            if (!string.IsNullOrWhiteSpace(fileName) && fileName.StartsWith(requiredPrefix, StringComparison.OrdinalIgnoreCase))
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

    private void CleanupOrphanHeroFiles(string? activeImageUrl, string? activeVideoUrl)
    {
        try
        {
            var webRoot = _environment.WebRootPath ?? Path.Combine(Directory.GetCurrentDirectory(), "wwwroot");
            var uploadsDir = Path.Combine(webRoot, "uploads", "hero");
            if (!Directory.Exists(uploadsDir))
            {
                return;
            }

            var activeFiles = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            foreach (var url in new[] { activeImageUrl, activeVideoUrl })
            {
                if (string.IsNullOrWhiteSpace(url) || !url.Contains("/uploads/hero/", StringComparison.OrdinalIgnoreCase))
                {
                    continue;
                }
                var pathPart = Uri.TryCreate(url, UriKind.Absolute, out var uri) ? uri.AbsolutePath : url;
                var fileName = Path.GetFileName(pathPart);
                if (!string.IsNullOrWhiteSpace(fileName))
                {
                    activeFiles.Add(fileName);
                }
            }

            var graceCutoffUtc = DateTime.UtcNow.AddHours(-1);
            foreach (var filePath in Directory.EnumerateFiles(uploadsDir))
            {
                var name = Path.GetFileName(filePath);
                if (name.StartsWith("hero_", StringComparison.OrdinalIgnoreCase) && !activeFiles.Contains(name))
                {
                    // Skip recently uploaded files so concurrent founder edits never delete an unsaved upload
                    if (System.IO.File.GetLastWriteTimeUtc(filePath) < graceCutoffUtc)
                    {
                        System.IO.File.Delete(filePath);
                    }
                }
            }
        }
        catch
        {
            // Non-fatal cleanup
        }
    }

    private static bool IsValidVideoHeader(byte[] header, string ext)
    {
        return ext switch
        {
            // MP4/ISO BMFF box has 'ftyp' at bytes 4..7
            ".mp4" => header.Length >= 8 &&
                      header[4] == 0x66 && header[5] == 0x74 && header[6] == 0x79 && header[7] == 0x70,
            // WebM/Matroska EBML header: 1A 45 DF A3
            ".webm" => header.Length >= 4 &&
                       header[0] == 0x1A && header[1] == 0x45 && header[2] == 0xDF && header[3] == 0xA3,
            _ => false
        };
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
