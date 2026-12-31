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

export const DEFAULT_HERO_SETTINGS: SiteHeroSettings = {
  backgroundImageUrl: 'assets/images/hero/hero-bg.jpg',
  backgroundVideoUrl: null,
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
  highlight1Ar: 'جودة موثوقة وأمان متكامل',
  highlight1En: 'Reliable & Secure',
  highlight2Ar: 'سرعة عالية وأداء سلس',
  highlight2En: 'Fast & High Performance',
  highlight3Ar: 'قابلة للتوسع مع نمو أعمالك',
  highlight3En: 'Built to Scale',
  highlight4Ar: 'دعم فني مستمر بعد الإطلاق',
  highlight4En: 'Ongoing Support',
  servicesTagAr: 'خدماتنا',
  servicesTagEn: 'Our Services',
  servicesTitleAr: 'حلول برمجية متكاملة',
  servicesTitleEn: 'End-to-End Software Engineering',
  servicesTitleHighlightAr: 'لنمو أعمالك',
  servicesTitleHighlightEn: 'Capabilities',
  servicesSubtitleAr: 'نصمم ونبني برمجيات متطورة عبر خمسة مجالات تقنية متخصصة، محوّلين رؤيتك التجارية إلى واقع تقني صلب وقابل للنمو.',
  servicesSubtitleEn: 'We architect and build robust software across five specialized domains, translating business goals into scalable technical reality.',
  methodologyTagAr: 'منهجية العمل',
  methodologyTagEn: 'Engineering Methodology',
  methodologyTitleAr: 'من الفكرة الأولى إلى',
  methodologyTitleEn: 'From Concept to',
  methodologyTitleHighlightAr: 'الإطلاق التشغيلي الكامل',
  methodologyTitleHighlightEn: 'Full Operational Launch',
  methodologySubtitleAr: 'نتبع مسار تنفيذ واضح يضمن الشفافية التامة، سرعة الإنجاز، وجودة عالية في كل مرحلة.',
  methodologySubtitleEn: 'A structured, transparent workflow engineered for clarity, speed, and lasting business quality at every stage.',
  projectsTagAr: 'أعمالنا المختارة',
  projectsTagEn: 'Featured Work',
  projectsTitleAr: 'مشاريع حقيقية في بيئة الإنتاج',
  projectsTitleEn: 'Recent Production Deployments',
  projectsSubtitleAr: 'استكشف دراسات حالة واقعية تعكس عمقنا الهندسي، ومعايير أدائنا، والأثر التجاري الحقيقي الذي أحدثناه.',
  projectsSubtitleEn: 'Explore real-world case studies demonstrating our engineering rigor, performance metrics, and commercial impact.',
  aboutTagAr: 'من نحن',
  aboutTagEn: 'About INVOX',
  aboutTitleAr: 'شريكك التقني لتحويل فكرتك إلى منصة تنمو بثبات',
  aboutTitleEn: 'Your Technology Partner for Sustainable Business Growth',
  aboutSubtitleAr: 'في إنفوكس، نضع نجاح مشروعك أولاً — نبني معك حلولاً رقمية ذكية تعزز المبيعات، تختصر وقت فريقك، وتمنح عملاءك تجربة مريحة واحترافية.',
  aboutSubtitleEn: 'At INVOX, your business growth comes first. We create smart digital products that boost sales, save your team hours every day, and deliver a smooth customer experience that sets you apart.',
  ctaTitleAr: 'هل أنت جاهز لإطلاق مشروعك وتوسيع أعمالك بثقة؟',
  ctaTitleEn: 'Ready to Turn Your Vision Into a Growing Business?',
  ctaSubtitleAr: 'شاركنا فكرتك الآن واحصل على استشارة واضحة وخطة تنفيذ عملية تناسب أهدافك وميزانيتك من اليوم الأول.',
  ctaSubtitleEn: 'Share your goals with our team and get a clear roadmap, realistic timeline, and dedicated support from day one.',
  ctaButtonAr: 'ابدأ مشروعك الآن',
  ctaButtonEn: 'Start Your Project',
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
  private readonly cacheKey = 'invox_hero_settings_v1';

  private readonly initialCache = this.readCachedSettings();
  readonly heroSettings = signal<SiteHeroSettings>(this.initialCache ?? DEFAULT_HERO_SETTINGS);
  // Wait for the live API response before painting hero media so a replaced background never flashes on refresh
  readonly hasBackgroundReady = signal<boolean>(false);
  readonly homeSections = computed<HomeSectionsContent>(() =>
    parseHomeSectionsJson(this.heroSettings().homeSectionsJson)
  );
  private loaded = false;
  private inFlight$: Observable<SiteHeroSettings> | null = null;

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
    this.inFlight$ = this.getPublicSettings().pipe(
      shareReplay(1),
      finalize(() => {
        this.inFlight$ = null;
      })
    );
    this.inFlight$.subscribe({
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
    this.writeCachedSettings(data);
  }

  private readCachedSettings(): SiteHeroSettings | null {
    try {
      if (typeof localStorage === 'undefined') {
        return null;
      }
      const raw = localStorage.getItem(this.cacheKey);
      if (!raw) {
        return null;
      }
      const parsed = JSON.parse(raw) as Partial<SiteHeroSettings>;
      if (!parsed || typeof parsed !== 'object' || !parsed.backgroundImageUrl?.trim()) {
        return null;
      }
      return this.normalize(parsed);
    } catch {
      return null;
    }
  }

  private writeCachedSettings(data: SiteHeroSettings): void {
    try {
      if (typeof localStorage === 'undefined') {
        return;
      }
      localStorage.setItem(this.cacheKey, JSON.stringify(data));
    } catch {
      // Ignore storage quota or private browsing errors
    }
  }

  private normalize(raw: Partial<SiteHeroSettings>): SiteHeroSettings {
    const opacity = typeof raw.overlayOpacity === 'number' && !Number.isNaN(raw.overlayOpacity)
      ? Math.min(92, Math.max(20, Math.round(raw.overlayOpacity)))
      : DEFAULT_HERO_SETTINGS.overlayOpacity;

    return {
      backgroundImageUrl: raw.backgroundImageUrl?.trim() || DEFAULT_HERO_SETTINGS.backgroundImageUrl,
      backgroundVideoUrl: raw.backgroundVideoUrl?.trim() || null,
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
      servicesTagAr: raw.servicesTagAr?.trim() || DEFAULT_HERO_SETTINGS.servicesTagAr,
      servicesTagEn: raw.servicesTagEn?.trim() || DEFAULT_HERO_SETTINGS.servicesTagEn,
      servicesTitleAr: raw.servicesTitleAr?.trim() || DEFAULT_HERO_SETTINGS.servicesTitleAr,
      servicesTitleEn: raw.servicesTitleEn?.trim() || DEFAULT_HERO_SETTINGS.servicesTitleEn,
      servicesTitleHighlightAr: raw.servicesTitleHighlightAr !== undefined ? (raw.servicesTitleHighlightAr ?? '').trim() : DEFAULT_HERO_SETTINGS.servicesTitleHighlightAr,
      servicesTitleHighlightEn: raw.servicesTitleHighlightEn !== undefined ? (raw.servicesTitleHighlightEn ?? '').trim() : DEFAULT_HERO_SETTINGS.servicesTitleHighlightEn,
      servicesSubtitleAr: raw.servicesSubtitleAr?.trim() || DEFAULT_HERO_SETTINGS.servicesSubtitleAr,
      servicesSubtitleEn: raw.servicesSubtitleEn?.trim() || DEFAULT_HERO_SETTINGS.servicesSubtitleEn,
      methodologyTagAr: raw.methodologyTagAr?.trim() || DEFAULT_HERO_SETTINGS.methodologyTagAr,
      methodologyTagEn: raw.methodologyTagEn?.trim() || DEFAULT_HERO_SETTINGS.methodologyTagEn,
      methodologyTitleAr: raw.methodologyTitleAr?.trim() || DEFAULT_HERO_SETTINGS.methodologyTitleAr,
      methodologyTitleEn: raw.methodologyTitleEn?.trim() || DEFAULT_HERO_SETTINGS.methodologyTitleEn,
      methodologyTitleHighlightAr: raw.methodologyTitleHighlightAr !== undefined ? (raw.methodologyTitleHighlightAr ?? '').trim() : DEFAULT_HERO_SETTINGS.methodologyTitleHighlightAr,
      methodologyTitleHighlightEn: raw.methodologyTitleHighlightEn !== undefined ? (raw.methodologyTitleHighlightEn ?? '').trim() : DEFAULT_HERO_SETTINGS.methodologyTitleHighlightEn,
      methodologySubtitleAr: raw.methodologySubtitleAr?.trim() || DEFAULT_HERO_SETTINGS.methodologySubtitleAr,
      methodologySubtitleEn: raw.methodologySubtitleEn?.trim() || DEFAULT_HERO_SETTINGS.methodologySubtitleEn,
      projectsTagAr: raw.projectsTagAr?.trim() || DEFAULT_HERO_SETTINGS.projectsTagAr,
      projectsTagEn: raw.projectsTagEn?.trim() || DEFAULT_HERO_SETTINGS.projectsTagEn,
      projectsTitleAr: raw.projectsTitleAr?.trim() || DEFAULT_HERO_SETTINGS.projectsTitleAr,
      projectsTitleEn: raw.projectsTitleEn?.trim() || DEFAULT_HERO_SETTINGS.projectsTitleEn,
      projectsSubtitleAr: raw.projectsSubtitleAr?.trim() || DEFAULT_HERO_SETTINGS.projectsSubtitleAr,
      projectsSubtitleEn: raw.projectsSubtitleEn?.trim() || DEFAULT_HERO_SETTINGS.projectsSubtitleEn,
      aboutTagAr: raw.aboutTagAr?.trim() || DEFAULT_HERO_SETTINGS.aboutTagAr,
      aboutTagEn: raw.aboutTagEn?.trim() || DEFAULT_HERO_SETTINGS.aboutTagEn,
      aboutTitleAr: raw.aboutTitleAr?.trim() || DEFAULT_HERO_SETTINGS.aboutTitleAr,
      aboutTitleEn: raw.aboutTitleEn?.trim() || DEFAULT_HERO_SETTINGS.aboutTitleEn,
      aboutSubtitleAr: raw.aboutSubtitleAr?.trim() || DEFAULT_HERO_SETTINGS.aboutSubtitleAr,
      aboutSubtitleEn: raw.aboutSubtitleEn?.trim() || DEFAULT_HERO_SETTINGS.aboutSubtitleEn,
      ctaTitleAr: raw.ctaTitleAr?.trim() || DEFAULT_HERO_SETTINGS.ctaTitleAr,
      ctaTitleEn: raw.ctaTitleEn?.trim() || DEFAULT_HERO_SETTINGS.ctaTitleEn,
      ctaSubtitleAr: raw.ctaSubtitleAr?.trim() || DEFAULT_HERO_SETTINGS.ctaSubtitleAr,
      ctaSubtitleEn: raw.ctaSubtitleEn?.trim() || DEFAULT_HERO_SETTINGS.ctaSubtitleEn,
      ctaButtonAr: raw.ctaButtonAr?.trim() || DEFAULT_HERO_SETTINGS.ctaButtonAr,
      ctaButtonEn: raw.ctaButtonEn?.trim() || DEFAULT_HERO_SETTINGS.ctaButtonEn,
      showServices: raw.showServices ?? DEFAULT_HERO_SETTINGS.showServices,
      showProjects: raw.showProjects ?? DEFAULT_HERO_SETTINGS.showProjects,
      showClients: raw.showClients ?? DEFAULT_HERO_SETTINGS.showClients,
      showPartners: raw.showPartners ?? DEFAULT_HERO_SETTINGS.showPartners,
      showFounders: raw.showFounders ?? DEFAULT_HERO_SETTINGS.showFounders,
      showContact: raw.showContact ?? DEFAULT_HERO_SETTINGS.showContact,
      homeSectionsJson: raw.homeSectionsJson ?? null,
      updatedAtUtc: raw.updatedAtUtc ?? null
    };
  }
}
