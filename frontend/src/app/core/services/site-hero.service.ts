import { Injectable, computed, inject, signal } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable, map, tap, shareReplay, finalize } from 'rxjs';
import { environment } from '../../../environments/environment';
import {
  SiteHeroSettings,
  UpdateSiteHeroSettingsDto,
  UploadHeroBackgroundResponse,
  UploadHeroVideoResponse
} from '../models/site-hero.model';
import { HomeSectionsContent, parseHomeSectionsJson } from '../models/home-sections.model';

export const EMPTY_HERO_SETTINGS: SiteHeroSettings = {
  backgroundImageUrl: '',
  backgroundVideoUrl: null,
  overlayOpacity: 72,
  eyebrowAr: '',
  eyebrowEn: '',
  titleAr: '',
  titleEn: '',
  subtitleAr: '',
  subtitleEn: '',
  primaryCtaAr: '',
  primaryCtaEn: '',
  secondaryCtaAr: '',
  secondaryCtaEn: '',
  highlight1Ar: '',
  highlight1En: '',
  highlight2Ar: '',
  highlight2En: '',
  highlight3Ar: '',
  highlight3En: '',
  highlight4Ar: '',
  highlight4En: '',
  servicesTagAr: '',
  servicesTagEn: '',
  servicesTitleAr: '',
  servicesTitleEn: '',
  servicesTitleHighlightAr: '',
  servicesTitleHighlightEn: '',
  servicesSubtitleAr: '',
  servicesSubtitleEn: '',
  methodologyTagAr: '',
  methodologyTagEn: '',
  methodologyTitleAr: '',
  methodologyTitleEn: '',
  methodologyTitleHighlightAr: '',
  methodologyTitleHighlightEn: '',
  methodologySubtitleAr: '',
  methodologySubtitleEn: '',
  projectsTagAr: '',
  projectsTagEn: '',
  projectsTitleAr: '',
  projectsTitleEn: '',
  projectsSubtitleAr: '',
  projectsSubtitleEn: '',
  aboutTagAr: '',
  aboutTagEn: '',
  aboutTitleAr: '',
  aboutTitleEn: '',
  aboutSubtitleAr: '',
  aboutSubtitleEn: '',
  ctaTitleAr: '',
  ctaTitleEn: '',
  ctaSubtitleAr: '',
  ctaSubtitleEn: '',
  ctaButtonAr: '',
  ctaButtonEn: '',
  showServices: true,
  showProjects: true,
  showClients: true,
  showPartners: true,
  showFounders: true,
  showContact: true,
  homeSectionsJson: null,
  updatedAtUtc: null
};

@Injectable({
  providedIn: 'root'
})
export class SiteHeroService {
  private readonly http = inject(HttpClient);
  private readonly publicUrl = `${environment.apiUrl}/site-settings/hero`;
  private readonly adminUrl = `${environment.apiUrl}/admin/site-settings/hero`;
  private readonly legacyCacheKey = 'invox_hero_settings_v1';

  // Never hydrate from stale localStorage or hardcoded defaults — wait strictly for the live API response
  readonly heroSettings = signal<SiteHeroSettings>({ ...EMPTY_HERO_SETTINGS });
  readonly hasBackgroundReady = signal<boolean>(false);
  readonly initialLoaded = signal<boolean>(false);
  readonly homeSections = computed<HomeSectionsContent>(() =>
    parseHomeSectionsJson(this.heroSettings().homeSectionsJson)
  );
  private loaded = false;
  private inFlight$: Observable<SiteHeroSettings> | null = null;

  constructor() {
    // Purge any legacy cached payload left in visitors' browsers (including in-app WebViews)
    try {
      if (typeof localStorage !== 'undefined') {
        localStorage.removeItem(this.legacyCacheKey);
      }
    } catch {
      // Ignore storage access errors
    }
  }

  get isLoaded(): boolean {
    return this.loaded;
  }

  getInFlight(): Observable<SiteHeroSettings> | null {
    return this.inFlight$;
  }

  ensureLoaded(): void {
    if (this.loaded || this.inFlight$) {
      return;
    }
    this.inFlight$ = this.getPublicSettings(true).pipe(
      shareReplay(1),
      finalize(() => {
        this.inFlight$ = null;
      })
    );
    this.inFlight$.subscribe({
      next: () => {},
      error: () => {
        this.loaded = false;
        this.hasBackgroundReady.set(true);
        this.initialLoaded.set(true);
      }
    });
  }

  getPublicSettings(bypassCache = true): Observable<SiteHeroSettings> {
    const url = bypassCache ? `${this.publicUrl}?_=${Date.now()}` : this.publicUrl;
    return this.http.get<Partial<SiteHeroSettings>>(url, {
      headers: {
        'Cache-Control': 'no-cache, no-store, must-revalidate',
        Pragma: 'no-cache'
      }
    }).pipe(
      map(raw => this.normalize(raw)),
      tap(data => {
        this.applySettings(data);
        this.loaded = true;
      })
    );
  }

  updateSettings(dto: UpdateSiteHeroSettingsDto): Observable<SiteHeroSettings> {
    return this.http.put<Partial<SiteHeroSettings>>(this.adminUrl, dto).pipe(
      map(raw => this.normalize(raw)),
      tap(data => {
        this.applySettings(data);
        this.loaded = true;
      })
    );
  }

