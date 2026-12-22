import { Component, inject, OnInit, OnDestroy, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { Router, RouterLink, RouterLinkActive, RouterOutlet } from '@angular/router';
import { AdminAuthService } from '../../../core/services/admin-auth.service';
import { SignalRNotificationService, ToastAlert } from '../../../core/services/signalr-notification.service';
import { AdminNotificationsService } from '../../../core/services/admin-notifications.service';
import { Subscription } from 'rxjs';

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
  private readonly notificationsService = inject(AdminNotificationsService);
  private readonly router = inject(Router);

  readonly isSidebarCollapsed = signal<boolean>(false);
  readonly isMobileMenuOpen = signal<boolean>(false);
  readonly unreadNotificationsCount = signal<number>(0);
  readonly showLogoutConfirm = signal<boolean>(false);

  private sub = new Subscription();

  ngOnInit(): void {
    // Start SignalR connection upon entering the admin dashboard
    this.signalRService.startConnection();

    // Fetch initial unread count
    this.refreshUnreadCount();

    // Listen for incoming real-time notifications to increment badge
    this.sub.add(
      this.signalRService.anyNotification$.subscribe(() => {
        this.unreadNotificationsCount.update(c => c + 1);
      })
    );

    // Listen for read state updates from NotificationsComponent
    this.sub.add(
      this.notificationsService.notificationReadStateChanged$.subscribe(() => {
        this.refreshUnreadCount();
      })
    );
  }

  ngOnDestroy(): void {
    this.sub.unsubscribe();
  }

  toggleSidebar(): void {
    this.isSidebarCollapsed.update(v => !v);
  }

  toggleMobileMenu(): void {
    this.isMobileMenuOpen.update(v => !v);
  }

  closeMobileMenu(): void {
    this.isMobileMenuOpen.set(false);
  }

  onNotificationsNavClick(): void {
    this.closeMobileMenu();
    if (this.unreadNotificationsCount() > 0) {
      this.unreadNotificationsCount.set(0);
      this.notificationsService.markAllAsRead().subscribe({
        error: () => this.refreshUnreadCount()
      });
    }
  }

  refreshUnreadCount(): void {
    this.notificationsService.getNotifications({ page: 1, pageSize: 1, unreadOnly: true }).subscribe({
      next: (res) => {
        this.unreadNotificationsCount.set(res.totalCount);
      },
      error: () => {}
    });
  }

  cleanDisplayText(value: string | null | undefined): string {
    if (!value) return '';
    return value.replace(/\bINV-REQ-[A-Z0-9-]+\b\s*/gi, '').replace(/\s{2,}/g, ' ').trim();
  }

  confirmLogout(): void {
    this.showLogoutConfirm.set(true);
  }

  cancelLogout(): void {
    this.showLogoutConfirm.set(false);
  }

  executeLogout(): void {
    this.signalRService.stopConnection();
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
      if (toast.title?.startsWith('Client Portal Message:') && toast.relatedEntityId) {
        this.router.navigate(['/admin/clients', toast.relatedEntityId]);
      } else {
        this.router.navigate(['/admin/contact-messages']);
      }
      this.dismissToast(toast.id);
    }
  }
}
