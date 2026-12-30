import { Component, inject, OnInit, OnDestroy, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ActivatedRoute, Router } from '@angular/router';
import { Subscription } from 'rxjs';
import { AdminNotificationsService } from '../../../core/services/admin-notifications.service';
import { SignalRNotificationService } from '../../../core/services/signalr-notification.service';
import { AdminI18nService } from '../../../core/services/admin-i18n.service';
import { WebPushService } from '../../../core/services/web-push.service';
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
  private readonly route = inject(ActivatedRoute);
  readonly i18n = inject(AdminI18nService);
  readonly webPush = inject(WebPushService);

  readonly notificationsResult = signal<PagedResult<AdminNotification> | null>(null);
  readonly isLoading = signal<boolean>(true);
  readonly isMarkingAll = signal<boolean>(false);
  readonly errorMessage = signal<string | null>(null);
  readonly activeActionId = signal<string | null>(null);
  readonly pushFeedback = signal<{ type: 'success' | 'error'; text: string } | null>(null);

  unreadOnlyFilter = false;
  currentPage = 1;
  pageSize = 10;

  private sub = new Subscription();

  ngOnInit(): void {
    this.sub.add(
      this.route.queryParamMap.subscribe(params => {
        const unread = params.get('unreadOnly');
        this.unreadOnlyFilter = unread === 'true';
        this.currentPage = 1;
        this.loadNotifications();
      })
    );
    void this.webPush.initialize();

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
      },
      error: () => {
        this.isLoading.set(false);
        this.errorMessage.set(this.i18n.t('errorGeneric'));
      }
    });
  }

  markAllRead(): void {
    if (this.isMarkingAll()) return;
    this.isMarkingAll.set(true);
    this.errorMessage.set(null);

    this.notificationsService.markAllAsRead().subscribe({
      next: () => {
        this.isMarkingAll.set(false);
        this.loadNotifications(false);
      },
      error: () => {
        this.isMarkingAll.set(false);
        this.errorMessage.set(this.i18n.t('errorGeneric'));
      }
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
    this.errorMessage.set(null);
    this.notificationsService.markAsRead(item.id).subscribe({
      next: (updated) => {
        this.activeActionId.set(null);
        if (this.unreadOnlyFilter) {
          const current = this.notificationsResult();
          if (current) {
            this.notificationsResult.set({
              ...current,
              items: current.items.filter(x => x.id !== updated.id),
              totalCount: Math.max(0, current.totalCount - 1)
            });
          }
        } else {
          this.updateItemInList(updated);
        }
      },
      error: () => {
        this.activeActionId.set(null);
        this.errorMessage.set(this.i18n.t('errorGeneric'));
      }
    });
  }

  markAsUnread(item: AdminNotification): void {
    this.activeActionId.set(item.id);
    this.errorMessage.set(null);
    this.notificationsService.markAsUnread(item.id).subscribe({
      next: (updated) => {
        this.activeActionId.set(null);
        this.updateItemInList(updated);
      },
      error: () => {
        this.activeActionId.set(null);
        this.errorMessage.set(this.i18n.t('errorGeneric'));
      }
    });
  }

  hasUnreadOnPage(): boolean {
    const res = this.notificationsResult();
    return !!res && res.items.some(i => !i.isRead);
  }

  navigateToRelated(item: AdminNotification): void {
    if (!item.isRead) {
      this.notificationsService.markAsRead(item.id).subscribe({
        next: (updated) => this.updateItemInList(updated),
        error: () => {}
      });
    }

    const type = (item.notificationType || '').toLowerCase();
    if (type.includes('projectrequest')) {
      if (item.relatedEntityId) {
        this.router.navigate(['/admin/project-requests', item.relatedEntityId]);
      } else {
        this.router.navigate(['/admin/project-requests']);
      }
    } else if (type.includes('contactmessage')) {
      const isPortal = /client portal message/i.test(item.title || '');
      if (isPortal && item.relatedEntityId) {
        this.router.navigate(['/admin/clients', item.relatedEntityId]);
      } else if (item.relatedEntityId) {
        this.router.navigate(['/admin/contact-messages'], { queryParams: { id: item.relatedEntityId } });
      } else {
        this.router.navigate(['/admin/contact-messages']);
      }
    } else {
      this.router.navigate(['/admin']);
    }
  }

  async enablePush(): Promise<void> {
    this.pushFeedback.set(null);
    const ok = await this.webPush.subscribe();
    if (ok) {
      this.pushFeedback.set({ type: 'success', text: this.i18n.t('pushEnabledSuccess') });
    } else {
      this.pushFeedback.set({ type: 'error', text: this.resolvePushError() });
    }
  }

  async disablePush(): Promise<void> {
    this.pushFeedback.set(null);
    const ok = await this.webPush.unsubscribe();
    if (ok) {
      this.pushFeedback.set({ type: 'success', text: this.i18n.t('pushDisabledSuccess') });
    } else {
      this.pushFeedback.set({ type: 'error', text: this.resolvePushError() });
    }
  }

  async testPush(): Promise<void> {
    this.pushFeedback.set(null);
    const delivered = await this.webPush.sendTest();
    if (delivered > 0) {
      this.pushFeedback.set({ type: 'success', text: this.i18n.t('pushTestSent') });
    } else {
      this.pushFeedback.set({ type: 'error', text: this.i18n.t('pushTestFailed') });
    }
  }

  private resolvePushError(): string {
    switch (this.webPush.errorKey()) {
      case 'unsupported':
        return this.i18n.t('pushUnsupported');
      case 'notConfigured':
        return this.i18n.t('pushNotConfigured');
      case 'denied':
        return this.i18n.t('pushBlocked');
      case 'testFailed':
        return this.i18n.t('pushTestFailed');
      default:
        return this.i18n.t('pushErrorGeneric');
    }
  }

  private updateItemInList(updated: AdminNotification): void {
    const current = this.notificationsResult();
    if (!current) return;

    this.notificationsResult.set({
      ...current,
      items: current.items.map(x => (x.id === updated.id ? updated : x))
    });
  }
}
