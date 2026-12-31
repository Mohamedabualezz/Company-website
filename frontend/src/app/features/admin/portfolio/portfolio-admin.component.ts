import { Component, inject, OnInit, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormBuilder, FormGroup, FormsModule, ReactiveFormsModule, Validators } from '@angular/forms';
import { ActivatedRoute } from '@angular/router';
import { firstValueFrom } from 'rxjs';
import { AdminPortfolioService } from '../../../core/services/admin-portfolio.service';
import { AdminI18nService } from '../../../core/services/admin-i18n.service';
import {
  AdminPortfolioFilter,
  AdminPortfolioProject,
  CreatePortfolioProjectDto,
  PagedResult,
  UpdatePortfolioProjectDto
} from '../../../core/models/admin.model';

@Component({
  selector: 'app-admin-portfolio',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule, FormsModule],
  templateUrl: './portfolio-admin.component.html',
  styleUrl: './portfolio-admin.component.scss'
})
export class PortfolioAdminComponent implements OnInit {
  private readonly fb = inject(FormBuilder);
  private readonly portfolioService = inject(AdminPortfolioService);
  private readonly route = inject(ActivatedRoute);
  readonly i18n = inject(AdminI18nService);

  readonly projectsResult = signal<PagedResult<AdminPortfolioProject> | null>(null);
  readonly isLoading = signal<boolean>(true);
  readonly errorMessage = signal<string | null>(null);
  readonly successMessage = signal<string | null>(null);

  // Full-Screen Editor state
  readonly isModalOpen = signal<boolean>(false);
  readonly isEditing = signal<boolean>(false);
  readonly activeProjectId = signal<string | null>(null);
  readonly isSaving = signal<boolean>(false);
  readonly formError = signal<string | null>(null);

  // Cover Image state
  readonly imagePreviewUrl = signal<string>('');
  readonly imageLoadError = signal<boolean>(false);
  readonly isUploading = signal<boolean>(false);
  readonly uploadError = signal<string | null>(null);
  readonly selectedFileName = signal<string | null>(null);
  readonly selectedFileSize = signal<string | null>(null);
  readonly isDragging = signal<boolean>(false);
  readonly showManualUrlInput = signal<boolean>(false);

  // Gallery state
  readonly galleryImages = signal<string[]>([]);
  readonly existingTechnologies = signal<string[]>([]);
  readonly isUploadingGallery = signal<boolean>(false);
  readonly galleryUploadError = signal<string | null>(null);
  readonly isGalleryDragging = signal<boolean>(false);
  galleryUrlInput = '';

  readonly submitAttempted = signal<boolean>(false);

  // Delete Confirmation state
  readonly projectToDelete = signal<AdminPortfolioProject | null>(null);
  readonly isDeleting = signal<boolean>(false);

  // Filters & Pagination
  searchQuery = '';
  selectedCategory = 'All';
  selectedPublishedFilter: string = 'All';
  currentPage = 1;
  pageSize = 12;

  readonly categories = [
    { value: 'Web', label: 'Web Applications' },
    { value: 'Mobile', label: 'Mobile Apps' },
    { value: 'AI', label: 'AI Solutions' },
    { value: 'SaaS', label: 'SaaS Platforms' },
    { value: 'ERP', label: 'ERP & Business Systems' }
  ];

  projectForm!: FormGroup;

  ngOnInit(): void {
    this.initForm();
    this.route.queryParamMap.subscribe(params => {
      const pub = params.get('published');
      if (pub === 'true' || pub === 'false' || pub === 'All') {
        this.selectedPublishedFilter = pub;
        this.currentPage = 1;
      }
      this.loadProjects();
    });
  }

  private initForm(): void {
    this.projectForm = this.fb.group({
      title: ['', [Validators.required, Validators.maxLength(200)]],
      slug: [
        '',
        [
          Validators.required,
          Validators.maxLength(200),
          Validators.pattern(/^[a-z0-9]+(?:-[a-z0-9]+)*$/)
        ]
      ],
      shortDescription: ['', [Validators.required, Validators.maxLength(500)]],
      description: ['', [Validators.required, Validators.maxLength(4000)]],
      category: ['Web', [Validators.required]],
      thumbnailUrl: ['', [Validators.required, Validators.maxLength(500)]],
      projectUrl: ['', [Validators.maxLength(500), this.optionalUrlValidator]],
      isFeatured: [false],
      displayOrder: [0, [Validators.min(0)]],
      isPublished: [true]
    });

    this.projectForm.get('thumbnailUrl')?.valueChanges.subscribe(val => {
      this.imagePreviewUrl.set(val ? String(val).trim() : '');
      this.imageLoadError.set(false);
    });
  }

