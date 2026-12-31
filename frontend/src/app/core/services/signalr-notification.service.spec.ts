import { TestBed } from '@angular/core/testing';
import { Subject } from 'rxjs';
import { SignalRNotificationService } from './signalr-notification.service';
import { AdminAuthService } from './admin-auth.service';

describe('SignalRNotificationService', () => {
  let service: SignalRNotificationService;
  let authServiceMock: {
    isAuthenticated: ReturnType<typeof vi.fn>;
    getAccessToken: ReturnType<typeof vi.fn>;
    sessionEnded$: Subject<void>;
  };

  beforeEach(() => {
    authServiceMock = {
      isAuthenticated: vi.fn(),
      getAccessToken: vi.fn(),
      sessionEnded$: new Subject<void>()
    };

    TestBed.configureTestingModule({
      providers: [
        SignalRNotificationService,
        { provide: AdminAuthService, useValue: authServiceMock }
      ]
    });

    service = TestBed.inject(SignalRNotificationService);
  });

  it('should be created in disconnected state', () => {
    expect(service).toBeTruthy();
    expect(service.connectionStatus()).toBe('disconnected');
    expect(service.activeToasts().length).toBe(0);
  });

  it('should not initiate connection if user is unauthenticated', () => {
    authServiceMock.isAuthenticated.mockReturnValue(false);

    service.startConnection();

    expect(service.connectionStatus()).toBe('disconnected');
  });

  it('should dismiss active toast when requested', () => {
    service.activeToasts.set([
      { id: 'toast-1', type: 'info', title: 'Test 1', message: 'Hello', createdAt: new Date() },
      { id: 'toast-2', type: 'project-request', title: 'Test 2', message: 'World', createdAt: new Date() }
    ]);

    service.dismissToast('toast-1');

    expect(service.activeToasts().length).toBe(1);
    expect(service.activeToasts()[0].id).toBe('toast-2');
  });
});
