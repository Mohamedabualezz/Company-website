namespace Invox.Infrastructure.Services;

/// <summary>
/// Validates persisted URLs for images, logos, and external links to prevent javascript:/data:/ftp: injection
/// and path-traversal attempts.
/// </summary>
public static class UrlSecurityValidator
{
    public static bool IsSafeAssetOrHttpUrl(string? value, bool allowRelativeAsset = true)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            return false;
        }

        var trimmed = value.Trim();

        if (trimmed.StartsWith("javascript:", StringComparison.OrdinalIgnoreCase)
            || trimmed.StartsWith("data:", StringComparison.OrdinalIgnoreCase)
            || trimmed.StartsWith("vbscript:", StringComparison.OrdinalIgnoreCase))
        {
            return false;
        }

        if (allowRelativeAsset && (trimmed.StartsWith("/uploads/", StringComparison.Ordinal) || trimmed.StartsWith("/assets/", StringComparison.Ordinal) || trimmed.StartsWith("assets/", StringComparison.Ordinal)))
        {
            return !trimmed.Contains("..", StringComparison.Ordinal)
                && !trimmed.Contains('\\')
                && !trimmed.Contains('\r')
                && !trimmed.Contains('\n');
        }

        if (Uri.TryCreate(trimmed, UriKind.Absolute, out var uri))
        {
            return uri.Scheme.Equals(Uri.UriSchemeHttp, StringComparison.OrdinalIgnoreCase)
                || uri.Scheme.Equals(Uri.UriSchemeHttps, StringComparison.OrdinalIgnoreCase);
        }

        return false;
    }

    public static bool IsSafeExternalHttpUrl(string? value)
        => IsSafeAssetOrHttpUrl(value, allowRelativeAsset: false);
}
