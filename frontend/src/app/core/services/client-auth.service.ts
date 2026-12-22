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
  readonly isAuthenticated = computed(() => !!this.token() && !this.isTokenExpired());

  constructor() {
    if (this.token() && this.isTokenExpired()) {
      this.clearSession();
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
          this.adminAuth.applySession(res.founderAuth);
        } else if (res.clientAuth) {
          this.saveSession(res.clientAuth);
        }
      })
    );
  }

  googleLogin(idToken: string): Observable<ClientAuthResponse> {
    return this.http.post<ClientAuthResponse>(`${this.apiUrl}/google`, { idToken }).pipe(
      tap(res => this.saveSession(res))
    );
  }

  changePassword(payload: ClientChangePasswordRequest): Observable<{ message: string; hasPassword: boolean }> {
    return this.http.post<{ message: string; hasPassword: boolean }>(`${this.apiUrl}/change-password`, payload).pipe(
      tap(res => {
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
      sessionStorage.setItem(CLIENT_PROFILE_KEY, JSON.stringify(profile));
    } catch {
      // Ignore storage errors
    }
  }

  getAccessToken(): string | null {
    if (this.isTokenExpired()) {
      this.clearSession();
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
      sessionStorage.setItem(CLIENT_TOKEN_KEY, res.accessToken);
      sessionStorage.setItem(CLIENT_EXPIRES_KEY, res.expiresAtUtc);
      sessionStorage.setItem(CLIENT_PROFILE_KEY, JSON.stringify(res.profile));
    } catch {
      // Ignore storage errors
    }
    this.token.set(res.accessToken);
    this.currentClient.set(res.profile);
  }

  private clearSession(): void {
    try {
      sessionStorage.removeItem(CLIENT_TOKEN_KEY);
      sessionStorage.removeItem(CLIENT_EXPIRES_KEY);
      sessionStorage.removeItem(CLIENT_PROFILE_KEY);
    } catch {
      // Ignore storage errors
    }
    this.token.set(null);
    this.currentClient.set(null);
  }

  private getStoredToken(): string | null {
    try {
      return sessionStorage.getItem(CLIENT_TOKEN_KEY);
    } catch {
      return null;
    }
  }

  private getStoredExpiresAt(): string | null {
    try {
      return sessionStorage.getItem(CLIENT_EXPIRES_KEY);
    } catch {
      return null;
    }
  }

  private getStoredProfile(): ClientProfile | null {
    try {
      const raw = sessionStorage.getItem(CLIENT_PROFILE_KEY);
      return raw ? JSON.parse(raw) : null;
    } catch {
      return null;
    }
  }
}
