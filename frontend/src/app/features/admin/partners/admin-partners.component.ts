import { Component, OnInit, inject, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormBuilder, FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';
import { PartnersService } from '../../../core/services/partners.service';
import { AdminI18nService } from '../../../core/services/admin-i18n.service';
import { Partner, UpsertPartnerDto } from '../../../core/models/partner.model';

interface PartnerTagPreset {
  ar: string;
  en: string;
}

@Component({
  selector: 'app-admin-partners',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule],
  templateUrl: './admin-partners.component.html',
  styleUrl: './admin-partners.component.scss'
})
export class AdminPartnersComponent implements OnInit {
  private readonly fb = inject(FormBuilder);
  private readonly service = inject(PartnersService);
  readonly i18n = inject(AdminI18nService);

  readonly partners = signal<Partner[]>([]);
  readonly isLoading = signal<boolean>(true);
  readonly errorMessage = signal<string | null>(null);
  readonly successMessage = signal<string | null>(null);

  readonly isModalOpen = signal<boolean>(false);
  readonly isEditing = signal<boolean>(false);
  readonly activeId = signal<string | null>(null);
  readonly isSaving = signal<boolean>(false);
  readonly isUploading = signal<boolean>(false);
  readonly formError = signal<string | null>(null);
  readonly logoPreview = signal<string>('');
  readonly logoLoadError = signal<boolean>(false);
  readonly brokenCardLogos = signal<Record<string, boolean>>({});

  readonly partnerToDelete = signal<Partner | null>(null);
  readonly togglingId = signal<string | null>(null);
  readonly isDeleting = signal<boolean>(false);

  readonly tagPresets: PartnerTagPreset[] = [
    { ar: 'شريك استراتيجي', en: 'Strategic Partner' },
    { ar: 'شريك تقني', en: 'Technology Partner' },
    { ar: 'شريك سحابي', en: 'Cloud Partner' },
    { ar: 'موزع معتمد', en: 'Authorized Partner' }
  ];

  form!: FormGroup;

  ngOnInit(): void {
    this.form = this.fb.group({
      name: ['', [Validators.required, Validators.minLength(2), Validators.maxLength(150)]],
      tagAr: ['', [Validators.maxLength(80)]],
      tagEn: ['', [Validators.maxLength(80)]],
      description: ['', [Validators.maxLength(400)]],
      logoUrl: ['', [Validators.maxLength(500)]],
      displayOrder: [0, [Validators.min(0), Validators.max(10000)]],
      isPublished: [true]
    });

    this.form.get('logoUrl')?.valueChanges.subscribe(val => {
      this.logoLoadError.set(false);
      this.logoPreview.set(val ? String(val).trim() : '');
    });

    this.loadPartners();
  }

  loadPartners(): void {
    this.isLoading.set(true);
    this.errorMessage.set(null);

    this.service.getAllAdmin().subscribe({
      next: (list) => {
        this.partners.set(list);
        this.brokenCardLogos.set({});
        this.isLoading.set(false);
      },
      error: () => {
        this.isLoading.set(false);
        this.errorMessage.set(
          this.i18n.isRtl() ? 'فشل تحميل قائمة الشركاء.' : 'Failed to load partners.'
        );
      }
    });
  }

  openCreateModal(): void {
    this.isEditing.set(false);
    this.activeId.set(null);
    this.formError.set(null);
    this.logoPreview.set('');
    this.logoLoadError.set(false);
    this.form.reset({
      name: '',
      tagAr: '',
      tagEn: '',
      description: '',
      logoUrl: '',
      displayOrder: this.partners().length + 1,
      isPublished: true
    });
    this.isModalOpen.set(true);
  }

  openEditModal(p: Partner): void {
    this.isEditing.set(true);
    this.activeId.set(p.id);
    this.formError.set(null);
    this.logoLoadError.set(false);
    this.logoPreview.set(p.logoUrl || '');
    this.form.patchValue({
      name: p.name,
      tagAr: p.tagAr || '',
      tagEn: p.tagEn || '',
      description: p.description || '',
      logoUrl: p.logoUrl || '',
      displayOrder: p.displayOrder,
      isPublished: p.isPublished
    });
    this.isModalOpen.set(true);
  }

  closeModal(): void {
    this.isModalOpen.set(false);
    this.formError.set(null);
  }

  applyTagPreset(preset: PartnerTagPreset): void {
    this.form.patchValue({
      tagAr: preset.ar,
      tagEn: preset.en
    });
  }

  onCardLogoError(id: string): void {
    this.brokenCardLogos.update(prev => ({ ...prev, [id]: true }));
  }

  onPreviewLogoError(): void {
    this.logoLoadError.set(true);
  }

