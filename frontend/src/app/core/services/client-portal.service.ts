import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable, tap } from 'rxjs';
import { environment } from '../../../environments/environment';
import {
  ClientMessage,
  ClientProfile,
  ClientProjectSummary,
  CreateClientProjectRequest,
  SendClientMessageRequest,
  UpdateClientProfileDto
} from '../models/client-portal.model';
import { ProjectRequestResponse } from '../models/project-request.model';
import { ClientAuthService } from './client-auth.service';

@Injectable({
  providedIn: 'root'
})
export class ClientPortalService {
  private readonly http = inject(HttpClient);
  private readonly clientAuth = inject(ClientAuthService);
  private readonly apiUrl = `${environment.apiUrl}/client-portal`;

  getProfile(): Observable<ClientProfile> {
    return this.http.get<ClientProfile>(`${this.apiUrl}/profile`).pipe(
      tap(profile => this.clientAuth.updateStoredProfile(profile))
    );
  }

  updateProfile(dto: UpdateClientProfileDto): Observable<ClientProfile> {
    return this.http.put<ClientProfile>(`${this.apiUrl}/profile`, dto).pipe(
      tap(profile => this.clientAuth.updateStoredProfile(profile))
    );
  }

  uploadAvatar(file: File): Observable<{ avatarUrl: string }> {
    const formData = new FormData();
    formData.append('file', file);
    return this.http.post<{ avatarUrl: string }>(`${this.apiUrl}/profile/avatar`, formData).pipe(
      tap(res => {
        const current = this.clientAuth.currentClient();
        if (current) {
          this.clientAuth.updateStoredProfile({ ...current, avatarUrl: res.avatarUrl });
        }
      })
    );
  }

  removeAvatar(): Observable<void> {
    return this.http.delete<void>(`${this.apiUrl}/profile/avatar`).pipe(
      tap(() => {
        const current = this.clientAuth.currentClient();
        if (current) {
          this.clientAuth.updateStoredProfile({ ...current, avatarUrl: null });
        }
      })
    );
  }

  getProjects(): Observable<ClientProjectSummary[]> {
    return this.http.get<ClientProjectSummary[]>(`${this.apiUrl}/projects`);
  }

  createProjectRequest(dto: CreateClientProjectRequest): Observable<ProjectRequestResponse> {
    return this.http.post<ProjectRequestResponse>(`${this.apiUrl}/projects`, dto);
  }

  getMessages(): Observable<ClientMessage[]> {
    return this.http.get<ClientMessage[]>(`${this.apiUrl}/messages`).pipe(
      tap(() => {
        const current = this.clientAuth.currentClient();
        if (current && current.unreadMessagesCount > 0) {
          this.clientAuth.updateStoredProfile({ ...current, unreadMessagesCount: 0 });
        }
      })
    );
  }

  sendMessage(dto: SendClientMessageRequest): Observable<ClientMessage> {
    return this.http.post<ClientMessage>(`${this.apiUrl}/messages`, dto);
  }
}
