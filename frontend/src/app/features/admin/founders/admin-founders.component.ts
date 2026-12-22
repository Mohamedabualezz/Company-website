import { Component, OnInit, inject, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormBuilder, FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';
import { FounderService } from '../../../core/services/founder.service';
import { AdminI18nService } from '../../../core/services/admin-i18n.service';
import { FounderProfile, UpsertFounderProfileDto } from '../../../core/models/founder.model';

@Component({
  selector: 'app-admin-founders',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule],
  templateUrl: './admin-founders.component.html',
  styleUrl: './admin-founders.component.scss'
})
export class AdminFoundersComponent implements OnInit {
  private readonly fb = inject(FormBuilder);
  private readonly founderService = inject(FounderService);
  readonly i18n = inject(AdminI18nService);

  readonly founders = signal<FounderProfile[]>([]);
  readonly isLoading = signal<boolean>(true);
  readonly isSaving = signal<boolean>(false);
  readonly isUploading = signal<boolean>(false);
  readonly error = signal<string | null>(null);
  readonly modalError = signal<string | null>(null);
  readonly isModalOpen = signal<boolean>(false);
  readonly editingId = signal<string | null>(null);
  readonly deleteTarget = signal<FounderProfile | null>(null);
  readonly isDeleting = signal<boolean>(false);

  form: FormGroup = this.fb.group({
    nameAr: ['', [Validators.required, Validators.maxLength(150)]],
    nameEn: ['', [Validators.required, Validators.maxLength(150)]],
    roleAr: ['', [Validators.required, Validators.maxLength(150)]],
    roleEn: ['', [Validators.required, Validators.maxLength(150)]],
    educationAr: ['', [Validators.maxLength(600)]],
    educationEn: ['', [Validators.maxLength(600)]],
    bioAr: ['', [Validators.maxLength(1500)]],
    bioEn: ['', [Validators.maxLength(1500)]],
    photoUrl: ['', [Validators.maxLength(600)]],
    portfolioUrl: ['', [Validators.maxLength(500)]],
    phone: ['', [Validators.maxLength(40)]],
    email: ['', [Validators.maxLength(256), Validators.email]],
    whatsAppUrl: ['', [Validators.maxLength(500)]],
    linkedInUrl: ['', [Validators.maxLength(500)]],
    gitHubUrl: ['', [Validators.maxLength(500)]],
    displayOrder: [0],
    isPublished: [true]
  });

  ngOnInit(): void {
    this.loadFounders();
  }

  loadFounders(): void {
    this.isLoading.set(true);
    this.error.set(null);

    this.founderService.getAllAdmin().subscribe({
      next: (items) => {
        this.founders.set(items);
        this.isLoading.set(false);
      },
      error: () => {
        this.error.set(this.i18n.t('errorGeneric'));
        this.isLoading.set(false);
      }
    });
  }

  openCreateModal(): void {
    this.editingId.set(null);
    this.modalError.set(null);
    this.form.reset({
      nameAr: '',
      nameEn: '',
      roleAr: '',
      roleEn: '',
      educationAr: '',
      educationEn: '',
      bioAr: '',
      bioEn: '',
      photoUrl: '',
      portfolioUrl: '',
      phone: '',
      email: '',
      whatsAppUrl: '',
      linkedInUrl: '',
      gitHubUrl: '',
      displayOrder: this.founders().length,
      isPublished: true
    });
    this.isModalOpen.set(true);
  }

  openEditModal(f: FounderProfile): void {
    this.editingId.set(f.id);
    this.modalError.set(null);
    this.form.reset({
      nameAr: f.nameAr,
      nameEn: f.nameEn,
      roleAr: f.roleAr,
      roleEn: f.roleEn,
      educationAr: f.educationAr || '',
      educationEn: f.educationEn || '',
      bioAr: f.bioAr || '',
      bioEn: f.bioEn || '',
      photoUrl: f.photoUrl || '',
      portfolioUrl: f.portfolioUrl || '',
      phone: f.phone || '',
      email: f.email || '',
      whatsAppUrl: f.whatsAppUrl || '',
      linkedInUrl: f.linkedInUrl || '',
      gitHubUrl: f.gitHubUrl || '',
      displayOrder: f.displayOrder,
      isPublished: f.isPublished
    });
    this.isModalOpen.set(true);
  }

