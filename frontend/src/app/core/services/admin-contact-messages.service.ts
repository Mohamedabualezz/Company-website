import { Injectable, inject } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';
import { AdminContactMessage, ContactMessageFilter, PagedResult } from '../models/admin.model';

@Injectable({
  providedIn: 'root'
})
export class AdminContactMessagesService {
  private readonly http = inject(HttpClient);
  private readonly apiUrl = `${environment.apiUrl}/admin/contact-messages`;

  getContactMessages(filter: ContactMessageFilter = {}): Observable<PagedResult<AdminContactMessage>> {
    let params = new HttpParams();

    if (filter.page) {
      params = params.set('page', filter.page.toString());
    }
    if (filter.pageSize) {
      params = params.set('pageSize', filter.pageSize.toString());
    }
    if (filter.status && filter.status !== 'All') {
      params = params.set('status', filter.status);
    }
    if (filter.search && filter.search.trim()) {
      params = params.set('search', filter.search.trim());
    }
    if (filter.sortBy) {
      params = params.set('sortBy', filter.sortBy);
    }
    if (filter.sortOrder) {
      params = params.set('sortOrder', filter.sortOrder);
    }

    return this.http.get<PagedResult<AdminContactMessage>>(this.apiUrl, { params });
  }

  getContactMessageById(id: string): Observable<AdminContactMessage> {
    return this.http.get<AdminContactMessage>(`${this.apiUrl}/${id}`);
  }

  updateStatus(id: string, status: string): Observable<AdminContactMessage> {
    return this.http.patch<AdminContactMessage>(`${this.apiUrl}/${id}/status`, { status });
  }
}
