import { Component, HostListener, OnInit, computed, inject, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormBuilder, FormGroup, FormsModule, ReactiveFormsModule, Validators } from '@angular/forms';
import { RouterLink } from '@angular/router';
import { SiteHeroService, DEFAULT_HERO_SETTINGS } from '../../../core/services/site-hero.service';
import { AdminI18nService } from '../../../core/services/admin-i18n.service';
import { SiteHeroSettings, UpdateSiteHeroSettingsDto } from '../../../core/models/site-hero.model';
import {
  EditableAboutPillar,
  EditableAssuranceItem,
  HomeSectionsContent,
  cloneDefaultHomeSections,
  parseHomeSectionsJson
} from '../../../core/models/home-sections.model';

export type HomeSectionKey =
  | 'hero'
  | 'services'
  | 'projects'
  | 'methodology'
  | 'about'
  | 'partners'
  | 'cta'
  | 'visibility';

interface SectionHubCard {
  key: HomeSectionKey;
  order: string;
  icon: HomeSectionKey;
  titleAr: string;
  titleEn: string;
  descAr: string;
  descEn: string;
  quickLink?: string;
  quickLinkAr?: string;
  quickLinkEn?: string;
}

@Component({
  selector: 'app-admin-hero-settings',
  standalone: true,
  imports: [CommonModule, FormsModule, ReactiveFormsModule, RouterLink],
  templateUrl: './admin-hero-settings.component.html',
  styleUrl: './admin-hero-settings.component.scss'
})
export class AdminHeroSettingsComponent implements OnInit {
  private readonly fb = inject(FormBuilder);
  private readonly heroService = inject(SiteHeroService);
  readonly i18n = inject(AdminI18nService);

  readonly isLoading = signal<boolean>(true);
  readonly isSaving = signal<boolean>(false);
  readonly isUploading = signal<boolean>(false);
  readonly isUploadingVideo = signal<boolean>(false);
  readonly successMessage = signal<string | null>(null);
  readonly errorMessage = signal<string | null>(null);
  readonly lastUpdatedUtc = signal<string | null>(null);
  readonly previewLang = signal<'ar' | 'en'>('ar');

  readonly activeSection = signal<HomeSectionKey | null>(null);
  readonly sectionsDraft = signal<HomeSectionsContent>(cloneDefaultHomeSections());
  readonly sectionsDirty = signal<boolean>(false);

  private lastSavedSnapshot: SiteHeroSettings | null = null;

  readonly hubCards: SectionHubCard[] = [
    {
      key: 'hero',
      order: '01',
      icon: 'hero',
      titleAr: 'الهيرو (الواجهة الرئيسية)',
      titleEn: 'Hero Section',
      descAr: 'الصورة أو الفيديو بالخلفية، شفافية الطبقة، العنوان المتحرك، الأزرار، والمميزات الأربع.',
      descEn: 'Background image or video, overlay opacity, headline, CTAs, highlights, and microcopy.'
    },
    {
      key: 'services',
      order: '02',
      icon: 'services',
      titleAr: 'سكشن الخدمات',
      titleEn: 'Services Section',
      descAr: 'عنوان القسم والشارة + تعديل جميع كروت الخدمات الـ 5 وشريط الطلب المخصص بالأسفل.',
      descEn: 'Section heading, all 5 service cards, button labels, and the custom project CTA strip.'
    },
    {
      key: 'projects',
      order: '03',
      icon: 'projects',
      titleAr: 'سكشن المشاريع المميزة',
      titleEn: 'Featured Projects',
      descAr: 'الشارة، العنوان، الوصف، وإظهار/إخفاء القسم في الصفحة الرئيسية.',
      descEn: 'Tag, title, subtitle, and visibility toggle for the featured projects showcase.',
      quickLink: '/admin/portfolio',
      quickLinkAr: 'إدارة المشاريع',
      quickLinkEn: 'Manage Projects'
    },
    {
      key: 'methodology',
      order: '04',
      icon: 'methodology',
      titleAr: 'منهجية العمل (إزاي بنشتغل)',
      titleEn: 'Work Methodology',
      descAr: 'عنوان القسم + تعديل تفاصيل المراحل الـ 5 بالكامل (العنوان، الوصف، الملاحظة، المخرجات).',
      descEn: 'Section heading and full editing of all 5 stages, callouts, and deliverables.'
    },
    {
      key: 'about',
      order: '05',
      icon: 'about',
      titleAr: 'سكشن من نحن',
      titleEn: 'About INVOX',
      descAr: 'العنوان والكلام الرئيسي + ضماناتنا الفعلية مع كل عميل + الكروت الصغيرة بالأسفل.',
      descEn: 'Main narrative, concrete client assurances, and the bottom value pillars.'
    },
    {
      key: 'partners',
      order: '06',
      icon: 'partners',
      titleAr: 'سكشن شركائنا',
      titleEn: 'Our Partners',
      descAr: 'العنوان، الجزء الملوّن، الوصف، وإظهار/إخفاء السكشن المتحرك ثلاثي الأبعاد.',
      descEn: 'Title, highlighted phrase, subtitle, and visibility toggle for the 3D carousel.',
      quickLink: '/admin/partners',
      quickLinkAr: 'إدارة الشركاء',
      quickLinkEn: 'Manage Partners'
    },
    {
      key: 'cta',
      order: '07',
      icon: 'cta',
      titleAr: 'بانر الدعوة لاتخاذ إجراء',
      titleEn: 'Bottom CTA Banner',
      descAr: 'البانر الختامي أسفل الصفحة الرئيسية: العنوان، الوصف، نص الزر، والنص التطميني.',
      descEn: 'Closing conversion banner: title, subtitle, button text, and reassuring microcopy.'
    },
    {
      key: 'visibility',
      order: '08',
      icon: 'visibility',
      titleAr: 'إظهار وإخفاء الصفحات والأقسام',
      titleEn: 'Page & Section Visibility',
      descAr: 'التحكم السريع في ظهور صفحات الموقع في الناف بار والفوتر والصفحة الرئيسية.',
      descEn: 'Control which public pages and homepage sections are visible to visitors.'
    }
  ];