  onLogoSelected(event: Event): void {
    const input = event.target as HTMLInputElement;
    if (!input.files || input.files.length === 0) return;
    const file = input.files[0];
    input.value = '';

    const ext = '.' + (file.name.split('.').pop()?.toLowerCase() || '');
    const allowed = ['.jpg', '.jpeg', '.png', '.webp', '.svg'];
    if (!allowed.includes(ext)) {
      this.formError.set(this.i18n.t('showcaseFileError'));
      return;
    }
    if (file.size > 5 * 1024 * 1024) {
      this.formError.set(this.i18n.t('showcaseFileError'));
      return;
    }

    this.isUploading.set(true);
    this.formError.set(null);

    this.service.uploadLogo(file).subscribe({
      next: (res) => {
        this.isUploading.set(false);
        this.logoLoadError.set(false);
        this.form.patchValue({ logoUrl: res.logoUrl });
        this.logoPreview.set(res.logoUrl);
      },
      error: (err) => {
        this.isUploading.set(false);
        this.formError.set(
          err.error?.message || (this.i18n.isRtl() ? 'فشل رفع شعار الشريك.' : 'Failed to upload partner logo.')
        );
      }
    });
  }

  clearLogo(): void {
    this.form.patchValue({ logoUrl: '' });
    this.logoPreview.set('');
    this.logoLoadError.set(false);
  }

  save(): void {
    if (this.form.invalid) {
      this.form.markAllAsTouched();
      this.formError.set(
        this.i18n.isRtl()
          ? 'يرجى إدخال اسم الشريك (حرفين على الأقل).'
          : 'Please enter the partner name (at least 2 characters).'
      );
      return;
    }

    const v = this.form.value;

    const dto: UpsertPartnerDto = {
      name: v.name.trim(),
      tagAr: v.tagAr?.trim() || null,
      tagEn: v.tagEn?.trim() || null,
      description: v.description?.trim() || null,
      logoUrl: (v.logoUrl || '').trim(),
      displayOrder: Math.max(0, Number(v.displayOrder) || 0),
      isPublished: !!v.isPublished
    };

    this.isSaving.set(true);
    this.formError.set(null);

    const request$ = this.isEditing() && this.activeId()
      ? this.service.update(this.activeId()!, dto)
      : this.service.create(dto);

    request$.subscribe({
      next: (saved) => {
        this.isSaving.set(false);
        this.closeModal();
        this.successMessage.set(
          this.i18n.isRtl()
            ? `تم حفظ الشريك "${saved.name}" بنجاح.`
            : `Partner "${saved.name}" saved successfully.`
        );
        this.loadPartners();
      },
      error: (err) => {
        this.isSaving.set(false);
        const validationErrors = err.error?.errors
          ? Object.values(err.error.errors).flat().join(' ')
          : null;
        this.formError.set(
          validationErrors || err.error?.message || (this.i18n.isRtl() ? 'فشل حفظ بيانات الشريك.' : 'Failed to save partner.')
        );
      }
    });
  }

  togglePublish(p: Partner): void {
    if (this.togglingId()) return;
    this.togglingId.set(p.id);

    const dto: UpsertPartnerDto = {
      name: p.name,
      tagAr: p.tagAr,
      tagEn: p.tagEn,
      description: p.description,
      logoUrl: p.logoUrl,
      displayOrder: p.displayOrder,
      isPublished: !p.isPublished
    };

    this.service.update(p.id, dto).subscribe({
      next: (updated) => {
        this.togglingId.set(null);
        this.successMessage.set(
          this.i18n.isRtl()
            ? `أصبح "${updated.name}" الآن ${updated.isPublished ? 'منشوراً' : 'مخفياً'}.`
            : `"${updated.name}" is now ${updated.isPublished ? 'Published' : 'Hidden'}.`
        );
        this.loadPartners();
      },
      error: () => {
        this.togglingId.set(null);
        this.errorMessage.set(
          this.i18n.isRtl() ? 'فشل تحديث حالة الظهور.' : 'Failed to update visibility.'
        );
      }
    });
  }

  confirmDelete(p: Partner): void {
    this.partnerToDelete.set(p);
  }

  cancelDelete(): void {
    this.partnerToDelete.set(null);
  }

  executeDelete(): void {
    const target = this.partnerToDelete();
    if (!target || this.isDeleting()) return;

    this.isDeleting.set(true);
    this.service.delete(target.id).subscribe({
      next: () => {
        this.isDeleting.set(false);
        this.partnerToDelete.set(null);
        this.successMessage.set(
          this.i18n.isRtl() ? `تم حذف الشريك "${target.name}".` : `Partner "${target.name}" removed.`
        );
        this.loadPartners();
      },
      error: () => {
        this.isDeleting.set(false);
        this.partnerToDelete.set(null);
        this.errorMessage.set(
          this.i18n.isRtl() ? 'فشل حذف الشريك.' : 'Failed to delete partner.'
        );
      }
    });
  }
}
