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
  readonly successMessage = signal<string | null>(null);
  readonly errorMessage = signal<string | null>(null);
  readonly lastUpdatedUtc = signal<string | null>(null);
  readonly previewLang = signal<'ar' | 'en'>('ar');

  form: FormGroup = this.fb.group({
    backgroundImageUrl: [DEFAULT_HERO_SETTINGS.backgroundImageUrl, [Validators.required, Validators.maxLength(600)]],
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
    highlight4En: [DEFAULT_HERO_SETTINGS.highlight4En, [Validators.required, Validators.maxLength(120)]]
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

  get previewOverlayRgba(): string {
    const raw = Number(this.form.get('overlayOpacity')?.value ?? DEFAULT_HERO_SETTINGS.overlayOpacity);
    const alpha = Math.min(92, Math.max(20, raw)) / 100;
    return `rgba(9, 14, 26, ${alpha.toFixed(2)})`;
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
      highlight4En: v.highlight4En.trim()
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
      highlight4En: data.highlight4En
    });
  }
}
