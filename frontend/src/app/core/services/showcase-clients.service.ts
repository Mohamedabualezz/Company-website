import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';
import { ShowcaseClient, UpsertShowcaseClientDto } from '../models/showcase-client.model';

@Injectable({
  providedIn: 'root'
})
export class ShowcaseClientsService {
  private readonly http = inject(HttpClient);
  private readonly publicUrl = `${environment.apiUrl}/clients`;
  private readonly adminUrl = `${environment.apiUrl}/admin/showcase-clients`;

  getPublishedClients(): Observable<ShowcaseClient[]> {
    return this.http.get<ShowcaseClient[]>(this.publicUrl);
  }

  getAllAdmin(): Observable<ShowcaseClient[]> {
    return this.http.get<ShowcaseClient[]>(this.adminUrl);
  }

  create(dto: UpsertShowcaseClientDto): Observable<ShowcaseClient> {
    return this.http.post<ShowcaseClient>(this.adminUrl, dto);
  }

  update(id: string, dto: UpsertShowcaseClientDto): Observable<ShowcaseClient> {
    return this.http.put<ShowcaseClient>(`${this.adminUrl}/${id}`, dto);
  }

  delete(id: string): Observable<void> {
    return this.http.delete<void>(`${this.adminUrl}/${id}`);
  }

  uploadLogo(file: File): Observable<{ logoUrl: string; relativeUrl: string; fileName: string }> {
    const formData = new FormData();
    formData.append('file', file);
    return this.http.post<{ logoUrl: string; relativeUrl: string; fileName: string }>(
      `${this.adminUrl}/upload-logo`,
      formData
    );
  }
}
