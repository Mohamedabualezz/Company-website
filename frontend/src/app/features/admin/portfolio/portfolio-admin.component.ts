import { Component, inject, OnInit, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormBuilder, FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';
import { FormsModule } from '@angular/forms';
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
  readonly i18n = inject(AdminI18nService);

  readonly projectsResult = signal<PagedResult<AdminPortfolioProject> | null>(null);
  readonly isLoading = signal<boolean>(true);
  readonly errorMessage = signal<string | null>(null);
  readonly successMessage = signal<string | null>(null);

  // Modal / Drawer Editor state
  readonly isModalOpen = signal<boolean>(false);
  readonly isEditing = signal<boolean>(false);
  readonly activeProjectId = signal<string | null>(null);
  readonly isSaving = signal<boolean>(false);
  readonly formError = signal<string | null>(null);

  // Live Image Preview & Tech Preview state
  readonly imagePreviewUrl = signal<string>('');
  readonly imageLoadError = signal<boolean>(false);
  readonly parsedTechnologies = signal<string[]>([]);

  // Direct File Upload state
  readonly isUploading = signal<boolean>(false);
  readonly uploadError = signal<string | null>(null);
  readonly selectedFileName = signal<string | null>(null);
  readonly selectedFileSize = signal<string | null>(null);
  readonly isDragging = signal<boolean>(false);
  readonly showManualUrlInput = signal<boolean>(false);
  readonly submitAttempted = signal<boolean>(false);

  // Delete Confirmation state
  readonly projectToDelete = signal<AdminPortfolioProject | null>(null);
  readonly isDeleting = signal<boolean>(false);

  // Filters & Pagination
  searchQuery = '';
  selectedCategory = 'All';
  selectedPublishedFilter: string = 'All'; // 'All' | 'true' | 'false'
  currentPage = 1;
  pageSize = 10;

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
    this.loadProjects();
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
      technologiesInput: ['', [Validators.required]],
      thumbnailUrl: ['', [Validators.required, Validators.maxLength(500)]],
      projectUrl: ['', [Validators.maxLength(500), this.optionalUrlValidator]],
      isFeatured: [false],
      displayOrder: [0, [Validators.min(0)]],
      isPublished: [true]
    });

    // Real-time preview for thumbnail image
    this.projectForm.get('thumbnailUrl')?.valueChanges.subscribe(val => {
      this.imagePreviewUrl.set(val ? val.trim() : '');
      this.imageLoadError.set(false);
    });

    // Real-time parsed technologies
    this.projectForm.get('technologiesInput')?.valueChanges.subscribe(val => {
      const items = val
        ? val.split(',').map((t: string) => t.trim()).filter((t: string) => t.length > 0)
        : [];
      this.parsedTechnologies.set(items);
    });
  }

  onImageError(): void {
    this.imageLoadError.set(true);
  }

  onImageLoad(): void {
    this.imageLoadError.set(false);
  }

  optionalUrlValidator(control: import('@angular/forms').AbstractControl): import('@angular/forms').ValidationErrors | null {
    if (!control.value || !control.value.trim()) return null;
    const val = control.value.trim();
    try {
      const url = new URL(val);
      if (url.protocol === 'http:' || url.protocol === 'https:') {
        return null;
      }
    } catch {}
    return { invalidUrl: true };
  }

  onFileSelected(event: Event): void {
    const input = event.target as HTMLInputElement;
    if (!input.files || input.files.length === 0) return;
    const file = input.files[0];
    this.processFile(file);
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

    // Validate extension
    const ext = '.' + file.name.split('.').pop()?.toLowerCase();
    const allowed = ['.jpg', '.jpeg', '.png', '.webp'];
    if (!allowed.includes(ext)) {
      this.uploadError.set(`Invalid file format "${ext}". Please upload a JPG, PNG, or WEBP image.`);
      return;
    }

    // Validate size (max 10MB)
    const maxBytes = 10 * 1024 * 1024;
    if (file.size > maxBytes) {
      this.uploadError.set('File size exceeds 10 MB limit. Please select a smaller image.');
      return;
    }

    // Immediate client preview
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

    // Upload to backend storage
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
        this.uploadError.set(err.error?.message || 'Failed to upload image. Please try again.');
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
        this.errorMessage.set('Failed to load portfolio case studies. Please retry.');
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
    this.selectedFileName.set(null);
    this.selectedFileSize.set(null);
    this.showManualUrlInput.set(false);
    this.imagePreviewUrl.set('');
    this.imageLoadError.set(false);
    this.parsedTechnologies.set([]);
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
    this.selectedFileName.set(p.thumbnailUrl ? p.thumbnailUrl.split('/').pop() || null : null);
    this.selectedFileSize.set(null);
    this.showManualUrlInput.set(false);
    this.imagePreviewUrl.set(p.thumbnailUrl || '');
    this.imageLoadError.set(false);
    this.parsedTechnologies.set(p.technologies || []);
    this.projectForm.patchValue({
      title: p.title,
      slug: p.slug,
      shortDescription: p.shortDescription,
      description: p.description,
      category: p.category,
      technologiesInput: p.technologies.join(', '),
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
    if (this.isUploading()) {
      this.formError.set('Please wait for the image upload to finish before saving.');
      return;
    }
    this.submitAttempted.set(true);
    if (this.projectForm.invalid) {
      return;
    }

    this.isSaving.set(true);
    this.formError.set(null);

    const val = this.projectForm.value;
    const techs = val.technologiesInput
      ? val.technologiesInput.split(',').map((t: string) => t.trim()).filter((t: string) => t.length > 0)
      : [];

    if (techs.length === 0) {
      this.formError.set('Please provide at least one technology (comma separated).');
      this.isSaving.set(false);
      return;
    }

    if (this.isEditing() && this.activeProjectId()) {
      const updateDto: UpdatePortfolioProjectDto = {
        title: val.title.trim(),
        slug: val.slug.trim(),
        shortDescription: val.shortDescription.trim(),
        description: val.description.trim(),
        category: val.category,
        technologies: techs,
        thumbnailUrl: val.thumbnailUrl.trim(),
        projectUrl: val.projectUrl ? val.projectUrl.trim() : null,
        isFeatured: !!val.isFeatured,
        displayOrder: Number(val.displayOrder) || 0,
        isPublished: !!val.isPublished
      };

      this.portfolioService.updateProject(this.activeProjectId()!, updateDto).subscribe({
        next: (saved) => {
          this.isSaving.set(false);
          this.closeModal();
          this.successMessage.set(`Case study "${saved.title}" updated successfully.`);
          this.loadProjects(false);
        },
        error: (err) => {
          this.isSaving.set(false);
          if (err.status === 409) {
            this.formError.set(`Slug conflict: A case study with slug "${val.slug}" already exists.`);
          } else {
            this.formError.set(err.error?.message || 'Failed to update portfolio project.');
          }
        }
      });
    } else {
      const createDto: CreatePortfolioProjectDto = {
        title: val.title.trim(),
        slug: val.slug.trim(),
        shortDescription: val.shortDescription.trim(),
        description: val.description.trim(),
        category: val.category,
        technologies: techs,
        thumbnailUrl: val.thumbnailUrl.trim(),
        projectUrl: val.projectUrl ? val.projectUrl.trim() : null,
        isFeatured: !!val.isFeatured,
        displayOrder: Number(val.displayOrder) || 0,
        isPublished: !!val.isPublished
      };

      this.portfolioService.createProject(createDto).subscribe({
        next: (created) => {
          this.isSaving.set(false);
          this.closeModal();
          this.successMessage.set(`Case study "${created.title}" created successfully.`);
          this.loadProjects(false);
        },
        error: (err) => {
          this.isSaving.set(false);
          if (err.status === 409) {
            this.formError.set(`Slug conflict: A case study with slug "${val.slug}" already exists.`);
          } else {
            this.formError.set(err.error?.message || 'Failed to create portfolio project.');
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
      technologies: [...p.technologies],
      thumbnailUrl: p.thumbnailUrl,
      projectUrl: p.projectUrl,
      isFeatured: p.isFeatured,
      displayOrder: p.displayOrder,
      isPublished: !p.isPublished
    };

    this.portfolioService.updateProject(p.id, updateDto).subscribe({
      next: (res) => {
        this.successMessage.set(
          `Project "${res.title}" is now ${res.isPublished ? 'Published' : 'Unpublished (Draft)'}.`
        );
        this.loadProjects(false);
      },
      error: (err) => {
        this.errorMessage.set(err.error?.message || 'Failed to change project publication status.');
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
        this.successMessage.set(`Project "${p.title}" deleted permanently.`);
        this.loadProjects(false);
      },
      error: (err) => {
        this.isDeleting.set(false);
        this.projectToDelete.set(null);
        this.errorMessage.set(err.error?.message || 'Failed to delete project.');
      }
    });
  }
}
