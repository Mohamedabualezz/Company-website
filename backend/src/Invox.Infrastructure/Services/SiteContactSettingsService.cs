using System.Net.Mail;
using Invox.Application.Common.Interfaces;
using Invox.Application.Features.SiteSettings.Dtos;
using Invox.Application.Features.SiteSettings.Services;
using Invox.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Invox.Infrastructure.Services;

public class SiteContactSettingsService : ISiteContactSettingsService
{
    private const int MaxEntriesPerChannel = 10;
    private readonly IApplicationDbContext _context;

    public SiteContactSettingsService(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<SiteContactSettingsDto> GetAsync(CancellationToken cancellationToken = default)
    {
        var entity = await _context.SiteContactSettings
            .AsNoTracking()
            .OrderBy(x => x.CreatedAtUtc)
            .FirstOrDefaultAsync(cancellationToken);

        if (entity == null)
        {
            return new SiteContactSettingsDto
            {
                Email = SiteContactSettings.DefaultEmail,
                Phone = SiteContactSettings.DefaultPhone,
                Emails = [SiteContactSettings.DefaultEmail],
                Phones = [SiteContactSettings.DefaultPhone],
                WorkingHoursAr = SiteContactSettings.DefaultWorkingHoursAr,
                WorkingHoursEn = SiteContactSettings.DefaultWorkingHoursEn,
                WhatsAppUrl = SiteContactSettings.DefaultWhatsAppUrl,
                FacebookUrl = null,
                InstagramUrl = SiteContactSettings.DefaultInstagramUrl,
                WhatsAppUrls = [SiteContactSettings.DefaultWhatsAppUrl],
                FacebookUrls = [],
                InstagramUrls = [SiteContactSettings.DefaultInstagramUrl],
                UpdatedAtUtc = null
            };
        }

        return MapToDto(entity);
    }

    public async Task<SiteContactSettingsDto> UpdateAsync(
        UpdateSiteContactSettingsDto dto,
        CancellationToken cancellationToken = default)
    {
        var rawEmails = dto.Emails != null
            ? dto.Emails
            : (string.IsNullOrWhiteSpace(dto.Email) ? [] : [dto.Email]);

        var rawPhones = dto.Phones != null
            ? dto.Phones
            : (string.IsNullOrWhiteSpace(dto.Phone) ? [] : [dto.Phone]);

        var rawWhatsApp = dto.WhatsAppUrls != null
            ? dto.WhatsAppUrls
            : (string.IsNullOrWhiteSpace(dto.WhatsAppUrl) ? [] : [dto.WhatsAppUrl]);

        var rawFacebook = dto.FacebookUrls != null
            ? dto.FacebookUrls
            : (string.IsNullOrWhiteSpace(dto.FacebookUrl) ? [] : [dto.FacebookUrl]);

        var rawInstagram = dto.InstagramUrls != null
            ? dto.InstagramUrls
            : (string.IsNullOrWhiteSpace(dto.InstagramUrl) ? [] : [dto.InstagramUrl]);

        var emails = ValidateEmails(rawEmails);
        var phones = ValidatePhones(rawPhones);
        var whatsAppUrls = ValidateHttpUrls(rawWhatsApp, nameof(dto.WhatsAppUrls));
        var facebookUrls = ValidateHttpUrls(rawFacebook, nameof(dto.FacebookUrls));
        var instagramUrls = ValidateHttpUrls(rawInstagram, nameof(dto.InstagramUrls));

        var entity = await _context.SiteContactSettings
            .OrderBy(x => x.CreatedAtUtc)
            .FirstOrDefaultAsync(cancellationToken);

        if (entity == null)
        {
            entity = new SiteContactSettings(
                emails: emails,
                phones: phones,
                workingHoursAr: dto.WorkingHoursAr,
                workingHoursEn: dto.WorkingHoursEn,
                whatsAppUrls: whatsAppUrls,
                facebookUrls: facebookUrls,
                instagramUrls: instagramUrls);

            _context.SiteContactSettings.Add(entity);
        }
        else
        {
            entity.Update(
                emails: emails,
                phones: phones,
                workingHoursAr: dto.WorkingHoursAr,
                workingHoursEn: dto.WorkingHoursEn,
                whatsAppUrls: whatsAppUrls,
                facebookUrls: facebookUrls,
                instagramUrls: instagramUrls);
        }

        try
        {
            await _context.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateException)
        {
            var existing = await _context.SiteContactSettings
                .OrderBy(x => x.CreatedAtUtc)
                .FirstOrDefaultAsync(cancellationToken);
            if (existing == null) throw;

            existing.Update(
                emails: emails,
                phones: phones,
                workingHoursAr: dto.WorkingHoursAr,
                workingHoursEn: dto.WorkingHoursEn,
                whatsAppUrls: whatsAppUrls,
                facebookUrls: facebookUrls,
                instagramUrls: instagramUrls);

            await _context.SaveChangesAsync(cancellationToken);
            return MapToDto(existing);
        }

        return MapToDto(entity);
    }

    private static List<string> ValidateEmails(IEnumerable<string> rawValues)
    {
        var list = CleanDistinct(rawValues);
        if (list.Count == 0)
        {
            throw new ArgumentException("At least one valid email address is required.");
        }
        if (list.Count > MaxEntriesPerChannel)
        {
            throw new ArgumentException($"A maximum of {MaxEntriesPerChannel} email addresses are allowed.");
        }

        foreach (var email in list)
        {
            if (email.Length > 256 || !MailAddress.TryCreate(email, out var addr) || !string.Equals(addr.Address, email, StringComparison.OrdinalIgnoreCase))
            {
                throw new ArgumentException($"'{email}' is not a valid email address.");
            }
        }

        return list;
    }

    private static List<string> ValidatePhones(IEnumerable<string> rawValues)
    {
        var list = CleanDistinct(rawValues);
        if (list.Count == 0)
        {
            throw new ArgumentException("At least one phone number is required.");
        }
        if (list.Count > MaxEntriesPerChannel)
        {
            throw new ArgumentException($"A maximum of {MaxEntriesPerChannel} phone numbers are allowed.");
        }

        foreach (var phone in list)
        {
            if (phone.Length > 40)
            {
                throw new ArgumentException($"Phone number '{phone}' exceeds 40 characters.");
            }
        }

        return list;
    }

    private static List<string> ValidateHttpUrls(IEnumerable<string> rawValues, string fieldName)
    {
        var list = CleanDistinct(rawValues);
        if (list.Count > MaxEntriesPerChannel)
        {
            throw new ArgumentException($"A maximum of {MaxEntriesPerChannel} links are allowed for {fieldName}.");
        }

        foreach (var url in list)
        {
            if (url.Length > 500 ||
                !Uri.TryCreate(url, UriKind.Absolute, out var uri) ||
                (uri.Scheme != Uri.UriSchemeHttp && uri.Scheme != Uri.UriSchemeHttps))
            {
                throw new ArgumentException($"{fieldName} entry '{url}' must be a valid http:// or https:// URL.");
            }
        }

        return list;
    }

    private static List<string> CleanDistinct(IEnumerable<string>? values)
    {
        if (values == null) return [];
        return values
            .Where(v => !string.IsNullOrWhiteSpace(v))
            .Select(v => v.Trim())
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .ToList();
    }

    private static SiteContactSettingsDto MapToDto(SiteContactSettings entity)
    {
        var emails = entity.GetEmails();
        var phones = entity.GetPhones();
        var wa = entity.GetWhatsAppUrls();
        var fb = entity.GetFacebookUrls();
        var ig = entity.GetInstagramUrls();

        return new SiteContactSettingsDto
        {
            Email = emails.FirstOrDefault() ?? entity.Email,
            Phone = phones.FirstOrDefault() ?? entity.Phone,
            Emails = emails,
            Phones = phones,
            WorkingHoursAr = entity.WorkingHoursAr,
            WorkingHoursEn = entity.WorkingHoursEn,
            WhatsAppUrl = wa.FirstOrDefault(),
            FacebookUrl = fb.FirstOrDefault(),
            InstagramUrl = ig.FirstOrDefault(),
            WhatsAppUrls = wa,
            FacebookUrls = fb,
            InstagramUrls = ig,
            UpdatedAtUtc = entity.UpdatedAtUtc ?? entity.CreatedAtUtc
        };
    }
}