  onImageError(): void {
    this.imageLoadError.set(true);
  }

  onImageLoad(): void {
    this.imageLoadError.set(false);
  }

  optionalUrlValidator(control: import('@angular/forms').AbstractControl): import('@angular/forms').ValidationErrors | null {
    if (!control.value || !String(control.value).trim()) return null;
    const val = String(control.value).trim();
    try {
      const url = new URL(val);
      if (url.protocol === 'http:' || url.protocol === 'https:') {
        return null;
      }
    } catch {}
    return { invalidUrl: true };
  }

  // --- Cover Image Upload ---
  onFileSelected(event: Event): void {
    const input = event.target as HTMLInputElement;
    if (!input.files || input.files.length === 0) return;
    this.processFile(input.files[0]);
    input.value = '';
  }

  onDragOver(event: DragEvent): void {
    event.preventDefault();
    event.stopPropagation();
    this.isDragging.set(true);
  }

  onDragLeave(event: DragEvent): void {
    event.preventDefault();
    event.stopPropagation();
    this.isDragging.set(false);
  }

  onDrop(event: DragEvent): void {
    event.preventDefault();
    event.stopPropagation();
    this.isDragging.set(false);
    if (event.dataTransfer?.files && event.dataTransfer.files.length > 0) {
      this.processFile(event.dataTransfer.files[0]);
    }
  }

  processFile(file: File): void {
    this.uploadError.set(null);

    const validationError = this.validateImageFile(file);
    if (validationError) {
      this.uploadError.set(validationError);
      return;
    }

    const previousPreview = this.imagePreviewUrl();
    if (previousPreview && previousPreview.startsWith('blob:')) {
      URL.revokeObjectURL(previousPreview);
    }
    const previousThumbnailUrl = this.projectForm.get('thumbnailUrl')?.value || '';
    const objectUrl = URL.createObjectURL(file);
    this.imagePreviewUrl.set(objectUrl);
    this.imageLoadError.set(false);
    this.selectedFileName.set(file.name);
    this.selectedFileSize.set(this.formatFileSize(file.size));

    this.isUploading.set(true);
    this.portfolioService.uploadImage(file).subscribe({
      next: (res) => {
        URL.revokeObjectURL(objectUrl);
        this.isUploading.set(false);
        this.projectForm.patchValue({ thumbnailUrl: res.imageUrl });
        this.projectForm.get('thumbnailUrl')?.markAsDirty();
        this.projectForm.get('thumbnailUrl')?.markAsTouched();
        this.imagePreviewUrl.set(res.imageUrl);
        this.selectedFileName.set(res.fileName);
        this.selectedFileSize.set(this.formatFileSize(res.fileSize));
        this.uploadError.set(null);
      },
      error: (err) => {
        URL.revokeObjectURL(objectUrl);
        this.isUploading.set(false);
        this.imagePreviewUrl.set(previousThumbnailUrl);
        this.selectedFileName.set(null);
        this.selectedFileSize.set(null);
        this.uploadError.set(
          err.error?.message ||
            (this.i18n.isRtl() ? 'فشل رفع الصورة. حاول مرة أخرى.' : 'Failed to upload image. Please try again.')
        );
      }
    });
  }

  removeImage(): void {
    this.projectForm.patchValue({ thumbnailUrl: '' });
    this.projectForm.get('thumbnailUrl')?.markAsDirty();
    this.projectForm.get('thumbnailUrl')?.markAsTouched();
    this.imagePreviewUrl.set('');
    this.selectedFileName.set(null);
    this.selectedFileSize.set(null);
    this.uploadError.set(null);
  }

  toggleManualUrl(): void {
    this.showManualUrlInput.update(v => !v);
  }

  // --- Multi-Image Gallery Management ---
  onGalleryFilesSelected(event: Event): void {
    const input = event.target as HTMLInputElement;
    if (!input.files || input.files.length === 0) return;
    const files = Array.from(input.files);
    input.value = '';
    void this.uploadGalleryFiles(files);
  }

  onGalleryDragOver(event: DragEvent): void {
    event.preventDefault();
    event.stopPropagation();
    this.isGalleryDragging.set(true);
  }

  onGalleryDragLeave(event: DragEvent): void {
    event.preventDefault();
    event.stopPropagation();
    this.isGalleryDragging.set(false);
  }

