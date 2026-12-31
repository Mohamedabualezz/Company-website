import { Component, inject, OnInit, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { Router } from '@angular/router';
import { AdminClientsService } from '../../../core/services/admin-clients.service';
import { AdminI18nService } from '../../../core/services/admin-i18n.service';
import { AdminClientListItem, ClientFilter, PagedResult } from '../../../core/models/admin.model';

@Component({
  selector: 'app-admin-clients',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './clients.component.html',
  styleUrl: './clients.component.scss'
})
export class ClientsComponent implements OnInit {
  private readonly clientsService = inject(AdminClientsService);
  private readonly router = inject(Router);
  readonly i18n = inject(AdminI18nService);

  readonly clientsResult = signal<PagedResult<AdminClientListItem> | null>(null);
  readonly isLoading = signal<boolean>(true);
  readonly errorMessage = signal<string | null>(null);
  readonly duplicatePhoneSet = signal<Set<string>>(new Set());

  searchQuery = '';
  selectedType = 'All';
  currentPage = 1;
  pageSize = 10;
  sortOrder: 'asc' | 'desc' = 'desc';

  readonly availableTypes: string[] = ['New Client', 'Returning Client'];

  ngOnInit(): void {
    this.loadData();
  }

  loadData(showSpinner: boolean = true): void {
    if (showSpinner) {
      this.isLoading.set(true);
    }
    this.errorMessage.set(null);

    const filter: ClientFilter = {
      page: this.currentPage,
      pageSize: this.pageSize,
      clientType: this.selectedType === 'All' ? undefined : this.selectedType,
      search: this.searchQuery.trim() || undefined,
      sortOrder: this.sortOrder
    };

    this.clientsService.getClients(filter).subscribe({
      next: (result) => {
        this.clientsResult.set(result);
        this.computeDuplicatePhones(result.items);
        this.isLoading.set(false);
      },
      error: () => {
        this.isLoading.set(false);
        this.errorMessage.set(this.i18n.isRtl() ? 'معرفناش نحمّل قايمة العملاء، جرب تاني.' : 'Failed to load clients. Please retry.');
      }
    });
  }

  normalizePhone(phone?: string | null): string {
    if (!phone) return '';
    let digits = phone.replace(/\D/g, '');
    if (digits.startsWith('00') && digits.length > 9) {
      digits = digits.slice(2);
    }
    if (digits.length === 11 && digits.startsWith('01')) {
      digits = '20' + digits.slice(1);
    }
    return digits;
  }

  isDuplicatePhone(phone?: string | null): boolean {
    const norm = this.normalizePhone(phone);
    return norm.length >= 7 && this.duplicatePhoneSet().has(norm);
  }

  private computeDuplicatePhones(items: AdminClientListItem[]): void {
    const counts = new Map<string, number>();
    for (const item of items) {
      const norm = this.normalizePhone(item.phone);
      if (norm.length >= 7) {
        counts.set(norm, (counts.get(norm) || 0) + 1);
      }
    }
    const dups = new Set<string>();
    counts.forEach((count, key) => {
      if (count > 1) dups.add(key);
    });
    this.duplicatePhoneSet.set(dups);
  }

  onSearch(): void {
    this.currentPage = 1;
    this.loadData();
  }

  onTypeFilterChange(type: string): void {
    this.selectedType = type;
    this.currentPage = 1;
    this.loadData();
  }

  toggleSortOrder(): void {
    this.sortOrder = this.sortOrder === 'desc' ? 'asc' : 'desc';
    this.loadData();
  }

  goToPage(page: number): void {
    if (page < 1 || (this.clientsResult() && page > this.clientsResult()!.totalPages)) {
      return;
    }
    this.currentPage = page;
    this.loadData();
  }

  viewClientProfile(clientId: string): void {
    this.router.navigate(['/admin/clients', clientId]);
  }
}