  readonly activeCard = computed(() => {
    const key = this.activeSection();
    if (!key) return null;
    return this.hubCards.find(c => c.key === key) ?? null;
  });

  readonly visiblePagesCount = computed(() => {
    const v = this.form.getRawValue();
    return [
      v.showServices !== false,
      v.showProjects !== false,
      v.showClients !== false,
      v.showPartners !== false,
      v.showFounders !== false,
      v.showContact !== false
    ].filter(Boolean).length;
  });

  form: FormGroup = this.fb.group({
    backgroundImageUrl: [DEFAULT_HERO_SETTINGS.backgroundImageUrl, [Validators.required, Validators.maxLength(600)]],
    backgroundVideoUrl: [DEFAULT_HERO_SETTINGS.backgroundVideoUrl, [Validators.maxLength(600)]],
    overlayOpacity: [DEFAULT_HERO_SETTINGS.overlayOpacity, [Validators.required, Validators.min(20), Validators.max(92)]],
    eyebrowAr: [DEFAULT_HERO_SETTINGS.eyebrowAr, [Validators.required, Validators.maxLength(160)]],
    eyebrowEn: [DEFAULT_HERO_SETTINGS.eyebrowEn, [Validators.required, Validators.maxLength(160)]],
    titleAr: [DEFAULT_HERO_SETTINGS.titleAr, [Validators.required, Validators.maxLength(200)]],
    titleEn: [DEFAULT_HERO_SETTINGS.titleEn, [Validators.required, Validators.maxLength(200)]],
    subtitleAr: [DEFAULT_HERO_SETTINGS.subtitleAr, [Validators.required, Validators.maxLength(600)]],
    subtitleEn: [DEFAULT_HERO_SETTINGS.subtitleEn, [Validators.required, Validators.maxLength(600)]],
    primaryCtaAr: [DEFAULT_HERO_SETTINGS.primaryCtaAr, [Validators.required, Validators.maxLength(80)]],
    primaryCtaEn: [DEFAULT_HERO_SETTINGS.primaryCtaEn, [Validators.required, Validators.maxLength(80)]],
    secondaryCtaAr: [DEFAULT_HERO_SETTINGS.secondaryCtaAr, [Validators.required, Validators.maxLength(80)]],
    secondaryCtaEn: [DEFAULT_HERO_SETTINGS.secondaryCtaEn, [Validators.required, Validators.maxLength(80)]],
    highlight1Ar: [DEFAULT_HERO_SETTINGS.highlight1Ar, [Validators.required, Validators.maxLength(120)]],
    highlight1En: [DEFAULT_HERO_SETTINGS.highlight1En, [Validators.required, Validators.maxLength(120)]],
    highlight2Ar: [DEFAULT_HERO_SETTINGS.highlight2Ar, [Validators.required, Validators.maxLength(120)]],
    highlight2En: [DEFAULT_HERO_SETTINGS.highlight2En, [Validators.required, Validators.maxLength(120)]],
    highlight3Ar: [DEFAULT_HERO_SETTINGS.highlight3Ar, [Validators.required, Validators.maxLength(120)]],
    highlight3En: [DEFAULT_HERO_SETTINGS.highlight3En, [Validators.required, Validators.maxLength(120)]],
    highlight4Ar: [DEFAULT_HERO_SETTINGS.highlight4Ar, [Validators.required, Validators.maxLength(120)]],
    highlight4En: [DEFAULT_HERO_SETTINGS.highlight4En, [Validators.required, Validators.maxLength(120)]],
    servicesTagAr: [DEFAULT_HERO_SETTINGS.servicesTagAr, [Validators.maxLength(120)]],
    servicesTagEn: [DEFAULT_HERO_SETTINGS.servicesTagEn, [Validators.maxLength(120)]],
    servicesTitleAr: [DEFAULT_HERO_SETTINGS.servicesTitleAr, [Validators.maxLength(200)]],
    servicesTitleEn: [DEFAULT_HERO_SETTINGS.servicesTitleEn, [Validators.maxLength(200)]],
    servicesTitleHighlightAr: [DEFAULT_HERO_SETTINGS.servicesTitleHighlightAr, [Validators.maxLength(120)]],
    servicesTitleHighlightEn: [DEFAULT_HERO_SETTINGS.servicesTitleHighlightEn, [Validators.maxLength(120)]],
    servicesSubtitleAr: [DEFAULT_HERO_SETTINGS.servicesSubtitleAr, [Validators.maxLength(500)]],
    servicesSubtitleEn: [DEFAULT_HERO_SETTINGS.servicesSubtitleEn, [Validators.maxLength(500)]],
    methodologyTagAr: [DEFAULT_HERO_SETTINGS.methodologyTagAr, [Validators.maxLength(120)]],
    methodologyTagEn: [DEFAULT_HERO_SETTINGS.methodologyTagEn, [Validators.maxLength(120)]],
    methodologyTitleAr: [DEFAULT_HERO_SETTINGS.methodologyTitleAr, [Validators.maxLength(200)]],
    methodologyTitleEn: [DEFAULT_HERO_SETTINGS.methodologyTitleEn, [Validators.maxLength(200)]],
    methodologyTitleHighlightAr: [DEFAULT_HERO_SETTINGS.methodologyTitleHighlightAr, [Validators.maxLength(120)]],
    methodologyTitleHighlightEn: [DEFAULT_HERO_SETTINGS.methodologyTitleHighlightEn, [Validators.maxLength(120)]],
    methodologySubtitleAr: [DEFAULT_HERO_SETTINGS.methodologySubtitleAr, [Validators.maxLength(500)]],
    methodologySubtitleEn: [DEFAULT_HERO_SETTINGS.methodologySubtitleEn, [Validators.maxLength(500)]],
    projectsTagAr: [DEFAULT_HERO_SETTINGS.projectsTagAr, [Validators.maxLength(120)]],
    projectsTagEn: [DEFAULT_HERO_SETTINGS.projectsTagEn, [Validators.maxLength(120)]],
    projectsTitleAr: [DEFAULT_HERO_SETTINGS.projectsTitleAr, [Validators.maxLength(200)]],
    projectsTitleEn: [DEFAULT_HERO_SETTINGS.projectsTitleEn, [Validators.maxLength(200)]],
    projectsSubtitleAr: [DEFAULT_HERO_SETTINGS.projectsSubtitleAr, [Validators.maxLength(500)]],
    projectsSubtitleEn: [DEFAULT_HERO_SETTINGS.projectsSubtitleEn, [Validators.maxLength(500)]],
    aboutTagAr: [DEFAULT_HERO_SETTINGS.aboutTagAr, [Validators.maxLength(120)]],
    aboutTagEn: [DEFAULT_HERO_SETTINGS.aboutTagEn, [Validators.maxLength(120)]],
    aboutTitleAr: [DEFAULT_HERO_SETTINGS.aboutTitleAr, [Validators.maxLength(200)]],
    aboutTitleEn: [DEFAULT_HERO_SETTINGS.aboutTitleEn, [Validators.maxLength(200)]],
    aboutSubtitleAr: [DEFAULT_HERO_SETTINGS.aboutSubtitleAr, [Validators.maxLength(600)]],
    aboutSubtitleEn: [DEFAULT_HERO_SETTINGS.aboutSubtitleEn, [Validators.maxLength(600)]],
    ctaTitleAr: [DEFAULT_HERO_SETTINGS.ctaTitleAr, [Validators.maxLength(200)]],
    ctaTitleEn: [DEFAULT_HERO_SETTINGS.ctaTitleEn, [Validators.maxLength(200)]],
    ctaSubtitleAr: [DEFAULT_HERO_SETTINGS.ctaSubtitleAr, [Validators.maxLength(500)]],
    ctaSubtitleEn: [DEFAULT_HERO_SETTINGS.ctaSubtitleEn, [Validators.maxLength(500)]],
    ctaButtonAr: [DEFAULT_HERO_SETTINGS.ctaButtonAr, [Validators.maxLength(80)]],
    ctaButtonEn: [DEFAULT_HERO_SETTINGS.ctaButtonEn, [Validators.maxLength(80)]],
    showServices: [DEFAULT_HERO_SETTINGS.showServices],
    showProjects: [DEFAULT_HERO_SETTINGS.showProjects],
    showClients: [DEFAULT_HERO_SETTINGS.showClients],
    showPartners: [DEFAULT_HERO_SETTINGS.showPartners],
    showFounders: [DEFAULT_HERO_SETTINGS.showFounders],
    showContact: [DEFAULT_HERO_SETTINGS.showContact]
  });