  onGalleryDrop(event: DragEvent): void {
    event.preventDefault();
    event.stopPropagation();
    this.isGalleryDragging.set(false);
    if (event.dataTransfer?.files && event.dataTransfer.files.length > 0) {
      void this.uploadGalleryFiles(Array.from(event.dataTransfer.files));
    }
  }

  async uploadGalleryFiles(files: File[]): Promise<void> {
    this.galleryUploadError.set(null);
    const validFiles: File[] = [];

    for (const file of files) {
      const err = this.validateImageFile(file);
      if (err) {
        this.galleryUploadError.set(err);
        continue;
      }
      validFiles.push(file);
    }

    if (validFiles.length === 0) return;

    this.isUploadingGallery.set(true);
    const uploaded: string[] = [];

    for (const file of validFiles) {
      try {
        const res = await firstValueFrom(this.portfolioService.uploadImage(file));
        if (res?.imageUrl) {
          uploaded.push(res.imageUrl);
        }
      } catch (err: any) {
        this.galleryUploadError.set(
          err?.error?.message ||
            (this.i18n.isRtl() ? `فشل رفع الصورة: ${file.name}` : `Failed to upload: ${file.name}`)
        );
      }
    }

    if (uploaded.length > 0) {
      this.galleryImages.update(curr => [...curr, ...uploaded]);
      // Automatically set first gallery image as cover if cover is still empty
      if (!this.projectForm.get('thumbnailUrl')?.value?.trim()) {
        this.projectForm.patchValue({ thumbnailUrl: uploaded[0] });
        this.imagePreviewUrl.set(uploaded[0]);
      }
    }

    this.isUploadingGallery.set(false);
  }

  addGalleryUrl(): void {
    const raw = this.galleryUrlInput.trim();
    if (!raw) return;
    this.galleryUploadError.set(null);

    const isLocal = raw.startsWith('/') || raw.startsWith('assets/');
    let isValidHttp = false;
    try {
      const parsed = new URL(raw);
      isValidHttp = parsed.protocol === 'http:' || parsed.protocol === 'https:';
    } catch {}

    if (!isLocal && !isValidHttp) {
      this.galleryUploadError.set(
        this.i18n.isRtl()
          ? 'يرجى إدخال رابط صورة صالح يبدأ بـ https:// أو /uploads/...'
          : 'Please enter a valid image URL starting with https:// or /uploads/...'
      );
      return;
    }

    if (!this.galleryImages().includes(raw)) {
      this.galleryImages.update(curr => [...curr, raw]);
    }
    this.galleryUrlInput = '';
  }

  removeGalleryImage(index: number): void {
    this.galleryImages.update(curr => curr.filter((_, i) => i !== index));
  }

  moveGalleryImage(index: number, direction: -1 | 1): void {
    const nextIdx = index + direction;
    this.galleryImages.update(curr => {
      if (nextIdx < 0 || nextIdx >= curr.length) return curr;
      const copy = [...curr];
      [copy[index], copy[nextIdx]] = [copy[nextIdx], copy[index]];
      return copy;
    });
  }

  setAsCover(url: string): void {
    this.projectForm.patchValue({ thumbnailUrl: url });
    this.projectForm.get('thumbnailUrl')?.markAsDirty();
    this.imagePreviewUrl.set(url);
    this.imageLoadError.set(false);
  }

  private validateImageFile(file: File): string | null {
    const ext = '.' + (file.name.split('.').pop()?.toLowerCase() || '');
    const allowed = ['.jpg', '.jpeg', '.png', '.webp'];
    if (!allowed.includes(ext)) {
      return this.i18n.isRtl()
        ? `صيغة الملف "${ext}" غير مدعومة. المسموح: JPG, PNG, WEBP.`
        : `Invalid file format "${ext}". Allowed: JPG, PNG, WEBP.`;
    }
    if (file.size > 10 * 1024 * 1024) {
      return this.i18n.isRtl()
        ? 'حجم الصورة يتجاوز الحد الأقصى (10 ميجابايت).'
        : 'File size exceeds 10 MB limit.';
    }
    return null;
  }

  formatFileSize(bytes: number): string {
    if (bytes < 1024) return bytes + ' B';
    if (bytes < 1024 * 1024) return (bytes / 1024).toFixed(1) + ' KB';
    return (bytes / (1024 * 1024)).toFixed(1) + ' MB';
  }

