import { Injectable, inject, signal, computed } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Router } from '@angular/router';
import { Observable, Subject, tap, catchError, throwError } from 'rxjs';
import { environment } from '../../../environments/environment';
import { AdminAccount, AuthResponse, ChangeEmailRequest, ChangePasswordRequest, CreateAdminAccountRequest, LoginRequest, UpdateProfileRequest, UserInfo } from '../models/admin.model';

const TOKEN_KEY = 'invox_founder_token';
const EXPIRES_KEY = 'invox_founder_expires_at';
const USER_KEY = 'invox_founder_user';

@Injectable({
  providedIn: 'root'
})
export class AdminAuthService {
  private readonly http = inject(HttpClient);
  private readonly router = inject(Router);
  private readonly apiUrl = environment.apiUrl;

  // Reactive State Signals
  readonly currentUser = signal<UserInfo | null>(this.getStoredUser());
  readonly token = signal<string | null>(this.getStoredToken());
  readonly sessionEnded$ = new Subject<void>();
  private expiryTimer: ReturnType<typeof setTimeout> | null = null;
  readonly isAuthenticated = computed(() => {
    const t = this.token();
    return !!t && !this.isTokenExpired();
  });
  readonly mustChangePassword = computed(() => false);

  constructor() {
    // If token exists but is expired on startup, purge session immediately
    if (this.token() && this.isTokenExpired()) {
      this.clearSession();
    } else if (this.token()) {
      this.scheduleExpiryTimer();
    }

    // Synchronize login/logout across browser tabs
    if (typeof window !== 'undefined') {
      window.addEventListener('storage', (event) => {
        if (event.key === TOKEN_KEY || event.key === USER_KEY || event.key === EXPIRES_KEY || event.key === null) {
          const nextToken = this.getStoredToken();
          if (!nextToken || this.isTokenExpired()) {
            const wasLoggedIn = !!this.token();
            this.clearExpiryTimer();
            this.token.set(null);
            this.currentUser.set(null);
            this.sessionEnded$.next();
            if (wasLoggedIn && this.router.url.startsWith('/admin')) {
              this.router.navigate(['/portal/login']);
            }
          } else {
            this.token.set(nextToken);
            this.currentUser.set(this.getStoredUser());
            this.scheduleExpiryTimer();
          }
        }
      });
    }
  }

  /**
   * Authenticates founder credentials against POST /api/auth/login.
   * Saves the access token and user metadata into localStorage so sessions persist across tabs.
   */
  login(credentials: LoginRequest): Observable<AuthResponse> {
    return this.http.post<AuthResponse>(`${this.apiUrl}/auth/login`, credentials).pipe(
      tap(response => {
        this.saveSession(response);
      }),
      catchError(error => {
        return throwError(() => error);
      })
    );
  }

  /**
   * Refreshes and validates current founder profile against GET /api/auth/me.
   */
  fetchCurrentUser(): Observable<UserInfo> {
    return this.http.get<UserInfo>(`${this.apiUrl}/auth/me`).pipe(
      tap(user => {
        this.currentUser.set(user);
        this.persistUser(user);
      }),
      catchError(error => {
        if (error.status === 401 || error.status === 403) {
          this.logout();
        }
        return throwError(() => error);
      })
    );
  }

  /**
   * Submits mandatory first-login password change.
   * Updates stored session with refreshed token and sets mustChangePassword to false.
   */
  changeInitialPassword(payload: ChangePasswordRequest): Observable<AuthResponse> {
    return this.http.post<AuthResponse>(`${this.apiUrl}/auth/change-initial-password`, payload).pipe(
      tap(response => {
        this.saveSession(response);
      })
    );
  }

  /**
   * Submits password change from Account Settings.
   * Updates stored session with refreshed token.
   */
  changePassword(payload: ChangePasswordRequest): Observable<AuthResponse> {
    return this.http.post<AuthResponse>(`${this.apiUrl}/auth/change-password`, payload).pipe(
      tap(response => {
        this.saveSession(response);
      })
    );
  }

  /**
   * Submits email change from Account Settings.
   * Updates stored session with refreshed token.
   */
  changeEmail(payload: ChangeEmailRequest): Observable<AuthResponse> {
    return this.http.post<AuthResponse>(`${this.apiUrl}/auth/change-email`, payload).pipe(
      tap(response => {
        this.saveSession(response);
      })
    );
  }

  /**
   * Updates founder display full name.
   */
  updateProfile(payload: UpdateProfileRequest): Observable<UserInfo> {
    return this.http.put<UserInfo>(`${this.apiUrl}/auth/profile`, payload).pipe(
      tap(user => {
        this.currentUser.set(user);
        this.persistUser(user);
      })
    );
  }

