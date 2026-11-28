import { Component, inject, OnInit, OnDestroy, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { Router, RouterLink } from '@angular/router';
import { Subscription } from 'rxjs';
import { AdminMetricsService } from '../../../core/services/admin-metrics.service';
import { SignalRNotificationService } from '../../../core/services/signalr-notification.service';
import { DashboardMetrics } from '../../../core/models/admin.model';

@Component({
  selector: 'app-admin-overview',
  standalone: true,
  imports: [CommonModule, RouterLink],
  templateUrl: './overview.component.html',
  styleUrl: './overview.component.scss'
})
export class OverviewComponent implements OnInit, OnDestroy {
  private readonly metricsService = inject(AdminMetricsService);
  private readonly signalRService = inject(SignalRNotificationService);
  private readonly router = inject(Router);

  readonly metrics = signal<DashboardMetrics | null>(null);
  readonly isLoading = signal<boolean>(true);
  readonly errorMessage = signal<string | null>(null);

  private sub = new Subscription();

  ngOnInit(): void {
    this.loadMetrics();

    // Auto-refresh metrics whenever real-time event is received via SignalR
    this.sub.add(
      this.signalRService.anyNotification$.subscribe(() => {
        this.loadMetrics(false); // background refresh without resetting full loading skeleton
      })
    );
  }

  ngOnDestroy(): void {
    this.sub.unsubscribe();
  }

  loadMetrics(showLoadingSpinner: boolean = true): void {
    if (showLoadingSpinner) {
      this.isLoading.set(true);
    }
    this.errorMessage.set(null);

    this.metricsService.getMetrics().subscribe({
      next: (data) => {
        this.metrics.set(data);
        this.isLoading.set(false);
      },
      error: (err) => {
        this.isLoading.set(false);
        this.errorMessage.set(
          err.status === 401
            ? 'Unauthorized session. Please re-authenticate.'
            : 'Unable to load dashboard metrics from server. Please retry.'
        );
      }
    });
  }

  openRequest(id: string): void {
    this.router.navigate(['/admin/project-requests', id]);
  }

  openMessage(id: string): void {
    this.router.navigate(['/admin/contact-messages'], { queryParams: { id } });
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