  ngOnInit(): void {
    this.previewLang.set(this.i18n.isRtl() ? 'ar' : 'en');
    this.loadSettings();
  }

  @HostListener('document:keydown.escape')
  onEscapeKey(): void {
    if (this.activeSection() && !this.isSaving() && !this.isUploading() && !this.isUploadingVideo()) {
      this.closeSection();
    }
  }

  openSection(key: HomeSectionKey): void {
    this.successMessage.set(null);
    this.errorMessage.set(null);
    this.activeSection.set(key);
  }

  closeSection(): void {
    if (this.lastSavedSnapshot && (this.form.dirty || this.sectionsDirty())) {
      this.patchAll(this.lastSavedSnapshot);
    }
    this.activeSection.set(null);
    this.errorMessage.set(null);
  }

  getCardVisibility(key: HomeSectionKey): boolean | null {
    const v = this.form.getRawValue();
    switch (key) {
      case 'services': return v.showServices !== false;
      case 'projects': return v.showProjects !== false;
      case 'partners': return v.showPartners !== false;
      default: return null;
    }
  }

  getCardPreviewTitle(key: HomeSectionKey): string {
    const v = this.form.getRawValue();
    const s = this.sectionsDraft();
    const ar = this.i18n.isRtl();
    switch (key) {
      case 'hero': return (ar ? v.titleAr : v.titleEn) || '';
      case 'services': return (ar ? v.servicesTitleAr : v.servicesTitleEn) || '';
      case 'projects': return (ar ? v.projectsTitleAr : v.projectsTitleEn) || '';
      case 'methodology': return (ar ? v.methodologyTitleAr : v.methodologyTitleEn) || '';
      case 'about': return (ar ? v.aboutTitleAr : v.aboutTitleEn) || '';
      case 'partners': return `${ar ? s.partnersTitleAr : s.partnersTitleEn} ${ar ? s.partnersTitleHighlightAr : s.partnersTitleHighlightEn}`.trim();
      case 'cta': return (ar ? v.ctaTitleAr : v.ctaTitleEn) || '';
      case 'visibility':
        return ar
          ? `${this.visiblePagesCount()} من 6 صفحات ظاهرة حاليًا`
          : `${this.visiblePagesCount()} of 6 pages currently visible`;
    }
  }

