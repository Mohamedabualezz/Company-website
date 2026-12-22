import { CanActivateFn, Router } from '@angular/router';
import { inject } from '@angular/core';
import { ClientAuthService } from '../services/client-auth.service';

export const clientAuthGuard: CanActivateFn = () => {
  const clientAuth = inject(ClientAuthService);
  const router = inject(Router);

  if (clientAuth.isAuthenticated()) {
    return true;
  }

  return router.createUrlTree(['/portal/login']);
};

export const clientLoginGuard: CanActivateFn = () => {
  const clientAuth = inject(ClientAuthService);
  const router = inject(Router);

  if (clientAuth.isAuthenticated()) {
    return router.createUrlTree(['/portal']);
  }

  return true;
};
