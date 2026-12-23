import { inject } from '@angular/core';
import { CanActivateFn, Router } from '@angular/router';
import { AdminAuthService } from '../services/admin-auth.service';

/**
 * Protects administrative routes by requiring a valid, non-expired Founder session.
 * Authenticated founders navigate directly to administrative features.
 * Unauthenticated users are redirected to the unified login page (/portal/login).
 */
export const authGuard: CanActivateFn = (_route, state) => {
  const authService = inject(AdminAuthService);
  const router = inject(Router);

  if (!authService.isAuthenticated()) {
    return router.createUrlTree(['/portal/login'], {
      queryParams: { returnUrl: state.url }
    });
  }

  return true;
};
