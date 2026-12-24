import { Injectable } from '@angular/core';
import { environment } from '../../../environments/environment';

@Injectable({
  providedIn: 'root'
})
export class GoogleIdentityService {
  /**
   * Builds the backend URL that starts the server-side Google OAuth 2.0 Authorization Code + PKCE flow.
   */
  buildStartUrl(returnUrl: string = '/portal'): string {
    const trimmed = (returnUrl || '').trim();
    const isSafePortalRoute =
      trimmed.startsWith('/portal') &&
      !trimmed.startsWith('/portal/login') &&
      !trimmed.startsWith('/portal/register') &&
      !trimmed.startsWith('/portal/forgot-password') &&
      !trimmed.startsWith('//') &&
      !trimmed.includes('\\');
    const safeReturnUrl = isSafePortalRoute ? trimmed : '/portal';
    const base = `${environment.apiUrl}/client-auth/google/start`;
    return `${base}?returnUrl=${encodeURIComponent(safeReturnUrl)}`;
  }

  /**
   * Navigates the browser to the backend Google OAuth start endpoint.
   */
  startLogin(returnUrl: string = '/portal'): void {
    if (typeof window === 'undefined') {
      return;
    }
    window.location.href = this.buildStartUrl(returnUrl);
  }
}
