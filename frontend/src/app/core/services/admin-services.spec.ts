import { TestBed } from '@angular/core/testing';
import { provideHttpClient } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { environment } from '../../../environments/environment';
import { AdminMetricsService } from './admin-metrics.service';
import { AdminProjectRequestsService } from './admin-project-requests.service';
import { AdminContactMessagesService } from './admin-contact-messages.service';
import { AdminNotificationsService } from './admin-notifications.service';
import { AdminPortfolioService } from './admin-portfolio.service';

describe('Admin API Services', () => {
  let httpTesting: HttpTestingController;

  beforeEach(() => {
    TestBed.configureTestingModule({
      providers: [
        AdminMetricsService,
        AdminProjectRequestsService,
        AdminContactMessagesService,
        AdminNotificationsService,
        AdminPortfolioService,
        provideHttpClient(),
        provideHttpClientTesting()
      ]
    });
    httpTesting = TestBed.inject(HttpTestingController);
  });

  afterEach(() => {
    httpTesting.verify();
  });

  describe('AdminMetricsService', () => {
    it('should fetch dashboard metrics via GET /api/admin/metrics', () => {
      const service = TestBed.inject(AdminMetricsService);
      const mockMetrics = {
        totalProjectRequests: 12,
        newProjectRequests: 3,
        inReviewProjectRequests: 2,
        totalContactMessages: 25,
        unreadContactMessages: 5,
        publishedProjects: 8,
        unreadNotifications: 4,
        recentProjectRequests: [],
        recentContactMessages: []
      };

      service.getMetrics().subscribe(data => {
        expect(data.totalProjectRequests).toBe(12);
        expect(data.unreadNotifications).toBe(4);
      });

      const req = httpTesting.expectOne(`${environment.apiUrl}/admin/metrics`);
      expect(req.request.method).toBe('GET');
      req.flush(mockMetrics);
    });
  });

  describe('AdminProjectRequestsService', () => {
    it('should query project requests with serialized params', () => {
      const service = TestBed.inject(AdminProjectRequestsService);

      service.getProjectRequests({ page: 2, pageSize: 20, status: 'InReview', search: 'Acme' }).subscribe();

      const req = httpTesting.expectOne(r =>
        r.url === `${environment.apiUrl}/admin/project-requests` &&
        r.params.get('page') === '2' &&
        r.params.get('pageSize') === '20' &&
        r.params.get('status') === 'InReview' &&
        r.params.get('search') === 'Acme'
      );
      expect(req.request.method).toBe('GET');
      req.flush({ items: [], page: 2, pageSize: 20, totalCount: 0, totalPages: 0, hasPreviousPage: true, hasNextPage: false });
    });

    it('should update project request status via PATCH /api/admin/project-requests/{id}/status', () => {
      const service = TestBed.inject(AdminProjectRequestsService);
      const id = 'req-guid-1';

      service.updateStatus(id, 'Contacted').subscribe(res => {
        expect(res.status).toBe('Contacted');
      });

      const req = httpTesting.expectOne(`${environment.apiUrl}/admin/project-requests/${id}/status`);
      expect(req.request.method).toBe('PATCH');
      expect(req.request.body).toEqual({ status: 'Contacted' });
      req.flush({ id, status: 'Contacted' });
    });
  });

  describe('AdminContactMessagesService', () => {
    it('should update contact message status via PATCH /api/admin/contact-messages/{id}/status', () => {
      const service = TestBed.inject(AdminContactMessagesService);
      const id = 'msg-guid-1';

      service.updateStatus(id, 'Replied').subscribe(res => {
        expect(res.status).toBe('Replied');
      });

      const req = httpTesting.expectOne(`${environment.apiUrl}/admin/contact-messages/${id}/status`);
      expect(req.request.method).toBe('PATCH');
      expect(req.request.body).toEqual({ status: 'Replied' });
      req.flush({ id, status: 'Replied' });
    });
  });

  describe('AdminNotificationsService', () => {
    it('should mark notification as read via PATCH /api/admin/notifications/{id}/read', () => {
      const service = TestBed.inject(AdminNotificationsService);
      const id = 'notif-guid-1';

      service.markAsRead(id).subscribe(res => {
        expect(res.isRead).toBe(true);
      });

      const req = httpTesting.expectOne(`${environment.apiUrl}/admin/notifications/${id}/read`);
      expect(req.request.method).toBe('PATCH');
      req.flush({ id, isRead: true, readAtUtc: new Date().toISOString() });
    });

    it('should mark notification as unread via PATCH /api/admin/notifications/{id}/unread', () => {
      const service = TestBed.inject(AdminNotificationsService);
      const id = 'notif-guid-1';

      service.markAsUnread(id).subscribe(res => {
        expect(res.isRead).toBe(false);
      });

      const req = httpTesting.expectOne(`${environment.apiUrl}/admin/notifications/${id}/unread`);
      expect(req.request.method).toBe('PATCH');
      req.flush({ id, isRead: false, readAtUtc: null });
    });
  });

  describe('AdminPortfolioService', () => {
    it('should create portfolio project via POST /api/admin/projects', () => {
      const service = TestBed.inject(AdminPortfolioService);
      const newProj = {
        title: 'Fintech Platform',
        slug: 'fintech-platform',
        shortDescription: 'High performance trading',
        description: 'Detailed fintech implementation',
        category: 'Web Development',
        technologies: ['Angular', '.NET 10'],
        thumbnailUrl: 'https://example.com/thumb.jpg',
        galleryImages: [],
        projectUrl: 'https://fintech.example.com',
        isFeatured: true,
        displayOrder: 1,
        isPublished: true
      };

      service.createProject(newProj).subscribe(res => {
        expect(res.slug).toBe('fintech-platform');
      });

      const req = httpTesting.expectOne(`${environment.apiUrl}/admin/projects`);
      expect(req.request.method).toBe('POST');
      expect(req.request.body).toEqual(newProj);
      req.flush({ id: 'proj-1', ...newProj });
    });

    it('should delete portfolio project via DELETE /api/admin/projects/{id}', () => {
      const service = TestBed.inject(AdminPortfolioService);
      const id = 'proj-to-delete';

      service.deleteProject(id).subscribe();

      const req = httpTesting.expectOne(`${environment.apiUrl}/admin/projects/${id}`);
      expect(req.request.method).toBe('DELETE');
      req.flush(null, { status: 204, statusText: 'No Content' });
    });

    it('should upload portfolio project image via POST /api/admin/projects/upload-image', () => {
      const service = TestBed.inject(AdminPortfolioService);
      const blob = new Blob(['fake-image-bytes'], { type: 'image/png' });
      const testFile = new File([blob], 'test-mockup.png', { type: 'image/png' });

      service.uploadImage(testFile).subscribe(res => {
        expect(res.imageUrl).toBe('http://localhost:5159/uploads/portfolio/proj_test.png');
        expect(res.fileName).toBe('proj_test.png');
      });

      const req = httpTesting.expectOne(`${environment.apiUrl}/admin/projects/upload-image`);
      expect(req.request.method).toBe('POST');
      req.flush({
        imageUrl: 'http://localhost:5159/uploads/portfolio/proj_test.png',
        relativeUrl: '/uploads/portfolio/proj_test.png',
        fileName: 'proj_test.png',
        fileSize: 1024
      });
    });
  });
});
