import { TestBed } from '@angular/core/testing';
import { provideHttpClient } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { PortfolioService } from './portfolio.service';
import { environment } from '../../../environments/environment';

describe('PortfolioService', () => {
  let service: PortfolioService;
  let httpTesting: HttpTestingController;

  beforeEach(() => {
    TestBed.configureTestingModule({
      providers: [
        PortfolioService,
        provideHttpClient(),
        provideHttpClientTesting()
      ]
    });
    service = TestBed.inject(PortfolioService);
    httpTesting = TestBed.inject(HttpTestingController);
  });

  afterEach(() => {
    httpTesting.verify();
  });

  it('should fetch published projects', () => {
    const mockProjects = [
      {
        id: 'p1',
        title: 'Project 1',
        slug: 'project-1',
        shortDescription: 'Short 1',
        description: 'Full 1',
        category: 'Web',
        technologies: ['.NET', 'Angular'],
        thumbnailUrl: 'https://cdn.invox.local/1.png',
        isFeatured: true,
        displayOrder: 1,
        createdAtUtc: new Date().toISOString()
      }
    ];

    service.getProjects().subscribe(projects => {
      expect(projects.length).toBe(1);
      expect(projects[0].slug).toBe('project-1');
    });

    const req = httpTesting.expectOne(`${environment.apiUrl}/projects`);
    expect(req.request.method).toBe('GET');
    req.flush(mockProjects);
  });

  it('should fetch projects filtered by category', () => {
    service.getProjects('AI').subscribe();

    const req = httpTesting.expectOne(`${environment.apiUrl}/projects?category=AI`);
    expect(req.request.method).toBe('GET');
    req.flush([]);
  });

  it('should fetch single project by slug', () => {
    const mockProject = {
      id: 'p1',
      title: 'Project 1',
      slug: 'project-1',
      shortDescription: 'Short 1',
      description: 'Full 1',
      category: 'Web',
      technologies: ['.NET'],
      thumbnailUrl: 'https://cdn.invox.local/1.png',
      isFeatured: true,
      displayOrder: 1,
      createdAtUtc: new Date().toISOString()
    };

    service.getProjectBySlug('project-1').subscribe(project => {
      expect(project.title).toBe('Project 1');
    });

    const req = httpTesting.expectOne(`${environment.apiUrl}/projects/project-1`);
    expect(req.request.method).toBe('GET');
    req.flush(mockProject);
  });
});
