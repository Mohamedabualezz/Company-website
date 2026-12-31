import { Injectable, inject } from '@angular/core';
import { HttpClient, HttpErrorResponse } from '@angular/common/http';
import { Observable, throwError } from 'rxjs';
import { catchError } from 'rxjs/operators';
import { environment } from '../../../environments/environment';
import { CreateProjectRequest, ProjectRequestResponse } from '../models/project-request.model';
import { LocalizationService } from './localization.service';

@Injectable({
  providedIn: 'root'
})
export class ProjectRequestService {
  private readonly http = inject(HttpClient);
  private readonly loc = inject(LocalizationService);
  private readonly baseUrl = `${environment.apiUrl}/project-requests`;

  submitRequest(request: CreateProjectRequest): Observable<ProjectRequestResponse> {
    return this.http.post<ProjectRequestResponse>(this.baseUrl, request).pipe(
      catchError(err => this.handleError(err))
    );
  }

  private handleError(error: HttpErrorResponse): Observable<never> {
    const isAr = this.loc.isRtl();
    let errorMessage = isAr
      ? 'معرفناش نبعت طلب المشروع دلوقتي، جرب تاني.'
      : 'Failed to submit project inquiry. Please try again.';

    // 1. Connection / Network / CORS / Server Unreachable (status === 0 or browser fetch failure)
    if (
      error.status === 0 ||
      (error.error instanceof Error && error.error.message?.toLowerCase().includes('fetch')) ||
      (typeof error.error?.message === 'string' && error.error.message.toLowerCase().includes('fetch')) ||
      (typeof error.message === 'string' && error.message.toLowerCase().includes('failed to fetch'))
    ) {
      errorMessage = isAr
        ? 'مش قادرين نوصل للسيرفر دلوقتي. تأكد من الإنترنت وجرب تاني.'
        : 'Unable to connect to the INVOX API server. Please check your internet connection or verify the server is running.';
      return throwError(() => new Error(errorMessage));
    }

    // 2. HTTP 400 Bad Request / Validation errors (ProblemDetails or ModelState errors)
    if (error.status === 400 || error.status === 422) {
      if (error.error) {
        if (typeof error.error === 'string') {
          try {
            const parsed = JSON.parse(error.error);
            if (parsed.errors) {
              const validationErrors: string[] = [];
              for (const key of Object.keys(parsed.errors)) {
                const val = parsed.errors[key];
                if (Array.isArray(val)) validationErrors.push(...val);
                else if (typeof val === 'string') validationErrors.push(val);
              }
              if (validationErrors.length > 0) {
                return throwError(() => new Error(validationErrors.join(' ')));
              }
            }
            if (parsed.message) return throwError(() => new Error(parsed.message));
          } catch {
            return throwError(() => new Error(error.error));
          }
        } else if (error.error.errors && typeof error.error.errors === 'object') {
          const validationErrors: string[] = [];
          for (const key of Object.keys(error.error.errors)) {
            const fieldErrors = error.error.errors[key];
            if (Array.isArray(fieldErrors)) {
              validationErrors.push(...fieldErrors);
            } else if (typeof fieldErrors === 'string') {
              validationErrors.push(fieldErrors);
            }
          }
          if (validationErrors.length > 0) {
            return throwError(() => new Error(validationErrors.join(' ')));
          }
        } else if (error.error.message) {
          return throwError(() => new Error(error.error.message));
        } else if (error.error.title) {
          return throwError(() => new Error(error.error.detail || error.error.title));
        }
      }
      return throwError(() => new Error(
        isAr ? 'البيانات المدخلة مش صحيحة، راجع الحقول المطلوبة وجرب تاني.' : 'Invalid project details provided. Please verify all required fields.'
      ));
    }

    // 3. HTTP 429 Rate Limit
    if (error.status === 429) {
      return throwError(() => new Error(
        isAr ? 'بعتّ طلبات كتير في وقت قصير، استنى شوية وجرب تاني.' : 'Too many requests. Please wait a moment and try again.'
      ));
    }

    // 4. Server errors (500, 502, 503, 504)
    if (error.status >= 500) {
      return throwError(() => new Error(
        isAr ? 'حصلت مشكلة في السيرفر وإحنا بنستلم طلبك، جرب تاني بعد شوية.' : 'The INVOX server encountered an error processing your request. Please try again shortly.'
      ));
    }

    // 5. Generic fallback
    if (error.error?.message && !error.error.message.toLowerCase().includes('fetch')) {
      errorMessage = error.error.message;
    }

    return throwError(() => new Error(errorMessage));
  }
}
