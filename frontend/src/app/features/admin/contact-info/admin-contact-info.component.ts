import { Component, OnInit, inject, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormArray, FormBuilder, FormControl, ReactiveFormsModule, Validators } from '@angular/forms';
import { SiteContactService } from '../../../core/services/site-contact.service';
import { AdminI18nService } from '../../../core/services/admin-i18n.service';
import { UpdateSiteContactSettingsDto } from '../../../core/models/site-contact.model';
import { phoneValidator } from '../../../core/validators/form-validators';

type ListFieldKey = 'emails' | 'phones' | 'whatsAppUrls' | 'facebookUrls' | 'instagramUrls';

@Component({
  selector: 'app-admin-contact-info',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule],
  templateUrl: './admin-contact-info.component.html',
  styleUrl: './admin-contact-info.component.scss'
})
export class AdminContactInfoComponent implements OnInit {
  private readonly fb = inject(FormBuilder);
  private readonly siteContact = inject(SiteContactService);
  readonly i18n = inject(AdminI18nService);

  readonly isLoading = signal<boolean>(true);
  readonly isSaving = signal<boolean>(false);
  readonly submitAttempted = signal<boolean>(false);
  readonly successMessage = signal<string | null>(null);
  readonly errorMessage = signal<string | null>(null);
  readonly lastUpdated = signal<string | null>(null);
  readonly urlErrorKeys = signal<Record<string, boolean>>({});
  readonly maxEntries = 10;

  readonly form = this.fb.group({
    emails: this.fb.array<FormControl<string>>([]),
    phones: this.fb.array<FormControl<string>>([]),
    workingHoursAr: ['', [Validators.required, Validators.maxLength(200)]],
    workingHoursEn: ['', [Validators.required, Validators.maxLength(200)]],
    whatsAppUrls: this.fb.array<FormControl<string>>([]),
    facebookUrls: this.fb.array<FormControl<string>>([]),
    instagramUrls: this.fb.array<FormControl<string>>([])
  });

  get emails(): FormArray<FormControl<string>> {
    return this.form.controls.emails;
  }
  get phones(): FormArray<FormControl<string>> {
    return this.form.controls.phones;
  }
  get whatsAppUrls(): FormArray<FormControl<string>> {
    return this.form.controls.whatsAppUrls;
  }
  get facebookUrls(): FormArray<FormControl<string>> {
    return this.form.controls.facebookUrls;
  }
  get instagramUrls(): FormArray<FormControl<string>> {
    return this.form.controls.instagramUrls;
  }

  ngOnInit(): void {
    this.loadSettings();
  }

  loadSettings(): void {
    this.isLoading.set(true);
    this.errorMessage.set(null);
    this.successMessage.set(null);
    this.submitAttempted.set(false);
    this.urlErrorKeys.set({});

    this.siteContact.getPublicSettings().subscribe({
      next: (data) => {
        this.populateArray(this.emails, data.emails?.length ? data.emails : [data.email], 'email');
        this.populateArray(this.phones, data.phones?.length ? data.phones : [data.phone], 'phone');
        this.populateArray(this.whatsAppUrls, data.whatsAppUrls ?? [], 'url');
        this.populateArray(this.facebookUrls, data.facebookUrls ?? [], 'url');
        this.populateArray(this.instagramUrls, data.instagramUrls ?? [], 'url');

        this.form.patchValue({
          workingHoursAr: data.workingHoursAr,
          workingHoursEn: data.workingHoursEn
        });
        this.form.markAsPristine();
        this.lastUpdated.set(data.updatedAtUtc || null);
        this.isLoading.set(false);
      },
      error: () => {
        this.errorMessage.set(this.i18n.t('contactInfoLoadError'));
        this.isLoading.set(false);
      }
    });
  }

  addItem(field: ListFieldKey): void {
    const arr = this.form.controls[field];
    if (arr.length >= this.maxEntries) return;

    const kind = field === 'emails' ? 'email' : (field === 'phones' ? 'phone' : 'url');
    arr.push(this.createControl('', kind));
    this.form.markAsDirty();
  }

