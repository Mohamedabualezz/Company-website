import { Component, inject, OnDestroy, OnInit, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { ActivatedRoute, Router } from '@angular/router';
import { Subscription } from 'rxjs';
import { AdminProjectRequestsService } from '../../../../core/services/admin-project-requests.service';
import { AdminI18nService } from '../../../../core/services/admin-i18n.service';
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
  readonly i18n = inject(AdminI18nService);
  private paramSub?: Subscription;

  readonly request = signal<AdminProjectRequest | null>(null);
  readonly isLoading = signal<boolean>(true);
  readonly errorMessage = signal<string | null>(null);
  readonly successMessage = signal<string | null>(null);
  readonly isUpdatingStatus = signal<boolean>(false);

  // Manual Status Email Modal state
  readonly isStatusEmailModalOpen = signal<boolean>(false);
  readonly isSendingStatusEmail = signal<boolean>(false);
  readonly statusEmailError = signal<string | null>(null);
  statusEmailNote = '';
  statusEmailLang: 'ar' | 'en' = 'ar';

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
        this.successMessage.set(
          this.i18n.isRtl()
            ? `تم تغيير حالة الطلب إلى "${this.i18n.statusLabel(updated.status)}" بنجاح.`
            : `Lifecycle status changed to "${this.i18n.statusLabel(updated.status)}" successfully.`
        );
      },
      error: (err) => {
        this.isUpdatingStatus.set(false);
        this.errorMessage.set(err.error?.message || (this.i18n.isRtl() ? 'فشل تحديث حالة الطلب.' : 'Failed to update request status.'));
      }
    });
  }

  openStatusEmailModal(): void {
    this.statusEmailNote = '';
    this.statusEmailLang = this.i18n.isRtl() ? 'ar' : 'en';
    this.statusEmailError.set(null);
    this.isStatusEmailModalOpen.set(true);
  }

  closeStatusEmailModal(): void {
    if (this.isSendingStatusEmail()) {
      return;
    }
    this.isStatusEmailModalOpen.set(false);
    this.statusEmailError.set(null);
  }

  sendStatusEmail(): void {
    const current = this.request();
    if (!current || this.isSendingStatusEmail()) {
      return;
    }

    this.isSendingStatusEmail.set(true);
    this.statusEmailError.set(null);
    this.successMessage.set(null);

    this.projectRequestsService.sendStatusEmail(current.id, {
      note: this.statusEmailNote.trim() || null,
      language: this.statusEmailLang
    }).subscribe({
      next: (res) => {
        this.isSendingStatusEmail.set(false);
        if (res.emailSent) {
          this.isStatusEmailModalOpen.set(false);
          this.statusEmailNote = '';
          this.successMessage.set(res.message);
        } else {
          this.statusEmailError.set(res.errorMessage ? `${res.message} (${res.errorMessage})` : res.message);
        }
      },
      error: (err) => {
        this.isSendingStatusEmail.set(false);
        this.statusEmailError.set(
          err.error?.message ||
          (this.i18n.isRtl() ? 'تعذر إرسال إيميل تحديث الحالة.' : 'Failed to send status email.')
        );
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
    return this.i18n.projectTypeLabel(type);
  }

  statusDescription(status: string): string {
    if (this.i18n.isRtl()) {
      const ar: Record<string, string> = {
        New: 'طلب جديد بانتظار المراجعة المبدئية من المؤسسين',
        InReview: 'قيد المراجعة والدراسة الهندسية حاليًا',
        Contacted: 'تم التواصل مع العميل لمتابعة تفاصيل الطلب',
        InProgress: 'المشروع قيد التنفيذ والتطوير الفعلي',
        Completed: 'تم إكمال تسليم المشروع بنجاح',
        Archived: 'طلب مؤرشف أو مغلق'
      };
      return ar[status] || '';
    }
    const en: Record<string, string> = {
      New: 'Newly received, awaiting initial founder review',
      InReview: 'Currently undergoing engineering scoping',
      Contacted: 'Client has been contacted with inquiry follow-up',
      InProgress: 'Project is actively under development',
      Completed: 'Project delivery completed',
      Archived: 'Archived or closed requirement'
    };
    return en[status] || '';
  }
}
