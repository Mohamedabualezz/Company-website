import { Component, HostListener, inject, OnInit, OnDestroy, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { NavigationEnd, Router, RouterLink, RouterLinkActive, RouterOutlet } from '@angular/router';
import { Subscription } from 'rxjs';
import { filter } from 'rxjs/operators';
import { AdminAuthService } from '../../../core/services/admin-auth.service';
import { SignalRNotificationService, ToastAlert } from '../../../core/services/signalr-notification.service';
import { AdminNotificationsService } from '../../../core/services/admin-notifications.service';
import { AdminMetricsService } from '../../../core/services/admin-metrics.service';
import { AdminI18nService } from '../../../core/services/admin-i18n.service';
import { ThemeService } from '../../../core/services/theme.service';
import { WebPushService } from '../../../core/services/web-push.service';
import { ScrollLockService } from '../../../core/services/scroll-lock.service';

@Component({
  selector: 'app-admin-layout',
  standalone: true,
  imports: [CommonModule, RouterOutlet, RouterLink, RouterLinkActive],
  templateUrl: './admin-layout.component.html',
  styleUrl: './admin-layout.component.scss'
})
export class AdminLayoutComponent implements OnInit, OnDestroy {
  readonly authService = inject(AdminAuthService);
  readonly signalRService = inject(SignalRNotificationService);
  readonly i18n = inject(AdminI18nService);
  readonly themeService = inject(ThemeService);
  private readonly webPush = inject(WebPushService);
  private readonly scrollLock = inject(ScrollLockService);
  private readonly notificationsService = inject(AdminNotificationsService);
  private readonly metricsService = inject(AdminMetricsService);
  private readonly router = inject(Router);

  readonly isSidebarCollapsed = signal<boolean>(false);
  readonly isMobileMenuOpen = signal<boolean>(false);
  readonly unreadNotificationsCount = signal<number>(0);
  readonly newProjectRequestsCount = signal<number>(0);
  readonly unreadClientMessagesCount = signal<number>(0);
  readonly unreadContactMessagesCount = signal<number>(0);
  readonly showLogoutConfirm = signal<boolean>(false);

  private isLockHeld = false;
  private sub = new Subscription();

  ngOnInit(): void {
    this.signalRService.startConnection();
    this.refreshBadges();

    this.sub.add(
      this.signalRService.anyNotification$.subscribe(() => {
        this.refreshBadges();
      })
    );

    this.sub.add(
      this.notificationsService.notificationReadStateChanged$.subscribe(() => {
        this.refreshBadges();
      })
    );

    this.sub.add(
      this.router.events
        .pipe(filter((event): event is NavigationEnd => event instanceof NavigationEnd))
        .subscribe(() => {
          this.closeMobileMenu();
          this.refreshBadges();
        })
    );
  }

  ngOnDestroy(): void {
    this.sub.unsubscribe();
    this.setScrollLock(false);
  }

  @HostListener('window:resize')
  onWindowResize(): void {
    if (typeof window !== 'undefined' && window.innerWidth > 768 && this.isMobileMenuOpen()) {
      this.closeMobileMenu();
    }
  }

  @HostListener('document:keydown.escape')
  onEscapeKey(): void {
    if (this.showLogoutConfirm()) {
      this.cancelLogout();
    } else if (this.isMobileMenuOpen()) {
      this.closeMobileMenu();
    }
  }

  toggleSidebar(): void {
    this.isSidebarCollapsed.update(v => !v);
  }

  toggleMobileMenu(): void {
    const next = !this.isMobileMenuOpen();
    this.isMobileMenuOpen.set(next);
    this.setScrollLock(next);
  }

  closeMobileMenu(): void {
    if (this.isMobileMenuOpen()) {
      this.isMobileMenuOpen.set(false);
    }
    this.setScrollLock(false);
  }

  private setScrollLock(locked: boolean): void {
    if (locked === this.isLockHeld) {
      return;
    }
    this.isLockHeld = locked;
    if (locked) {
      this.scrollLock.lock();
    } else {
      this.scrollLock.unlock();
    }
  }

  onNotificationsNavClick(): void {
    this.closeMobileMenu();
  }

  refreshUnreadCount(): void {
    this.refreshBadges();
  }

  refreshBadges(): void {
    this.metricsService.getMetrics().subscribe({
      next: (m) => {
        this.unreadNotificationsCount.set(m.unreadNotifications ?? 0);
        this.newProjectRequestsCount.set(m.newProjectRequests ?? 0);
        this.unreadClientMessagesCount.set(m.unreadClientMessages ?? 0);
        this.unreadContactMessagesCount.set(m.unreadContactMessages ?? 0);
      },
      error: () => {
        this.notificationsService.getNotifications({ page: 1, pageSize: 1, unreadOnly: true }).subscribe({
          next: (res) => this.unreadNotificationsCount.set(res.totalCount),
          error: () => {}
        });
      }
    });
  }

  confirmLogout(): void {
    this.showLogoutConfirm.set(true);
  }

  cancelLogout(): void {
    this.showLogoutConfirm.set(false);
  }

  executeLogout(): void {
    this.showLogoutConfirm.set(false);
    this.signalRService.stopConnection();
    void this.webPush.unsubscribeSilently().catch(() => {});
    this.authService.logout(false);
    this.router.navigate(['/']);
  }

  dismissToast(toastId: string): void {
    this.signalRService.dismissToast(toastId);
  }

  onToastClick(toast: ToastAlert): void {
    if (toast.type === 'project-request') {
      if (toast.relatedEntityId) {
        this.router.navigate(['/admin/project-requests', toast.relatedEntityId]);
      } else {
        this.router.navigate(['/admin/project-requests']);
      }
      this.dismissToast(toast.id);
    } else if (toast.type === 'contact-message') {
      const isClientPortal =
        toast.notificationType === 'ClientMessageReceived' ||
        /client portal message/i.test(toast.title || '');
      if (isClientPortal && toast.relatedEntityId) {
        this.router.navigate(['/admin/clients', toast.relatedEntityId]);
      } else if (toast.relatedEntityId) {
        this.router.navigate(['/admin/contact-messages'], { queryParams: { id: toast.relatedEntityId } });
      } else {
        this.router.navigate(['/admin/contact-messages']);
      }
      this.dismissToast(toast.id);
    }
  }
}