  loadProjects(showSpinner: boolean = true): void {
    if (showSpinner) {
      this.isLoading.set(true);
    }
    this.errorMessage.set(null);

    const filter: AdminPortfolioFilter = {
      page: this.currentPage,
      pageSize: this.pageSize,
      category: this.selectedCategory === 'All' ? undefined : this.selectedCategory,
      isPublished: this.selectedPublishedFilter === 'All' ? undefined : this.selectedPublishedFilter === 'true',
      search: this.searchQuery.trim() || undefined
    };

    this.portfolioService.getProjects(filter).subscribe({
      next: (result) => {
        this.projectsResult.set(result);
        this.isLoading.set(false);
      },
      error: () => {
        this.isLoading.set(false);
        this.errorMessage.set(
          this.i18n.isRtl() ? 'فشل تحميل المشاريع. حاول مرة أخرى.' : 'Failed to load portfolio projects. Please retry.'
        );
      }
    });
  }

  onSearch(): void {
    this.currentPage = 1;
    this.loadProjects();
  }

  onCategoryChange(cat: string): void {
    this.selectedCategory = cat;
    this.currentPage = 1;
    this.loadProjects();
  }

  onPublishedFilterChange(pub: string): void {
    this.selectedPublishedFilter = pub;
    this.currentPage = 1;
    this.loadProjects();
  }

  goToPage(page: number): void {
    if (page < 1 || (this.projectsResult() && page > this.projectsResult()!.totalPages)) {
      return;
    }
    this.currentPage = page;
    this.loadProjects();
  }

  openCreateModal(): void {
    this.isEditing.set(false);
    this.activeProjectId.set(null);
    this.formError.set(null);
    this.uploadError.set(null);
    this.galleryUploadError.set(null);
    this.selectedFileName.set(null);
    this.selectedFileSize.set(null);
    this.showManualUrlInput.set(false);
    this.imagePreviewUrl.set('');
    this.imageLoadError.set(false);
    this.galleryImages.set([]);
    this.existingTechnologies.set([]);
    this.galleryUrlInput = '';
    this.projectForm.reset({
      category: 'Web',
      displayOrder: 0,
      isFeatured: false,
      isPublished: true
    });
    this.submitAttempted.set(false);
    this.isModalOpen.set(true);
  }

  openEditModal(p: AdminPortfolioProject): void {
    this.submitAttempted.set(false);
    this.isEditing.set(true);
    this.activeProjectId.set(p.id);
    this.formError.set(null);
    this.uploadError.set(null);
    this.galleryUploadError.set(null);
    this.selectedFileName.set(p.thumbnailUrl ? p.thumbnailUrl.split('/').pop() || null : null);
    this.selectedFileSize.set(null);
    this.showManualUrlInput.set(false);
    this.imagePreviewUrl.set(p.thumbnailUrl || '');
    this.imageLoadError.set(false);
    this.galleryImages.set([...(p.galleryImages || [])]);
    this.existingTechnologies.set([...(p.technologies || [])]);
    this.galleryUrlInput = '';
    this.projectForm.patchValue({
      title: p.title,
      slug: p.slug,
      shortDescription: p.shortDescription,
      description: p.description,
      category: p.category,
      thumbnailUrl: p.thumbnailUrl,
      projectUrl: p.projectUrl || '',
      isFeatured: p.isFeatured,
      displayOrder: p.displayOrder,
      isPublished: p.isPublished
    });
    this.isModalOpen.set(true);
  }

  closeModal(): void {
    this.isModalOpen.set(false);
    this.submitAttempted.set(false);
    this.formError.set(null);
    this.galleryUploadError.set(null);
  }

  generateSlug(): void {
    const titleVal = this.projectForm.get('title')?.value;
    if (titleVal && !this.isEditing()) {
      const ascii = titleVal
        .toLowerCase()
        .trim()
        .replace(/[^a-z0-9\s-]/g, '')
        .replace(/[\s_-]+/g, '-')
        .replace(/^-+|-+$/g, '');
      const fallback = ascii || `project-${Date.now().toString(36)}`;
      this.projectForm.patchValue({ slug: fallback });
    }
  }