  uploadBackground(file: File): Observable<UploadHeroBackgroundResponse> {
    const formData = new FormData();
    formData.append('file', file);
    return this.http.post<UploadHeroBackgroundResponse>(`${this.adminUrl}/upload-background`, formData);
  }

  uploadBackgroundVideo(file: File): Observable<UploadHeroVideoResponse> {
    const formData = new FormData();
    formData.append('file', file);
    return this.http.post<UploadHeroVideoResponse>(`${this.adminUrl}/upload-video`, formData);
  }

  private applySettings(data: SiteHeroSettings): void {
    this.heroSettings.set(data);
    this.hasBackgroundReady.set(true);
    this.initialLoaded.set(true);
  }

  private normalize(raw: Partial<SiteHeroSettings>): SiteHeroSettings {
    const opacity = typeof raw.overlayOpacity === 'number' && !Number.isNaN(raw.overlayOpacity)
      ? Math.min(92, Math.max(20, Math.round(raw.overlayOpacity)))
      : EMPTY_HERO_SETTINGS.overlayOpacity;

    const str = (v: unknown): string => (typeof v === 'string' ? v.trim() : '');

    return {
      backgroundImageUrl: str(raw.backgroundImageUrl),
      backgroundVideoUrl: str(raw.backgroundVideoUrl) || null,
      overlayOpacity: opacity,
      eyebrowAr: str(raw.eyebrowAr),
      eyebrowEn: str(raw.eyebrowEn),
      titleAr: str(raw.titleAr),
      titleEn: str(raw.titleEn),
      subtitleAr: str(raw.subtitleAr),
      subtitleEn: str(raw.subtitleEn),
      primaryCtaAr: str(raw.primaryCtaAr),
      primaryCtaEn: str(raw.primaryCtaEn),
      secondaryCtaAr: str(raw.secondaryCtaAr),
      secondaryCtaEn: str(raw.secondaryCtaEn),
      highlight1Ar: str(raw.highlight1Ar),
      highlight1En: str(raw.highlight1En),
      highlight2Ar: str(raw.highlight2Ar),
      highlight2En: str(raw.highlight2En),
      highlight3Ar: str(raw.highlight3Ar),
      highlight3En: str(raw.highlight3En),
      highlight4Ar: str(raw.highlight4Ar),
      highlight4En: str(raw.highlight4En),
      servicesTagAr: str(raw.servicesTagAr),
      servicesTagEn: str(raw.servicesTagEn),
      servicesTitleAr: str(raw.servicesTitleAr),
      servicesTitleEn: str(raw.servicesTitleEn),
      servicesTitleHighlightAr: str(raw.servicesTitleHighlightAr),
      servicesTitleHighlightEn: str(raw.servicesTitleHighlightEn),
      servicesSubtitleAr: str(raw.servicesSubtitleAr),
      servicesSubtitleEn: str(raw.servicesSubtitleEn),
      methodologyTagAr: str(raw.methodologyTagAr),
      methodologyTagEn: str(raw.methodologyTagEn),
      methodologyTitleAr: str(raw.methodologyTitleAr),
      methodologyTitleEn: str(raw.methodologyTitleEn),
      methodologyTitleHighlightAr: str(raw.methodologyTitleHighlightAr),
      methodologyTitleHighlightEn: str(raw.methodologyTitleHighlightEn),
      methodologySubtitleAr: str(raw.methodologySubtitleAr),
      methodologySubtitleEn: str(raw.methodologySubtitleEn),
      projectsTagAr: str(raw.projectsTagAr),
      projectsTagEn: str(raw.projectsTagEn),
      projectsTitleAr: str(raw.projectsTitleAr),
      projectsTitleEn: str(raw.projectsTitleEn),
      projectsSubtitleAr: str(raw.projectsSubtitleAr),
      projectsSubtitleEn: str(raw.projectsSubtitleEn),
      aboutTagAr: str(raw.aboutTagAr),
      aboutTagEn: str(raw.aboutTagEn),
      aboutTitleAr: str(raw.aboutTitleAr),
      aboutTitleEn: str(raw.aboutTitleEn),
      aboutSubtitleAr: str(raw.aboutSubtitleAr),
      aboutSubtitleEn: str(raw.aboutSubtitleEn),
      ctaTitleAr: str(raw.ctaTitleAr),
      ctaTitleEn: str(raw.ctaTitleEn),
      ctaSubtitleAr: str(raw.ctaSubtitleAr),
      ctaSubtitleEn: str(raw.ctaSubtitleEn),
      ctaButtonAr: str(raw.ctaButtonAr),
      ctaButtonEn: str(raw.ctaButtonEn),
      showServices: raw.showServices ?? true,
      showProjects: raw.showProjects ?? true,
      showClients: raw.showClients ?? true,
      showPartners: raw.showPartners ?? true,
      showFounders: raw.showFounders ?? true,
      showContact: raw.showContact ?? true,
      homeSectionsJson: raw.homeSectionsJson ?? null,
      updatedAtUtc: raw.updatedAtUtc ?? null
    };
  }
}
