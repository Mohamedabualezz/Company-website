import { Component, OnInit, inject, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormBuilder, FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';
import { SiteHeroService, DEFAULT_HERO_SETTINGS } from '../../../core/services/site-hero.service';
import { AdminI18nService } from '../../../core/services/admin-i18n.service';
import { SiteHeroSettings, UpdateSiteHeroSettingsDto } from '../../../core/models/site-hero.model';

@Component({
  selector: 'app-admin-hero-settings',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule],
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
    showFounders: [DEFAULT_HERO_SETTINGS.showFounders],
    showContact: [DEFAULT_HERO_SETTINGS.showContact]
  });

  ngOnInit(): void {
    this.previewLang.set(this.i18n.isRtl() ? 'ar' : 'en');
    this.loadSettings();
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
        this.patchForm(data);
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

  resetTextsToDefault(): void {
    this.patchForm({
      ...DEFAULT_HERO_SETTINGS,
      backgroundImageUrl: this.form.get('backgroundImageUrl')?.value || DEFAULT_HERO_SETTINGS.backgroundImageUrl,
      overlayOpacity: Number(this.form.get('overlayOpacity')?.value ?? DEFAULT_HERO_SETTINGS.overlayOpacity)
    });
    this.form.markAsDirty();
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
      showFounders: v.showFounders !== false,
      showContact: v.showContact !== false
    };

    this.isSaving.set(true);
    this.heroService.updateSettings(dto).subscribe({
      next: (saved) => {
        this.patchForm(saved);
        this.lastUpdatedUtc.set(saved.updatedAtUtc);
        this.form.markAsPristine();
        this.successMessage.set(this.i18n.t('heroSettingsSavedSuccess'));
        this.isSaving.set(false);
      },
      error: (err) => {
        this.errorMessage.set(err?.error?.message || this.i18n.t('heroSettingsSaveError'));
        this.isSaving.set(false);
      }
    });
  }

  private patchForm(data: SiteHeroSettings): void {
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
      showFounders: data.showFounders !== false,
      showContact: data.showContact !== false
    });
  }
}