  removeItem(field: ListFieldKey, index: number): void {
    const arr = this.form.controls[field];
    if ((field === 'emails' || field === 'phones') && arr.length <= 1) {
      return;
    }
    arr.removeAt(index);
    this.form.markAsDirty();
  }

  isInvalidUrl(field: ListFieldKey, index: number): boolean {
    return this.submitAttempted() && !!this.urlErrorKeys()[`${field}-${index}`];
  }

  private createControl(value: string, kind: 'email' | 'phone' | 'url'): FormControl<string> {
    if (kind === 'email') {
      return this.fb.nonNullable.control(value, [Validators.required, Validators.email, Validators.maxLength(256)]);
    }
    if (kind === 'phone') {
      return this.fb.nonNullable.control(value, [Validators.required, phoneValidator, Validators.maxLength(32)]);
    }
    return this.fb.nonNullable.control(value, [Validators.maxLength(500)]);
  }

  private populateArray(arr: FormArray<FormControl<string>>, values: string[], kind: 'email' | 'phone' | 'url'): void {
    arr.clear();
    const source = values && values.length > 0 ? values : (kind === 'url' ? [] : ['']);
    for (const val of source) {
      arr.push(this.createControl(val, kind));
    }
  }

  private validateUrlArray(field: ListFieldKey, arr: FormArray<FormControl<string>>, errMap: Record<string, boolean>): string[] {
    const validValues: string[] = [];
    arr.controls.forEach((ctrl, idx) => {
      const trimmed = (ctrl.value || '').trim();
      if (!trimmed) return;
      try {
        const parsed = new URL(trimmed);
        if (parsed.protocol !== 'http:' && parsed.protocol !== 'https:') {
          errMap[`${field}-${idx}`] = true;
        } else {
          validValues.push(trimmed);
        }
      } catch {
        errMap[`${field}-${idx}`] = true;
      }
    });
    return validValues;
  }

  onSave(): void {
    this.submitAttempted.set(true);
    this.successMessage.set(null);
    this.errorMessage.set(null);

    const errMap: Record<string, boolean> = {};
    const wa = this.validateUrlArray('whatsAppUrls', this.whatsAppUrls, errMap);
    const fb = this.validateUrlArray('facebookUrls', this.facebookUrls, errMap);
    const ig = this.validateUrlArray('instagramUrls', this.instagramUrls, errMap);
    this.urlErrorKeys.set(errMap);

    const emails = this.emails.controls.map(c => c.value.trim()).filter(Boolean);
    const phones = this.phones.controls.map(c => c.value.trim()).filter(Boolean);

    if (
      this.form.invalid ||
      Object.keys(errMap).length > 0 ||
      emails.length === 0 ||
      phones.length === 0
    ) {
      this.errorMessage.set(this.i18n.t('contactInfoSaveError'));
      return;
    }

    const dto: UpdateSiteContactSettingsDto = {
      email: emails[0],
      phone: phones[0],
      emails,
      phones,
      workingHoursAr: this.form.controls.workingHoursAr.value!.trim(),
      workingHoursEn: this.form.controls.workingHoursEn.value!.trim(),
      whatsAppUrl: wa[0] ?? null,
      facebookUrl: fb[0] ?? null,
      instagramUrl: ig[0] ?? null,
      whatsAppUrls: wa,
      facebookUrls: fb,
      instagramUrls: ig
    };

    this.isSaving.set(true);
    this.siteContact.updateSettings(dto).subscribe({
      next: (saved) => {
        this.isSaving.set(false);
        this.submitAttempted.set(false);
        this.urlErrorKeys.set({});
        this.populateArray(this.emails, saved.emails, 'email');
        this.populateArray(this.phones, saved.phones, 'phone');
        this.populateArray(this.whatsAppUrls, saved.whatsAppUrls, 'url');
        this.populateArray(this.facebookUrls, saved.facebookUrls, 'url');
        this.populateArray(this.instagramUrls, saved.instagramUrls, 'url');
        this.form.markAsPristine();
        this.lastUpdated.set(saved.updatedAtUtc || null);
        this.successMessage.set(this.i18n.t('contactInfoSavedSuccess'));
      },
      error: (err) => {
        this.isSaving.set(false);
        this.errorMessage.set(err.error?.message || this.i18n.t('contactInfoSaveError'));
      }
    });
  }
}
