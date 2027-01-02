import { Injectable, inject, signal } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable, map, tap } from 'rxjs';
import { environment } from '../../../environments/environment';
import { SiteContactSettings, UpdateSiteContactSettingsDto } from '../models/site-contact.model';

export const EMPTY_CONTACT_SETTINGS: SiteContactSettings = {
  email: '',
  phone: '',
  emails: [],
  phones: [],
  workingHoursAr: '',
  workingHoursEn: '',
  whatsAppUrl: null,
  facebookUrl: null,
  instagramUrl: null,
  whatsAppUrls: [],
  facebookUrls: [],
  instagramUrls: [],
  updatedAtUtc: null
};

@Injectable({
  providedIn: 'root'
})
export class SiteContactService {
  private readonly http = inject(HttpClient);
  private readonly publicUrl = `${environment.apiUrl}/site-settings/contact`;
  private readonly adminUrl = `${environment.apiUrl}/admin/site-settings/contact`;

  readonly contactInfo = signal<SiteContactSettings>({ ...EMPTY_CONTACT_SETTINGS });
  readonly initialLoaded = signal<boolean>(false);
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
        this.initialLoaded.set(true);
      }
    });
  }

  getPublicSettings(): Observable<SiteContactSettings> {
    const url = `${this.publicUrl}?_=${Date.now()}`;
    return this.http.get<Partial<SiteContactSettings>>(url, {
      headers: {
        'Cache-Control': 'no-cache, no-store, must-revalidate',
        Pragma: 'no-cache'
      }
    }).pipe(
      map(raw => this.normalize(raw)),
      tap(data => {
        this.contactInfo.set(data);
        this.initialLoaded.set(true);
        this.loaded = true;
      })
    );
  }

  updateSettings(dto: UpdateSiteContactSettingsDto): Observable<SiteContactSettings> {
    return this.http.put<Partial<SiteContactSettings>>(this.adminUrl, dto).pipe(
      map(raw => this.normalize(raw)),
      tap(data => {
        this.contactInfo.set(data);
        this.initialLoaded.set(true);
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
    const cleanList = (arr: unknown, single?: string | null): string[] => {
      if (Array.isArray(arr)) {
        return arr.filter((v): v is string => typeof v === 'string').map(v => v.trim()).filter(Boolean);
      }
      const trimmed = typeof single === 'string' ? single.trim() : '';
      return trimmed ? [trimmed] : [];
    };

    const emails = cleanList(raw.emails, raw.email);
    const phones = cleanList(raw.phones, raw.phone);
    const whatsAppUrls = cleanList(raw.whatsAppUrls, raw.whatsAppUrl);
    const facebookUrls = cleanList(raw.facebookUrls, raw.facebookUrl);
    const instagramUrls = cleanList(raw.instagramUrls, raw.instagramUrl);

    return {
      email: emails[0] ?? '',
      phone: phones[0] ?? '',
      emails,
      phones,
      workingHoursAr: typeof raw.workingHoursAr === 'string' ? raw.workingHoursAr.trim() : '',
      workingHoursEn: typeof raw.workingHoursEn === 'string' ? raw.workingHoursEn.trim() : '',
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
