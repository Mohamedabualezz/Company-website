import { HttpInterceptorFn, HttpErrorResponse } from '@angular/common/http';
import { inject } from '@angular/core';
import { catchError, throwError } from 'rxjs';
import { AdminAuthService } from '../services/admin-auth.service';

export const authInterceptor: HttpInterceptorFn = (req, next) => {
  const authService = inject(AdminAuthService);
  const token = authService.getAccessToken();

  let authReq = req;

  // Attach Authorization header if token exists and URL targets protected API endpoints
  if (token && (req.url.includes('/api/admin') || req.url.includes('/api/auth/me'))) {
    authReq = req.clone({
      setHeaders: {
        Authorization: `Bearer ${token}`
      }
    });
  }

  return next(authReq).pipe(
    catchError((error: HttpErrorResponse) => {
      // 401 Unauthorized on protected routes triggers automatic session revocation
      if (error.status === 401 && (req.url.includes('/api/admin') || req.url.includes('/api/auth/me'))) {
        authService.logout(true);
      }
      return throwError(() => error);
    })
  );
};