  /**
   * Lists all admin/founder accounts with full dashboard access.
   */
  listAdminAccounts(): Observable<AdminAccount[]> {
    return this.http.get<AdminAccount[]>(`${this.apiUrl}/admin/accounts`);
  }

  /**
   * Creates a new admin/founder account with full dashboard permissions.
   */
  createAdminAccount(payload: CreateAdminAccountRequest): Observable<AdminAccount> {
    return this.http.post<AdminAccount>(`${this.apiUrl}/admin/accounts`, payload);
  }

  /**
   * Toggles active status for a non-primary admin/founder account.
   */
  toggleAdminAccountActive(id: string): Observable<AdminAccount> {
    return this.http.patch<AdminAccount>(`${this.apiUrl}/admin/accounts/${id}/toggle-active`, {});
  }

  /**
   * Deletes a non-primary admin/founder account.
   */
  deleteAdminAccount(id: string): Observable<void> {
    return this.http.delete<void>(`${this.apiUrl}/admin/accounts/${id}`);
  }

  /**
   * Clears founder session storage, resets signals, and redirects to the unified login page (/portal/login).
   */
  logout(redirect: boolean = true): void {
    this.clearSession();
    if (redirect) {
      this.router.navigate(['/portal/login']);
    }
  }

  /**
   * Returns current access token string or null.
   */
  getAccessToken(): string | null {
    if (this.isTokenExpired()) {
      return null;
    }
    return this.token();
  }

  /**
   * Checks whether the current stored token has exceeded its expiration time.
   */
  isTokenExpired(): boolean {
    const expiresAtStr = this.getStoredExpiresAt();
    if (!expiresAtStr) {
      return true;
    }
    const expiresAt = new Date(expiresAtStr).getTime();
    if (isNaN(expiresAt)) {
      return true;
    }
    // Buffer by 5 seconds to prevent race conditions during transit
    return Date.now() >= expiresAt - 5000;
  }

  private saveSession(response: AuthResponse): void {
    try {
      localStorage.setItem(TOKEN_KEY, response.accessToken);
      localStorage.setItem(EXPIRES_KEY, response.expiresAtUtc);
      localStorage.setItem(USER_KEY, JSON.stringify(response.user));
    } catch {
      // Storage quota or privacy sandbox fallback
    }

    this.token.set(response.accessToken);
    this.currentUser.set(response.user);
    this.scheduleExpiryTimer();
  }

  applySession(response: AuthResponse): void {
    this.saveSession(response);
  }

  private persistUser(user: UserInfo): void {
    try {
      localStorage.setItem(USER_KEY, JSON.stringify(user));
    } catch {
      // Ignore
    }
  }

  private clearSession(): void {
    this.clearExpiryTimer();
    try {
      localStorage.removeItem(TOKEN_KEY);
      localStorage.removeItem(EXPIRES_KEY);
      localStorage.removeItem(USER_KEY);
      sessionStorage.removeItem(TOKEN_KEY);
      sessionStorage.removeItem(EXPIRES_KEY);
      sessionStorage.removeItem(USER_KEY);
    } catch {
      // Ignore
    }

    this.token.set(null);
    this.currentUser.set(null);
    this.sessionEnded$.next();
  }

  private scheduleExpiryTimer(): void {
    this.clearExpiryTimer();
    if (typeof window === 'undefined') return;
    const expiresAtStr = this.getStoredExpiresAt();
    if (!expiresAtStr) return;
    const delayMs = new Date(expiresAtStr).getTime() - Date.now() - 5000;
    if (!Number.isFinite(delayMs) || delayMs <= 0) {
      this.clearSession();
      if (this.router.url.startsWith('/admin')) {
        this.router.navigate(['/portal/login']);
      }
      return;
    }
    this.expiryTimer = setTimeout(() => {
      this.expiryTimer = null;
      if (this.isTokenExpired()) {
        const wasOnAdmin = this.router.url.startsWith('/admin');
        this.clearSession();
        if (wasOnAdmin) {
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
      return localStorage.getItem(TOKEN_KEY);
    } catch {
      return null;
    }
  }

  private getStoredExpiresAt(): string | null {
    try {
      return localStorage.getItem(EXPIRES_KEY);
    } catch {
      return null;
    }
  }

  private getStoredUser(): UserInfo | null {
    try {
      const raw = localStorage.getItem(USER_KEY);
      return raw ? JSON.parse(raw) : null;
    } catch {
      return null;
    }
  }
}
