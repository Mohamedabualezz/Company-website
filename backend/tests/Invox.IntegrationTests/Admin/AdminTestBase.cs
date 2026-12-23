using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using Invox.Application.Common.Interfaces;
using Invox.Application.Common.Models;
using Invox.Infrastructure.Persistence;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace Invox.IntegrationTests.Admin;

public abstract class AdminTestBase : IClassFixture<WebApplicationFactory<Program>>
{
    protected readonly WebApplicationFactory<Program> Factory;
    protected readonly HttpClient Client;
    protected static readonly JsonSerializerOptions JsonOptions = new() { PropertyNameCaseInsensitive = true };

    protected AdminTestBase(WebApplicationFactory<Program> factory)
    {
        Factory = factory;
        Client = factory.CreateClient();
    }

    protected async Task<string> GetFounderTokenAsync(int founderNumber = 1)
    {
        var emails = new[] { "ali@gmail.com", "mohamed@gmail.com", "ezz@gmail.com" };
        var email = (founderNumber >= 1 && founderNumber <= 3) 
            ? emails[founderNumber - 1] 
            : $"founder{founderNumber}@invox.local";

        var response = await Client.PostAsJsonAsync("/api/auth/login", new LoginRequest
        {
            Email = email,
            Password = "123456"
        });

        if (!response.IsSuccessStatusCode)
        {
            response = await Client.PostAsJsonAsync("/api/auth/login", new LoginRequest
            {
                Email = email,
                Password = $"Founder{founderNumber}@Invox2026!"
            });
        }

        if (!response.IsSuccessStatusCode)
        {
            response = await Client.PostAsJsonAsync("/api/auth/login", new LoginRequest
            {
                Email = $"founder{founderNumber}@invox.local",
                Password = "123456"
            });
        }

        response.EnsureSuccessStatusCode();

        var content = await response.Content.ReadFromJsonAsync<AuthResponse>(JsonOptions);
        return content!.AccessToken;
    }

    protected async Task<Guid> GetFounderUserIdAsync(int founderNumber = 1)
    {
        var emails = new[] { "ali@gmail.com", "mohamed@gmail.com", "ezz@gmail.com" };
        var targetEmail = (founderNumber >= 1 && founderNumber <= 3) 
            ? emails[founderNumber - 1] 
            : $"founder{founderNumber}@invox.local";

        using var scope = Factory.Services.CreateScope();
        var userManager = scope.ServiceProvider.GetRequiredService<Microsoft.AspNetCore.Identity.UserManager<Invox.Infrastructure.Identity.ApplicationUser>>();
        var user = await userManager.FindByEmailAsync(targetEmail) 
            ?? await userManager.FindByEmailAsync($"founder{founderNumber}@invox.local");
        return user?.Id ?? Guid.Empty;
    }

    protected async Task<string> GetNonFounderTokenAsync()
    {
        using var scope = Factory.Services.CreateScope();
        var userManager = scope.ServiceProvider.GetRequiredService<Microsoft.AspNetCore.Identity.UserManager<Invox.Infrastructure.Identity.ApplicationUser>>();
        var jwtService = scope.ServiceProvider.GetRequiredService<IJwtTokenService>();

        const string email = "regularuser@example.com";
        var user = await userManager.FindByEmailAsync(email);
        if (user == null)
        {
            user = new Invox.Infrastructure.Identity.ApplicationUser
            {
                Id = Guid.NewGuid(),
                UserName = email,
                Email = email,
                FullName = "Regular User",
                EmailConfirmed = true,
                IsActive = true,
                CreatedAtUtc = DateTime.UtcNow
            };
            var result = await userManager.CreateAsync(user, "RegularUser@2026!");
            if (!result.Succeeded)
            {
                throw new InvalidOperationException($"Failed to create non-founder test user: {string.Join("; ", result.Errors.Select(e => e.Description))}");
            }
        }

        var (token, _) = jwtService.GenerateToken(
            user.Id,
            user.Email!,
            user.FullName,
            "RegularUser", // Non-founder role
            mustChangePassword: false,
            securityStamp: user.SecurityStamp);
        return token;
    }

    protected string GetNonFounderToken()
    {
        using var scope = Factory.Services.CreateScope();
        var jwtService = scope.ServiceProvider.GetRequiredService<IJwtTokenService>();
        var (token, _) = jwtService.GenerateToken(
            Guid.NewGuid(),
            "regularuser@example.com",
            "Regular User",
            "RegularUser"); // Non-founder role
        return token;
    }

    protected HttpClient CreateFounderClient(string token)
    {
        var client = Factory.CreateClient();
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
        return client;
    }

    protected ApplicationDbContext GetDbContext()
    {
        var scope = Factory.Services.CreateScope();
        return scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
    }
}
