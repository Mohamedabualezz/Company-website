import { Component, inject, OnInit, OnDestroy, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { Router, RouterLink } from '@angular/router';
import { Subscription } from 'rxjs';
import { AdminMetricsService } from '../../../core/services/admin-metrics.service';
import { SignalRNotificationService } from '../../../core/services/signalr-notification.service';
import { AdminI18nService } from '../../../core/services/admin-i18n.service';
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
  readonly i18n = inject(AdminI18nService);

  readonly metrics = signal<DashboardMetrics | null>(null);
  readonly isLoading = signal<boolean>(true);
  readonly errorMessage = signal<string | null>(null);
  readonly skeletonCards = [1, 2, 3, 4, 5, 6];

  private sub = new Subscription();

  ngOnInit(): void {
    this.loadMetrics();

    this.sub.add(
      this.signalRService.anyNotification$.subscribe(() => {
        this.loadMetrics(false);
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
            ? this.i18n.t('errorUnauthorized')
            : this.i18n.t('errorGeneric')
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
}
