import { Component, HostListener, inject, OnInit, OnDestroy, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { ActivatedRoute } from '@angular/router';
import { Subscription } from 'rxjs';
import { AdminContactMessagesService } from '../../../core/services/admin-contact-messages.service';
import { SignalRNotificationService } from '../../../core/services/signalr-notification.service';
import { AdminI18nService } from '../../../core/services/admin-i18n.service';
import { AdminContactMessage, ContactMessageFilter, PagedResult } from '../../../core/models/admin.model';

@Component({
  selector: 'app-admin-contact-messages',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './contact-messages.component.html',
  styleUrl: './contact-messages.component.scss'
})
export class ContactMessagesComponent implements OnInit, OnDestroy {
  private readonly contactService = inject(AdminContactMessagesService);
  private readonly signalRService = inject(SignalRNotificationService);
  private readonly route = inject(ActivatedRoute);
  readonly i18n = inject(AdminI18nService);

  readonly messagesResult = signal<PagedResult<AdminContactMessage> | null>(null);
  readonly isLoading = signal<boolean>(true);
  readonly errorMessage = signal<string | null>(null);
  readonly successMessage = signal<string | null>(null);

  // Selected message for detail view
  readonly selectedMessage = signal<AdminContactMessage | null>(null);
  readonly isUpdatingStatus = signal<boolean>(false);
  readonly drawerError = signal<string | null>(null);

  // Filter & Pagination state
  searchQuery = '';
  selectedStatus = 'All';
  currentPage = 1;
  pageSize = 10;
  sortOrder: 'asc' | 'desc' = 'desc';

  readonly availableStatuses: string[] = ['Unread', 'Read', 'Replied', 'Archived'];

  private sub = new Subscription();

  ngOnInit(): void {
    this.sub.add(
      this.route.queryParamMap.subscribe(params => {
        const targetId = params.get('id');
        const statusParam = params.get('status');
        if (statusParam && (statusParam === 'All' || this.availableStatuses.includes(statusParam))) {
          this.selectedStatus = statusParam;
          this.currentPage = 1;
        }
        this.loadData(true);
        if (targetId) {
          this.contactService.getContactMessageById(targetId.trim()).subscribe({
            next: (msg) => this.openDetails(msg),
            error: () => this.errorMessage.set(this.i18n.isRtl() ? 'الرسالة دي مش موجودة.' : 'Contact message not found.')
          });
        }
      })
    );

    // Live update when a new contact inquiry arrives via SignalR
    this.sub.add(
      this.signalRService.contactMessageReceived$.subscribe(() => {
        this.loadData(false);
      })
    );
  }

  @HostListener('document:keydown.escape')
  onEscapeKey(): void {
    if (this.selectedMessage()) {
      this.closeDetails();
    }
  }

  buildMailtoHref(msg: AdminContactMessage): string {
    const subject = encodeURIComponent(`Re: ${msg.subject || ''}`);
    return `mailto:${msg.email}?subject=${subject}`;
  }

  ngOnDestroy(): void {
    this.sub.unsubscribe();
  }

  loadData(showSpinner: boolean = true, openId?: string | null): void {
    if (showSpinner) {
      this.isLoading.set(true);
    }
    this.errorMessage.set(null);

    const filter: ContactMessageFilter = {
      page: this.currentPage,
      pageSize: this.pageSize,
      status: this.selectedStatus === 'All' ? undefined : this.selectedStatus,
      search: this.searchQuery.trim() || undefined,
      sortBy: 'createdAt',
      sortOrder: this.sortOrder
    };

    this.contactService.getContactMessages(filter).subscribe({
      next: (result) => {
        this.messagesResult.set(result);
        this.isLoading.set(false);

        if (openId) {
          const target = result.items.find(x => x.id === openId);
          if (target) {
            this.openDetails(target);
          }
        }

        if (this.selectedMessage()) {
          const updated = result.items.find(x => x.id === this.selectedMessage()!.id);
          if (updated) {
            this.selectedMessage.set(updated);
          }
        }
      },
      error: () => {
        this.isLoading.set(false);
        this.errorMessage.set(this.i18n.isRtl() ? 'معرفناش نحمّل رسايل التواصل، جرب تاني.' : 'Failed to load contact inquiries. Please retry.');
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
    if (page < 1 || (this.messagesResult() && page > this.messagesResult()!.totalPages)) {
      return;
    }
    this.currentPage = page;
    this.loadData();
  }

  openDetails(msg: AdminContactMessage): void {
    this.selectedMessage.set(msg);
    this.successMessage.set(null);
    this.drawerError.set(null);

    // If message is Unread, automatically update status to Read when opened
    if (msg.status === 'Unread') {
      this.updateStatus('Read', false);
    }
  }

  closeDetails(): void {
    this.selectedMessage.set(null);
    this.successMessage.set(null);
    this.drawerError.set(null);
  }

  updateStatus(newStatus: string, showNotification: boolean = true): void {
    const current = this.selectedMessage();
    if (!current || current.status === newStatus || this.isUpdatingStatus()) {
      return;
    }

    this.isUpdatingStatus.set(true);
    if (showNotification) {
      this.successMessage.set(null);
    }
    this.drawerError.set(null);

    this.contactService.updateStatus(current.id, newStatus).subscribe({
      next: (updated) => {
        this.isUpdatingStatus.set(false);
        this.selectedMessage.set(updated);
        if (showNotification) {
          this.successMessage.set(
            this.i18n.isRtl()
              ? `تم تحديث حالة الرسالة إلى "${this.i18n.statusLabel(updated.status)}".`
              : `Message status marked as "${updated.status}".`
          );
        }
        this.loadData(false);
      },
      error: (err) => {
        this.isUpdatingStatus.set(false);
        this.drawerError.set(err.error?.message || (this.i18n.isRtl() ? 'معرفناش نحدّث حالة الرسالة.' : 'Failed to update message status.'));
      }
    });
  }
}
