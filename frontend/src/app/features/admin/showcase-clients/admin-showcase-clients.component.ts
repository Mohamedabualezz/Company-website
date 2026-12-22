import { Component, OnInit, inject, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormBuilder, FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';
import { ShowcaseClientsService } from '../../../core/services/showcase-clients.service';
import { AdminI18nService } from '../../../core/services/admin-i18n.service';
import { ShowcaseClient, UpsertShowcaseClientDto } from '../../../core/models/showcase-client.model';

@Component({
  selector: 'app-admin-showcase-clients',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule],
  templateUrl: './admin-showcase-clients.component.html',
  styleUrl: './admin-showcase-clients.component.scss'
})
export class AdminShowcaseClientsComponent implements OnInit {
  private readonly fb = inject(FormBuilder);
  private readonly service = inject(ShowcaseClientsService);
  readonly i18n = inject(AdminI18nService);

  readonly clients = signal<ShowcaseClient[]>([]);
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

  readonly clientToDelete = signal<ShowcaseClient | null>(null);
  readonly togglingId = signal<string | null>(null);
  readonly isDeleting = signal<boolean>(false);

  form!: FormGroup;

  ngOnInit(): void {
    this.form = this.fb.group({
      name: ['', [Validators.required, Validators.minLength(2), Validators.maxLength(150)]],
      description: ['', [Validators.maxLength(500)]],
      logoUrl: ['', [Validators.maxLength(500)]],
      websiteUrl: ['', [Validators.maxLength(500)]],
      displayOrder: [0, [Validators.min(0)]],
      isPublished: [true]
    });

    this.form.get('logoUrl')?.valueChanges.subscribe(val => {
      this.logoPreview.set(val ? val.trim() : '');
    });

    this.loadClients();
  }

  loadClients(): void {
    this.isLoading.set(true);
    this.errorMessage.set(null);

    this.service.getAllAdmin().subscribe({
      next: (list) => {
        this.clients.set(list);
        this.isLoading.set(false);
      },
      error: () => {
        this.isLoading.set(false);
        this.errorMessage.set('Failed to load showcase clients.');
      }
    });
  }

  openCreateModal(): void {
    this.isEditing.set(false);
    this.activeId.set(null);
    this.formError.set(null);
    this.logoPreview.set('');
    this.form.reset({
      name: '',
      description: '',
      logoUrl: '',
      websiteUrl: '',
      displayOrder: this.clients().length + 1,
      isPublished: true
    });
    this.isModalOpen.set(true);
  }

  openEditModal(c: ShowcaseClient): void {
    this.isEditing.set(true);
    this.activeId.set(c.id);
    this.formError.set(null);
    this.logoPreview.set(c.logoUrl);
    this.form.patchValue({
      name: c.name,
      description: c.description || '',
      logoUrl: c.logoUrl,
      websiteUrl: c.websiteUrl || '',
      displayOrder: c.displayOrder,
      isPublished: c.isPublished
    });
    this.isModalOpen.set(true);
  }

  closeModal(): void {
    this.isModalOpen.set(false);
    this.formError.set(null);
  }

  onLogoSelected(event: Event): void {
    const input = event.target as HTMLInputElement;
    if (!input.files || input.files.length === 0) return;
    const file = input.files[0];
    input.value = '';

    const ext = '.' + (file.name.split('.').pop()?.toLowerCase() || '');
    const allowed = ['.jpg', '.jpeg', '.png', '.webp', '.svg'];
    if (!allowed.includes(ext)) {
      this.formError.set('Only JPG, PNG, WEBP, or SVG logo files are allowed.');
      return;
    }
    if (file.size > 5 * 1024 * 1024) {
      this.formError.set('Logo file size exceeds the 5 MB limit.');
      return;
    }

    this.isUploading.set(true);
    this.formError.set(null);

    this.service.uploadLogo(file).subscribe({
      next: (res) => {
        this.isUploading.set(false);
        this.form.patchValue({ logoUrl: res.logoUrl });
        this.logoPreview.set(res.logoUrl);
      },
      error: (err) => {
        this.isUploading.set(false);
        this.formError.set(err.error?.message || 'Failed to upload logo image.');
      }
    });
  }

  save(): void {
    if (this.form.invalid) {
      this.form.markAllAsTouched();
      this.formError.set('Please enter the client name (at least 2 characters).');
      return;
    }

    const v = this.form.value;
    let website = v.websiteUrl?.trim() || '';
    if (website) {
      if (!/^https?:\/\//i.test(website)) {
        website = 'https://' + website;
      }
      try {
        const parsed = new URL(website);
        if (parsed.protocol !== 'http:' && parsed.protocol !== 'https:') {
          this.formError.set('Website link must start with http:// or https://');
          return;
        }
      } catch {
        this.formError.set('Please enter a valid website URL.');
        return;
      }
    }

    const dto: UpsertShowcaseClientDto = {
      name: v.name.trim(),
      description: v.description?.trim() || null,
      logoUrl: (v.logoUrl || '').trim(),
      websiteUrl: website || null,
      displayOrder: Number(v.displayOrder) || 0,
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
        this.successMessage.set(`Client "${saved.name}" saved successfully.`);
        this.loadClients();
      },
      error: (err) => {
        this.isSaving.set(false);
        const validationErrors = err.error?.errors
          ? Object.values(err.error.errors).flat().join(' ')
          : null;
        this.formError.set(validationErrors || err.error?.message || 'Failed to save client.');
      }
    });
  }

  togglePublish(c: ShowcaseClient): void {
    if (this.togglingId()) return;
    this.togglingId.set(c.id);

    const dto: UpsertShowcaseClientDto = {
      name: c.name,
      description: c.description,
      logoUrl: c.logoUrl,
      websiteUrl: c.websiteUrl,
      displayOrder: c.displayOrder,
      isPublished: !c.isPublished
    };

    this.service.update(c.id, dto).subscribe({
      next: (updated) => {
        this.togglingId.set(null);
        this.successMessage.set(`"${updated.name}" is now ${updated.isPublished ? 'Published' : 'Hidden'}.`);
        this.loadClients();
      },
      error: () => {
        this.togglingId.set(null);
        this.errorMessage.set('Failed to update visibility.');
      }
    });
  }

  confirmDelete(c: ShowcaseClient): void {
    this.clientToDelete.set(c);
  }

  cancelDelete(): void {
    this.clientToDelete.set(null);
  }

  executeDelete(): void {
    const target = this.clientToDelete();
    if (!target || this.isDeleting()) return;

    this.isDeleting.set(true);
    this.service.delete(target.id).subscribe({
      next: () => {
        this.isDeleting.set(false);
        this.clientToDelete.set(null);
        this.successMessage.set(`Client "${target.name}" removed.`);
        this.loadClients();
      },
      error: () => {
        this.isDeleting.set(false);
        this.clientToDelete.set(null);
        this.errorMessage.set('Failed to delete client.');
      }
    });
  }
}
