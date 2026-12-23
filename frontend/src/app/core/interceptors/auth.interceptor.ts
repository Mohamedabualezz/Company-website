import { HttpInterceptorFn, HttpErrorResponse } from '@angular/common/http';
import { inject } from '@angular/core';
import { catchError, throwError } from 'rxjs';
import { AdminAuthService } from '../services/admin-auth.service';
import { ClientAuthService } from '../services/client-auth.service';
import { LocalizationService } from '../services/localization.service';

export const authInterceptor: HttpInterceptorFn = (req, next) => {
  const adminAuth = inject(AdminAuthService);
  const clientAuth = inject(ClientAuthService);
  const loc = inject(LocalizationService);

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
  const isPushEndpoint =
    req.url.includes('/api/push/') &&
    !req.url.includes('/api/push/public-key');

  const headersToSet: Record<string, string> = {
    'Accept-Language': loc.currentLang()
  };

  if (isAdminEndpoint) {
    const token = adminAuth.getAccessToken();
    if (token) {
      headersToSet['Authorization'] = `Bearer ${token}`;
    }
  } else if (isClientEndpoint) {
    const clientToken = clientAuth.getAccessToken();
    if (clientToken) {
      headersToSet['Authorization'] = `Bearer ${clientToken}`;
    }
  } else if (isPushEndpoint) {
    const onAdminRoute = typeof window !== 'undefined' && window.location.pathname.startsWith('/admin');
    const token = onAdminRoute
      ? (adminAuth.getAccessToken() || clientAuth.getAccessToken())
      : (clientAuth.getAccessToken() || adminAuth.getAccessToken());
    if (token) {
      headersToSet['Authorization'] = `Bearer ${token}`;
    }
  }

  const authReq = req.clone({ setHeaders: headersToSet });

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
