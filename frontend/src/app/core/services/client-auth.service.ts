import { Injectable, inject, signal, computed } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Router } from '@angular/router';
import { Observable, tap } from 'rxjs';
import { environment } from '../../../environments/environment';
import {
  ClientAuthConfig,
  ClientAuthResponse,
  ClientChangePasswordRequest,
  ClientLoginRequest,
  ClientProfile,
  ClientRegisterRequest,
  GoogleExchangeResponse,
  PasswordResetConfirmRequest,
  PasswordResetGenericResponse,
  PasswordResetVerifyResponse,
  UnifiedLoginResponse
} from '../models/client-portal.model';
import { AdminAuthService } from './admin-auth.service';

const CLIENT_TOKEN_KEY = 'invox_client_token';
const CLIENT_EXPIRES_KEY = 'invox_client_expires_at';
const CLIENT_PROFILE_KEY = 'invox_client_profile';

@Injectable({
  providedIn: 'root'
})
export class ClientAuthService {
  private readonly http = inject(HttpClient);
  private readonly router = inject(Router);
  private readonly adminAuth = inject(AdminAuthService);
  private readonly apiUrl = `${environment.apiUrl}/client-auth`;

  readonly currentClient = signal<ClientProfile | null>(this.getStoredProfile());
  readonly token = signal<string | null>(this.getStoredToken());
  private expiryTimer: ReturnType<typeof setTimeout> | null = null;
  readonly isAuthenticated = computed(() => !!this.token() && !this.isTokenExpired());

  constructor() {
    if (this.token() && this.isTokenExpired()) {
      this.clearSession();
    } else if (this.token()) {
      this.scheduleExpiryTimer();
    }

    // Synchronize client login/logout across browser tabs
    if (typeof window !== 'undefined') {
      window.addEventListener('storage', (event) => {
        if (event.key === CLIENT_TOKEN_KEY || event.key === CLIENT_PROFILE_KEY || event.key === CLIENT_EXPIRES_KEY || event.key === null) {
          const nextToken = this.getStoredToken();
          if (!nextToken || this.isTokenExpired()) {
            const wasLoggedIn = !!this.token();
            this.clearExpiryTimer();
            this.token.set(null);
            this.currentClient.set(null);
            if (wasLoggedIn && this.router.url.startsWith('/portal') && !this.router.url.startsWith('/portal/login') && !this.router.url.startsWith('/portal/register') && !this.router.url.startsWith('/portal/forgot-password')) {
              this.router.navigate(['/portal/login']);
            }
          } else {
            this.token.set(nextToken);
            this.currentClient.set(this.getStoredProfile());
            this.scheduleExpiryTimer();
          }
        }
      });
    }
  }

  getAuthConfig(): Observable<ClientAuthConfig> {
    return this.http.get<ClientAuthConfig>(`${this.apiUrl}/config`);
  }

  register(payload: ClientRegisterRequest): Observable<ClientAuthResponse> {
    return this.http.post<ClientAuthResponse>(`${this.apiUrl}/register`, payload).pipe(
      tap(res => this.saveSession(res))
    );
  }

  login(payload: ClientLoginRequest): Observable<ClientAuthResponse> {
    return this.http.post<ClientAuthResponse>(`${this.apiUrl}/login`, payload).pipe(
      tap(res => this.saveSession(res))
    );
  }

  unifiedLogin(payload: ClientLoginRequest): Observable<UnifiedLoginResponse> {
    return this.http.post<UnifiedLoginResponse>(`${this.apiUrl}/unified-login`, payload).pipe(
      tap(res => {
        if (res.accountType === 'Founder' && res.founderAuth) {
          // Ensure no stale client session stays active alongside the founder session
          this.clearSession();
          this.adminAuth.applySession(res.founderAuth);
        } else if (res.clientAuth) {
          // Ensure no stale founder session stays active alongside the client session
          this.adminAuth.logout(false);
          this.saveSession(res.clientAuth);
        }
      })
    );
  }

  exchangeGoogleCode(exchangeCode: string): Observable<GoogleExchangeResponse> {
    return this.http.post<GoogleExchangeResponse>(`${this.apiUrl}/google/exchange`, { exchangeCode }).pipe(
      tap(res => {
        if (res?.clientAuth) {
          this.adminAuth.logout(false);
          this.saveSession(res.clientAuth);
        }
      })
    );
  }

  requestPasswordResetOtp(email: string): Observable<PasswordResetGenericResponse> {
    return this.http.post<PasswordResetGenericResponse>(`${this.apiUrl}/password-reset/request`, { email });
  }

  resendPasswordResetOtp(email: string): Observable<PasswordResetGenericResponse> {
    return this.http.post<PasswordResetGenericResponse>(`${this.apiUrl}/password-reset/resend`, { email });
  }

  verifyPasswordResetOtp(email: string, otp: string): Observable<PasswordResetVerifyResponse> {
    return this.http.post<PasswordResetVerifyResponse>(`${this.apiUrl}/password-reset/verify`, { email, otp });
  }

  confirmPasswordReset(payload: PasswordResetConfirmRequest): Observable<{ message: string }> {
    return this.http.post<{ message: string }>(`${this.apiUrl}/password-reset/confirm`, payload);
  }

  requestEmailVerification(): Observable<PasswordResetGenericResponse> {
    return this.http.post<PasswordResetGenericResponse>(`${this.apiUrl}/verify-email/request`, {});
  }

