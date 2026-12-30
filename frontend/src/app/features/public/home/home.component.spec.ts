import { ComponentFixture, TestBed } from '@angular/core/testing';
import { provideRouter } from '@angular/router';
import { provideHttpClient } from '@angular/common/http';
import { provideHttpClientTesting, HttpTestingController } from '@angular/common/http/testing';
import { HomeComponent } from './home.component';
import { environment } from '../../../../environments/environment';

describe('HomeComponent (Featured Projects)', () => {
  let fixture: ComponentFixture<HomeComponent>;
  let httpMock: HttpTestingController;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [HomeComponent],
      providers: [provideRouter([]), provideHttpClient(), provideHttpClientTesting()]
    }).compileComponents();

    fixture = TestBed.createComponent(HomeComponent);
    httpMock = TestBed.inject(HttpTestingController);
  });

  afterEach(() => {
    httpMock.verify();
  });

  it('should show skeleton cards while loading, then filter projects and display extra tech count', () => {
    fixture.detectChanges();

    // Flush secondary startup requests cleanly
    httpMock.match(req => req.url.includes('/site-settings/')).forEach(r => r.flush({}));
    httpMock.match(req => req.url === `${environment.apiUrl}/clients`).forEach(r => r.flush([]));
    httpMock.match(req => req.url === `${environment.apiUrl}/partners`).forEach(r => r.flush([]));

    expect(fixture.nativeElement.querySelectorAll('.skeleton-card').length).toBe(3);

    const req = httpMock.expectOne(`${environment.apiUrl}/projects`);
    req.flush([
      {
        id: '1',
        title: 'OmniSupply ERP',
        slug: 'omnisupply-erp',
        shortDescription: 'ERP platform',
        description: 'Full ERP platform',
        category: 'ERP',
        technologies: ['Angular', '.NET', 'SQL Server', 'Redis', 'Docker'],
        thumbnailUrl: 'https://example.com/erp.png',
        isFeatured: true,
        displayOrder: 1,
        createdAtUtc: ''
      },
      {
        id: '2',
        title: 'CogniDoc AI',
        slug: 'cognidoc-ai',
        shortDescription: 'AI engine',
        description: 'AI document engine',
        category: 'AI',
        technologies: ['Python', 'FastAPI'],
        thumbnailUrl: 'https://example.com/ai.png',
        isFeatured: true,
        displayOrder: 2,
        createdAtUtc: ''
      }
    ]);
    fixture.detectChanges();

    expect(fixture.nativeElement.querySelectorAll('.skeleton-card').length).toBe(0);
    expect(fixture.nativeElement.querySelectorAll('.project-showcase-card').length).toBe(2);
    expect(fixture.nativeElement.querySelector('.project-tech-pill.more')?.textContent?.trim()).toBe('+2');

    // Category filter pills appear when 2+ categories exist
    const pills = fixture.nativeElement.querySelectorAll('.proj-filter-pill') as NodeListOf<HTMLButtonElement>;
    expect(pills.length).toBe(3); // All, ERP, AI

    pills[2].click(); // AI
    fixture.detectChanges();
    expect(fixture.nativeElement.querySelectorAll('.project-showcase-card').length).toBe(1);
    expect(fixture.nativeElement.querySelector('.project-title')?.textContent).toContain('CogniDoc AI');
  });
});
