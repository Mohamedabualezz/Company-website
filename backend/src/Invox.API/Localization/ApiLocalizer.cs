namespace Invox.API.Localization;

/// <summary>
/// Lightweight request-scoped helper to return English or Arabic API messages based on the Accept-Language header.
/// Defaults to English when no Arabic preference is provided so existing English clients and tests stay unchanged.
/// </summary>
public static class ApiLocalizer
{
    public static bool IsArabic(HttpContext? context)
    {
        var header = context?.Request.Headers.AcceptLanguage.ToString();
        if (string.IsNullOrWhiteSpace(header))
        {
            return false;
        }

        // Check primary language token (e.g. "ar", "ar-EG,ar;q=0.9,en;q=0.8")
        var first = header.Split(',')[0].Trim();
        return first.StartsWith("ar", StringComparison.OrdinalIgnoreCase);
    }

    public static string Pick(HttpContext? context, string en, string ar)
        => IsArabic(context) ? ar : en;
}
