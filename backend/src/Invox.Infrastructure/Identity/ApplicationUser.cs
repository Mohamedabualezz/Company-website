using Microsoft.AspNetCore.Identity;

namespace Invox.Infrastructure.Identity;

/// <summary>
/// Custom ASP.NET Core Identity user representing an authenticated system user or founder administrator.
/// </summary>
public class ApplicationUser : IdentityUser<Guid>
{
    public string FullName { get; set; } = string.Empty;
    public Guid? ClientId { get; set; }
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public DateTime? LastLoginAtUtc { get; set; }
    public bool IsActive { get; set; } = true;
    public bool MustChangePassword { get; set; } = false;
}
