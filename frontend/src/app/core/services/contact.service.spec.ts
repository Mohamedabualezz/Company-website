import { TestBed } from '@angular/core/testing';
import { provideHttpClient } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { ContactService } from './contact.service';
import { environment } from '../../../environments/environment';

describe('ContactService', () => {
  let service: ContactService;
  let httpTesting: HttpTestingController;

  beforeEach(() => {
    TestBed.configureTestingModule({
      providers: [
        ContactService,
        provideHttpClient(),
        provideHttpClientTesting()
      ]
    });
    service = TestBed.inject(ContactService);
    httpTesting = TestBed.inject(HttpTestingController);
  });

  afterEach(() => {
    httpTesting.verify();
  });

  it('should be created', () => {
    expect(service).toBeTruthy();
  });

  it('should post message to /contact and return response', () => {
    const payload = {
      fullName: 'Bruce Wayne',
      email: 'bruce@wayne.local',
      subject: 'Security Software',
      message: 'Need high-grade enterprise software.'
    };

    const mockResponse = {
      id: 'msg-123',
      ...payload,
      phone: null,
      status: 'Unread',
      createdAtUtc: new Date().toISOString()
    };

    service.sendMessage(payload).subscribe(res => {
      expect(res.id).toBe('msg-123');
      expect(res.fullName).toBe('Bruce Wayne');
    });

    const req = httpTesting.expectOne(`${environment.apiUrl}/contact`);
    expect(req.request.method).toBe('POST');
    expect(req.request.body).toEqual(payload);
    req.flush(mockResponse, { status: 201, statusText: 'Created' });
  });

  it('should handle validation errors from backend', () => {
    const payload = {
      fullName: 'X',
      email: 'invalid',
      subject: '',
      message: 'Too short'
    };

    service.sendMessage(payload).subscribe({
      next: () => expect.unreachable('Should have failed'),
      error: (err: Error) => {
        expect(err.message).toContain('Please enter a valid email');
      }
    });

    const req = httpTesting.expectOne(`${environment.apiUrl}/contact`);
    req.flush(
      { errors: { Email: ['Please enter a valid email.'] } },
      { status: 400, statusText: 'Bad Request' }
    );
  });
});
