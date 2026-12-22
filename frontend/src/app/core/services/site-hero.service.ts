import { Injectable, inject, signal } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable, map, tap } from 'rxjs';
import { environment } from '../../../environments/environment';
import {
  SiteHeroSettings,
  UpdateSiteHeroSettingsDto,
  UploadHeroBackgroundResponse
} from '../models/site-hero.model';

export const DEFAULT_HERO_SETTINGS: SiteHeroSettings = {
  backgroundImageUrl: 'assets/images/hero/hero-bg.jpg',
  overlayOpacity: 72,
  eyebrowAr: 'شريكك التقني للنمو والنجاح',
  eyebrowEn: 'Your Tech Partner for Growth',
  titleAr: 'نبني برمجيات مخصصة تنمّي أعمالك',
  titleEn: 'Custom Software Built to Grow Your Business',
  subtitleAr: 'في إنفوكس، نحوّل أفكارك إلى منصات رقمية سريعة وآمنة وقابلة للتوسع، لتدير أعمالك بكفاءة أعلى وتقدّم تجربة استثنائية لعملائك.',
  subtitleEn: 'At INVOX, we turn your ideas into fast, secure, and scalable digital platforms that streamline operations and deliver an exceptional experience for your customers.',
  primaryCtaAr: 'ابدأ مشروعك',
  primaryCtaEn: 'Start a Project',
  secondaryCtaAr: 'شاهد مشاريعنا',
  secondaryCtaEn: 'View Our Projects',
  highlight1Ar: 'شغل مضمون وأمان كامل',
  highlight1En: 'Reliable & Secure',
  highlight2Ar: 'سرعة عالية وأداء سلس',
  highlight2En: 'Fast & High Performance',
  highlight3Ar: 'تكبر معاك وقت ما تكبر',
  highlight3En: 'Built to Scale',
  highlight4Ar: 'معاك في الدعم علطول',
  highlight4En: 'Ongoing Support',
  updatedAtUtc: null
};

@Injectable({
  providedIn: 'root'
})
export class SiteHeroService {
  private readonly http = inject(HttpClient);
  private readonly publicUrl = `${environment.apiUrl}/site-settings/hero`;
  private readonly adminUrl = `${environment.apiUrl}/admin/site-settings/hero`;

  readonly heroSettings = signal<SiteHeroSettings>(DEFAULT_HERO_SETTINGS);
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

  getPublicSettings(): Observable<SiteHeroSettings> {
    return this.http.get<Partial<SiteHeroSettings>>(this.publicUrl).pipe(
      map(raw => this.normalize(raw)),
      tap(data => {
        this.heroSettings.set(data);
        this.loaded = true;
      })
    );
  }

  updateSettings(dto: UpdateSiteHeroSettingsDto): Observable<SiteHeroSettings> {
    return this.http.put<Partial<SiteHeroSettings>>(this.adminUrl, dto).pipe(
      map(raw => this.normalize(raw)),
      tap(data => {
        this.heroSettings.set(data);
        this.loaded = true;
      })
    );
  }

  uploadBackground(file: File): Observable<UploadHeroBackgroundResponse> {
    const formData = new FormData();
    formData.append('file', file);
    return this.http.post<UploadHeroBackgroundResponse>(`${this.adminUrl}/upload-background`, formData);
  }

  private normalize(raw: Partial<SiteHeroSettings>): SiteHeroSettings {
    const opacity = typeof raw.overlayOpacity === 'number' && !Number.isNaN(raw.overlayOpacity)
      ? Math.min(92, Math.max(20, Math.round(raw.overlayOpacity)))
      : DEFAULT_HERO_SETTINGS.overlayOpacity;

    return {
      backgroundImageUrl: raw.backgroundImageUrl?.trim() || DEFAULT_HERO_SETTINGS.backgroundImageUrl,
      overlayOpacity: opacity,
      eyebrowAr: raw.eyebrowAr?.trim() || DEFAULT_HERO_SETTINGS.eyebrowAr,
      eyebrowEn: raw.eyebrowEn?.trim() || DEFAULT_HERO_SETTINGS.eyebrowEn,
      titleAr: raw.titleAr?.trim() || DEFAULT_HERO_SETTINGS.titleAr,
      titleEn: raw.titleEn?.trim() || DEFAULT_HERO_SETTINGS.titleEn,
      subtitleAr: raw.subtitleAr?.trim() || DEFAULT_HERO_SETTINGS.subtitleAr,
      subtitleEn: raw.subtitleEn?.trim() || DEFAULT_HERO_SETTINGS.subtitleEn,
      primaryCtaAr: raw.primaryCtaAr?.trim() || DEFAULT_HERO_SETTINGS.primaryCtaAr,
      primaryCtaEn: raw.primaryCtaEn?.trim() || DEFAULT_HERO_SETTINGS.primaryCtaEn,
      secondaryCtaAr: raw.secondaryCtaAr?.trim() || DEFAULT_HERO_SETTINGS.secondaryCtaAr,
      secondaryCtaEn: raw.secondaryCtaEn?.trim() || DEFAULT_HERO_SETTINGS.secondaryCtaEn,
      highlight1Ar: raw.highlight1Ar?.trim() || DEFAULT_HERO_SETTINGS.highlight1Ar,
      highlight1En: raw.highlight1En?.trim() || DEFAULT_HERO_SETTINGS.highlight1En,
      highlight2Ar: raw.highlight2Ar?.trim() || DEFAULT_HERO_SETTINGS.highlight2Ar,
      highlight2En: raw.highlight2En?.trim() || DEFAULT_HERO_SETTINGS.highlight2En,
      highlight3Ar: raw.highlight3Ar?.trim() || DEFAULT_HERO_SETTINGS.highlight3Ar,
      highlight3En: raw.highlight3En?.trim() || DEFAULT_HERO_SETTINGS.highlight3En,
      highlight4Ar: raw.highlight4Ar?.trim() || DEFAULT_HERO_SETTINGS.highlight4Ar,
      highlight4En: raw.highlight4En?.trim() || DEFAULT_HERO_SETTINGS.highlight4En,
      updatedAtUtc: raw.updatedAtUtc ?? null
    };
  }
}
