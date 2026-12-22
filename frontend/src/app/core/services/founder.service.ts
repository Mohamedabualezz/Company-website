import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';
import {
  FounderProfile,
  UpsertFounderProfileDto,
  UploadFounderPhotoResponse
} from '../models/founder.model';

@Injectable({
  providedIn: 'root'
})
export class FounderService {
  private readonly http = inject(HttpClient);
  private readonly publicUrl = `${environment.apiUrl}/founders`;
  private readonly adminUrl = `${environment.apiUrl}/admin/founders`;

  getPublished(): Observable<FounderProfile[]> {
    return this.http.get<FounderProfile[]>(this.publicUrl);
  }

  getAllAdmin(): Observable<FounderProfile[]> {
    return this.http.get<FounderProfile[]>(this.adminUrl);
  }

  create(dto: UpsertFounderProfileDto): Observable<FounderProfile> {
    return this.http.post<FounderProfile>(this.adminUrl, dto);
  }

  update(id: string, dto: UpsertFounderProfileDto): Observable<FounderProfile> {
    return this.http.put<FounderProfile>(`${this.adminUrl}/${id}`, dto);
  }

  delete(id: string): Observable<void> {
    return this.http.delete<void>(`${this.adminUrl}/${id}`);
  }

  uploadPhoto(file: File): Observable<UploadFounderPhotoResponse> {
    const formData = new FormData();
    formData.append('file', file);
    return this.http.post<UploadFounderPhotoResponse>(`${this.adminUrl}/upload-photo`, formData);
  }
}
