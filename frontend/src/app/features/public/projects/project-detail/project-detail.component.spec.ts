import { ComponentFixture, TestBed } from '@angular/core/testing';
import { ProjectDetailComponent } from './project-detail.component';
import { PortfolioService } from '../../../../core/services/portfolio.service';
import { LocalizationService } from '../../../../core/services/localization.service';
import { ActivatedRoute, provideRouter } from '@angular/router';
import { of, throwError, BehaviorSubject } from 'rxjs';
import { describe, it, expect, vi, beforeEach } from 'vitest';
import { PortfolioProject } from '../../../../core/models/portfolio.model';

describe('ProjectDetailComponent (Case Study Presentation)', () => {
  let component: ProjectDetailComponent;
  let fixture: ComponentFixture<ProjectDetailComponent>;
  let portfolioServiceMock: { getProjectBySlug: any };
  let localizationServiceMock: any;
  let paramMapSubject: BehaviorSubject<any>;

  const mockProjectWithUrl: PortfolioProject = {
    id: 'proj-1',
    title: 'Enterprise Learning Platform',
    slug: 'enterprise-learning-platform',
    shortDescription: 'High-throughput educational platform with live proctored examinations.',
    description: 'Engineered as an Angular standalone application with real-time examination proctoring.',
    category: 'Web',
    technologies: ['Angular 18', 'ASP.NET Core', 'SQL Server', 'SignalR', 'Docker'],
    thumbnailUrl: 'http://localhost:5159/uploads/portfolio/learning.png',
    projectUrl: 'https://demo.invox.dev/edu-core',
    isFeatured: true,
    displayOrder: 1,
    createdAtUtc: '2026-01-01T00:00:00Z'
  };

  const mockProjectWithoutUrl: PortfolioProject = {
    id: 'proj-2',
    title: 'MedSync Mobile Telehealth',
    slug: 'medsync-mobile-telehealth',
    shortDescription: 'Secure patient-physician mobile application with encrypted end-to-end consultations.',
    description: 'Cross-platform mobile solution built for low-bandwidth healthcare environments.',
    category: 'Mobile',
    technologies: ['Flutter', 'WebRTC', 'ASP.NET Core', 'PostgreSQL'],
    thumbnailUrl: 'http://localhost:5159/uploads/portfolio/medsync.png',
    projectUrl: null,
    isFeatured: false,
    displayOrder: 2,
    createdAtUtc: '2026-02-01T00:00:00Z'
  };

  beforeEach(async () => {
    paramMapSubject = new BehaviorSubject({
      get: (param: string) => param === 'slug' ? 'enterprise-learning-platform' : null
    });

    portfolioServiceMock = {
      getProjectBySlug: vi.fn().mockReturnValue(of(mockProjectWithUrl))
    };

    localizationServiceMock = {
      t: vi.fn((key: string) => key),
      currentLang: vi.fn(() => 'en'),
      isRtl: vi.fn(() => false)
    };

    await TestBed.configureTestingModule({
      imports: [ProjectDetailComponent],
      providers: [
        provideRouter([]),
        { provide: PortfolioService, useValue: portfolioServiceMock },
        { provide: LocalizationService, useValue: localizationServiceMock },
        {
          provide: ActivatedRoute,
          useValue: {
            paramMap: paramMapSubject.asObservable()
          }
        }
      ]
    }).compileComponents();

    fixture = TestBed.createComponent(ProjectDetailComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create the component', () => {
    expect(component).toBeTruthy();
  });

  it('should load project details and render header and prominent image showcase', () => {
    expect(component.project()).toEqual(mockProjectWithUrl);
    expect(component.isLoading()).toBe(false);

    const compiled = fixture.nativeElement as HTMLElement;
    const titleEl = compiled.querySelector('.project-main-title');
    expect(titleEl?.textContent).toContain('Enterprise Learning Platform');

    const showcaseImg = compiled.querySelector('.showcase-img') as HTMLImageElement;
    expect(showcaseImg).toBeTruthy();
    expect(showcaseImg.getAttribute('src')).toBe('http://localhost:5159/uploads/portfolio/learning.png');
  });

  it('should render Visit Website button when projectUrl exists', () => {
    const compiled = fixture.nativeElement as HTMLElement;
    const heroVisitBtn = compiled.querySelector('.btn-visit-website-hero') as HTMLAnchorElement;
    expect(heroVisitBtn).toBeTruthy();
    expect(heroVisitBtn.getAttribute('href')).toBe('https://demo.invox.dev/edu-core');

    const sidebarVisitBtn = compiled.querySelector('.sidebar-visit-link') as HTMLAnchorElement;
    expect(sidebarVisitBtn).toBeTruthy();
    expect(sidebarVisitBtn.getAttribute('href')).toBe('https://demo.invox.dev/edu-core');
  });

  it('should HIDE Visit Website button when projectUrl is null or empty', () => {
    portfolioServiceMock.getProjectBySlug.mockReturnValue(of(mockProjectWithoutUrl));
    paramMapSubject.next({
      get: (param: string) => param === 'slug' ? 'medsync-mobile-telehealth' : null
    });
    fixture.detectChanges();

    const compiled = fixture.nativeElement as HTMLElement;
    const heroVisitBtn = compiled.querySelector('.btn-visit-website-hero');
    expect(heroVisitBtn).toBeNull();

    const sidebarVisitBtn = compiled.querySelector('.sidebar-visit-link');
    expect(sidebarVisitBtn).toBeNull();
  });

  it('should strictly NOT render any technical stack information or tech tags', () => {
    const compiled = fixture.nativeElement as HTMLElement;
    const textContent = compiled.textContent || '';
    expect(textContent).not.toContain('Angular 18');
    expect(textContent).not.toContain('ASP.NET Core');
    expect(textContent).not.toContain('SignalR');
    expect(textContent).not.toContain('Docker');
    expect(textContent).not.toContain('Clean Architecture');
  });

  it('should render clean back navigation link returning to /projects', () => {
    const compiled = fixture.nativeElement as HTMLElement;
    const backLink = compiled.querySelector('.back-link') as HTMLAnchorElement;
    expect(backLink).toBeTruthy();
    expect(backLink.getAttribute('href')).toBe('/projects');
  });

  it('should handle image loading error by displaying clean fallback showcase', () => {
    component.onImageError();
    fixture.detectChanges();

    expect(component.imageLoadError()).toBe(true);

    const compiled = fixture.nativeElement as HTMLElement;
    const fallback = compiled.querySelector('.showcase-fallback');
    expect(fallback).toBeTruthy();
  });

  it('should display error state when project is not found', () => {
    portfolioServiceMock.getProjectBySlug.mockReturnValue(throwError(() => new Error('Not found')));
    component.loadProject('non-existent');
    fixture.detectChanges();

    expect(component.error()).toBe('Not found');
    expect(component.isLoading()).toBe(false);

    const compiled = fixture.nativeElement as HTMLElement;
    const errorState = compiled.querySelector('.error-state');
    expect(errorState).toBeTruthy();
  });
});
