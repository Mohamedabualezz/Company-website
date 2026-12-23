import { TestBed } from '@angular/core/testing';
import { provideHttpClient } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { provideRouter, Router } from '@angular/router';
import { AdminAuthService } from './admin-auth.service';
import { environment } from '../../../environments/environment';
import { AuthResponse, UserInfo } from '../models/admin.model';

describe('AdminAuthService', () => {
  let service: AdminAuthService;
  let httpTesting: HttpTestingController;
  let router: Router;

  beforeEach(() => {
    localStorage.clear();
    sessionStorage.clear();
    TestBed.configureTestingModule({
      providers: [
        AdminAuthService,
        provideHttpClient(),
        provideHttpClientTesting(),
        provideRouter([])
      ]
    });
    service = TestBed.inject(AdminAuthService);
    httpTesting = TestBed.inject(HttpTestingController);
    router = TestBed.inject(Router);
  });

  afterEach(() => {
    httpTesting.verify();
    localStorage.clear();
    sessionStorage.clear();
  });

  it('should be created and initial state unauthenticated', () => {
    expect(service).toBeTruthy();
    expect(service.isAuthenticated()).toBe(false);
    expect(service.currentUser()).toBeNull();
  });

  it('should authenticate founder and save session', () => {
    const futureDate = new Date(Date.now() + 3600 * 1000).toISOString();
    const mockAuthResponse: AuthResponse = {
      accessToken: 'valid-jwt-token-123',
      tokenType: 'Bearer',
      expiresAtUtc: futureDate,
      user: {
        id: '11111111-1111-1111-1111-111111111111',
        email: 'founder1@invox.local',
        fullName: 'Founder One',
        role: 'Founder'
      }
    };

    service.login({ email: 'founder1@invox.local', password: 'Password123!' }).subscribe((res) => {
      expect(res.accessToken).toBe('valid-jwt-token-123');
      expect(service.isAuthenticated()).toBe(true);
      expect(service.currentUser()?.email).toBe('founder1@invox.local');
      expect(service.getAccessToken()).toBe('valid-jwt-token-123');
    });

    const req = httpTesting.expectOne(`${environment.apiUrl}/auth/login`);
    expect(req.request.method).toBe('POST');
    req.flush(mockAuthResponse);
  });

  it('should clear session and redirect on logout', () => {
    const futureDate = new Date(Date.now() + 3600 * 1000).toISOString();
    const mockAuthResponse: AuthResponse = {
      accessToken: 'token-xyz',
      tokenType: 'Bearer',
      expiresAtUtc: futureDate,
      user: {
        id: 'id-1',
        email: 'founder1@invox.local',
        fullName: 'Founder',
        role: 'Founder'
      }
    };

    // First login
    service.login({ email: 'founder1@invox.local', password: 'pw' }).subscribe();
    httpTesting.expectOne(`${environment.apiUrl}/auth/login`).flush(mockAuthResponse);
    expect(service.isAuthenticated()).toBe(true);

    const navigateSpy = vi.spyOn(router, 'navigate');

    // Logout
    service.logout(true);

    expect(service.isAuthenticated()).toBe(false);
    expect(service.currentUser()).toBeNull();
    expect(service.getAccessToken()).toBeNull();
    expect(navigateSpy).toHaveBeenCalledWith(['/portal/login']);
  });

  it('should detect expired token and clear session', () => {
    // Set expired token manually in localStorage
    const pastDate = new Date(Date.now() - 10000).toISOString();
    localStorage.setItem('invox_founder_token', 'expired-token');
    localStorage.setItem('invox_founder_expires_at', pastDate);

    expect(service.isTokenExpired()).toBe(true);
    expect(service.getAccessToken()).toBeNull();
    expect(service.isAuthenticated()).toBe(false);
  });

  it('should fetch current user profile via GET /api/auth/me', () => {
    const mockUser: UserInfo = {
      id: 'founder-guid-999',
      email: 'founder2@invox.local',
      fullName: 'Founder Two',
      role: 'Founder'
    };

    service.fetchCurrentUser().subscribe((user) => {
      expect(user.fullName).toBe('Founder Two');
      expect(service.currentUser()?.id).toBe('founder-guid-999');
    });

    const req = httpTesting.expectOne(`${environment.apiUrl}/auth/me`);
    expect(req.request.method).toBe('GET');
    req.flush(mockUser);
  });

  it('should call change-initial-password and update session', () => {
    const futureDate = new Date(Date.now() + 3600 * 1000).toISOString();
    const mockAuthResponse: AuthResponse = {
      accessToken: 'refreshed-token-456',
      tokenType: 'Bearer',
      expiresAtUtc: futureDate,
      user: {
        id: '1',
        email: 'founder1@invox.local',
        fullName: 'Ali',
        role: 'Founder',
        mustChangePassword: false
      }
    };

    service.changeInitialPassword({
      currentPassword: '123456',
      newPassword: 'NewSecurePassword2026!',
      confirmNewPassword: 'NewSecurePassword2026!'
    }).subscribe((res) => {
      expect(res.accessToken).toBe('refreshed-token-456');
      expect(service.mustChangePassword()).toBe(false);
      expect(service.currentUser()?.fullName).toBe('Ali');
    });

    const req = httpTesting.expectOne(`${environment.apiUrl}/auth/change-initial-password`);
    expect(req.request.method).toBe('POST');
    req.flush(mockAuthResponse);
  });

  it('should call change-password from settings and renew token', () => {
    const futureDate = new Date(Date.now() + 3600 * 1000).toISOString();
    const mockAuthResponse: AuthResponse = {
      accessToken: 'settings-token-789',
      tokenType: 'Bearer',
      expiresAtUtc: futureDate,
      user: {
        id: '2',
        email: 'founder2@invox.local',
        fullName: 'Mohamed',
        role: 'Founder',
        mustChangePassword: false
      }
    };

    service.changePassword({
      currentPassword: 'OldPassword!',
      newPassword: 'NewPassword!',
      confirmNewPassword: 'NewPassword!'
    }).subscribe((res) => {
      expect(res.accessToken).toBe('settings-token-789');
      expect(service.currentUser()?.fullName).toBe('Mohamed');
    });

    const req = httpTesting.expectOne(`${environment.apiUrl}/auth/change-password`);
    expect(req.request.method).toBe('POST');
    req.flush(mockAuthResponse);
  });

  it('should call change-email and update stored email', () => {
    const futureDate = new Date(Date.now() + 3600 * 1000).toISOString();
    const mockAuthResponse: AuthResponse = {
      accessToken: 'email-token-000',
      tokenType: 'Bearer',
      expiresAtUtc: futureDate,
      user: {
        id: '3',
        email: 'ezz.updated@invox.local',
        fullName: 'Ezz',
        role: 'Founder',
        mustChangePassword: false
      }
    };

    service.changeEmail({
      newEmail: 'ezz.updated@invox.local',
      currentPassword: 'Password123!'
    }).subscribe((res) => {
      expect(service.currentUser()?.email).toBe('ezz.updated@invox.local');
    });

    const req = httpTesting.expectOne(`${environment.apiUrl}/auth/change-email`);
    expect(req.request.method).toBe('POST');
    req.flush(mockAuthResponse);
  });

  it('should call updateProfile and update currentUser name', () => {
    const mockUser: UserInfo = {
      id: '1',
      email: 'founder1@invox.local',
      fullName: 'Ali Updated',
      role: 'Founder',
      mustChangePassword: false
    };

    service.updateProfile({ fullName: 'Ali Updated' }).subscribe((user) => {
      expect(service.currentUser()?.fullName).toBe('Ali Updated');
    });

    const req = httpTesting.expectOne(`${environment.apiUrl}/auth/profile`);
    expect(req.request.method).toBe('PUT');
    req.flush(mockUser);
  });
});