  confirmEmailVerification(otp: string): Observable<ClientAuthResponse> {
    return this.http.post<ClientAuthResponse>(`${this.apiUrl}/verify-email/confirm`, { otp }).pipe(
      tap(res => this.saveSession(res))
    );
  }

  changePassword(payload: ClientChangePasswordRequest): Observable<{ message: string; hasPassword: boolean; accessToken?: string; expiresAtUtc?: string }> {
    return this.http.post<{ message: string; hasPassword: boolean; accessToken?: string; expiresAtUtc?: string }>(`${this.apiUrl}/change-password`, payload).pipe(
      tap(res => {
        if (res.accessToken && res.expiresAtUtc) {
          try {
            localStorage.setItem(CLIENT_TOKEN_KEY, res.accessToken);
            localStorage.setItem(CLIENT_EXPIRES_KEY, res.expiresAtUtc);
            sessionStorage.removeItem(CLIENT_TOKEN_KEY);
            sessionStorage.removeItem(CLIENT_EXPIRES_KEY);
          } catch {
            // Ignore storage errors
          }
          this.token.set(res.accessToken);
        }
        const current = this.currentClient();
        if (current) {
          this.updateStoredProfile({ ...current, hasPassword: res.hasPassword });
        }
      })
    );
  }

  updateStoredProfile(profile: ClientProfile): void {
    this.currentClient.set(profile);
    try {
      localStorage.setItem(CLIENT_PROFILE_KEY, JSON.stringify(profile));
      sessionStorage.removeItem(CLIENT_PROFILE_KEY);
    } catch {
      // Ignore storage errors
    }
  }

  getAccessToken(): string | null {
    if (this.isTokenExpired()) {
      return null;
    }
    return this.token();
  }

  logout(redirectToLogin: boolean = true): void {
    this.clearSession();
    if (redirectToLogin) {
      this.router.navigate(['/portal/login']);
    }
  }

  isTokenExpired(): boolean {
    const expiresAtStr = this.getStoredExpiresAt();
    if (!expiresAtStr) return true;
    const expiresAt = new Date(expiresAtStr).getTime();
    if (isNaN(expiresAt)) return true;
    return Date.now() >= expiresAt - 5000;
  }

  private saveSession(res: ClientAuthResponse): void {
    try {
      localStorage.setItem(CLIENT_TOKEN_KEY, res.accessToken);
      localStorage.setItem(CLIENT_EXPIRES_KEY, res.expiresAtUtc);
      localStorage.setItem(CLIENT_PROFILE_KEY, JSON.stringify(res.profile));
      sessionStorage.removeItem(CLIENT_TOKEN_KEY);
      sessionStorage.removeItem(CLIENT_EXPIRES_KEY);
      sessionStorage.removeItem(CLIENT_PROFILE_KEY);
    } catch {
      // Ignore storage errors
    }
    this.token.set(res.accessToken);
    this.currentClient.set(res.profile);
    this.scheduleExpiryTimer();
  }

  private clearSession(): void {
    this.clearExpiryTimer();
    try {
      localStorage.removeItem(CLIENT_TOKEN_KEY);
      localStorage.removeItem(CLIENT_EXPIRES_KEY);
      localStorage.removeItem(CLIENT_PROFILE_KEY);
      sessionStorage.removeItem(CLIENT_TOKEN_KEY);
      sessionStorage.removeItem(CLIENT_EXPIRES_KEY);
      sessionStorage.removeItem(CLIENT_PROFILE_KEY);
    } catch {
      // Ignore storage errors
    }
    this.token.set(null);
    this.currentClient.set(null);
  }

  private scheduleExpiryTimer(): void {
    this.clearExpiryTimer();
    if (typeof window === 'undefined') return;
    const expiresAtStr = this.getStoredExpiresAt();
    if (!expiresAtStr) return;
    const delayMs = new Date(expiresAtStr).getTime() - Date.now() - 5000;
    if (!Number.isFinite(delayMs) || delayMs <= 0) {
      this.clearSession();
      return;
    }
    this.expiryTimer = setTimeout(() => {
      this.expiryTimer = null;
      if (this.isTokenExpired()) {
        const isProtectedPortal = this.router.url.startsWith('/portal')
          && !this.router.url.startsWith('/portal/login')
          && !this.router.url.startsWith('/portal/register')
          && !this.router.url.startsWith('/portal/forgot-password');
        this.clearSession();
        if (isProtectedPortal) {
          this.router.navigate(['/portal/login']);
        }
      }
    }, Math.min(delayMs, 2_147_483_647));
  }

  private clearExpiryTimer(): void {
    if (this.expiryTimer) {
      clearTimeout(this.expiryTimer);
      this.expiryTimer = null;
    }
  }

  private getStoredToken(): string | null {
    try {
      return localStorage.getItem(CLIENT_TOKEN_KEY);
    } catch {
      return null;
    }
  }

  private getStoredExpiresAt(): string | null {
    try {
      return localStorage.getItem(CLIENT_EXPIRES_KEY);
    } catch {
      return null;
    }
  }

  private getStoredProfile(): ClientProfile | null {
    try {
      const raw = localStorage.getItem(CLIENT_PROFILE_KEY);
      return raw ? JSON.parse(raw) : null;
    } catch {
      return null;
    }
  }
}
