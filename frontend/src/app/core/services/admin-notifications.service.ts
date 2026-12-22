import { Injectable, inject } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { Observable, Subject, tap } from 'rxjs';
import { environment } from '../../../environments/environment';
import { AdminNotification, NotificationFilter, PagedResult } from '../models/admin.model';

@Injectable({
  providedIn: 'root'
})
export class AdminNotificationsService {
  private readonly http = inject(HttpClient);
  private readonly apiUrl = `${environment.apiUrl}/admin/notifications`;

  readonly notificationReadStateChanged$ = new Subject<void>();

  getNotifications(filter: NotificationFilter = {}): Observable<PagedResult<AdminNotification>> {
    let params = new HttpParams();

    if (filter.page) {
      params = params.set('page', filter.page.toString());
    }
    if (filter.pageSize) {
      params = params.set('pageSize', filter.pageSize.toString());
    }
    if (filter.unreadOnly !== undefined && filter.unreadOnly !== null) {
      params = params.set('unreadOnly', filter.unreadOnly.toString());
    }

    return this.http.get<PagedResult<AdminNotification>>(this.apiUrl, { params });
  }

  markAsRead(id: string): Observable<AdminNotification> {
    return this.http.patch<AdminNotification>(`${this.apiUrl}/${id}/read`, {}).pipe(
      tap(() => this.notificationReadStateChanged$.next())
    );
  }

  markAsUnread(id: string): Observable<AdminNotification> {
    return this.http.patch<AdminNotification>(`${this.apiUrl}/${id}/unread`, {}).pipe(
      tap(() => this.notificationReadStateChanged$.next())
    );
  }

  markAllAsRead(): Observable<{ markedCount: number }> {
    return this.http.patch<{ markedCount: number }>(`${this.apiUrl}/read-all`, {}).pipe(
      tap(() => this.notificationReadStateChanged$.next())
    );
  }
}
