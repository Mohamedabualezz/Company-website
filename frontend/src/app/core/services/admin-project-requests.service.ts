import { Injectable, inject } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';
import { AdminProjectRequest, PagedResult, ProjectRequestFilter } from '../models/admin.model';

@Injectable({
  providedIn: 'root'
})
export class AdminProjectRequestsService {
  private readonly http = inject(HttpClient);
  private readonly apiUrl = `${environment.apiUrl}/admin/project-requests`;

  getProjectRequests(filter: ProjectRequestFilter = {}): Observable<PagedResult<AdminProjectRequest>> {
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

    return this.http.get<PagedResult<AdminProjectRequest>>(this.apiUrl, { params });
  }

  getProjectRequestById(id: string): Observable<AdminProjectRequest> {
    return this.http.get<AdminProjectRequest>(`${this.apiUrl}/${id}`);
  }

  getProjectRequestByReferenceNumber(referenceNumber: string): Observable<AdminProjectRequest> {
    return this.http.get<AdminProjectRequest>(`${this.apiUrl}/by-ref/${encodeURIComponent(referenceNumber)}`);
  }

  updateStatus(id: string, status: string): Observable<AdminProjectRequest> {
    return this.http.patch<AdminProjectRequest>(`${this.apiUrl}/${id}/status`, { status });
  }

  sendStatusEmail(id: string, payload: { note?: string | null; language: 'ar' | 'en' }): Observable<{
    emailSent: boolean;
    recipient: string;
    subject: string;
    message: string;
    errorMessage?: string | null;
  }> {
    return this.http.post<{
      emailSent: boolean;
      recipient: string;
      subject: string;
      message: string;
      errorMessage?: string | null;
    }>(`${this.apiUrl}/${id}/send-status-email`, payload);
  }
}
