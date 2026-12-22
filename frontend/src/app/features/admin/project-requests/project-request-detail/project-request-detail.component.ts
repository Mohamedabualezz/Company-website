import { Component, inject, OnDestroy, OnInit, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { ActivatedRoute, Router } from '@angular/router';
import { Subscription } from 'rxjs';
import { AdminProjectRequestsService } from '../../../../core/services/admin-project-requests.service';
import { AdminProjectRequest } from '../../../../core/models/admin.model';

@Component({
  selector: 'app-project-request-detail',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './project-request-detail.component.html',
  styleUrl: './project-request-detail.component.scss'
})
export class ProjectRequestDetailComponent implements OnInit, OnDestroy {
  private readonly route = inject(ActivatedRoute);
  private readonly router = inject(Router);
  private readonly projectRequestsService = inject(AdminProjectRequestsService);
  private paramSub?: Subscription;

  readonly request = signal<AdminProjectRequest | null>(null);
  readonly isLoading = signal<boolean>(true);
  readonly errorMessage = signal<string | null>(null);
  readonly successMessage = signal<string | null>(null);
  readonly isUpdatingStatus = signal<boolean>(false);

  readonly availableStatuses: string[] = ['New', 'InReview', 'Contacted', 'InProgress', 'Completed', 'Archived'];

  ngOnInit(): void {
    this.paramSub = this.route.paramMap.subscribe(params => {
      const idParam = params.get('id');
      if (idParam) {
        this.successMessage.set(null);
        this.loadRequest(idParam);
      } else {
        this.errorMessage.set('Project request ID not provided.');
        this.isLoading.set(false);
      }
    });
  }

  ngOnDestroy(): void {
    this.paramSub?.unsubscribe();
  }

  loadRequest(idOrRef: string): void {
    this.isLoading.set(true);
    this.errorMessage.set(null);

    // If it looks like a GUID, fetch by ID; otherwise try fetching by reference number
    const isGuid = /^[0-9a-f]{8}-[0-9a-f]{4}-[0-9a-f]{4}-[0-9a-f]{4}-[0-9a-f]{12}$/i.test(idOrRef);

    const fetch$ = isGuid
      ? this.projectRequestsService.getProjectRequestById(idOrRef)
      : this.projectRequestsService.getProjectRequestByReferenceNumber(idOrRef);

    fetch$.subscribe({
      next: (data) => {
        this.request.set(data);
        this.isLoading.set(false);
      },
      error: () => {
        this.isLoading.set(false);
        this.errorMessage.set('Project request not found.');
      }
    });
  }

  updateStatus(newStatus: string): void {
    const current = this.request();
    if (!current || current.status === newStatus) {
      return;
    }

    this.isUpdatingStatus.set(true);
    this.successMessage.set(null);
    this.errorMessage.set(null);

    this.projectRequestsService.updateStatus(current.id, newStatus).subscribe({
      next: (updated) => {
        this.isUpdatingStatus.set(false);
        this.request.set(updated);
        this.successMessage.set(`Lifecycle status changed to "${updated.status}" successfully.`);
      },
      error: (err) => {
        this.isUpdatingStatus.set(false);
        this.errorMessage.set(err.error?.message || 'Failed to update request status.');
      }
    });
  }

  viewClientProfile(clientId?: string | null): void {
    if (clientId) {
      this.router.navigate(['/admin/clients', clientId]);
    }
  }

  goBack(): void {
    this.router.navigate(['/admin/project-requests']);
  }

  formatProjectType(type: string): string {
    const mapping: Record<string, string> = {
      'corporate-website': 'Corporate Website',
      'landing-page': 'Landing Page',
      'ecommerce-store': 'E-commerce Platform',
      'mobile-app': 'Mobile Application',
      'saas-platform': 'SaaS Platform',
      'erp-system': 'ERP / Business System',
      'custom-software': 'AI & Custom Software',
      'other': 'Other / Custom Solution'
    };
    return mapping[type?.toLowerCase()] || type;
  }
}
