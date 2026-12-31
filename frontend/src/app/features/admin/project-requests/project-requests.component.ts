import { Component, HostListener, inject, OnInit, OnDestroy, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { ActivatedRoute, Router } from '@angular/router';
import { Subscription } from 'rxjs';
import { AdminProjectRequestsService } from '../../../core/services/admin-project-requests.service';
import { SignalRNotificationService } from '../../../core/services/signalr-notification.service';
import { AdminI18nService } from '../../../core/services/admin-i18n.service';
import { AdminProjectRequest, PagedResult, ProjectRequestFilter } from '../../../core/models/admin.model';

@Component({
  selector: 'app-admin-project-requests',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './project-requests.component.html',
  styleUrl: './project-requests.component.scss'
})
export class ProjectRequestsComponent implements OnInit, OnDestroy {
  private readonly projectRequestsService = inject(AdminProjectRequestsService);
  private readonly signalRService = inject(SignalRNotificationService);
  private readonly route = inject(ActivatedRoute);
  private readonly router = inject(Router);
  readonly i18n = inject(AdminI18nService);

  readonly requestsResult = signal<PagedResult<AdminProjectRequest> | null>(null);
  readonly isLoading = signal<boolean>(true);
  readonly errorMessage = signal<string | null>(null);
  readonly successMessage = signal<string | null>(null);

  // Selected for slide-over detail inspector
  readonly selectedRequest = signal<AdminProjectRequest | null>(null);
  readonly isUpdatingStatus = signal<boolean>(false);
  readonly drawerError = signal<string | null>(null);

  // Query filter state
  searchQuery = '';
  selectedStatus = 'All';
  currentPage = 1;
  pageSize = 10;
  sortOrder: 'asc' | 'desc' = 'desc';

  readonly availableStatuses: string[] = ['New', 'InReview', 'Contacted', 'InProgress', 'Completed', 'Archived'];

  private sub = new Subscription();

  ngOnInit(): void {
    // React to query parameters e.g. from email link or notification (including same-route updates)
    this.sub.add(
      this.route.queryParamMap.subscribe(params => {
        const refParam = params.get('referenceNumber');
        const idParam = params.get('id');
        const statusParam = params.get('status');

        if (statusParam && (statusParam === 'All' || this.availableStatuses.includes(statusParam))) {
          this.selectedStatus = statusParam;
          this.currentPage = 1;
        }

        if (refParam) {
          this.searchQuery = refParam.trim();
          this.loadData(true, (items) => {
            const match = items.find(x => x.referenceNumber.toLowerCase() === refParam.toLowerCase());
            if (match) this.selectedRequest.set(match);
          });
        } else if (idParam) {
          this.loadData(true);
          this.projectRequestsService.getProjectRequestById(idParam.trim()).subscribe({
            next: (req) => {
              this.selectedRequest.set(req);
              this.drawerError.set(null);
            },
            error: () => {
              this.errorMessage.set(this.i18n.isRtl() ? 'طلب المشروع ده مش موجود.' : 'Project request not found.');
            }
          });
        } else {
          this.loadData(true);
        }
      })
    );

    // Live update when a new project request arrives via SignalR
    this.sub.add(
      this.signalRService.projectRequestReceived$.subscribe(() => {
        this.loadData(false);
      })
    );
  }

  @HostListener('document:keydown.escape')
  onEscapeKey(): void {
    if (this.selectedRequest()) {
      this.closeDetails();
    }
  }

  ngOnDestroy(): void {
    this.sub.unsubscribe();
  }

  loadData(showSpinner: boolean = true, onLoaded?: (items: AdminProjectRequest[]) => void): void {
    if (showSpinner) {
      this.isLoading.set(true);
    }
    this.errorMessage.set(null);

    const filter: ProjectRequestFilter = {
      page: this.currentPage,
      pageSize: this.pageSize,
      status: this.selectedStatus === 'All' ? undefined : this.selectedStatus,
      search: this.searchQuery.trim() || undefined,
      sortBy: 'createdAt',
      sortOrder: this.sortOrder
    };

    this.projectRequestsService.getProjectRequests(filter).subscribe({
      next: (result) => {
        this.requestsResult.set(result);
        this.isLoading.set(false);

        if (onLoaded) {
          onLoaded(result.items);
        }

        // If currently inspected request was updated, refresh its details
        if (this.selectedRequest()) {
          const updated = result.items.find(x => x.id === this.selectedRequest()!.id);
          if (updated) {
            this.selectedRequest.set(updated);
          }
        }
      },
      error: () => {
        this.isLoading.set(false);
        this.errorMessage.set(this.i18n.isRtl() ? 'معرفناش نحمّل طلبات المشاريع، جرب تاني.' : 'Failed to load project requests. Please retry.');
      }
    });
  }

  onSearch(): void {
    this.currentPage = 1;
    this.loadData();
  }

  onStatusFilterChange(status: string): void {
    this.selectedStatus = status;
    this.currentPage = 1;
    this.loadData();
  }

  toggleSortOrder(): void {
    this.sortOrder = this.sortOrder === 'desc' ? 'asc' : 'desc';
    this.loadData();
  }

  goToPage(page: number): void {
    if (page < 1 || (this.requestsResult() && page > this.requestsResult()!.totalPages)) {
      return;
    }
    this.currentPage = page;
    this.loadData();
  }

  openDetails(req: AdminProjectRequest): void {
    this.router.navigate(['/admin/project-requests', req.id]);
  }

  openDedicatedDetailPage(id: string): void {
    this.router.navigate(['/admin/project-requests', id]);
  }

  openClientProfile(clientId?: string | null): void {
    if (clientId) {
      this.router.navigate(['/admin/clients', clientId]);
    }
  }

  closeDetails(): void {
    this.selectedRequest.set(null);
    this.successMessage.set(null);
    this.drawerError.set(null);
  }

  updateStatus(newStatus: string): void {
    const current = this.selectedRequest();
    if (!current || current.status === newStatus || this.isUpdatingStatus()) {
      return;
    }

    this.isUpdatingStatus.set(true);
    this.successMessage.set(null);
    this.drawerError.set(null);

    this.projectRequestsService.updateStatus(current.id, newStatus).subscribe({
      next: (updated) => {
        this.isUpdatingStatus.set(false);
        this.selectedRequest.set(updated);
        this.successMessage.set(
          this.i18n.isRtl()
            ? `تم تحديث الحالة إلى "${this.i18n.statusLabel(updated.status)}" بنجاح.`
            : `Status updated to "${updated.status}" successfully.`
        );
        // Refresh background list items
        this.loadData(false);
      },
      error: (err) => {
        this.isUpdatingStatus.set(false);
        this.drawerError.set(err.error?.message || (this.i18n.isRtl() ? 'معرفناش نحدّث حالة الطلب.' : 'Failed to update request status.'));
      }
    });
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