  getCardMeta(key: HomeSectionKey): string {
    const v = this.form.getRawValue();
    const s = this.sectionsDraft();
    const ar = this.i18n.isRtl();
    switch (key) {
      case 'hero':
        if (v.backgroundVideoUrl?.trim()) {
          return ar ? 'خلفية فيديو • 4 مميزات' : 'Video bg • 4 highlights';
        }
        return ar ? 'خلفية صورة • 4 مميزات' : 'Image bg • 4 highlights';
      case 'services':
        return ar ? `${s.servicesCards.length} كروت خدمات + شريط مخصص` : `${s.servicesCards.length} service cards + custom CTA`;
      case 'projects':
        return ar ? 'عناوين السكشن + رابط إدارة المشاريع' : 'Headings + portfolio link';
      case 'methodology':
        return ar ? `${s.methodologyStages.length} مراحل تفصيلية` : `${s.methodologyStages.length} detailed stages`;
      case 'about':
        return ar ? `${s.aboutAssurances.length} ضمانات • ${s.aboutPillars.length} كروت سفلية` : `${s.aboutAssurances.length} guarantees • ${s.aboutPillars.length} pillars`;
      case 'partners':
        return ar ? 'عناوين السكشن + رابط إدارة الشركاء' : 'Headings + partners link';
      case 'cta':
        return ar ? `زر: ${v.ctaButtonAr}` : `CTA: ${v.ctaButtonEn}`;
      case 'visibility':
        return ar ? 'الناف بار • الفوتر • الرئيسية' : 'Navbar • Footer • Home';
    }
  }

  markSectionsDirty(): void {
    this.sectionsDirty.set(true);
  }

  addAssurance(): void {
    const nextItem: EditableAssuranceItem = {
      icon: 'shield',
      titleAr: 'ضمان جديد',
      titleEn: 'New Guarantee'
    };
    this.sectionsDraft.update(s => ({
      ...s,
      aboutAssurances: [...s.aboutAssurances, nextItem]
    }));
    this.markSectionsDirty();
  }

  removeAssurance(index: number): void {
    this.sectionsDraft.update(s => ({
      ...s,
      aboutAssurances: s.aboutAssurances.filter((_, i) => i !== index)
    }));
    this.markSectionsDirty();
  }

  addPillar(): void {
    const nextNum = String(this.sectionsDraft().aboutPillars.length + 1).padStart(2, '0');
    const nextItem: EditableAboutPillar = {
      num: nextNum,
      icon: 'compass',
      titleAr: 'عنوان الركيزة',
      titleEn: 'Pillar Title',
      descAr: 'وصف مختصر يوضح القيمة المضافة للعميل.',
      descEn: 'Brief description highlighting client value.'
    };
    this.sectionsDraft.update(s => ({
      ...s,
      aboutPillars: [...s.aboutPillars, nextItem]
    }));
    this.markSectionsDirty();
  }

  removePillar(index: number): void {
    this.sectionsDraft.update(s => ({
      ...s,
      aboutPillars: s.aboutPillars.filter((_, i) => i !== index)
    }));
    this.markSectionsDirty();
  }

