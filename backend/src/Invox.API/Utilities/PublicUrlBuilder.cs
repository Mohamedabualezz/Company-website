using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Invox.API.Utilities;

/// <summary>
/// Builds public asset URLs strictly from trusted configuration (API_URL) rather than raw Request.Host headers
/// to prevent host-header poisoning and stale domain links.
/// </summary>
public static class PublicUrlBuilder
{
    public static string BuildAssetUrl(HttpContext httpContext, string relativeUrl)
    {
        if (string.IsNullOrWhiteSpace(relativeUrl))
        {
            return string.Empty;
        }

        var normalized = relativeUrl.StartsWith('/') ? relativeUrl : "/" + relativeUrl;
        var config = httpContext.RequestServices.GetService<IConfiguration>();
        var configuredApiBase = config?["API_URL"] ?? config?["App:ApiUrl"];

        if (!string.IsNullOrWhiteSpace(configuredApiBase) &&
            Uri.TryCreate(configuredApiBase.Trim(), UriKind.Absolute, out var uri) &&
            (uri.Scheme == Uri.UriSchemeHttp || uri.Scheme == Uri.UriSchemeHttps))
        {
            return $"{uri.GetLeftPart(UriPartial.Authority)}{normalized}";
        }

        return normalized;
    }
}
