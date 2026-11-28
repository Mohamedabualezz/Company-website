import { ComponentFixture, TestBed } from '@angular/core/testing';
import { ProjectsComponent } from './projects.component';
import { PortfolioService } from '../../../core/services/portfolio.service';
import { LocalizationService } from '../../../core/services/localization.service';
import { of, throwError } from 'rxjs';
import { provideRouter } from '@angular/router';
import { describe, it, expect, vi, beforeEach } from 'vitest';
import { PortfolioProject } from '../../../core/models/portfolio.model';

describe('ProjectsComponent (Portfolio Cards Image Layout)', () => {
  let component: ProjectsComponent;
  let fixture: ComponentFixture<ProjectsComponent>;
  let portfolioServiceMock: { getProjects: any };
  let localizationServiceMock: any;

  const mockProjects: PortfolioProject[] = [
    {
      id: 'proj-1',
      title: 'Enterprise Learning Platform',
      slug: 'enterprise-learning-platform',
      shortDescription: 'High-throughput educational platform with live proctored examinations.',
      description: 'Full description of enterprise learning platform.',
      category: 'Web',
      technologies: ['Angular 18', 'ASP.NET Core', 'SignalR', 'Docker'],
      thumbnailUrl: '/assets/images/portfolio/learning-platform.svg',
      projectUrl: 'https://demo.invox.dev/edu-core',
      isFeatured: true,
      displayOrder: 1,
      createdAtUtc: '2026-01-01T00:00:00Z'
    },
    {
      id: 'proj-2',
      title: 'OmniSupply Cloud ERP',
      slug: 'omnisupply-cloud-erp',
      shortDescription: 'Centralized enterprise resource planning solution for supply chain.',
      description: 'Full description of ERP system.',
      category: 'ERP',
      technologies: ['C# .NET Core', 'SQL Server', 'Angular Admin UI'],
      thumbnailUrl: '/assets/images/portfolio/omnisupply-erp.svg',
      projectUrl: null,
      isFeatured: false,
      displayOrder: 2,
      createdAtUtc: '2026-01-02T00:00:00Z'
    }
  ];

  beforeEach(async () => {
    portfolioServiceMock = {
      getProjects: vi.fn().mockReturnValue(of(mockProjects))
    };

    localizationServiceMock = {
      t: vi.fn((key: string) => key),
      currentLang: vi.fn(() => 'en'),
      isRtl: vi.fn(() => false)
    };

    await TestBed.configureTestingModule({
      imports: [ProjectsComponent],
      providers: [
        provideRouter([]),
        { provide: PortfolioService, useValue: portfolioServiceMock },
        { provide: LocalizationService, useValue: localizationServiceMock }
      ]
    }).compileComponents();

    fixture = TestBed.createComponent(ProjectsComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create the projects component', () => {
    expect(component).toBeTruthy();
  });

  it('should load projects on initialization and render project cards', () => {
    expect(component.projects().length).toBe(2);
    expect(component.isLoading()).toBe(false);

    const compiled = fixture.nativeElement as HTMLElement;
    const cards = compiled.querySelectorAll('.project-card');
    expect(cards.length).toBe(2);
  });

  it('should render large, dedicated image container (.card-media) for each card', () => {
    const compiled = fixture.nativeElement as HTMLElement;
    const mediaContainers = compiled.querySelectorAll('.card-media');
    expect(mediaContainers.length).toBe(2);

    const firstImg = mediaContainers[0].querySelector('img.project-thumbnail-img') as HTMLImageElement;
    expect(firstImg).toBeTruthy();
    expect(firstImg.getAttribute('src')).toBe('/assets/images/portfolio/learning-platform.svg');
  });

  it('should handle broken image errors cleanly with fallback artwork without breaking card dimensions', () => {
    component.handleImageError('proj-1');
    fixture.detectChanges();

    expect(component.brokenImages()['proj-1']).toBe(true);

    const compiled = fixture.nativeElement as HTMLElement;
    const firstMedia = compiled.querySelector('.project-card .card-media');
    const artwork = firstMedia?.querySelector('.media-artwork');
    expect(artwork).toBeTruthy();
  });

  it('should filter projects when category pill is selected', () => {
    component.setCategory('ERP');
    expect(component.selectedCategory()).toBe('ERP');
    expect(portfolioServiceMock.getProjects).toHaveBeenCalledWith('ERP');
  });

  it('should display error state and allow retry when service fails', () => {
    portfolioServiceMock.getProjects.mockReturnValue(throwError(() => new Error('Network error')));
    component.loadProjects();
    fixture.detectChanges();

    expect(component.error()).toBe('Network error');
    expect(component.isLoading()).toBe(false);

    const compiled = fixture.nativeElement as HTMLElement;
    const errorState = compiled.querySelector('.error-state');
    expect(errorState).toBeTruthy();
  });

  it('should render consistent View Project link for each card pointing to project details', () => {
    const compiled = fixture.nativeElement as HTMLElement;
    const cards = compiled.querySelectorAll('.project-card');

    const firstDetailLink = cards[0].querySelector('.link-detail') as HTMLAnchorElement;
    expect(firstDetailLink).toBeTruthy();
    expect(firstDetailLink.getAttribute('href')).toBe('/projects/enterprise-learning-platform');

    const secondDetailLink = cards[1].querySelector('.link-detail') as HTMLAnchorElement;
    expect(secondDetailLink).toBeTruthy();
    expect(secondDetailLink.getAttribute('href')).toBe('/projects/omnisupply-cloud-erp');
  });

  it('should NOT render technical stack badges or tech tags in public cards', () => {
    const compiled = fixture.nativeElement as HTMLElement;
    const textContent = compiled.textContent || '';
    expect(textContent).not.toContain('Angular 18');
    expect(textContent).not.toContain('Docker');
    expect(textContent).not.toContain('SignalR');
    expect(textContent).not.toContain('PostgreSQL');
  });

  it('should navigate to project details when image or title is clicked', () => {
    const compiled = fixture.nativeElement as HTMLElement;
    const firstCard = compiled.querySelector('.project-card')!;

    const mediaLink = firstCard.querySelector('.portfolio-media-link') as HTMLAnchorElement;
    expect(mediaLink.getAttribute('href')).toBe('/projects/enterprise-learning-platform');

    const titleLink = firstCard.querySelector('.portfolio-title a') as HTMLAnchorElement;
    expect(titleLink.getAttribute('href')).toBe('/projects/enterprise-learning-platform');
  });
});
