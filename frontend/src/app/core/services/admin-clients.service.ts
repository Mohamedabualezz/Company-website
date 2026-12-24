import { Injectable, inject } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';
import { AdminClientDetail, AdminClientListItem, AdminClientNote, ClientFilter, PagedResult, UpdateClientDto } from '../models/admin.model';
import { ClientMessage } from '../models/client-portal.model';

@Injectable({
  providedIn: 'root'
})
export class AdminClientsService {
  private readonly http = inject(HttpClient);
  private readonly apiUrl = `${environment.apiUrl}/admin/clients`;

  getClients(filter: ClientFilter = {}): Observable<PagedResult<AdminClientListItem>> {
    let params = new HttpParams();

    if (filter.page) {
      params = params.set('page', filter.page.toString());
    }
    if (filter.pageSize) {
      params = params.set('pageSize', filter.pageSize.toString());
    }
    if (filter.clientType && filter.clientType !== 'All') {
      params = params.set('clientType', filter.clientType);
    }
    if (filter.search && filter.search.trim()) {
      params = params.set('search', filter.search.trim());
    }
    if (filter.sortOrder) {
      params = params.set('sortOrder', filter.sortOrder);
    }

    return this.http.get<PagedResult<AdminClientListItem>>(this.apiUrl, { params });
  }

  getClientById(id: string): Observable<AdminClientDetail> {
    return this.http.get<AdminClientDetail>(`${this.apiUrl}/${id}`);
  }

  addNote(clientId: string, content: string): Observable<AdminClientNote> {
    return this.http.post<AdminClientNote>(`${this.apiUrl}/${clientId}/notes`, { content });
  }

  updateClient(id: string, dto: UpdateClientDto): Observable<AdminClientDetail> {
    return this.http.put<AdminClientDetail>(`${this.apiUrl}/${id}`, dto);
  }

  deleteClient(id: string): Observable<void> {
    return this.http.delete<void>(`${this.apiUrl}/${id}`);
  }

  mergeClients(sourceId: string, targetId: string): Observable<AdminClientDetail> {
    return this.http.post<AdminClientDetail>(`${this.apiUrl}/${sourceId}/merge/${targetId}`, {});
  }

  replyToClient(clientId: string, body: string, subject?: string | null): Observable<ClientMessage> {
    return this.http.post<ClientMessage>(`${this.apiUrl}/${clientId}/messages`, {
      subject: subject || null,
      body
    });
  }

  sendEmailToClient(
    clientId: string,
    payload: { subject: string; body: string; language: 'ar' | 'en' }
  ): Observable<{
    emailSent: boolean;
    recipient: string;
    subject: string;
    message: string;
    errorMessage?: string | null;
    clientMessage?: ClientMessage | null;
  }> {
    return this.http.post<{
      emailSent: boolean;
      recipient: string;
      subject: string;
      message: string;
      errorMessage?: string | null;
      clientMessage?: ClientMessage | null;
    }>(`${this.apiUrl}/${clientId}/send-email`, payload);
  }
}
