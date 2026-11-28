import { TestBed } from '@angular/core/testing';
import { provideHttpClient } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { ProjectRequestService } from './project-request.service';
import { environment } from '../../../environments/environment';

describe('ProjectRequestService', () => {
  let service: ProjectRequestService;
  let httpTesting: HttpTestingController;

  beforeEach(() => {
    TestBed.configureTestingModule({
      providers: [
        ProjectRequestService,
        provideHttpClient(),
        provideHttpClientTesting()
      ]
    });
    service = TestBed.inject(ProjectRequestService);
    httpTesting = TestBed.inject(HttpTestingController);
  });

  afterEach(() => {
    httpTesting.verify();
  });

  it('should post project request and return real ReferenceNumber', () => {
    const payload = {
      projectType: 'saas-platform',
      projectScope: 'Multi-Tenant SaaS',
      complexity: 'Intermediate',
      projectDescription: 'Long detailed description of the SaaS software system.',
      selectedFeatures: ['Real-time WebSocket / Chat'],
      fullName: 'Sarah Connor',
      email: 'sarah@skynet.local',
      phone: '+1 555-0100'
    };

    const mockResponse = {
      id: 'req-001',
      referenceNumber: 'INV-REQ-20261118-TEST',
      ...payload,
      status: 'New',
      createdAtUtc: new Date().toISOString()
    };

    service.submitRequest(payload).subscribe(res => {
      expect(res.referenceNumber).toBe('INV-REQ-20261118-TEST');
      expect(res.status).toBe('New');
    });

    const req = httpTesting.expectOne(`${environment.apiUrl}/project-requests`);
    expect(req.request.method).toBe('POST');
    req.flush(mockResponse, { status: 201, statusText: 'Created' });
  });

  it('should transform raw fetch / status 0 network error into friendly connection message', () => {
    const payload = {
      projectType: 'saas-platform',
      projectScope: 'Multi-Tenant SaaS',
      complexity: 'Intermediate',
      projectDescription: 'Long detailed description of the SaaS software system.',
      selectedFeatures: [],
      fullName: 'Sarah Connor',
      email: 'sarah@skynet.local',
      phone: '+1 555-0100'
    };

    service.submitRequest(payload).subscribe({
      next: () => {
        expect('unexpected success').toBe('expected failure');
      },
      error: (err: Error) => {
        expect(err.message).toBe('Unable to connect to the INVOX API server. Please check your internet connection or verify the server is running.');
        expect(err.message).not.toContain('Failed to fetch');
      }
    });

    const req = httpTesting.expectOne(`${environment.apiUrl}/project-requests`);
    // Simulate browser fetch failure (status 0 and ErrorEvent with 'Failed to fetch')
    req.error(new ProgressEvent('error'), { status: 0, statusText: 'Unknown Error' });
  });

  it('should format validation errors from ASP.NET ProblemDetails', () => {
    const payload = {
      projectType: 'saas-platform',
      projectScope: 'Multi-Tenant SaaS',
      complexity: 'Intermediate',
      projectDescription: 'Short',
      selectedFeatures: [],
      fullName: 'S',
      email: 'invalid-email',
      phone: '123'
    };

    service.submitRequest(payload).subscribe({
      next: () => {
        expect('unexpected success').toBe('expected failure');
      },
      error: (err: Error) => {
        expect(err.message).toContain('Please provide a valid email address.');
      }
    });

    const req = httpTesting.expectOne(`${environment.apiUrl}/project-requests`);
    req.flush({
      errors: {
        Email: ['Please provide a valid email address.']
      }
    }, { status: 400, statusText: 'Bad Request' });
  });
});
