using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using Invox.API.Localization;
using Invox.Application.Features.ClientPortal.Dtos;
using Invox.Application.Features.ClientPortal.Services;
using Invox.Application.Features.ProjectRequests.Dtos;
using Invox.Infrastructure.Identity;
using Invox.Infrastructure.Persistence;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace Invox.API.Controllers;

/// <summary>
/// Authenticated client portal endpoints. Every query is strictly scoped to the authenticated client's own ID.
/// </summary>
[Route("api/client-portal")]
[Authorize(Policy = "ClientPolicy")]
public class ClientPortalController : ApiControllerBase
{
    private readonly IClientPortalService _portalService;
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly ApplicationDbContext _dbContext;
    private readonly IWebHostEnvironment _environment;
    private readonly ILogger<ClientPortalController> _logger;

    public ClientPortalController(
        IClientPortalService portalService,
        UserManager<ApplicationUser> userManager,
        ApplicationDbContext dbContext,
        IWebHostEnvironment environment,
        ILogger<ClientPortalController> logger)
    {
        _portalService = portalService;
        _userManager = userManager;
        _dbContext = dbContext;
        _environment = environment;
        _logger = logger;
    }

    [HttpGet("profile")]
    [ProducesResponseType(typeof(ClientProfileDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> GetProfile(CancellationToken cancellationToken)
    {
        var user = await ResolveAuthenticatedClientUserAsync();
        if (user == null)
        {
            return Unauthorized();
        }

        var hasPassword = await _userManager.HasPasswordAsync(user);
        if (!user.ClientId.HasValue)
        {
            return Ok(new ClientProfileDto
            {
                ClientId = Guid.Empty,
                UserId = user.Id,
                FullName = user.FullName,
                Email = user.Email ?? string.Empty,
                Phone = user.PhoneNumber ?? string.Empty,
                CompanyName = null,
                AvatarUrl = null,
                HasPassword = hasPassword,
                EmailConfirmed = user.EmailConfirmed,
                HasPendingHistoryLink = !user.EmailConfirmed,
                UnreadMessagesCount = 0,
                CreatedAtUtc = user.CreatedAtUtc
            });
        }

        var profile = await _portalService.GetProfileAsync(user.ClientId.Value, user.Id, hasPassword, cancellationToken);
        if (profile == null)
        {
            return Unauthorized();
        }

        return Ok(new ClientProfileDto
        {
            ClientId = profile.ClientId,
            UserId = profile.UserId,
            FullName = profile.FullName,
            Email = profile.Email,
            Phone = profile.Phone,
            CompanyName = profile.CompanyName,
            AvatarUrl = profile.AvatarUrl,
            HasPassword = profile.HasPassword,
            EmailConfirmed = user.EmailConfirmed,
            HasPendingHistoryLink = false,
            UnreadMessagesCount = profile.UnreadMessagesCount,
            CreatedAtUtc = profile.CreatedAtUtc
        });
    }

    [HttpPut("profile")]
    [ProducesResponseType(typeof(ClientProfileDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> UpdateProfile([FromBody] UpdateClientProfileDto dto, CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        var user = await ResolveAuthenticatedClientUserAsync();
        if (user == null || !user.ClientId.HasValue)
        {
            return Unauthorized();
        }

        var trimmedPhone = dto.Phone.Trim();
        if (!PhoneIdentifierHelper.IsValidPhoneInput(trimmedPhone))
        {
            return BadRequest(new
            {
                message = ApiLocalizer.Pick(
                    HttpContext,
                    "Please enter a valid phone number.",
                    "يرجى إدخال رقم هاتف صحيح.")
            });
        }

        if (await PhoneIdentifierHelper.IsPhoneInUseByAnotherUserAsync(
            _userManager, _dbContext, trimmedPhone, excludeUserId: user.Id, excludeClientId: user.ClientId, cancellationToken))
        {
            return Conflict(new
            {
                message = ApiLocalizer.Pick(
                    HttpContext,
                    "This phone number is already associated with another account.",
                    "رقم الهاتف هذا مرتبط بحساب آخر بالفعل.")
            });
        }

        user.FullName = dto.FullName.Trim();
        user.PhoneNumber = trimmedPhone;
        await _userManager.UpdateAsync(user);

        var hasPassword = await _userManager.HasPasswordAsync(user);
        var updated = await _portalService.UpdateProfileAsync(user.ClientId.Value, user.Id, hasPassword, dto, cancellationToken);
        return updated == null ? NotFound() : Ok(updated);
    }

    [HttpPost("profile/avatar")]
    [Consumes("multipart/form-data")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> UploadAvatar(IFormFile file, CancellationToken cancellationToken)
    {
        var user = await ResolveAuthenticatedClientUserAsync();
        if (user == null || !user.ClientId.HasValue)
        {
            return Unauthorized();
        }

        if (file == null || file.Length == 0)
        {
            return BadRequest(new { message = "No image file was provided." });
        }

        const long maxFileSize = 5 * 1024 * 1024;
        if (file.Length > maxFileSize)
        {
            return BadRequest(new { message = "Profile image size exceeds the 5 MB maximum limit." });
        }

        var ext = Path.GetExtension(file.FileName).ToLowerInvariant();
        var allowedExtensions = new[] { ".jpg", ".jpeg", ".png", ".webp" };
        if (!allowedExtensions.Contains(ext))
        {
            return BadRequest(new { message = $"Invalid file format '{ext}'. Allowed formats: JPG, PNG, WEBP." });
        }

        var allowedMimes = new[] { "image/jpeg", "image/png", "image/webp" };
        if (!allowedMimes.Contains(file.ContentType.ToLowerInvariant()))
        {
            return BadRequest(new { message = "Invalid content type. Must be JPG, PNG, or WEBP." });
        }

        using (var stream = file.OpenReadStream())
        {
            var header = new byte[12];
            var bytesRead = await stream.ReadAsync(header, 0, header.Length, cancellationToken);
            if (bytesRead < 4 || !IsValidImageHeader(header, ext))
            {
                return BadRequest(new { message = "File signature does not match a valid image." });
            }
        }

        var webRoot = _environment.WebRootPath ?? Path.Combine(Directory.GetCurrentDirectory(), "wwwroot");
        var uploadsDir = Path.Combine(webRoot, "uploads", "avatars");
        Directory.CreateDirectory(uploadsDir);

        var safeFileName = $"avatar_{user.ClientId.Value:N}_{DateTime.UtcNow:yyyyMMddHHmmss}_{Guid.NewGuid():N}{ext}";
        var destinationPath = Path.Combine(uploadsDir, safeFileName);

        await using (var destStream = new FileStream(destinationPath, FileMode.Create))
        {
            await file.CopyToAsync(destStream, cancellationToken);
        }

        var relativeUrl = $"/uploads/avatars/{safeFileName}";
        var fullUrl = Invox.API.Utilities.PublicUrlBuilder.BuildAssetUrl(HttpContext, relativeUrl);

        var oldAvatar = await _portalService.UpdateAvatarAsync(user.ClientId.Value, fullUrl, cancellationToken);
        TryDeleteLocalAvatarFile(webRoot, oldAvatar);

        _logger.LogInformation("Client {ClientId} uploaded new avatar {FileName}.", user.ClientId.Value, safeFileName);
        return Ok(new { avatarUrl = fullUrl });
    }

    [HttpDelete("profile/avatar")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> RemoveAvatar(CancellationToken cancellationToken)
    {
        var user = await ResolveAuthenticatedClientUserAsync();
        if (user == null || !user.ClientId.HasValue)
        {
            return Unauthorized();
        }

        var webRoot = _environment.WebRootPath ?? Path.Combine(Directory.GetCurrentDirectory(), "wwwroot");
        var oldAvatar = await _portalService.UpdateAvatarAsync(user.ClientId.Value, null, cancellationToken);
        TryDeleteLocalAvatarFile(webRoot, oldAvatar);

        return NoContent();
    }

    [HttpGet("projects")]
    [ProducesResponseType(typeof(IReadOnlyList<ClientProjectSummaryDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> GetMyProjects(CancellationToken cancellationToken)
    {
        var user = await ResolveAuthenticatedClientUserAsync();
        if (user == null)
        {
            return Unauthorized();
        }

        if (!user.ClientId.HasValue)
        {
            return Ok(Array.Empty<ClientProjectSummaryDto>());
        }

        var projects = await _portalService.GetProjectsAsync(user.ClientId.Value, cancellationToken);
        return Ok(projects);
    }

    [HttpPost("projects")]
    [EnableRateLimiting("public-submissions")]
    [ProducesResponseType(typeof(ProjectRequestResponseDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> CreateMyProjectRequest(
        [FromBody] CreateClientProjectRequestDto dto,
        CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        var user = await ResolveAuthenticatedClientUserAsync();
        if (user == null)
        {
            return Unauthorized();
        }
        if (!user.ClientId.HasValue)
        {
            return StatusCode(StatusCodes.Status403Forbidden, new
            {
                message = ApiLocalizer.Pick(
                    HttpContext,
                    "Please verify your email address first to unlock your account history.",
                    "أكد إيميلك الأول عشان تربط حسابك وتقدر تبعت طلبات جديدة."),
                errorCode = "email_verification_required"
            });
        }

        var result = await _portalService.CreateProjectRequestAsync(user.ClientId.Value, dto, cancellationToken);
        return StatusCode(StatusCodes.Status201Created, result);
    }

    [HttpGet("messages")]
    [ProducesResponseType(typeof(IReadOnlyList<ClientMessageDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> GetMyMessages(CancellationToken cancellationToken)
    {
        var user = await ResolveAuthenticatedClientUserAsync();
        if (user == null)
        {
            return Unauthorized();
        }

        if (!user.ClientId.HasValue)
        {
            return Ok(Array.Empty<ClientMessageDto>());
        }

        var messages = await _portalService.GetMessagesAsync(user.ClientId.Value, markAdminRepliesAsRead: true, cancellationToken);
        return Ok(messages);
    }

    [HttpPost("messages")]
    [EnableRateLimiting("public-submissions")]
    [ProducesResponseType(typeof(ClientMessageDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> SendMessage(
        [FromBody] SendClientMessageDto dto,
        CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        var user = await ResolveAuthenticatedClientUserAsync();
        if (user == null)
        {
            return Unauthorized();
        }
        if (!user.ClientId.HasValue)
        {
            return StatusCode(StatusCodes.Status403Forbidden, new
            {
                message = ApiLocalizer.Pick(
                    HttpContext,
                    "Please verify your email address first to send messages.",
                    "أكد إيميلك الأول عشان تقدر تبعت رسايل."),
                errorCode = "email_verification_required"
            });
        }

        try
        {
            var created = await _portalService.SendMessageAsync(user.ClientId.Value, dto, cancellationToken);
            return StatusCode(StatusCodes.Status201Created, created);
        }
        catch (UnauthorizedAccessException ex)
        {
            return StatusCode(StatusCodes.Status403Forbidden, new { message = ex.Message });
        }
    }

    private async Task<ApplicationUser?> ResolveAuthenticatedClientUserAsync()
    {
        var userIdStr = User.FindFirstValue(ClaimTypes.NameIdentifier)
            ?? User.FindFirstValue(JwtRegisteredClaimNames.Sub);

        if (string.IsNullOrEmpty(userIdStr) || !Guid.TryParse(userIdStr, out var userId))
        {
            return null;
        }

        var user = await _userManager.FindByIdAsync(userId.ToString());
        if (user == null || !user.IsActive || !await _userManager.IsInRoleAsync(user, ClientAuthController.ClientRoleName))
        {
            return null;
        }

        return user;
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

    private static void TryDeleteLocalAvatarFile(string webRoot, string? oldAvatarUrl)
    {
        if (string.IsNullOrWhiteSpace(oldAvatarUrl) || !oldAvatarUrl.Contains("/uploads/avatars/", StringComparison.OrdinalIgnoreCase))
        {
            return;
        }

        try
        {
            var fileName = Path.GetFileName(new Uri(oldAvatarUrl, UriKind.RelativeOrAbsolute).IsAbsoluteUri
                ? new Uri(oldAvatarUrl).AbsolutePath
                : oldAvatarUrl);

            if (!string.IsNullOrWhiteSpace(fileName))
            {
                var path = Path.Combine(webRoot, "uploads", "avatars", fileName);
                if (System.IO.File.Exists(path))
                {
                    System.IO.File.Delete(path);
                }
            }
        }
        catch
        {
            // Non-fatal cleanup
        }
    }
}
