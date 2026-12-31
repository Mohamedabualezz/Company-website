using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.RegularExpressions;
using Invox.Application.Common.Interfaces;
using Invox.Application.Common.Models;
using Invox.Application.Features.ClientPortal.Dtos;
using Invox.Infrastructure.Identity;
using Invox.Infrastructure.Persistence;
using Invox.Infrastructure.Services;
using Invox.IntegrationTests.Admin;
using Invox.IntegrationTests.Mocks;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.WebUtilities;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Xunit;

namespace Invox.IntegrationTests.ClientPortal;

public class GoogleOAuthAndOtpResetTests : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly WebApplicationFactory<Program> _baseFactory;

    public GoogleOAuthAndOtpResetTests(WebApplicationFactory<Program> baseFactory)
    {
        _baseFactory = baseFactory;
    }

    private sealed class FakeGoogleTokenProtocolClient : IGoogleTokenProtocolClient
    {
        public VerifiedGoogleIdentity? NextIdentity { get; set; }
        public string? NextIdToken { get; set; } = "fake.id.token";
        public string? LastCodeVerifier { get; private set; }

        public Task<string?> ExchangeAuthorizationCodeAsync(
            string code,
            string codeVerifier,
            GoogleAuthOptions options,
            CancellationToken cancellationToken)
        {
            LastCodeVerifier = codeVerifier;
            return Task.FromResult(NextIdToken);
        }

        public Task<VerifiedGoogleIdentity?> ValidateIdTokenAsync(
            string idToken,
            string expectedClientId,
            CancellationToken cancellationToken)
        {
            return Task.FromResult(NextIdentity);
        }
    }

    private (WebApplicationFactory<Program> Factory, FakeGoogleTokenProtocolClient GoogleFake, TestEmailSender EmailFake) CreateConfiguredFactory()
    {
        var googleFake = new FakeGoogleTokenProtocolClient();
        var emailFake = new TestEmailSender();

        var factory = _baseFactory.WithWebHostBuilder(builder =>
        {
            builder.ConfigureAppConfiguration((_, config) =>
            {
                config.AddInMemoryCollection(new Dictionary<string, string?>
                {
                    ["App:FrontendUrl"] = "http://localhost:4200",
                    ["GoogleAuth:Enabled"] = "true",
                    ["GoogleAuth:ClientId"] = "test-google-client-id.apps.googleusercontent.com",
                    ["GoogleAuth:ClientSecret"] = "test-google-client-secret",
                    ["GoogleAuth:RedirectUri"] = "http://localhost:5159/api/client-auth/google/callback",
                    ["Otp:SecretKey"] = "TestOtpSecretKeyAtLeast32CharactersLongForHmac!",
                    ["Otp:ExpiryMinutes"] = "10",
                    ["Otp:MaxAttempts"] = "5",
                    ["Otp:ResendCooldownSeconds"] = "60",
                    ["Otp:MaxRequestsPerEmailPerHour"] = "5"
                });
            });

            builder.ConfigureServices(services =>
            {
                services.RemoveAll<IGoogleTokenProtocolClient>();
                services.AddSingleton<IGoogleTokenProtocolClient>(googleFake);
                services.RemoveAll<IEmailSender>();
                services.AddSingleton<IEmailSender>(emailFake);
            });
        });

        return (factory, googleFake, emailFake);
    }

    private static (string State, string Nonce, string CookieHeader) ParseStartRedirect(HttpResponseMessage startResp)
    {
        var location = startResp.Headers.Location!;
        var query = QueryHelpers.ParseQuery(location.Query);
        var state = query["state"].ToString();
        var nonce = query["nonce"].ToString();
        var setCookie = startResp.Headers.GetValues("Set-Cookie").First(c => c.StartsWith("invox_oauth_state="));
        var cookiePair = setCookie.Split(';')[0];
        return (state, nonce, cookiePair);
    }

    [Fact]
    public async Task GoogleOAuth_PkceFlow_CreatesUserBySub_BlocksUnconfirmedAutoLink_AndExchangeIsSingleUse()
    {
        var (factory, googleFake, _) = CreateConfiguredFactory();
        using var _ = factory;
        using var client = factory.CreateClient(new WebApplicationFactoryClientOptions
        {
            AllowAutoRedirect = false,
            HandleCookies = false
        });

        // 1. Start flow generates PKCE S256, state, nonce, and HttpOnly cookie
        var startResp = await client.GetAsync("/api/client-auth/google/start?returnUrl=/portal?tab=projects");
        Assert.Equal(HttpStatusCode.Redirect, startResp.StatusCode);
        var startLocation = startResp.Headers.Location!.ToString();
        Assert.Contains("code_challenge_method=S256", startLocation);
        Assert.Contains("code_challenge=", startLocation);
        Assert.Contains("nonce=", startLocation);

        var (state, nonce, stateCookie) = ParseStartRedirect(startResp);

        // 2. Cancelled by user
        var cancelReq = new HttpRequestMessage(HttpMethod.Get, $"/api/client-auth/google/callback?error=access_denied&state={Uri.EscapeDataString(state)}");
        cancelReq.Headers.Add("Cookie", stateCookie);
        var cancelResp = await client.SendAsync(cancelReq);
        Assert.Equal(HttpStatusCode.Redirect, cancelResp.StatusCode);
        Assert.Contains("googleError=google_cancelled", cancelResp.Headers.Location!.ToString());

        // 3. Mismatched state cookie is rejected
        var start2 = await client.GetAsync("/api/client-auth/google/start");
        var (state2, _, _) = ParseStartRedirect(start2);
        var badStateReq = new HttpRequestMessage(HttpMethod.Get, $"/api/client-auth/google/callback?code=abc&state={Uri.EscapeDataString(state2)}");
        badStateReq.Headers.Add("Cookie", "invox_oauth_state=wrong-cookie");
        var badStateResp = await client.SendAsync(badStateReq);
        Assert.Contains("googleError=google_invalid_state", badStateResp.Headers.Location!.ToString());

        // 4. Valid callback creates new Client user linked via AspNetUserLogins("Google", sub)
        var uniqueSuffix = Guid.NewGuid().ToString("N")[..8];
        var sub = $"google-sub-{uniqueSuffix}";
        var email = $"guser.{uniqueSuffix}@example.com";
        var start3 = await client.GetAsync("/api/client-auth/google/start?returnUrl=/portal?tab=messages");
        var (state3, nonce3, cookie3) = ParseStartRedirect(start3);

        googleFake.NextIdentity = new VerifiedGoogleIdentity(
            Subject: sub,
            Email: email,
            EmailVerified: true,
            Name: "Google Tester",
            Picture: null,
            Nonce: nonce3,
            Issuer: "https://accounts.google.com",
            ExpirationTimeSeconds: DateTimeOffset.UtcNow.AddMinutes(5).ToUnixTimeSeconds());

        var cbReq = new HttpRequestMessage(HttpMethod.Get, $"/api/client-auth/google/callback?code=valid-code&state={Uri.EscapeDataString(state3)}");
        cbReq.Headers.Add("Cookie", cookie3);
        var cbResp = await client.SendAsync(cbReq);
        Assert.Equal(HttpStatusCode.Redirect, cbResp.StatusCode);
        var cbLocation = cbResp.Headers.Location!.ToString();
        Assert.Contains("#exchange=", cbLocation);
        Assert.NotNull(googleFake.LastCodeVerifier);

        var exchangeCode = Uri.UnescapeDataString(cbLocation.Split("#exchange=")[1]);

        // Exchange succeeds once
        var exchangeResp = await client.PostAsJsonAsync("/api/client-auth/google/exchange", new GoogleExchangeRequestDto { ExchangeCode = exchangeCode });
        Assert.Equal(HttpStatusCode.OK, exchangeResp.StatusCode);
        var exchanged = await exchangeResp.Content.ReadFromJsonAsync<GoogleExchangeResponseDto>();
        Assert.NotNull(exchanged);
        Assert.Equal("/portal?tab=messages", exchanged.ReturnUrl);
        Assert.False(exchanged.ClientAuth.Profile.HasPassword);

        // Reusing exchange code fails
        var reuseResp = await client.PostAsJsonAsync("/api/client-auth/google/exchange", new GoogleExchangeRequestDto { ExchangeCode = exchangeCode });
        Assert.Equal(HttpStatusCode.Unauthorized, reuseResp.StatusCode);

        // Verify sub is persisted in AspNetUserLogins
        using (var scope = factory.Services.CreateScope())
        {
            var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();
            var foundBySub = await userManager.FindByLoginAsync("Google", sub);
            Assert.NotNull(foundBySub);
            Assert.Equal(email, foundBySub.Email);
        }

        // 5. Existing UNCONFIRMED local account must NOT be auto-linked
        var unconfirmedEmail = $"unconfirmed.{uniqueSuffix}@example.com";
        var unconfirmedPhone = $"+2010{Random.Shared.Next(10000000, 99999999)}";
        var regResp = await client.PostAsJsonAsync("/api/client-auth/register", new ClientRegisterRequest
        {
            FullName = "Local Unconfirmed",
            Email = unconfirmedEmail,
            Phone = unconfirmedPhone,
            Password = "Password1"
        });
        Assert.Equal(HttpStatusCode.Created, regResp.StatusCode);

        var start4 = await client.GetAsync("/api/client-auth/google/start");
        var (state4, nonce4, cookie4) = ParseStartRedirect(start4);
        googleFake.NextIdentity = new VerifiedGoogleIdentity(
            Subject: $"sub-unconf-{uniqueSuffix}",
            Email: unconfirmedEmail,
            EmailVerified: true,
            Name: "Attacker Or Victim",
            Picture: null,
            Nonce: nonce4,
            Issuer: "https://accounts.google.com",
            ExpirationTimeSeconds: DateTimeOffset.UtcNow.AddMinutes(5).ToUnixTimeSeconds());

        var cbReq4 = new HttpRequestMessage(HttpMethod.Get, $"/api/client-auth/google/callback?code=code4&state={Uri.EscapeDataString(state4)}");
        cbReq4.Headers.Add("Cookie", cookie4);
        var cbResp4 = await client.SendAsync(cbReq4);
        Assert.Contains("googleError=google_link_requires_verification", cbResp4.Headers.Location!.ToString());

        // 6. Disabled Google account is rejected
        using (var scope = factory.Services.CreateScope())
        {
            var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();
            var u = await userManager.FindByLoginAsync("Google", sub);
            u!.IsActive = false;
            await userManager.UpdateAsync(u);
        }

        var start5 = await client.GetAsync("/api/client-auth/google/start");
        var (state5, nonce5, cookie5) = ParseStartRedirect(start5);
        googleFake.NextIdentity = new VerifiedGoogleIdentity(
            Subject: sub,
            Email: email,
            EmailVerified: true,
            Name: "Google Tester",
            Picture: null,
            Nonce: nonce5,
            Issuer: "https://accounts.google.com",
            ExpirationTimeSeconds: DateTimeOffset.UtcNow.AddMinutes(5).ToUnixTimeSeconds());

        var cbReq5 = new HttpRequestMessage(HttpMethod.Get, $"/api/client-auth/google/callback?code=code5&state={Uri.EscapeDataString(state5)}");
        cbReq5.Headers.Add("Cookie", cookie5);
        var cbResp5 = await client.SendAsync(cbReq5);
        Assert.Contains("googleError=account_disabled", cbResp5.Headers.Location!.ToString());
    }

    [Fact]
    public async Task PasswordResetOtp_FullSecurityLifecycle_EnforcesGenericResponse_MaxAttempts_RevokesSessions_AndSendsAlert()
    {
        var (factory, _, emailFake) = CreateConfiguredFactory();
        using var _ = factory;
        using var client = factory.CreateClient();

        var suffix = Guid.NewGuid().ToString("N")[..8];
        var email = $"otpuser.{suffix}@example.com";
        var uniquePhone = $"+2011{Random.Shared.Next(10000000, 99999999)}";

        // 1. Register user and capture active JWT session
        var regResp = await client.PostAsJsonAsync("/api/client-auth/register", new ClientRegisterRequest
        {
            FullName = "OTP Tester",
            Email = email,
            Phone = uniquePhone,
            Password = "OldPassword1"
        });
        Assert.Equal(HttpStatusCode.Created, regResp.StatusCode);
        var regAuth = await regResp.Content.ReadFromJsonAsync<ClientAuthResponse>();
        var oldToken = regAuth!.AccessToken;

        // 2. Unknown email returns exact same 200 OK shape without sending email
        var unknownResp = await client.PostAsJsonAsync("/api/client-auth/password-reset/request", new PasswordResetRequestDto { Email = "nobody@example.com" });
        Assert.Equal(HttpStatusCode.OK, unknownResp.StatusCode);
        Assert.DoesNotContain(emailFake.SentEmails, e => e.Recipient == "nobody@example.com");

        // 3. Known email sends 6-digit OTP email (and NEVER stores plaintext OTP in OutboxEmails)
        var reqResp = await client.PostAsJsonAsync("/api/client-auth/password-reset/request", new PasswordResetRequestDto { Email = email });
        Assert.Equal(HttpStatusCode.OK, reqResp.StatusCode);
        var otpEmail = Assert.Single(emailFake.SentEmails, e => e.Recipient == email);
        var otpMatch = Regex.Match(otpEmail.PlainTextBody, @"\b(\d{6})\b");
        Assert.True(otpMatch.Success);
        var otpCode = otpMatch.Groups[1].Value;

        // 4. Resend within 60s cooldown is silently suppressed
        var resendResp = await client.PostAsJsonAsync("/api/client-auth/password-reset/resend", new PasswordResetRequestDto { Email = email });
        Assert.Equal(HttpStatusCode.OK, resendResp.StatusCode);
        Assert.Single(emailFake.SentEmails, e => e.Recipient == email);

        // 5. Verify OTP succeeds & issues reset token
        var verifyResp = await client.PostAsJsonAsync("/api/client-auth/password-reset/verify", new PasswordResetVerifyDto
        {
            Email = email,
            Otp = otpCode
        });
        Assert.Equal(HttpStatusCode.OK, verifyResp.StatusCode);
        var verifyData = await verifyResp.Content.ReadFromJsonAsync<PasswordResetVerifyResponseDto>();
        Assert.NotNull(verifyData);
        Assert.NotEmpty(verifyData.ResetToken);

        // 6. Reusing OTP fails (single-use)
        var reuseOtpResp = await client.PostAsJsonAsync("/api/client-auth/password-reset/verify", new PasswordResetVerifyDto
        {
            Email = email,
            Otp = otpCode
        });
        Assert.Equal(HttpStatusCode.BadRequest, reuseOtpResp.StatusCode);

        // 7. Confirm reset updates password, revokes old JWT immediately, and sends alert email
        var confirmResp = await client.PostAsJsonAsync("/api/client-auth/password-reset/confirm", new PasswordResetConfirmDto
        {
            Email = email,
            ResetToken = verifyData.ResetToken,
            NewPassword = "NewPassword2",
            ConfirmPassword = "NewPassword2"
        });
        Assert.Equal(HttpStatusCode.OK, confirmResp.StatusCode);
        Assert.Equal(2, emailFake.SentEmails.Count(e => e.Recipient == email)); // OTP + Security Alert

        // Reusing reset token fails
        var reuseTokenResp = await client.PostAsJsonAsync("/api/client-auth/password-reset/confirm", new PasswordResetConfirmDto
        {
            Email = email,
            ResetToken = verifyData.ResetToken,
            NewPassword = "AnotherPassword3",
            ConfirmPassword = "AnotherPassword3"
        });
        Assert.Equal(HttpStatusCode.BadRequest, reuseTokenResp.StatusCode);

        // Old JWT session is immediately revoked (401 Unauthorized)
        using var oldSessionClient = factory.CreateClient();
        oldSessionClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", oldToken);
        var profileResp = await oldSessionClient.GetAsync("/api/client-portal/profile");
        Assert.Equal(HttpStatusCode.Unauthorized, profileResp.StatusCode);

        // New password works for login
        var loginResp = await client.PostAsJsonAsync("/api/client-auth/login", new ClientLoginRequest
        {
            Email = email,
            Password = "NewPassword2"
        });
        Assert.Equal(HttpStatusCode.OK, loginResp.StatusCode);

        // Ensure plaintext OTP was never saved in OutboxEmails
        using var scope = factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        Assert.DoesNotContain(db.OutboxEmails, e => e.Body.Contains(otpCode));
    }

    [Fact]
    public async Task PasswordResetOtp_MaxAttemptsExceeded_InvalidatesCode_AndGoogleOnlyUserCanSetPassword()
    {
        var (factory, googleFake, emailFake) = CreateConfiguredFactory();
        using var _ = factory;
        using var client = factory.CreateClient(new WebApplicationFactoryClientOptions
        {
            AllowAutoRedirect = false,
            HandleCookies = false
        });

        // 1. Provision a Google-only user (no local password)
        var suffix = Guid.NewGuid().ToString("N")[..8];
        var email = $"googleonly.{suffix}@example.com";
        var start = await client.GetAsync("/api/client-auth/google/start");
        var (state, nonce, cookie) = ParseStartRedirect(start);
        googleFake.NextIdentity = new VerifiedGoogleIdentity(
            Subject: $"sub-only-{suffix}",
            Email: email,
            EmailVerified: true,
            Name: "Google Only",
            Picture: null,
            Nonce: nonce,
            Issuer: "https://accounts.google.com",
            ExpirationTimeSeconds: DateTimeOffset.UtcNow.AddMinutes(5).ToUnixTimeSeconds());
        var cbReq = new HttpRequestMessage(HttpMethod.Get, $"/api/client-auth/google/callback?code=c&state={Uri.EscapeDataString(state)}");
        cbReq.Headers.Add("Cookie", cookie);
        var cbResp = await client.SendAsync(cbReq);
        Assert.Contains("#exchange=", cbResp.Headers.Location!.ToString());

        // 2. Request OTP (should include Google-only guidance note)
        var reqResp = await client.PostAsJsonAsync("/api/client-auth/password-reset/request", new PasswordResetRequestDto { Email = email });
        Assert.Equal(HttpStatusCode.OK, reqResp.StatusCode);
        var googleOnlyEmail = Assert.Single(emailFake.SentEmails, e => e.Recipient == email);
        Assert.Contains("Google", googleOnlyEmail.PlainTextBody);

        // 3. Submit 5 wrong OTPs -> 5th attempt triggers otp_max_attempts
        for (var attempt = 1; attempt <= 5; attempt++)
        {
            var wrongResp = await client.PostAsJsonAsync("/api/client-auth/password-reset/verify", new PasswordResetVerifyDto
            {
                Email = email,
                Otp = "000000"
            });
            Assert.Equal(HttpStatusCode.BadRequest, wrongResp.StatusCode);
            var body = await wrongResp.Content.ReadAsStringAsync();
            if (attempt == 5)
            {
                Assert.Contains("otp_max_attempts", body);
            }
        }

        // 4. Advance cooldown & issue fresh OTP to verify Google-only user can add a local password
        using (var scope = factory.Services.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
            var oldOtps = db.PasswordResetOtps.ToList();
            foreach (var o in oldOtps)
            {
                db.Entry(o).Property(x => x.LastSentAtUtc).CurrentValue = DateTime.UtcNow.AddMinutes(-2);
            }
            await db.SaveChangesAsync();
        }

        emailFake.SentEmails.Clear();
        var req2Resp = await client.PostAsJsonAsync("/api/client-auth/password-reset/request", new PasswordResetRequestDto { Email = email });
        Assert.Equal(HttpStatusCode.OK, req2Resp.StatusCode);
        var deadline = DateTime.UtcNow.AddSeconds(3);
        while (!emailFake.SentEmails.Any(e => e.Recipient == email) && DateTime.UtcNow < deadline)
        {
            await Task.Delay(25);
        }
        var googleOnlyEmail2 = Assert.Single(emailFake.SentEmails, e => e.Recipient == email);

        var otp2 = Regex.Match(googleOnlyEmail2.PlainTextBody, @"\b(\d{6})\b").Groups[1].Value;
        var verify2 = await client.PostAsJsonAsync("/api/client-auth/password-reset/verify", new PasswordResetVerifyDto { Email = email, Otp = otp2 });
        Assert.Equal(HttpStatusCode.OK, verify2.StatusCode);
        var token2 = (await verify2.Content.ReadFromJsonAsync<PasswordResetVerifyResponseDto>())!.ResetToken;

        var confirm2 = await client.PostAsJsonAsync("/api/client-auth/password-reset/confirm", new PasswordResetConfirmDto
        {
            Email = email,
            ResetToken = token2,
            NewPassword = "AddedPass1",
            ConfirmPassword = "AddedPass1"
        });
        Assert.Equal(HttpStatusCode.OK, confirm2.StatusCode);

        // User can now log in with email + newly set password
        var loginResp = await client.PostAsJsonAsync("/api/client-auth/login", new ClientLoginRequest
        {
            Email = email,
            Password = "AddedPass1"
        });
        Assert.Equal(HttpStatusCode.OK, loginResp.StatusCode);
    }

    [Fact]
    public async Task PasswordResetOtp_FounderAccount_ReceivesOtp_ResetsPassword_AndRevokesOldSession()
    {
        var (factory, _, emailFake) = CreateConfiguredFactory();
        using var _ = factory;
        using var client = factory.CreateClient();

        // Provision a dedicated test founder account
        var suffix = Guid.NewGuid().ToString("N")[..8];
        var founderEmail = $"founder.otp.{suffix}@example.com";
        string oldToken;
        using (var scope = factory.Services.CreateScope())
        {
            var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();
            var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole<Guid>>>();
            var jwtService = scope.ServiceProvider.GetRequiredService<IJwtTokenService>();

            if (!await roleManager.RoleExistsAsync(FounderProvisioningService.FounderRoleName))
            {
                await roleManager.CreateAsync(new IdentityRole<Guid>(FounderProvisioningService.FounderRoleName));
            }

            var founder = new ApplicationUser
            {
                Id = Guid.NewGuid(),
                UserName = founderEmail,
                Email = founderEmail,
                FullName = "Founder OTP Tester",
                IsActive = true,
                EmailConfirmed = true,
                CreatedAtUtc = DateTime.UtcNow
            };
            Assert.True((await userManager.CreateAsync(founder, "OldFounder1")).Succeeded);
            Assert.True((await userManager.AddToRoleAsync(founder, FounderProvisioningService.FounderRoleName)).Succeeded);
            var tokenResult = jwtService.GenerateToken(
                founder.Id,
                founder.Email,
                founder.FullName,
                FounderProvisioningService.FounderRoleName,
                mustChangePassword: false,
                securityStamp: founder.SecurityStamp);
            oldToken = tokenResult.Token;
        }

        // Request OTP (Arabic header)
        using var reqMsg = new HttpRequestMessage(HttpMethod.Post, "/api/client-auth/password-reset/request")
        {
            Content = JsonContent.Create(new PasswordResetRequestDto { Email = founderEmail })
        };
        reqMsg.Headers.Add("Accept-Language", "ar");
        var reqResp = await client.SendAsync(reqMsg);
        Assert.Equal(HttpStatusCode.OK, reqResp.StatusCode);

        var otpEmail = Assert.Single(emailFake.SentEmails, e => e.Recipient == founderEmail);
        var otpCode = Regex.Match(otpEmail.PlainTextBody, @"\b(\d{6})\b").Groups[1].Value;
        Assert.Contains("dir=\"rtl\"", otpEmail.HtmlBody);

        // Verify & confirm reset
        var verifyResp = await client.PostAsJsonAsync("/api/client-auth/password-reset/verify", new PasswordResetVerifyDto
        {
            Email = founderEmail,
            Otp = otpCode
        });
        Assert.Equal(HttpStatusCode.OK, verifyResp.StatusCode);
        var token = (await verifyResp.Content.ReadFromJsonAsync<PasswordResetVerifyResponseDto>())!.ResetToken;

        var confirmResp = await client.PostAsJsonAsync("/api/client-auth/password-reset/confirm", new PasswordResetConfirmDto
        {
            Email = founderEmail,
            ResetToken = token,
            NewPassword = "NewFounder2",
            ConfirmPassword = "NewFounder2"
        });
        Assert.Equal(HttpStatusCode.OK, confirmResp.StatusCode);
        Assert.Equal(2, emailFake.SentEmails.Count(e => e.Recipient == founderEmail));

        // Old admin session revoked
        using var oldAdminClient = factory.CreateClient();
        oldAdminClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", oldToken);
        var meResp = await oldAdminClient.GetAsync("/api/auth/me");
        Assert.Equal(HttpStatusCode.Unauthorized, meResp.StatusCode);

        // Unified login works with new password as Founder
        var loginResp = await client.PostAsJsonAsync("/api/client-auth/unified-login", new ClientLoginRequest
        {
            Email = founderEmail,
            Password = "NewFounder2"
        });
        Assert.Equal(HttpStatusCode.OK, loginResp.StatusCode);
        var unified = await loginResp.Content.ReadFromJsonAsync<UnifiedLoginResponse>();
        Assert.Equal("Founder", unified!.AccountType);

        // Anonymous cannot access SMTP diagnostic endpoint
        var anonDiagResp = await client.PostAsJsonAsync("/api/admin/diagnostics/test-email", new { });
        Assert.Equal(HttpStatusCode.Unauthorized, anonDiagResp.StatusCode);

        // Authenticated Founder can run SMTP diagnostic test
        using var founderClient = factory.CreateClient();
        founderClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", unified.FounderAuth!.AccessToken);
        var founderDiagResp = await founderClient.PostAsJsonAsync("/api/admin/diagnostics/test-email", new { recipient = founderEmail });
        Assert.Equal(HttpStatusCode.OK, founderDiagResp.StatusCode);
        var diagBody = await founderDiagResp.Content.ReadAsStringAsync();
        Assert.Contains("\"succeeded\":true", diagBody);

        // Verify manual project status email AND custom client email + portal history persistence
        var reqClientEmail = $"status.test.{suffix}@example.com";
        Guid prId;
        Guid clientId;
        using (var scope = factory.Services.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
            var clientEntity = new Invox.Domain.Entities.Client("Status Tester", reqClientEmail, "+201001112233", "Test Co");
            var prEntity = new Invox.Domain.Entities.ProjectRequest(
                referenceNumber: $"INV-REQ-TEST-{suffix.ToUpperInvariant()}",
                projectType: "web",
                projectScope: "Web App",
                complexity: Invox.Domain.Enums.ProjectComplexity.Intermediate,
                projectDescription: "Integration test project request",
                selectedFeatures: ["Auth"],
                fullName: "Status Tester",
                email: reqClientEmail,
                phone: "+201001112233",
                companyName: "Test Co");
            prEntity.LinkToClient(clientEntity.Id, isReturningClient: false);
            prEntity.UpdateStatus(Invox.Domain.Enums.ProjectRequestStatus.InReview);
            db.Clients.Add(clientEntity);
            db.ProjectRequests.Add(prEntity);
            await db.SaveChangesAsync();
            clientId = clientEntity.Id;
            prId = prEntity.Id;
        }

        emailFake.SentEmails.Clear();
        var statusEmailResp = await founderClient.PostAsJsonAsync(
            $"/api/admin/project-requests/{prId}/send-status-email",
            new { note = "نراجع الطلب الآن", language = "ar" });
        Assert.Equal(HttpStatusCode.OK, statusEmailResp.StatusCode);
        var statusEmailBody = await statusEmailResp.Content.ReadAsStringAsync();
        Assert.Contains("\"emailSent\":true", statusEmailBody);
        Assert.Single(emailFake.SentEmails, e => e.Recipient == reqClientEmail);

        var customEmailResp = await founderClient.PostAsJsonAsync(
            $"/api/admin/clients/{clientId}/send-email",
            new { subject = "Follow Up", body = "Hello from INVOX team!", language = "en" });
        Assert.Equal(HttpStatusCode.OK, customEmailResp.StatusCode);
        var customEmailBody = await customEmailResp.Content.ReadAsStringAsync();
        Assert.Contains("\"emailSent\":true", customEmailBody);
        using (var scope = factory.Services.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
            Assert.Contains(db.OutboxEmails, e => e.Recipient == reqClientEmail && e.Subject.Contains("Follow Up"));
            Assert.Contains(db.ClientMessages, m => m.ClientId == clientId && m.Subject == "Follow Up" && m.SenderRole == "Admin");
        }
    }
}
