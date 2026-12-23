import { TestBed } from '@angular/core/testing';
import { Router, ActivatedRouteSnapshot, RouterStateSnapshot, UrlTree } from '@angular/router';
import { provideRouter } from '@angular/router';
import { authGuard } from './auth.guard';
import { clientLoginGuard } from './client-auth.guard';
import { AdminAuthService } from '../services/admin-auth.service';
import { ClientAuthService } from '../services/client-auth.service';

describe('Admin Route Guards', () => {
  let authServiceMock: {
    isAuthenticated: ReturnType<typeof vi.fn>;
    currentUser: ReturnType<typeof vi.fn>;
  };
  let clientAuthServiceMock: {
    isAuthenticated: ReturnType<typeof vi.fn>;
  };
  let router: Router;

  beforeEach(() => {
    authServiceMock = {
      isAuthenticated: vi.fn(),
      currentUser: vi.fn().mockReturnValue({
        id: '1',
        email: 'ali@gmail.com',
        fullName: 'Ali',
        role: 'Founder',
        mustChangePassword: false
      })
    };

    clientAuthServiceMock = {
      isAuthenticated: vi.fn().mockReturnValue(false)
    };

    TestBed.configureTestingModule({
      providers: [
        provideRouter([]),
        { provide: AdminAuthService, useValue: authServiceMock },
        { provide: ClientAuthService, useValue: clientAuthServiceMock }
      ]
    });

    router = TestBed.inject(Router);
  });

  describe('authGuard', () => {
    it('should allow direct access to admin dashboard when founder is authenticated', () => {
      authServiceMock.isAuthenticated.mockReturnValue(true);

      const result = TestBed.runInInjectionContext(() =>
        authGuard({} as ActivatedRouteSnapshot, { url: '/admin' } as RouterStateSnapshot)
      );

      expect(result).toBe(true);
    });

    it('should allow direct access to admin subroutes when founder is authenticated', () => {
      authServiceMock.isAuthenticated.mockReturnValue(true);

      const result = TestBed.runInInjectionContext(() =>
        authGuard({} as ActivatedRouteSnapshot, { url: '/admin/settings' } as RouterStateSnapshot)
      );

      expect(result).toBe(true);
    });

    it('should redirect unauthenticated users to /portal/login with returnUrl', () => {
      authServiceMock.isAuthenticated.mockReturnValue(false);

      const result = TestBed.runInInjectionContext(() =>
        authGuard({} as ActivatedRouteSnapshot, { url: '/admin/project-requests' } as RouterStateSnapshot)
      );

      expect(result instanceof UrlTree).toBe(true);
      const urlTree = result as UrlTree;
      expect(router.serializeUrl(urlTree)).toContain('/portal/login');
      expect(urlTree.queryParams['returnUrl']).toBe('/admin/project-requests');
    });
  });

  describe('clientLoginGuard (unified login)', () => {
    it('should allow access to unified login page when unauthenticated', () => {
      authServiceMock.isAuthenticated.mockReturnValue(false);
      clientAuthServiceMock.isAuthenticated.mockReturnValue(false);

      const result = TestBed.runInInjectionContext(() =>
        clientLoginGuard({} as ActivatedRouteSnapshot, { url: '/portal/login' } as RouterStateSnapshot)
      );

      expect(result).toBe(true);
    });

    it('should redirect authenticated founders away from unified login page directly to /admin', () => {
      authServiceMock.isAuthenticated.mockReturnValue(true);

      const result = TestBed.runInInjectionContext(() =>
        clientLoginGuard({} as ActivatedRouteSnapshot, { url: '/portal/login' } as RouterStateSnapshot)
      );

      expect(result instanceof UrlTree).toBe(true);
      const urlTree = result as UrlTree;
      expect(router.serializeUrl(urlTree)).toBe('/admin');
    });
  });
});
