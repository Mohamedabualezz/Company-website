import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';
import { Partner, UpsertPartnerDto } from '../models/partner.model';

@Injectable({
  providedIn: 'root'
})
export class PartnersService {
  private readonly http = inject(HttpClient);
  private readonly publicUrl = `${environment.apiUrl}/partners`;
  private readonly adminUrl = `${environment.apiUrl}/admin/partners`;

  getPublishedPartners(): Observable<Partner[]> {
    return this.http.get<Partner[]>(this.publicUrl);
  }

  getAllAdmin(): Observable<Partner[]> {
    return this.http.get<Partner[]>(this.adminUrl);
  }

  create(dto: UpsertPartnerDto): Observable<Partner> {
    return this.http.post<Partner>(this.adminUrl, dto);
  }

  update(id: string, dto: UpsertPartnerDto): Observable<Partner> {
    return this.http.put<Partner>(`${this.adminUrl}/${id}`, dto);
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
