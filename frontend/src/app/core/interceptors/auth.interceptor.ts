import { HttpInterceptorFn, HttpErrorResponse } from '@angular/common/http';
import { inject } from '@angular/core';
import { catchError, throwError } from 'rxjs';
import { AdminAuthService } from '../services/admin-auth.service';
import { ClientAuthService } from '../services/client-auth.service';

export const authInterceptor: HttpInterceptorFn = (req, next) => {
  const adminAuth = inject(AdminAuthService);
  const clientAuth = inject(ClientAuthService);

  const isAdminEndpoint =
    req.url.includes('/api/admin') ||
    req.url.includes('/api/auth/me') ||
    req.url.includes('/api/auth/change-password') ||
    req.url.includes('/api/auth/change-initial-password') ||
    req.url.includes('/api/auth/change-email') ||
    req.url.includes('/api/auth/profile');
  const isClientEndpoint =
    req.url.includes('/api/client-portal') ||
    req.url.includes('/api/client-auth/change-password');

  let authReq = req;

  if (isAdminEndpoint) {
    const token = adminAuth.getAccessToken();
    if (token) {
      authReq = req.clone({
        setHeaders: { Authorization: `Bearer ${token}` }
      });
    }
  } else if (isClientEndpoint) {
    const clientToken = clientAuth.getAccessToken();
    if (clientToken) {
      authReq = req.clone({
        setHeaders: { Authorization: `Bearer ${clientToken}` }
      });
    }
  }

  return next(authReq).pipe(
    catchError((error: HttpErrorResponse) => {
      if (error.status === 401) {
        if (isAdminEndpoint) {
          adminAuth.logout(true);
        } else if (isClientEndpoint) {
          clientAuth.logout(true);
        }
      }
      return throwError(() => error);
    })
  );
};