  saveProject(): void {
    if (this.isUploading() || this.isUploadingGallery()) {
      this.formError.set(
        this.i18n.isRtl()
          ? 'يرجى الانتظار حتى يكتمل رفع الصور قبل الحفظ.'
          : 'Please wait for image uploads to finish before saving.'
      );
      return;
    }
    this.submitAttempted.set(true);
    if (this.projectForm.invalid) {
      return;
    }

    this.isSaving.set(true);
    this.formError.set(null);

    const val = this.projectForm.value;
    const payload = {
      title: val.title.trim(),
      slug: val.slug.trim(),
      shortDescription: val.shortDescription.trim(),
      description: val.description.trim(),
      category: val.category,
      technologies: [...this.existingTechnologies()],
      thumbnailUrl: val.thumbnailUrl.trim(),
      galleryImages: [...this.galleryImages()],
      projectUrl: val.projectUrl ? val.projectUrl.trim() : null,
      isFeatured: !!val.isFeatured,
      displayOrder: Number(val.displayOrder) || 0,
      isPublished: !!val.isPublished
    };

    if (this.isEditing() && this.activeProjectId()) {
      this.portfolioService.updateProject(this.activeProjectId()!, payload as UpdatePortfolioProjectDto).subscribe({
        next: (saved) => {
          this.isSaving.set(false);
          this.closeModal();
          this.successMessage.set(
            this.i18n.isRtl()
              ? `تم تحديث المشروع "${saved.title}" بنجاح.`
              : `Project "${saved.title}" updated successfully.`
          );
          this.loadProjects(false);
        },
        error: (err) => {
          this.isSaving.set(false);
          if (err.status === 409) {
            this.formError.set(
              this.i18n.isRtl()
                ? `يوجد مشروع آخر بنفس الرابط "${val.slug}".`
                : `Slug conflict: A project with slug "${val.slug}" already exists.`
            );
          } else {
            this.formError.set(
              err.error?.message ||
                (this.i18n.isRtl() ? 'فشل تحديث بيانات المشروع.' : 'Failed to update portfolio project.')
            );
          }
        }
      });
    } else {
      this.portfolioService.createProject(payload as CreatePortfolioProjectDto).subscribe({
        next: (created) => {
          this.isSaving.set(false);
          this.closeModal();
          this.successMessage.set(
            this.i18n.isRtl()
              ? `تم إضافة المشروع "${created.title}" بنجاح.`
              : `Project "${created.title}" created successfully.`
          );
          this.loadProjects(false);
        },
        error: (err) => {
          this.isSaving.set(false);
          if (err.status === 409) {
            this.formError.set(
              this.i18n.isRtl()
                ? `يوجد مشروع آخر بنفس الرابط "${val.slug}".`
                : `Slug conflict: A project with slug "${val.slug}" already exists.`
            );
          } else {
            this.formError.set(
              err.error?.message ||
                (this.i18n.isRtl() ? 'فشل إنشاء المشروع.' : 'Failed to create portfolio project.')
            );
          }
        }
      });
    }
  }

  togglePublish(p: AdminPortfolioProject): void {
    const updateDto: UpdatePortfolioProjectDto = {
      title: p.title,
      slug: p.slug,
      shortDescription: p.shortDescription,
      description: p.description,
      category: p.category,
      technologies: [...(p.technologies || [])],
      thumbnailUrl: p.thumbnailUrl,
      galleryImages: [...(p.galleryImages || [])],
      projectUrl: p.projectUrl,
      isFeatured: p.isFeatured,
      displayOrder: p.displayOrder,
      isPublished: !p.isPublished
    };

    this.portfolioService.updateProject(p.id, updateDto).subscribe({
      next: (res) => {
        this.successMessage.set(
          this.i18n.isRtl()
            ? `أصبح المشروع "${res.title}" الآن ${res.isPublished ? 'منشوراً' : 'مسودة'}.`
            : `Project "${res.title}" is now ${res.isPublished ? 'Published' : 'Draft'}.`
        );
        this.loadProjects(false);
      },
      error: (err) => {
        this.errorMessage.set(
          err.error?.message ||
            (this.i18n.isRtl() ? 'فشل تغيير حالة النشر.' : 'Failed to change publication status.')
        );
      }
    });
  }

  confirmDelete(p: AdminPortfolioProject): void {
    this.projectToDelete.set(p);
  }

  cancelDelete(): void {
    this.projectToDelete.set(null);
  }

  executeDelete(): void {
    const p = this.projectToDelete();
    if (!p) return;

    this.isDeleting.set(true);
    this.portfolioService.deleteProject(p.id).subscribe({
      next: () => {
        this.isDeleting.set(false);
        this.projectToDelete.set(null);
        this.successMessage.set(
          this.i18n.isRtl() ? `تم حذف المشروع "${p.title}" نهائياً.` : `Project "${p.title}" deleted permanently.`
        );
        this.loadProjects(false);
      },
      error: (err) => {
        this.isDeleting.set(false);
        this.projectToDelete.set(null);
        this.errorMessage.set(
          err.error?.message || (this.i18n.isRtl() ? 'فشل حذف المشروع.' : 'Failed to delete project.')
        );
      }
    });
  }
}
