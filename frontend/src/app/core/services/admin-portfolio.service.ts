import { Injectable, inject } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';
import {
  AdminPortfolioFilter,
  AdminPortfolioProject,
  CreatePortfolioProjectDto,
  PagedResult,
  UpdatePortfolioProjectDto
} from '../models/admin.model';

@Injectable({
  providedIn: 'root'
})
export class AdminPortfolioService {
  private readonly http = inject(HttpClient);
  private readonly apiUrl = `${environment.apiUrl}/admin/projects`;

  getProjects(filter: AdminPortfolioFilter = {}): Observable<PagedResult<AdminPortfolioProject>> {
    let params = new HttpParams();

    if (filter.page) {
      params = params.set('page', filter.page.toString());
    }
    if (filter.pageSize) {
      params = params.set('pageSize', filter.pageSize.toString());
    }
    if (filter.category && filter.category !== 'All') {
      params = params.set('category', filter.category);
    }
    if (filter.isPublished !== undefined && filter.isPublished !== null) {
      params = params.set('isPublished', filter.isPublished.toString());
    }
    if (filter.search && filter.search.trim()) {
      params = params.set('search', filter.search.trim());
    }

    return this.http.get<PagedResult<AdminPortfolioProject>>(this.apiUrl, { params });
  }

  getProjectById(id: string): Observable<AdminPortfolioProject> {
    return this.http.get<AdminPortfolioProject>(`${this.apiUrl}/${id}`);
  }

  createProject(dto: CreatePortfolioProjectDto): Observable<AdminPortfolioProject> {
    return this.http.post<AdminPortfolioProject>(this.apiUrl, dto);
  }

  updateProject(id: string, dto: UpdatePortfolioProjectDto): Observable<AdminPortfolioProject> {
    return this.http.put<AdminPortfolioProject>(`${this.apiUrl}/${id}`, dto);
  }

  deleteProject(id: string): Observable<void> {
    return this.http.delete<void>(`${this.apiUrl}/${id}`);
  }

  uploadImage(file: File): Observable<{ imageUrl: string; relativeUrl: string; fileName: string; fileSize: number }> {
    const formData = new FormData();
    formData.append('file', file);
    return this.http.post<{ imageUrl: string; relativeUrl: string; fileName: string; fileSize: number }>(
      `${this.apiUrl}/upload-image`,
      formData
    );
  }
}
