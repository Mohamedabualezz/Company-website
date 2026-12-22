import { Component, inject, OnInit, OnDestroy, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { Router } from '@angular/router';
import { Subscription } from 'rxjs';
import { AdminNotificationsService } from '../../../core/services/admin-notifications.service';
import { SignalRNotificationService } from '../../../core/services/signalr-notification.service';
import { AdminNotification, NotificationFilter, PagedResult } from '../../../core/models/admin.model';

@Component({
  selector: 'app-admin-notifications',
  standalone: true,
  imports: [CommonModule],
  templateUrl: './notifications.component.html',
  styleUrl: './notifications.component.scss'
})
export class NotificationsComponent implements OnInit, OnDestroy {
  private readonly notificationsService = inject(AdminNotificationsService);
  private readonly signalRService = inject(SignalRNotificationService);
  private readonly router = inject(Router);

  readonly notificationsResult = signal<PagedResult<AdminNotification> | null>(null);
  readonly isLoading = signal<boolean>(true);
  readonly errorMessage = signal<string | null>(null);
  readonly activeActionId = signal<string | null>(null);

  // Filter state
  unreadOnlyFilter = false;
  currentPage = 1;
  pageSize = 10;

  private sub = new Subscription();

  ngOnInit(): void {
    this.loadNotifications();

    // Auto-refresh when new notifications arrive via SignalR
    this.sub.add(
      this.signalRService.anyNotification$.subscribe(() => {
        this.loadNotifications(false);
      })
    );
  }

  ngOnDestroy(): void {
    this.sub.unsubscribe();
  }

  loadNotifications(showSpinner: boolean = true): void {
    if (showSpinner) {
      this.isLoading.set(true);
    }
    this.errorMessage.set(null);

    const filter: NotificationFilter = {
      page: this.currentPage,
      pageSize: this.pageSize,
      unreadOnly: this.unreadOnlyFilter ? true : undefined
    };

    this.notificationsService.getNotifications(filter).subscribe({
      next: (result) => {
        this.notificationsResult.set(result);
        this.isLoading.set(false);
        this.autoMarkAllReadIfNeeded(result);
      },
      error: () => {
        this.isLoading.set(false);
        this.errorMessage.set('Failed to load notifications. Please retry.');
      }
    });
  }

  private autoMarkAllReadIfNeeded(result: PagedResult<AdminNotification>): void {
    const hasUnread = result.items.some(item => !item.isRead);
    if (!hasUnread || this.unreadOnlyFilter) {
      return;
    }

    const nowIso = new Date().toISOString();
    this.notificationsService.markAllAsRead().subscribe({
      next: () => {
        const current = this.notificationsResult();
        if (!current) return;
        this.notificationsResult.set({
          ...current,
          items: current.items.map(item =>
            item.isRead ? item : { ...item, isRead: true, readAtUtc: item.readAtUtc || nowIso }
          )
        });
      },
      error: () => {}
    });
  }

  toggleUnreadFilter(unreadOnly: boolean): void {
    this.unreadOnlyFilter = unreadOnly;
    this.currentPage = 1;
    this.loadNotifications();
  }

  goToPage(page: number): void {
    if (page < 1 || (this.notificationsResult() && page > this.notificationsResult()!.totalPages)) {
      return;
    }
    this.currentPage = page;
    this.loadNotifications();
  }

  markAsRead(item: AdminNotification): void {
    this.activeActionId.set(item.id);
    this.notificationsService.markAsRead(item.id).subscribe({
      next: (updated) => {
        this.activeActionId.set(null);
        this.updateItemInList(updated);
      },
      error: () => {
        this.activeActionId.set(null);
      }
    });
  }

  markAsUnread(item: AdminNotification): void {
    this.activeActionId.set(item.id);
    this.notificationsService.markAsUnread(item.id).subscribe({
      next: (updated) => {
        this.activeActionId.set(null);
        this.updateItemInList(updated);
      },
      error: () => {
        this.activeActionId.set(null);
      }
    });
  }

  navigateToRelated(item: AdminNotification): void {
    // If unread, mark as read on navigation
    if (!item.isRead) {
      this.markAsRead(item);
    }

    const type = item.notificationType?.toLowerCase() || '';
    if (type.includes('projectrequest')) {
      if (item.relatedEntityId) {
        this.router.navigate(['/admin/project-requests', item.relatedEntityId]);
      } else {
        this.router.navigate(['/admin/project-requests']);
      }
    } else if (type.includes('contactmessage')) {
      if (item.relatedEntityId) {
        this.router.navigate(['/admin/contact-messages'], { queryParams: { id: item.relatedEntityId } });
      } else {
        this.router.navigate(['/admin/contact-messages']);
      }
    }
  }

  cleanDisplayText(value: string | null | undefined): string {
    if (!value) return '';
    return value.replace(/\bINV-REQ-[A-Z0-9-]+\b\s*/gi, '').replace(/\s{2,}/g, ' ').trim();
  }

  private updateItemInList(updated: AdminNotification): void {
    const current = this.notificationsResult();
    if (!current) return;

    const newItems = current.items.map(x => (x.id === updated.id ? updated : x));
    this.notificationsResult.set({
      ...current,
      items: newItems
    });
  }
}
