import { Injectable, inject, signal } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable, map, tap } from 'rxjs';
import { environment } from '../../../environments/environment';
import { SiteContactSettings, UpdateSiteContactSettingsDto } from '../models/site-contact.model';

const DEFAULT_CONTACT_SETTINGS: SiteContactSettings = {
  email: 'invox.solutions@gmail.com',
  phone: '+20 100 091 3380',
  emails: ['invox.solutions@gmail.com'],
  phones: ['+20 100 091 3380'],
  workingHoursAr: 'الأحد – الخميس، 09:00 – 20:00 بتوقيت القاهرة',
  workingHoursEn: 'Sun – Thu, 09:00 – 20:00 Cairo Time',
  whatsAppUrl: 'https://wa.me/201000913380',
  facebookUrl: null,
  instagramUrl: 'https://www.instagram.com/invox.eg?hvrq=MTAyZ3B6NnR1MHUxZQ==',
  whatsAppUrls: ['https://wa.me/201000913380'],
  facebookUrls: [],
  instagramUrls: ['https://www.instagram.com/invox.eg?hvrq=MTAyZ3B6NnR1MHUxZQ=='],
  updatedAtUtc: null
};

@Injectable({
  providedIn: 'root'
})
export class SiteContactService {
  private readonly http = inject(HttpClient);
  private readonly publicUrl = `${environment.apiUrl}/site-settings/contact`;
  private readonly adminUrl = `${environment.apiUrl}/admin/site-settings/contact`;

  readonly contactInfo = signal<SiteContactSettings>(DEFAULT_CONTACT_SETTINGS);
  private loaded = false;

  ensureLoaded(): void {
    if (this.loaded) {
      return;
    }
    this.loaded = true;
    this.getPublicSettings().subscribe({
      next: () => {},
      error: () => {
        this.loaded = false;
      }
    });
  }

  getPublicSettings(): Observable<SiteContactSettings> {
    return this.http.get<Partial<SiteContactSettings>>(this.publicUrl).pipe(
      map(raw => this.normalize(raw)),
      tap(data => {
        this.contactInfo.set(data);
        this.loaded = true;
      })
    );
  }

  updateSettings(dto: UpdateSiteContactSettingsDto): Observable<SiteContactSettings> {
    return this.http.put<Partial<SiteContactSettings>>(this.adminUrl, dto).pipe(
      map(raw => this.normalize(raw)),
      tap(data => {
        this.contactInfo.set(data);
        this.loaded = true;
      })
    );
  }

  toTelHref(phone: string): string {
    const cleaned = (phone || '').replace(/[^\d+]/g, '');
    return `tel:${cleaned}`;
  }

  extractWhatsAppPhone(url: string): string {
    if (!url) return '';
    try {
      const parsed = new URL(url);
      let digits = '';
      if (parsed.hostname.includes('wa.me')) {
        digits = parsed.pathname.replace(/\D/g, '');
      } else {
        digits = (parsed.searchParams.get('phone') || '').replace(/\D/g, '');
      }
      if (!digits) return '';
      if (digits.startsWith('20') && digits.length === 12) {
        return `+20 ${digits.slice(2, 5)} ${digits.slice(5, 8)} ${digits.slice(8)}`;
      }
      return `+${digits}`;
    } catch {
      return '';
    }
  }

  extractInstagramHandle(url: string): string {
    if (!url) return '';
    try {
      const parsed = new URL(url);
      const seg = parsed.pathname.split('/').filter(Boolean)[0];
      return seg ? `@${seg}` : '';
    } catch {
      return '';
    }
  }

  private normalize(raw: Partial<SiteContactSettings>): SiteContactSettings {
    const emails = Array.isArray(raw.emails) && raw.emails.length > 0
      ? raw.emails
      : (raw.email ? [raw.email] : []);
    const phones = Array.isArray(raw.phones) && raw.phones.length > 0
      ? raw.phones
      : (raw.phone ? [raw.phone] : []);
    const whatsAppUrls = Array.isArray(raw.whatsAppUrls)
      ? raw.whatsAppUrls
      : (raw.whatsAppUrl ? [raw.whatsAppUrl] : []);
    const facebookUrls = Array.isArray(raw.facebookUrls)
      ? raw.facebookUrls
      : (raw.facebookUrl ? [raw.facebookUrl] : []);
    const instagramUrls = Array.isArray(raw.instagramUrls)
      ? raw.instagramUrls
      : (raw.instagramUrl ? [raw.instagramUrl] : []);

    return {
      email: emails[0] || DEFAULT_CONTACT_SETTINGS.email,
      phone: phones[0] || DEFAULT_CONTACT_SETTINGS.phone,
      emails: emails.length > 0 ? emails : DEFAULT_CONTACT_SETTINGS.emails,
      phones: phones.length > 0 ? phones : DEFAULT_CONTACT_SETTINGS.phones,
      workingHoursAr: raw.workingHoursAr || DEFAULT_CONTACT_SETTINGS.workingHoursAr,
      workingHoursEn: raw.workingHoursEn || DEFAULT_CONTACT_SETTINGS.workingHoursEn,
      whatsAppUrl: whatsAppUrls[0] ?? null,
      facebookUrl: facebookUrls[0] ?? null,
      instagramUrl: instagramUrls[0] ?? null,
      whatsAppUrls,
      facebookUrls,
      instagramUrls,
      updatedAtUtc: raw.updatedAtUtc ?? null
    };
  }
}
