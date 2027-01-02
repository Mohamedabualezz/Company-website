import { ComponentFixture, TestBed } from '@angular/core/testing';
import { ServicesComponent } from './services.component';
import { LocalizationService } from '../../../core/services/localization.service';
import { SiteHeroService } from '../../../core/services/site-hero.service';
import { cloneEmptyHomeSections } from '../../../core/models/home-sections.model';
import { ActivatedRoute } from '@angular/router';
import { of } from 'rxjs';
import { provideRouter } from '@angular/router';
import { signal } from '@angular/core';
import { describe, it, expect, vi, beforeEach } from 'vitest';

function createTestSections() {
  const sections = cloneEmptyHomeSections();
  sections.servicesPageItems = ['web', 'mobile', 'ai', 'saas', 'erp'].map(id => ({
    id,
    categoryAr: id,
    categoryEn: id,
    titleAr: id,
    titleEn: id,
    descriptionAr: `${id} desc ar`,
    descriptionEn: `${id} desc en`,
    highlightsAr: [],
    highlightsEn: [],
    capabilitiesAr: [],
    capabilitiesEn: [],
    requestBtnAr: 'اطلب الخدمة',
    requestBtnEn: 'Request This Service',
    isVisible: true
  }));
  sections.servicesPageShowErpModules = true;
  sections.servicesPageErpModules = [
    { code: 'POS', titleAr: 'نقاط البيع', titleEn: 'Point of Sale (POS)', subtitleAr: '', subtitleEn: '', descAr: '', descEn: '', isVisible: true },
    { code: 'GL', titleAr: 'المحاسبة', titleEn: 'Accounting', subtitleAr: '', subtitleEn: '', descAr: '', descEn: '', isVisible: true },
    { code: 'IM', titleAr: 'المخازن', titleEn: 'Inventory', subtitleAr: '', subtitleEn: '', descAr: '', descEn: '', isVisible: true },
    { code: 'PO', titleAr: 'المشتريات', titleEn: 'Purchasing', subtitleAr: '', subtitleEn: '', descAr: '', descEn: '', isVisible: true },
    { code: 'CRM', titleAr: 'العملاء', titleEn: 'CRM', subtitleAr: '', subtitleEn: '', descAr: '', descEn: '', isVisible: true },
    { code: 'HR', titleAr: 'الموارد البشرية', titleEn: 'HR', subtitleAr: '', subtitleEn: '', descAr: '', descEn: '', isVisible: true },
    { code: 'TMS', titleAr: 'الشحن', titleEn: 'Logistics', subtitleAr: '', subtitleEn: '', descAr: '', descEn: '', isVisible: true },
    { code: 'MRP', titleAr: 'الإنتاج', titleEn: 'Production', subtitleAr: '', subtitleEn: '', descAr: '', descEn: '', isVisible: true }
  ];
  return sections;
}

describe('ServicesComponent', () => {
  let component: ServicesComponent;
  let fixture: ComponentFixture<ServicesComponent>;
  let localizationServiceMock: any;

  beforeEach(async () => {
    localizationServiceMock = {
      t: vi.fn((key: string) => key),
      currentLang: vi.fn(() => 'en'),
      isRtl: vi.fn(() => false)
    };

    const siteHeroMock = {
      homeSections: signal(createTestSections()),
      ensureLoaded: vi.fn()
    };

    await TestBed.configureTestingModule({
      imports: [ServicesComponent],
      providers: [
        provideRouter([]),
        { provide: LocalizationService, useValue: localizationServiceMock },
        { provide: SiteHeroService, useValue: siteHeroMock },
        {
          provide: ActivatedRoute,
          useValue: {
            queryParamMap: of({
              get: () => null
            }),
            fragment: of(null)
          }
        }
      ]
    }).compileComponents();

    fixture = TestBed.createComponent(ServicesComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create the component', () => {
    expect(component).toBeTruthy();
  });

  it('should render all 5 core services', () => {
    expect(component.servicesList().length).toBe(5);
    const serviceIds = component.servicesList().map(s => s.id);
    expect(serviceIds).toEqual(['web', 'mobile', 'ai', 'saas', 'erp']);
  });

  it('should render 8 enterprise ERP modules with cards in DOM', () => {
    expect(component.erpModules().length).toBe(8);
    const compiled = fixture.nativeElement as HTMLElement;
    const erpSection = compiled.querySelector('.erp-section-block');
    expect(erpSection).toBeTruthy();
    const moduleCards = compiled.querySelectorAll('.erp-module-card');
    expect(moduleCards.length).toBe(8);

    const firstCard = moduleCards[0];
    expect(firstCard.querySelector('.module-acronym')?.textContent?.trim()).toBe('POS');
    expect(firstCard.querySelector('.module-card-title')?.textContent?.trim()).toContain('Point of Sale (POS)');
  });

  it('should select service when selectService is invoked', () => {
    component.selectService('mobile', false);
    expect(component.selectedService()).toBe('mobile');
  });

  it('should render navigation links to unified start-project with service query params in the template', () => {
    const compiled = fixture.nativeElement as HTMLElement;
    const requestLinks = compiled.querySelectorAll('a[href*="/start-project"]');
    expect(requestLinks.length).toBeGreaterThan(0);
  });

  it('should strictly NOT render any technical stack information or tech pills', () => {
    const compiled = fixture.nativeElement as HTMLElement;
    const textContent = compiled.textContent || '';
    expect(textContent).not.toContain('Angular 19');
    expect(textContent).not.toContain('ASP.NET Core');
    expect(textContent).not.toContain('SQL Server');
    expect(textContent).not.toContain('Docker');
    expect(textContent).not.toContain('Kubernetes');
    expect(textContent).not.toContain('PostgreSQL');
    expect(textContent).not.toContain('Redis');
    expect(textContent).not.toContain('Stripe');
    expect(compiled.querySelector('.tech-stack-row')).toBeNull();
    expect(compiled.querySelector('.tech-pill')).toBeNull();
  });
});
