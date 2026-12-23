using Microsoft.AspNetCore.Identity;

namespace Invox.Infrastructure.Identity;

/// <summary>
/// Ensures passwords contain at least one letter (ASCII or Unicode letter) while keeping minimum length at 6 characters.
/// </summary>
public sealed class RequireLetterPasswordValidator : IPasswordValidator<ApplicationUser>
{
    public Task<IdentityResult> ValidateAsync(
        UserManager<ApplicationUser> manager,
        ApplicationUser user,
        string? password)
    {
        if (string.IsNullOrWhiteSpace(password) || !password.Any(char.IsLetter))
        {
            return Task.FromResult(IdentityResult.Failed(new IdentityError
            {
                Code = "PasswordRequiresLetter",
                Description = "Password must contain at least one letter."
            }));
        }

        return Task.FromResult(IdentityResult.Success);
    }
}