  get previewBgCss(): string {
    const url = (this.form.get('backgroundImageUrl')?.value || DEFAULT_HERO_SETTINGS.backgroundImageUrl).trim();
    const safeUrl = url.replace(/"/g, '%22').replace(/'/g, '%27');
    return `url("${safeUrl}")`;
  }

  get previewVideoUrl(): string | null {
    const raw = (this.form.get('backgroundVideoUrl')?.value || '').trim();
    if (!raw) return null;
    if (raw.startsWith('/') || /^https?:\/\//i.test(raw)) return raw;
    return `/${raw}`;
  }

  get previewOverlayRgba(): string {
    const raw = Number(this.form.get('overlayOpacity')?.value ?? DEFAULT_HERO_SETTINGS.overlayOpacity);
    const alpha = Math.min(92, Math.max(20, raw)) / 100;
    return `rgba(15, 31, 53, ${alpha.toFixed(2)})`;
  }

  loadSettings(): void {
    this.isLoading.set(true);
    this.errorMessage.set(null);
    this.successMessage.set(null);

    this.heroService.getPublicSettings().subscribe({
      next: (data) => {
        this.lastSavedSnapshot = { ...data };
        this.patchAll(data);
        this.lastUpdatedUtc.set(data.updatedAtUtc);
        this.isLoading.set(false);
      },
      error: () => {
        this.errorMessage.set(this.i18n.t('heroSettingsLoadError'));
        this.isLoading.set(false);
      }
    });
  }

  onBackgroundSelected(event: Event): void {
    const input = event.target as HTMLInputElement;
    const file = input.files?.[0];
    input.value = '';
    if (!file) return;

    const allowed = ['image/jpeg', 'image/jpg', 'image/png', 'image/webp'];
    if (!allowed.includes(file.type) || file.size > 8 * 1024 * 1024) {
      this.errorMessage.set(this.i18n.t('heroSettingsFileError'));
      return;
    }

    this.isUploading.set(true);
    this.errorMessage.set(null);
    this.successMessage.set(null);

    this.heroService.uploadBackground(file).subscribe({
      next: (res) => {
        this.form.patchValue({ backgroundImageUrl: res.imageUrl });
        this.form.markAsDirty();
        this.isUploading.set(false);
      },
      error: (err) => {
        this.errorMessage.set(err?.error?.message || this.i18n.t('heroSettingsFileError'));
        this.isUploading.set(false);
      }
    });
  }

  resetBackgroundToDefault(): void {
    this.form.patchValue({ backgroundImageUrl: DEFAULT_HERO_SETTINGS.backgroundImageUrl });
    this.form.markAsDirty();
  }

  onVideoSelected(event: Event): void {
    const input = event.target as HTMLInputElement;
    const file = input.files?.[0];
    input.value = '';
    if (!file) return;

    const allowed = ['video/mp4', 'video/webm'];
    if (!allowed.includes(file.type) || file.size > 35 * 1024 * 1024) {
      this.errorMessage.set(this.i18n.t('heroSettingsVideoFileError'));
      return;
    }

    this.isUploadingVideo.set(true);
    this.errorMessage.set(null);
    this.successMessage.set(null);

    this.heroService.uploadBackgroundVideo(file).subscribe({
      next: (res) => {
        this.form.patchValue({ backgroundVideoUrl: res.videoUrl });
        this.form.markAsDirty();
        this.isUploadingVideo.set(false);
      },
      error: (err) => {
        this.errorMessage.set(err?.error?.message || this.i18n.t('heroSettingsVideoFileError'));
        this.isUploadingVideo.set(false);
      }
    });
  }

  clearBackgroundVideo(): void {
    this.form.patchValue({ backgroundVideoUrl: '' });
    this.form.markAsDirty();
  }

  enforceMuted(event: Event): void {
    const video = event.target as HTMLVideoElement | null;
    if (!video) return;
    if (!video.muted) video.muted = true;
    if (video.volume !== 0) video.volume = 0;
  }

  resetActiveSection(): void {
    const key = this.activeSection();
    if (!key) return;
    const defaults = cloneDefaultHomeSections();

    switch (key) {
      case 'hero':
        this.form.patchValue({
          eyebrowAr: DEFAULT_HERO_SETTINGS.eyebrowAr,
          eyebrowEn: DEFAULT_HERO_SETTINGS.eyebrowEn,
          titleAr: DEFAULT_HERO_SETTINGS.titleAr,
          titleEn: DEFAULT_HERO_SETTINGS.titleEn,
          subtitleAr: DEFAULT_HERO_SETTINGS.subtitleAr,
          subtitleEn: DEFAULT_HERO_SETTINGS.subtitleEn,
          primaryCtaAr: DEFAULT_HERO_SETTINGS.primaryCtaAr,
          primaryCtaEn: DEFAULT_HERO_SETTINGS.primaryCtaEn,
          secondaryCtaAr: DEFAULT_HERO_SETTINGS.secondaryCtaAr,
          secondaryCtaEn: DEFAULT_HERO_SETTINGS.secondaryCtaEn,
          highlight1Ar: DEFAULT_HERO_SETTINGS.highlight1Ar,
          highlight1En: DEFAULT_HERO_SETTINGS.highlight1En,
          highlight2Ar: DEFAULT_HERO_SETTINGS.highlight2Ar,
          highlight2En: DEFAULT_HERO_SETTINGS.highlight2En,
          highlight3Ar: DEFAULT_HERO_SETTINGS.highlight3Ar,
          highlight3En: DEFAULT_HERO_SETTINGS.highlight3En,
          highlight4Ar: DEFAULT_HERO_SETTINGS.highlight4Ar,
          highlight4En: DEFAULT_HERO_SETTINGS.highlight4En
        });
        this.sectionsDraft.update(s => ({
          ...s,
          heroMicrocopyAr: defaults.heroMicrocopyAr,
          heroMicrocopyEn: defaults.heroMicrocopyEn
        }));
        break;

      case 'services':
        this.form.patchValue({
          servicesTagAr: DEFAULT_HERO_SETTINGS.servicesTagAr,
          servicesTagEn: DEFAULT_HERO_SETTINGS.servicesTagEn,
          servicesTitleAr: DEFAULT_HERO_SETTINGS.servicesTitleAr,
          servicesTitleEn: DEFAULT_HERO_SETTINGS.servicesTitleEn,
          servicesTitleHighlightAr: DEFAULT_HERO_SETTINGS.servicesTitleHighlightAr,
          servicesTitleHighlightEn: DEFAULT_HERO_SETTINGS.servicesTitleHighlightEn,
          servicesSubtitleAr: DEFAULT_HERO_SETTINGS.servicesSubtitleAr,
          servicesSubtitleEn: DEFAULT_HERO_SETTINGS.servicesSubtitleEn
        });
        this.sectionsDraft.update(s => ({
          ...s,
          servicesCards: defaults.servicesCards,
          servicesCustomCtaAr: defaults.servicesCustomCtaAr,
          servicesCustomCtaEn: defaults.servicesCustomCtaEn,
          servicesCustomBtnAr: defaults.servicesCustomBtnAr,
          servicesCustomBtnEn: defaults.servicesCustomBtnEn
        }));
        break;

      case 'projects':
        this.form.patchValue({
          projectsTagAr: DEFAULT_HERO_SETTINGS.projectsTagAr,
          projectsTagEn: DEFAULT_HERO_SETTINGS.projectsTagEn,
          projectsTitleAr: DEFAULT_HERO_SETTINGS.projectsTitleAr,
          projectsTitleEn: DEFAULT_HERO_SETTINGS.projectsTitleEn,
          projectsSubtitleAr: DEFAULT_HERO_SETTINGS.projectsSubtitleAr,
          projectsSubtitleEn: DEFAULT_HERO_SETTINGS.projectsSubtitleEn
        });
        break;

      case 'methodology':
        this.form.patchValue({
          methodologyTagAr: DEFAULT_HERO_SETTINGS.methodologyTagAr,
          methodologyTagEn: DEFAULT_HERO_SETTINGS.methodologyTagEn,
          methodologyTitleAr: DEFAULT_HERO_SETTINGS.methodologyTitleAr,
          methodologyTitleEn: DEFAULT_HERO_SETTINGS.methodologyTitleEn,
          methodologyTitleHighlightAr: DEFAULT_HERO_SETTINGS.methodologyTitleHighlightAr,
          methodologyTitleHighlightEn: DEFAULT_HERO_SETTINGS.methodologyTitleHighlightEn,
          methodologySubtitleAr: DEFAULT_HERO_SETTINGS.methodologySubtitleAr,
          methodologySubtitleEn: DEFAULT_HERO_SETTINGS.methodologySubtitleEn
        });
        this.sectionsDraft.update(s => ({
          ...s,
          methodologyStages: defaults.methodologyStages
        }));
        break;

      case 'about':
        this.form.patchValue({
          aboutTagAr: DEFAULT_HERO_SETTINGS.aboutTagAr,
          aboutTagEn: DEFAULT_HERO_SETTINGS.aboutTagEn,
          aboutTitleAr: DEFAULT_HERO_SETTINGS.aboutTitleAr,
          aboutTitleEn: DEFAULT_HERO_SETTINGS.aboutTitleEn,
          aboutSubtitleAr: DEFAULT_HERO_SETTINGS.aboutSubtitleAr,
          aboutSubtitleEn: DEFAULT_HERO_SETTINGS.aboutSubtitleEn
        });
        this.sectionsDraft.update(s => ({
          ...s,
          aboutAssurancesHeadingAr: defaults.aboutAssurancesHeadingAr,
          aboutAssurancesHeadingEn: defaults.aboutAssurancesHeadingEn,
          aboutAssurances: defaults.aboutAssurances,
          aboutPillars: defaults.aboutPillars
        }));
        break;

      case 'partners':
        this.sectionsDraft.update(s => ({
          ...s,
          partnersTitleAr: defaults.partnersTitleAr,
          partnersTitleHighlightAr: defaults.partnersTitleHighlightAr,
          partnersTitleEn: defaults.partnersTitleEn,
          partnersTitleHighlightEn: defaults.partnersTitleHighlightEn,
          partnersSubtitleAr: defaults.partnersSubtitleAr,
          partnersSubtitleEn: defaults.partnersSubtitleEn
        }));
        break;

      case 'cta':
        this.form.patchValue({
          ctaTitleAr: DEFAULT_HERO_SETTINGS.ctaTitleAr,
          ctaTitleEn: DEFAULT_HERO_SETTINGS.ctaTitleEn,
          ctaSubtitleAr: DEFAULT_HERO_SETTINGS.ctaSubtitleAr,
          ctaSubtitleEn: DEFAULT_HERO_SETTINGS.ctaSubtitleEn,
          ctaButtonAr: DEFAULT_HERO_SETTINGS.ctaButtonAr,
          ctaButtonEn: DEFAULT_HERO_SETTINGS.ctaButtonEn
        });
        this.sectionsDraft.update(s => ({
          ...s,
          ctaMicrocopyAr: defaults.ctaMicrocopyAr,
          ctaMicrocopyEn: defaults.ctaMicrocopyEn
        }));
        break;

      case 'visibility':
        this.form.patchValue({
          showServices: true,
          showProjects: true,
          showClients: true,
          showPartners: true,
          showFounders: true,
          showContact: true
        });
        break;
    }

    this.form.markAsDirty();
    this.markSectionsDirty();
  }

  save(): void {
    this.successMessage.set(null);
    this.errorMessage.set(null);

    if (this.form.invalid) {
      this.form.markAllAsTouched();
      this.errorMessage.set(this.i18n.t('heroSettingsSaveError'));
      return;
    }

    const v = this.form.getRawValue();
    const dto: UpdateSiteHeroSettingsDto = {
      backgroundImageUrl: v.backgroundImageUrl.trim(),
      backgroundVideoUrl: (v.backgroundVideoUrl || '').trim() || null,
      overlayOpacity: Number(v.overlayOpacity),
      eyebrowAr: v.eyebrowAr.trim(),
      eyebrowEn: v.eyebrowEn.trim(),
      titleAr: v.titleAr.trim(),
      titleEn: v.titleEn.trim(),
      subtitleAr: v.subtitleAr.trim(),
      subtitleEn: v.subtitleEn.trim(),
      primaryCtaAr: v.primaryCtaAr.trim(),
      primaryCtaEn: v.primaryCtaEn.trim(),
      secondaryCtaAr: v.secondaryCtaAr.trim(),
      secondaryCtaEn: v.secondaryCtaEn.trim(),
      highlight1Ar: v.highlight1Ar.trim(),
      highlight1En: v.highlight1En.trim(),
      highlight2Ar: v.highlight2Ar.trim(),
      highlight2En: v.highlight2En.trim(),
      highlight3Ar: v.highlight3Ar.trim(),
      highlight3En: v.highlight3En.trim(),
      highlight4Ar: v.highlight4Ar.trim(),
      highlight4En: v.highlight4En.trim(),
      servicesTagAr: (v.servicesTagAr || '').trim(),
      servicesTagEn: (v.servicesTagEn || '').trim(),
      servicesTitleAr: (v.servicesTitleAr || '').trim(),
      servicesTitleEn: (v.servicesTitleEn || '').trim(),
      servicesTitleHighlightAr: (v.servicesTitleHighlightAr || '').trim(),
      servicesTitleHighlightEn: (v.servicesTitleHighlightEn || '').trim(),
      servicesSubtitleAr: (v.servicesSubtitleAr || '').trim(),
      servicesSubtitleEn: (v.servicesSubtitleEn || '').trim(),
      methodologyTagAr: (v.methodologyTagAr || '').trim(),
      methodologyTagEn: (v.methodologyTagEn || '').trim(),
      methodologyTitleAr: (v.methodologyTitleAr || '').trim(),
      methodologyTitleEn: (v.methodologyTitleEn || '').trim(),
      methodologyTitleHighlightAr: (v.methodologyTitleHighlightAr || '').trim(),
      methodologyTitleHighlightEn: (v.methodologyTitleHighlightEn || '').trim(),
      methodologySubtitleAr: (v.methodologySubtitleAr || '').trim(),
      methodologySubtitleEn: (v.methodologySubtitleEn || '').trim(),
      projectsTagAr: (v.projectsTagAr || '').trim(),
      projectsTagEn: (v.projectsTagEn || '').trim(),
      projectsTitleAr: (v.projectsTitleAr || '').trim(),
      projectsTitleEn: (v.projectsTitleEn || '').trim(),
      projectsSubtitleAr: (v.projectsSubtitleAr || '').trim(),
      projectsSubtitleEn: (v.projectsSubtitleEn || '').trim(),
      aboutTagAr: (v.aboutTagAr || '').trim(),
      aboutTagEn: (v.aboutTagEn || '').trim(),
      aboutTitleAr: (v.aboutTitleAr || '').trim(),
      aboutTitleEn: (v.aboutTitleEn || '').trim(),
      aboutSubtitleAr: (v.aboutSubtitleAr || '').trim(),
      aboutSubtitleEn: (v.aboutSubtitleEn || '').trim(),
      ctaTitleAr: (v.ctaTitleAr || '').trim(),
      ctaTitleEn: (v.ctaTitleEn || '').trim(),
      ctaSubtitleAr: (v.ctaSubtitleAr || '').trim(),
      ctaSubtitleEn: (v.ctaSubtitleEn || '').trim(),
      ctaButtonAr: (v.ctaButtonAr || '').trim(),
      ctaButtonEn: (v.ctaButtonEn || '').trim(),
      showServices: v.showServices !== false,
      showProjects: v.showProjects !== false,
      showClients: v.showClients !== false,
      showPartners: v.showPartners !== false,
      showFounders: v.showFounders !== false,
      showContact: v.showContact !== false,
      homeSectionsJson: JSON.stringify(this.sectionsDraft())
    };

    this.isSaving.set(true);
    this.heroService.updateSettings(dto).subscribe({
      next: (saved) => {
        this.lastSavedSnapshot = { ...saved };
        this.patchAll(saved);
        this.lastUpdatedUtc.set(saved.updatedAtUtc);
        this.successMessage.set(this.i18n.t('heroSettingsSavedSuccess'));
        this.isSaving.set(false);
      },
      error: (err) => {
        this.errorMessage.set(err?.error?.message || this.i18n.t('heroSettingsSaveError'));
        this.isSaving.set(false);
      }
    });
  }

  private patchAll(data: SiteHeroSettings): void {
    this.form.patchValue({
      backgroundImageUrl: data.backgroundImageUrl,
      backgroundVideoUrl: data.backgroundVideoUrl || '',
      overlayOpacity: data.overlayOpacity,
      eyebrowAr: data.eyebrowAr,
      eyebrowEn: data.eyebrowEn,
      titleAr: data.titleAr,
      titleEn: data.titleEn,
      subtitleAr: data.subtitleAr,
      subtitleEn: data.subtitleEn,
      primaryCtaAr: data.primaryCtaAr,
      primaryCtaEn: data.primaryCtaEn,
      secondaryCtaAr: data.secondaryCtaAr,
      secondaryCtaEn: data.secondaryCtaEn,
      highlight1Ar: data.highlight1Ar,
      highlight1En: data.highlight1En,
      highlight2Ar: data.highlight2Ar,
      highlight2En: data.highlight2En,
      highlight3Ar: data.highlight3Ar,
      highlight3En: data.highlight3En,
      highlight4Ar: data.highlight4Ar,
      highlight4En: data.highlight4En,
      servicesTagAr: data.servicesTagAr,
      servicesTagEn: data.servicesTagEn,
      servicesTitleAr: data.servicesTitleAr,
      servicesTitleEn: data.servicesTitleEn,
      servicesTitleHighlightAr: data.servicesTitleHighlightAr,
      servicesTitleHighlightEn: data.servicesTitleHighlightEn,
      servicesSubtitleAr: data.servicesSubtitleAr,
      servicesSubtitleEn: data.servicesSubtitleEn,
      methodologyTagAr: data.methodologyTagAr,
      methodologyTagEn: data.methodologyTagEn,
      methodologyTitleAr: data.methodologyTitleAr,
      methodologyTitleEn: data.methodologyTitleEn,
      methodologyTitleHighlightAr: data.methodologyTitleHighlightAr,
      methodologyTitleHighlightEn: data.methodologyTitleHighlightEn,
      methodologySubtitleAr: data.methodologySubtitleAr,
      methodologySubtitleEn: data.methodologySubtitleEn,
      projectsTagAr: data.projectsTagAr,
      projectsTagEn: data.projectsTagEn,
      projectsTitleAr: data.projectsTitleAr,
      projectsTitleEn: data.projectsTitleEn,
      projectsSubtitleAr: data.projectsSubtitleAr,
      projectsSubtitleEn: data.projectsSubtitleEn,
      aboutTagAr: data.aboutTagAr,
      aboutTagEn: data.aboutTagEn,
      aboutTitleAr: data.aboutTitleAr,
      aboutTitleEn: data.aboutTitleEn,
      aboutSubtitleAr: data.aboutSubtitleAr,
      aboutSubtitleEn: data.aboutSubtitleEn,
      ctaTitleAr: data.ctaTitleAr,
      ctaTitleEn: data.ctaTitleEn,
      ctaSubtitleAr: data.ctaSubtitleAr,
      ctaSubtitleEn: data.ctaSubtitleEn,
      ctaButtonAr: data.ctaButtonAr,
      ctaButtonEn: data.ctaButtonEn,
      showServices: data.showServices !== false,
      showProjects: data.showProjects !== false,
      showClients: data.showClients !== false,
      showPartners: data.showPartners !== false,
      showFounders: data.showFounders !== false,
      showContact: data.showContact !== false
    });
    this.sectionsDraft.set(parseHomeSectionsJson(data.homeSectionsJson));
    this.form.markAsPristine();
    this.sectionsDirty.set(false);
  }
}
