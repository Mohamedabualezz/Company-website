import { Injectable, inject } from '@angular/core';
import { HttpClient, HttpErrorResponse, HttpParams } from '@angular/common/http';
import { Observable, throwError } from 'rxjs';
import { catchError } from 'rxjs/operators';
import { environment } from '../../../environments/environment';
import { PortfolioProject } from '../models/portfolio.model';
import { LocalizationService } from './localization.service';

@Injectable({
  providedIn: 'root'
})
export class PortfolioService {
  private readonly http = inject(HttpClient);
  private readonly loc = inject(LocalizationService);
  private readonly baseUrl = `${environment.apiUrl}/projects`;

  getProjects(category?: string): Observable<PortfolioProject[]> {
    let params = new HttpParams();
    if (category && category !== 'All') {
      params = params.set('category', category);
    }

    return this.http.get<PortfolioProject[]>(this.baseUrl, { params }).pipe(
      catchError(err => this.handleError(err))
    );
  }

  getProjectBySlug(slug: string): Observable<PortfolioProject> {
    return this.http.get<PortfolioProject>(`${this.baseUrl}/${encodeURIComponent(slug)}`).pipe(
      catchError(err => this.handleError(err))
    );
  }

  private handleError(error: HttpErrorResponse): Observable<never> {
    const isAr = this.loc.isRtl();
    let errorMessage = isAr ? 'معرفناش نحمّل المشاريع دلوقتي، جرب تاني.' : 'Failed to load portfolio projects.';

    if (error.status === 404) {
      errorMessage = isAr ? 'المشروع ده مش موجود أو اتوقف نشره.' : 'Project not found or is no longer published.';
    } else if (error.error?.message) {
      errorMessage = error.error.message;
    } else if (error.status === 0) {
      errorMessage = isAr ? 'مش قادرين نوصل للسيرفر دلوقتي.' : 'Unable to connect to the INVOX API server.';
    }

    return throwError(() => new Error(errorMessage));
  }
}