  closeModal(): void {
    this.isModalOpen.set(false);
    this.modalError.set(null);
  }

  onPhotoSelected(event: Event): void {
    const input = event.target as HTMLInputElement;
    const file = input.files?.[0];
    input.value = '';
    if (!file) return;

    const allowed = ['image/jpeg', 'image/jpg', 'image/png', 'image/webp'];
    if (!allowed.includes(file.type) || file.size > 5 * 1024 * 1024) {
      this.modalError.set(this.i18n.t('foundersPhotoError'));
      return;
    }

    this.isUploading.set(true);
    this.modalError.set(null);

    this.founderService.uploadPhoto(file).subscribe({
      next: (res) => {
        this.form.patchValue({ photoUrl: res.photoUrl });
        this.isUploading.set(false);
      },
      error: (err) => {
        this.modalError.set(err?.error?.message || this.i18n.t('foundersPhotoError'));
        this.isUploading.set(false);
      }
    });
  }

  clearPhoto(): void {
    this.form.patchValue({ photoUrl: '' });
  }

  save(): void {
    this.modalError.set(null);
    const v = this.form.getRawValue();

    // Email validator triggers on empty string only if not empty? Angular email validator allows empty string!
    if (this.form.invalid) {
      this.form.markAllAsTouched();
      this.modalError.set(this.i18n.t('foundersValidationError'));
      return;
    }

    const dto: UpsertFounderProfileDto = {
      nameAr: v.nameAr.trim(),
      nameEn: v.nameEn.trim(),
      roleAr: v.roleAr.trim(),
      roleEn: v.roleEn.trim(),
      educationAr: this.emptyToNull(v.educationAr),
      educationEn: this.emptyToNull(v.educationEn),
      bioAr: this.emptyToNull(v.bioAr),
      bioEn: this.emptyToNull(v.bioEn),
      photoUrl: this.emptyToNull(v.photoUrl),
      portfolioUrl: this.emptyToNull(v.portfolioUrl),
      phone: this.emptyToNull(v.phone),
      email: this.emptyToNull(v.email),
      whatsAppUrl: this.emptyToNull(v.whatsAppUrl),
      linkedInUrl: this.emptyToNull(v.linkedInUrl),
      gitHubUrl: this.emptyToNull(v.gitHubUrl),
      displayOrder: Number(v.displayOrder) || 0,
      isPublished: !!v.isPublished
    };

    this.isSaving.set(true);
    const id = this.editingId();
    const req = id
      ? this.founderService.update(id, dto)
      : this.founderService.create(dto);

    req.subscribe({
      next: () => {
        this.isSaving.set(false);
        this.closeModal();
        this.loadFounders();
      },
      error: (err) => {
        this.isSaving.set(false);
        this.modalError.set(err?.error?.message || this.i18n.t('foundersSaveError'));
      }
    });
  }

  confirmDelete(f: FounderProfile): void {
    this.deleteTarget.set(f);
  }

  cancelDelete(): void {
    this.deleteTarget.set(null);
  }

  executeDelete(): void {
    const target = this.deleteTarget();
    if (!target) return;

    this.isDeleting.set(true);
    this.founderService.delete(target.id).subscribe({
      next: () => {
        this.isDeleting.set(false);
        this.deleteTarget.set(null);
        this.loadFounders();
      },
      error: () => {
        this.isDeleting.set(false);
        this.error.set(this.i18n.t('errorGeneric'));
        this.deleteTarget.set(null);
      }
    });
  }

  private emptyToNull(value: string | null | undefined): string | null {
    const trimmed = (value || '').trim();
    return trimmed ? trimmed : null;
  }
}
