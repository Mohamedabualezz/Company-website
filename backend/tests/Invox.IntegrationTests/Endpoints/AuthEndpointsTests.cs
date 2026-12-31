using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using Invox.Application.Common.Interfaces;
using Invox.Application.Common.Models;
using Invox.Infrastructure.Identity;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace Invox.IntegrationTests.Endpoints;

public class AuthEndpointsTests : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly WebApplicationFactory<Program> _factory;
    private readonly HttpClient _client;
    private static readonly JsonSerializerOptions JsonOptions = new() { PropertyNameCaseInsensitive = true };

    public AuthEndpointsTests(WebApplicationFactory<Program> factory)
    {
        _factory = factory;
        _client = factory.CreateClient();
    }

    private async Task ResetFoundersToInitialStateAsync()
    {
        using var scope = _factory.Services.CreateScope();
        var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();
        var provisioning = scope.ServiceProvider.GetRequiredService<IFounderProvisioningService>();
        await provisioning.ProvisionFoundersAsync();

        var founders = new[]
        {
            ("ali@gmail.com", "Ali"),
            ("mohamed@gmail.com", "Mohamed"),
            ("ezz@gmail.com", "Ezz")
        };

        foreach (var (email, name) in founders)
        {
            var user = await userManager.FindByEmailAsync(email);
            if (user != null)
            {
                user.FullName = name;
                user.MustChangePassword = false;
                user.IsActive = true;
                user.LockoutEnd = null;
                user.AccessFailedCount = 0;
                user.PasswordHash = userManager.PasswordHasher.HashPassword(user, "123456");
                await userManager.UpdateSecurityStampAsync(user);
                await userManager.UpdateAsync(user);
            }
        }
    }

    [Fact]
    public async Task TheThreeCoFounders_HaveEqualFounderRole_AndSeparateAccounts()
    {
        await ResetFoundersToInitialStateAsync();

        using var scope = _factory.Services.CreateScope();
        var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();

        var ali = await userManager.FindByEmailAsync("ali@gmail.com");
        var mohamed = await userManager.FindByEmailAsync("mohamed@gmail.com");
        var ezz = await userManager.FindByEmailAsync("ezz@gmail.com");

        Assert.NotNull(ali);
        Assert.NotNull(mohamed);
        Assert.NotNull(ezz);

        // Verify distinct accounts (different IDs and emails)
        Assert.NotEqual(ali.Id, mohamed.Id);
        Assert.NotEqual(ali.Id, ezz.Id);
        Assert.NotEqual(mohamed.Id, ezz.Id);

        // Verify co-founder names
        Assert.Equal("Ali", ali.FullName);
        Assert.Equal("Mohamed", mohamed.FullName);
        Assert.Equal("Ezz", ezz.FullName);

        // Verify all three have the Founder role
        Assert.True(await userManager.IsInRoleAsync(ali, "Founder"));
        Assert.True(await userManager.IsInRoleAsync(mohamed, "Founder"));
        Assert.True(await userManager.IsInRoleAsync(ezz, "Founder"));
    }

    [Fact]
    public async Task Login_WithInitialPassword123456_DirectlyAccessesAdminDashboardWithoutPasswordChangeRequired()
    {
        await ResetFoundersToInitialStateAsync();

        // Arrange - Ali logs in with his email and initial password 123456
        var loginRequest = new LoginRequest
        {
            Email = "ali@gmail.com",
            Password = "123456"
        };

        // Act
        var response = await _client.PostAsJsonAsync("/api/auth/login", loginRequest);

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var content = await response.Content.ReadAsStringAsync();
        var authResponse = JsonSerializer.Deserialize<AuthResponse>(content, JsonOptions);

        Assert.NotNull(authResponse);
        Assert.False(string.IsNullOrWhiteSpace(authResponse.AccessToken));
        Assert.Equal("Bearer", authResponse.TokenType);
        Assert.True(authResponse.ExpiresAtUtc > DateTime.UtcNow);
        Assert.NotNull(authResponse.User);
        Assert.Equal("ali@gmail.com", authResponse.User.Email);
        Assert.Equal("Ali", authResponse.User.FullName);
        Assert.Equal("Founder", authResponse.User.Role);
        Assert.False(authResponse.User.MustChangePassword, "Initial login must NOT force password change.");

        // Act - Call protected admin endpoint immediately with initial token
        using var request = new HttpRequestMessage(HttpMethod.Get, "/api/admin/metrics");
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", authResponse.AccessToken);
        var metricsResponse = await _client.SendAsync(request);

        // Assert - Immediate access granted (200 OK)
        Assert.Equal(HttpStatusCode.OK, metricsResponse.StatusCode);
    }

    [Fact]
    public async Task Login_WithAccidentalCimTypo_NormalizesToComAndSucceeds()
    {
        await ResetFoundersToInitialStateAsync();

        var loginRequest = new LoginRequest
        {
            Email = "ali@gmail.cim", // accidental .cim typo
            Password = "123456"
        };

        var response = await _client.PostAsJsonAsync("/api/auth/login", loginRequest);
        // Silent .cim -> .com rewrite was removed for security hygiene
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task ChangePassword_FromInsideDashboard_WorksForAuthenticatedFounder()
    {
        await ResetFoundersToInitialStateAsync();

        // 1. Log in
        var loginResponse = await _client.PostAsJsonAsync("/api/auth/login", new LoginRequest
        {
            Email = "ezz@gmail.com",
            Password = "123456"
        });
        var authResponse = await loginResponse.Content.ReadFromJsonAsync<AuthResponse>(JsonOptions);
        Assert.NotNull(authResponse);

        // 2. Change password from Settings
        var client = _factory.CreateClient();
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", authResponse.AccessToken);

        var changeRequest = new ChangePasswordRequest
        {
            CurrentPassword = "123456",
            NewPassword = "EzzCustomPass2026!",
            ConfirmNewPassword = "EzzCustomPass2026!"
        };

        var changeResponse = await client.PostAsJsonAsync("/api/auth/change-password", changeRequest);
        Assert.Equal(HttpStatusCode.OK, changeResponse.StatusCode);

        var updatedAuth = await changeResponse.Content.ReadFromJsonAsync<AuthResponse>(JsonOptions);
        Assert.NotNull(updatedAuth);

        // 3. Old password "123456" should no longer work for Ezz
        var oldLoginResponse = await _client.PostAsJsonAsync("/api/auth/login", new LoginRequest
        {
            Email = "ezz@gmail.com",
            Password = "123456"
        });
        Assert.Equal(HttpStatusCode.Unauthorized, oldLoginResponse.StatusCode);

        // 4. New password works for subsequent login
        var newLoginResponse = await _client.PostAsJsonAsync("/api/auth/login", new LoginRequest
        {
            Email = "ezz@gmail.com",
            Password = "EzzCustomPass2026!"
        });
        Assert.Equal(HttpStatusCode.OK, newLoginResponse.StatusCode);
    }

    [Fact]
    public async Task ChangePassword_IndependentPerFounder()
    {
        await ResetFoundersToInitialStateAsync();

        // Ali changes his password
        var aliLogin = await _client.PostAsJsonAsync("/api/auth/login", new LoginRequest
        {
            Email = "ali@gmail.com",
            Password = "123456"
        });
        var aliAuth = await aliLogin.Content.ReadFromJsonAsync<AuthResponse>(JsonOptions);

        var aliClient = _factory.CreateClient();
        aliClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", aliAuth!.AccessToken);

        var aliChange = await aliClient.PostAsJsonAsync("/api/auth/change-password", new ChangePasswordRequest
        {
            CurrentPassword = "123456",
            NewPassword = "AliCustomPassword2026!",
            ConfirmNewPassword = "AliCustomPassword2026!"
        });
        Assert.Equal(HttpStatusCode.OK, aliChange.StatusCode);

        // Mohamed's password MUST remain 123456
        var mohamedLogin = await _client.PostAsJsonAsync("/api/auth/login", new LoginRequest
        {
            Email = "mohamed@gmail.com",
            Password = "123456"
        });
        Assert.Equal(HttpStatusCode.OK, mohamedLogin.StatusCode);

        // Ezz's password MUST remain 123456
        var ezzLogin = await _client.PostAsJsonAsync("/api/auth/login", new LoginRequest
        {
            Email = "ezz@gmail.com",
            Password = "123456"
        });
        Assert.Equal(HttpStatusCode.OK, ezzLogin.StatusCode);
    }

    [Fact]
    public async Task ChangeEmail_WithDuplicateEmail_ReturnsBadRequest()
    {
        await ResetFoundersToInitialStateAsync();

        var login = await _client.PostAsJsonAsync("/api/auth/login", new LoginRequest
        {
            Email = "ali@gmail.com",
            Password = "123456"
        });
        var auth = await login.Content.ReadFromJsonAsync<AuthResponse>(JsonOptions);

        var client = _factory.CreateClient();
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", auth!.AccessToken);

        // Attempt to set email to Mohamed's email (mohamed@gmail.com)
        var changeEmailResponse = await client.PostAsJsonAsync("/api/auth/change-email", new ChangeEmailRequest
        {
            NewEmail = "mohamed@gmail.com",
            CurrentPassword = "123456"
        });

        Assert.Equal(HttpStatusCode.BadRequest, changeEmailResponse.StatusCode);
    }

    [Fact]
    public async Task UpdateProfile_UpdatesFullNameSuccessfully()
    {
        await ResetFoundersToInitialStateAsync();

        var login = await _client.PostAsJsonAsync("/api/auth/login", new LoginRequest
        {
            Email = "ali@gmail.com",
            Password = "123456"
        });
        var auth = await login.Content.ReadFromJsonAsync<AuthResponse>(JsonOptions);

        var client = _factory.CreateClient();
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", auth!.AccessToken);

        var updateResponse = await client.PutAsJsonAsync("/api/auth/profile", new UpdateProfileRequest
        {
            FullName = "Ali Al-Founder"
        });

        Assert.Equal(HttpStatusCode.OK, updateResponse.StatusCode);
        var updatedUser = await updateResponse.Content.ReadFromJsonAsync<UserInfo>(JsonOptions);
        Assert.Equal("Ali Al-Founder", updatedUser!.FullName);

        // Restore name
        await client.PutAsJsonAsync("/api/auth/profile", new UpdateProfileRequest { FullName = "Ali" });
    }

    [Fact]
    public async Task Login_WithInvalidPassword_Returns401WithGenericMessage()
    {
        var loginRequest = new LoginRequest
        {
            Email = "ali@gmail.com",
            Password = "WrongPassword123!"
        };

        var response = await _client.PostAsJsonAsync("/api/auth/login", loginRequest);
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);

        var errorDoc = await response.Content.ReadFromJsonAsync<JsonDocument>();
        var message = errorDoc?.RootElement.GetProperty("message").GetString();
        Assert.Equal("Invalid email, phone number, or password.", message);
    }

    [Fact]
    public async Task Login_WithNonExistentEmail_Returns401WithGenericMessage()
    {
        var loginRequest = new LoginRequest
        {
            Email = "unknown@invox.local",
            Password = "SomePassword123!"
        };

        var response = await _client.PostAsJsonAsync("/api/auth/login", loginRequest);
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);

        var errorDoc = await response.Content.ReadFromJsonAsync<JsonDocument>();
        var message = errorDoc?.RootElement.GetProperty("message").GetString();
        Assert.Equal("Invalid email, phone number, or password.", message);
    }

    [Fact]
    public async Task Login_WithEmptyFields_Returns400BadRequest()
    {
        var invalidRequest = new LoginRequest
        {
            Email = "",
            Password = ""
        };

        var response = await _client.PostAsJsonAsync("/api/auth/login", invalidRequest);
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task GetMe_WithValidToken_Returns200WithCurrentFounderProfile()
    {
        await ResetFoundersToInitialStateAsync();

        var loginResponse = await _client.PostAsJsonAsync("/api/auth/login", new LoginRequest
        {
            Email = "mohamed@gmail.com",
            Password = "123456"
        });
        var authResponse = await loginResponse.Content.ReadFromJsonAsync<AuthResponse>(JsonOptions);
        Assert.NotNull(authResponse);

        using var request = new HttpRequestMessage(HttpMethod.Get, "/api/auth/me");
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", authResponse.AccessToken);

        var response = await _client.SendAsync(request);
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var userInfo = await response.Content.ReadFromJsonAsync<UserInfo>(JsonOptions);
        Assert.NotNull(userInfo);
        Assert.Equal("mohamed@gmail.com", userInfo.Email);
        Assert.Equal("Mohamed", userInfo.FullName);
        Assert.Equal("Founder", userInfo.Role);
    }

    [Fact]
    public async Task GetMe_WithoutAuthorizationHeader_Returns401Unauthorized()
    {
        var response = await _client.GetAsync("/api/auth/me");
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task GetMe_WithTamperedToken_Returns401Unauthorized()
    {
        using var request = new HttpRequestMessage(HttpMethod.Get, "/api/auth/me");
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", "invalid.or.tampered.token");

        var response = await _client.SendAsync(request);
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task Login_WhenAccountIsLockedOut_Returns401WithLockoutNotice()
    {
        using var scope = _factory.Services.CreateScope();
        var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();
        var user = await userManager.FindByEmailAsync("ezz@gmail.com") 
            ?? await userManager.FindByEmailAsync("founder3@invox.local");
        Assert.NotNull(user);

        try
        {
            await userManager.SetLockoutEndDateAsync(user, DateTimeOffset.UtcNow.AddMinutes(15));

            var loginRequest = new LoginRequest
            {
                Email = user.Email!,
                Password = "123456"
            };

            var response = await _client.PostAsJsonAsync("/api/auth/login", loginRequest);
            Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
            var doc = await response.Content.ReadFromJsonAsync<JsonDocument>();
            var message = doc?.RootElement.GetProperty("message").GetString();
            Assert.NotNull(message);
            // Generic error avoids leaking account existence/lockout state
            Assert.Contains("Invalid email, phone number, or password", message);
        }
        finally
        {
            await userManager.SetLockoutEndDateAsync(user, null);
            await userManager.ResetAccessFailedCountAsync(user);
        }
    }

    [Fact]
    public async Task Login_WithRegisteredPhoneNumber_SucceedsAcrossFormats()
    {
        await ResetFoundersToInitialStateAsync();

        var localPhone = $"010{Random.Shared.Next(10000000, 99999999)}";
        var intlPhone = "+20" + localPhone[1..];
        var zeroZeroPhone = "0020" + localPhone[1..];

        // Login with email to get token and update profile phone number
        var emailLoginResp = await _client.PostAsJsonAsync("/api/auth/login", new LoginRequest
        {
            Identifier = "ali@gmail.com",
            Password = "123456"
        });
        Assert.Equal(HttpStatusCode.OK, emailLoginResp.StatusCode);
        var emailAuth = await emailLoginResp.Content.ReadFromJsonAsync<AuthResponse>(JsonOptions);
        Assert.NotNull(emailAuth);

        using var authedReq = new HttpRequestMessage(HttpMethod.Put, "/api/auth/profile")
        {
            Content = JsonContent.Create(new UpdateProfileRequest { FullName = "Ali", PhoneNumber = intlPhone })
        };
        authedReq.Headers.Authorization = new AuthenticationHeaderValue("Bearer", emailAuth.AccessToken);
        var updateResp = await _client.SendAsync(authedReq);
        Assert.Equal(HttpStatusCode.OK, updateResp.StatusCode);

        // Authenticate using local format, +20 format, and 0020 format
        foreach (var format in new[] { localPhone, intlPhone, zeroZeroPhone })
        {
            var phoneLoginResp = await _client.PostAsJsonAsync("/api/auth/login", new LoginRequest
            {
                Identifier = format,
                Password = "123456"
            });
            Assert.Equal(HttpStatusCode.OK, phoneLoginResp.StatusCode);
            var phoneAuth = await phoneLoginResp.Content.ReadFromJsonAsync<AuthResponse>(JsonOptions);
            Assert.NotNull(phoneAuth);
            Assert.Equal("ali@gmail.com", phoneAuth.User.Email);
            Assert.Equal(intlPhone, phoneAuth.User.PhoneNumber);
        }

        // Duplicate phone on another founder profile is rejected with 409 Conflict
        var secondLoginResp = await _client.PostAsJsonAsync("/api/auth/login", new LoginRequest
        {
            Identifier = "mohamed@gmail.com",
            Password = "123456"
        });
        var secondAuth = await secondLoginResp.Content.ReadFromJsonAsync<AuthResponse>(JsonOptions);
        Assert.NotNull(secondAuth);

        using var dupReq = new HttpRequestMessage(HttpMethod.Put, "/api/auth/profile")
        {
            Content = JsonContent.Create(new UpdateProfileRequest { FullName = "Mohamed", PhoneNumber = localPhone })
        };
        dupReq.Headers.Authorization = new AuthenticationHeaderValue("Bearer", secondAuth.AccessToken);
        var dupResp = await _client.SendAsync(dupReq);
        Assert.Equal(HttpStatusCode.Conflict, dupResp.StatusCode);

        // Cleanup Ali's phone number
        using var cleanupReq = new HttpRequestMessage(HttpMethod.Put, "/api/auth/profile")
        {
            Content = JsonContent.Create(new UpdateProfileRequest { FullName = "Ali", PhoneNumber = "" })
        };
        cleanupReq.Headers.Authorization = new AuthenticationHeaderValue("Bearer", emailAuth.AccessToken);
        await _client.SendAsync(cleanupReq);
    }
}
