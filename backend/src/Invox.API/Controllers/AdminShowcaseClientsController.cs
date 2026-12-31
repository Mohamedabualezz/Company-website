using System.Xml;
using System.Xml.Linq;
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

        var ext = Path.GetExtension(file.FileName ?? string.Empty).ToLowerInvariant();
        var allowedExtensions = new[] { ".jpg", ".jpeg", ".png", ".webp", ".svg" };
        if (!allowedExtensions.Contains(ext))
        {
            return BadRequest(new { message = $"Invalid file format '{ext}'. Allowed formats: JPG, PNG, WEBP, SVG." });
        }

        if (ext != ".svg")
        {
            var allowedMimes = new[] { "image/jpeg", "image/jpg", "image/png", "image/x-png", "image/webp" };
            var contentType = (file.ContentType ?? string.Empty).ToLowerInvariant();
            if (!allowedMimes.Contains(contentType))
            {
                return BadRequest(new { message = "Invalid content type. Must be JPG, PNG, WEBP, or SVG." });
            }

            using var stream = file.OpenReadStream();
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
        else
        {
            using var reader = new StreamReader(file.OpenReadStream());
            var svgContent = await reader.ReadToEndAsync(cancellationToken);
            if (!IsSafeSvg(svgContent))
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
        var fullUrl = Invox.API.Utilities.PublicUrlBuilder.BuildAssetUrl(HttpContext, relativeUrl);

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

        try
        {
            var created = await _service.CreateAsync(dto, cancellationToken);
            return Created($"/api/admin/showcase-clients/{created.Id}", created);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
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

        try
        {
            var existing = await _service.GetByIdAsync(id, cancellationToken);
            var updated = await _service.UpdateAsync(id, dto, cancellationToken);
            if (updated == null)
            {
                return NotFound();
            }

            if (!string.Equals(existing?.LogoUrl, updated.LogoUrl, StringComparison.OrdinalIgnoreCase))
            {
                TryDeleteLocalClientLogo(existing?.LogoUrl);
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

        TryDeleteLocalClientLogo(existing?.LogoUrl);
        return NoContent();
    }

    private void TryDeleteLocalClientLogo(string? logoUrl)
    {
        if (string.IsNullOrWhiteSpace(logoUrl) || !logoUrl.Contains("/uploads/clients/", StringComparison.OrdinalIgnoreCase))
        {
            return;
        }

        try
        {
            var pathPart = Uri.TryCreate(logoUrl, UriKind.Absolute, out var uri) ? uri.AbsolutePath : logoUrl;
            var fileName = Path.GetFileName(pathPart);
            if (!string.IsNullOrWhiteSpace(fileName) && fileName.StartsWith("client_", StringComparison.OrdinalIgnoreCase))
            {
                var webRoot = _environment.WebRootPath ?? Path.Combine(Directory.GetCurrentDirectory(), "wwwroot");
                var fullPath = Path.Combine(webRoot, "uploads", "clients", fileName);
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

    private static bool IsSafeSvg(string svgContent)
    {
        if (string.IsNullOrWhiteSpace(svgContent)) return false;

        try
        {
            var settings = new XmlReaderSettings
            {
                DtdProcessing = DtdProcessing.Prohibit,
                XmlResolver = null,
                MaxCharactersFromEntities = 1024,
                MaxCharactersInDocument = 512_000
            };

            using var stringReader = new StringReader(svgContent);
            using var xmlReader = XmlReader.Create(stringReader, settings);
            var doc = XDocument.Load(xmlReader, LoadOptions.None);

            if (doc.Root == null || !string.Equals(doc.Root.Name.LocalName, "svg", StringComparison.OrdinalIgnoreCase))
            {
                return false;
            }

            if (doc.Nodes().OfType<XProcessingInstruction>().Any(pi =>
                    string.Equals(pi.Target, "xml-stylesheet", StringComparison.OrdinalIgnoreCase)))
            {
                return false;
            }

            var forbiddenElements = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
            {
                "script", "foreignObject", "iframe", "object", "embed", "applet", "link", "meta", "base",
                "set", "animate", "animateTransform", "handler", "image", "feImage", "use", "a", "style"
            };

            foreach (var element in doc.Descendants())
            {
                if (forbiddenElements.Contains(element.Name.LocalName))
                {
                    return false;
                }

                foreach (var attr in element.Attributes())
                {
                    var name = attr.Name.LocalName;
                    var value = attr.Value.Trim();
                    var compact = new string(value.Where(c => !char.IsWhiteSpace(c) && !char.IsControl(c)).ToArray());

                    if (name.StartsWith("on", StringComparison.OrdinalIgnoreCase))
                    {
                        return false;
                    }

                    if (name.Equals("href", StringComparison.OrdinalIgnoreCase) ||
                        name.Equals("src", StringComparison.OrdinalIgnoreCase) ||
                        name.Equals("style", StringComparison.OrdinalIgnoreCase))
                    {
                        if (compact.Contains("javascript:", StringComparison.OrdinalIgnoreCase) ||
                            compact.Contains("vbscript:", StringComparison.OrdinalIgnoreCase) ||
                            compact.Contains("data:text/html", StringComparison.OrdinalIgnoreCase) ||
                            compact.Contains("expression(", StringComparison.OrdinalIgnoreCase) ||
                            compact.Contains("url(", StringComparison.OrdinalIgnoreCase))
                        {
                            return false;
                        }

                        if (!name.Equals("style", StringComparison.OrdinalIgnoreCase) &&
                            (compact.StartsWith("http://", StringComparison.OrdinalIgnoreCase) ||
                             compact.StartsWith("https://", StringComparison.OrdinalIgnoreCase) ||
                             compact.StartsWith("//", StringComparison.Ordinal)))
                        {
                            return false;
                        }
                    }
                }
            }

            return true;
        }
        catch
        {
            return false;
        }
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
