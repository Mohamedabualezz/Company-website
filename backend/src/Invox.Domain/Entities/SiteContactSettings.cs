using System.Text.Json;
using Invox.Domain.Common;

namespace Invox.Domain.Entities;

/// <summary>
/// Stores the company's public direct-inquiry contact details and social channel URLs
/// displayed in the website footer and Contact page. Supports multiple entries per channel.
/// </summary>
public class SiteContactSettings : BaseEntity, IAggregateRoot
{
    // Primary scalar columns (kept synced to the first item of each list for backwards compatibility)
    public string Email { get; private set; } = string.Empty;
    public string Phone { get; private set; } = string.Empty;
    public string WorkingHoursAr { get; private set; } = string.Empty;
    public string WorkingHoursEn { get; private set; } = string.Empty;
    public string? WhatsAppUrl { get; private set; }
    public string? FacebookUrl { get; private set; }
    public string? InstagramUrl { get; private set; }

    // Multi-value JSON columns
    public string? EmailsJson { get; private set; }
    public string? PhonesJson { get; private set; }
    public string? WhatsAppUrlsJson { get; private set; }
    public string? FacebookUrlsJson { get; private set; }
    public string? InstagramUrlsJson { get; private set; }

    // Required for EF Core
    private SiteContactSettings() { }

    public SiteContactSettings(
        IEnumerable<string> emails,
        IEnumerable<string> phones,
        string? workingHoursAr,
        string? workingHoursEn,
        IEnumerable<string>? whatsAppUrls = null,
        IEnumerable<string>? facebookUrls = null,
        IEnumerable<string>? instagramUrls = null)
    {
        ApplyValues(emails, phones, workingHoursAr, workingHoursEn, whatsAppUrls, facebookUrls, instagramUrls);
        CreatedAtUtc = DateTime.UtcNow;
    }

    public void Update(
        IEnumerable<string> emails,
        IEnumerable<string> phones,
        string? workingHoursAr,
        string? workingHoursEn,
        IEnumerable<string>? whatsAppUrls,
        IEnumerable<string>? facebookUrls,
        IEnumerable<string>? instagramUrls)
    {
        ApplyValues(emails, phones, workingHoursAr, workingHoursEn, whatsAppUrls, facebookUrls, instagramUrls);
        UpdatedAtUtc = DateTime.UtcNow;
    }

    public List<string> GetEmails() => DeserializeList(EmailsJson, Email);
    public List<string> GetPhones() => DeserializeList(PhonesJson, Phone);
    public List<string> GetWhatsAppUrls() => DeserializeList(WhatsAppUrlsJson, WhatsAppUrl);
    public List<string> GetFacebookUrls() => DeserializeList(FacebookUrlsJson, FacebookUrl);
    public List<string> GetInstagramUrls() => DeserializeList(InstagramUrlsJson, InstagramUrl);

    private void ApplyValues(
        IEnumerable<string> emails,
        IEnumerable<string> phones,
        string? workingHoursAr,
        string? workingHoursEn,
        IEnumerable<string>? whatsAppUrls,
        IEnumerable<string>? facebookUrls,
        IEnumerable<string>? instagramUrls)
    {
        var emailList = NormalizeList(emails);
        var phoneList = NormalizeList(phones);
        var waList = NormalizeList(whatsAppUrls);
        var fbList = NormalizeList(facebookUrls);
        var igList = NormalizeList(instagramUrls);

        Email = emailList.FirstOrDefault() ?? string.Empty;
        Phone = phoneList.FirstOrDefault() ?? string.Empty;
        WorkingHoursAr = workingHoursAr?.Trim() ?? string.Empty;
        WorkingHoursEn = workingHoursEn?.Trim() ?? string.Empty;
        WhatsAppUrl = waList.FirstOrDefault();
        FacebookUrl = fbList.FirstOrDefault();
        InstagramUrl = igList.FirstOrDefault();

        EmailsJson = JsonSerializer.Serialize(emailList);
        PhonesJson = JsonSerializer.Serialize(phoneList);
        WhatsAppUrlsJson = JsonSerializer.Serialize(waList);
        FacebookUrlsJson = JsonSerializer.Serialize(fbList);
        InstagramUrlsJson = JsonSerializer.Serialize(igList);
    }

    private static List<string> NormalizeList(IEnumerable<string>? values)
    {
        if (values == null) return [];
        return values
            .Where(v => !string.IsNullOrWhiteSpace(v))
            .Select(v => v.Trim())
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .ToList();
    }

    private static List<string> DeserializeList(string? json, string? fallbackScalar)
    {
        if (!string.IsNullOrWhiteSpace(json))
        {
            try
            {
                var list = JsonSerializer.Deserialize<List<string>>(json);
                if (list != null)
                {
                    return NormalizeList(list);
                }
            }
            catch
            {
                // Fall back to scalar value if JSON is malformed
            }
        }

        return string.IsNullOrWhiteSpace(fallbackScalar) ? [] : [fallbackScalar.Trim()];
    }
}
