using Invox.Application.Features.ClientPortal.Dtos;

namespace Invox.Application.Common.Interfaces;

public record GoogleStartResult(string AuthorizationUrl, string StateCookieValue, DateTime ExpiresAtUtc);

public record GoogleCallbackResult(bool Succeeded, string RedirectUrl, string? ErrorCode = null);

public interface IGoogleOAuthService
{
    bool IsConfigured { get; }
    string? ClientId { get; }

    Task<GoogleStartResult> StartAuthorizationAsync(
        string? returnUrl,
        string language,
        CancellationToken cancellationToken = default);

    Task<GoogleCallbackResult> HandleCallbackAsync(
        string? code,
        string? state,
        string? stateCookieValue,
        string? providerError,
        string fallbackLanguage,
        CancellationToken cancellationToken = default);

    Task<GoogleExchangeResponseDto?> ExchangeCodeAsync(
        string exchangeCode,
        CancellationToken cancellationToken = default);
}
