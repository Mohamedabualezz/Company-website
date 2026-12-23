import { TestBed } from '@angular/core/testing';
import { HttpClient, provideHttpClient, withInterceptors } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { authInterceptor } from './auth.interceptor';
import { AdminAuthService } from '../services/admin-auth.service';

describe('authInterceptor', () => {
  let http: HttpClient;
  let httpTesting: HttpTestingController;
  let authServiceMock: {
    getAccessToken: ReturnType<typeof vi.fn>;
    logout: ReturnType<typeof vi.fn>;
  };

  beforeEach(() => {
    authServiceMock = {
      getAccessToken: vi.fn(),
      logout: vi.fn()
    };

    TestBed.configureTestingModule({
      providers: [
        provideHttpClient(withInterceptors([authInterceptor])),
        provideHttpClientTesting(),
        { provide: AdminAuthService, useValue: authServiceMock }
      ]
    });

    http = TestBed.inject(HttpClient);
    httpTesting = TestBed.inject(HttpTestingController);
  });

  afterEach(() => {
    httpTesting.verify();
  });

  it('should attach Bearer token to /api/admin requests when token exists', () => {
    authServiceMock.getAccessToken.mockReturnValue('jwt-token-abc');

    http.get('/api/admin/metrics').subscribe();

    const req = httpTesting.expectOne('/api/admin/metrics');
    expect(req.request.headers.get('Authorization')).toBe('Bearer jwt-token-abc');
    req.flush({});
  });

  it('should not attach Authorization header to public endpoints', () => {
    authServiceMock.getAccessToken.mockReturnValue('jwt-token-abc');

    http.get('/api/projects').subscribe();

    const req = httpTesting.expectOne('/api/projects');
    expect(req.request.headers.has('Authorization')).toBe(false);
    req.flush([]);
  });

  it('should trigger logout when 401 Unauthorized is returned from admin API', () => {
    authServiceMock.getAccessToken.mockReturnValue('expired-token');

    http.get('/api/admin/project-requests').subscribe({
      next: () => {},
      error: () => {}
    });

    const req = httpTesting.expectOne('/api/admin/project-requests');
    req.flush({ message: 'Unauthorized' }, { status: 401, statusText: 'Unauthorized' });

    expect(authServiceMock.logout).toHaveBeenCalledWith(true);
  });

  it('should attach Bearer token to all protected founder /api/auth/* endpoints', () => {
    authServiceMock.getAccessToken.mockReturnValue('founder-jwt-123');
    const protectedEndpoints = [
      '/api/auth/me',
      '/api/auth/change-password',
      '/api/auth/change-initial-password',
      '/api/auth/change-email',
      '/api/auth/profile'
    ];

    for (const url of protectedEndpoints) {
      http.post(url, {}).subscribe();
      const req = httpTesting.expectOne(url);
      expect(req.request.headers.get('Authorization')).toBe('Bearer founder-jwt-123');
      req.flush({});
    }
  });

  it('should attach Bearer token to /api/push/* endpoints except /api/push/public-key', () => {
    authServiceMock.getAccessToken.mockReturnValue('push-jwt-456');

    http.get('/api/push/public-key').subscribe();
    const publicReq = httpTesting.expectOne('/api/push/public-key');
    expect(publicReq.request.headers.has('Authorization')).toBe(false);
    publicReq.flush({ enabled: true, publicKey: 'abc' });

    http.post('/api/push/subscribe', {}).subscribe();
    const subReq = httpTesting.expectOne('/api/push/subscribe');
    expect(subReq.request.headers.get('Authorization')).toBe('Bearer push-jwt-456');
    subReq.flush({ enabled: true, isSubscribed: true, deviceCount: 1 });
  });
});
