import { ComponentFixture, TestBed } from '@angular/core/testing';
import { ProjectBuilderComponent } from './project-builder.component';
import { ProjectRequestService } from '../../../core/services/project-request.service';
import { LocalizationService } from '../../../core/services/localization.service';
import { ActivatedRoute, provideRouter } from '@angular/router';
import { of, throwError, BehaviorSubject } from 'rxjs';
import { describe, it, expect, vi, beforeEach } from 'vitest';

describe('ProjectBuilderComponent (Unified Project Request Form)', () => {
  let component: ProjectBuilderComponent;
  let fixture: ComponentFixture<ProjectBuilderComponent>;
  let projectRequestServiceMock: { submitRequest: any };
  let localizationServiceMock: any;
  let queryParamsSubject: BehaviorSubject<any>;

  beforeEach(async () => {
    projectRequestServiceMock = {
      submitRequest: vi.fn()
    };

    localizationServiceMock = {
      t: vi.fn((key: string) => key),
      currentLang: vi.fn(() => 'en'),
      isRtl: vi.fn(() => false)
    };

    queryParamsSubject = new BehaviorSubject({
      get: (param: string) => null
    });

    await TestBed.configureTestingModule({
      imports: [ProjectBuilderComponent],
      providers: [
        provideRouter([]),
        { provide: ProjectRequestService, useValue: projectRequestServiceMock },
        { provide: LocalizationService, useValue: localizationServiceMock },
        {
          provide: ActivatedRoute,
          useValue: {
            queryParamMap: queryParamsSubject.asObservable()
          }
        }
      ]
    }).compileComponents();

    fixture = TestBed.createComponent(ProjectBuilderComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create the component', () => {
    expect(component).toBeTruthy();
  });

  it('should initialize form with empty contact fields and project description', () => {
    expect(component.projectForm.get('fullName')?.value).toBe('');
    expect(component.projectForm.get('companyName')?.value).toBe('');
    expect(component.projectForm.get('email')?.value).toBe('');
    expect(component.projectForm.get('phone')?.value).toBe('');
    expect(component.projectForm.get('description')?.value).toBe('');
    expect(component.projectForm.get('service')).toBeNull();
  });

  it('should map incoming service query parameter to standard service slug', async () => {
    queryParamsSubject.next({
      get: (param: string) => param === 'service' ? 'erp' : null
    });
    fixture.detectChanges();

    expect(component.selectedServiceSlug()).toBe('erp-system');
  });

  it('should mark form invalid if required fields are missing or too short', () => {
    expect(component.projectForm.valid).toBe(false);

    component.projectForm.patchValue({
      fullName: 'A', // min 2
      email: 'invalid-email',
      phone: '123', // min 7
      description: 'short' // min 15
    });

    expect(component.projectForm.valid).toBe(false);
    expect(component.projectForm.get('fullName')?.valid).toBe(false);
    expect(component.projectForm.get('email')?.valid).toBe(false);
    expect(component.projectForm.get('phone')?.valid).toBe(false);
    expect(component.projectForm.get('description')?.valid).toBe(false);
  });

  it('should submit successfully and display confirmation state with reference code', () => {
    projectRequestServiceMock.submitRequest.mockReturnValue(of({
      id: 'req-999',
      referenceNumber: 'INV-REQ-20261122-0001',
      status: 'New',
      createdAt: new Date().toISOString()
    }));

    component.projectForm.patchValue({
      fullName: 'Tarek Founder',
      companyName: 'Cloud Corp',
      email: 'tarek@cloudcorp.io',
      phone: '+201000913380',
      description: 'We require a scalable multi-tenant SaaS platform with billing and role management.'
    });

    expect(component.projectForm.valid).toBe(true);

    component.onSubmit();

    expect(projectRequestServiceMock.submitRequest).toHaveBeenCalled();
    const payload = projectRequestServiceMock.submitRequest.mock.calls[0][0];
    expect(payload.projectType).toBe('corporate-website');
    expect(payload.fullName).toBe('Tarek Founder');
    expect(payload.email).toBe('tarek@cloudcorp.io');

    expect(component.isSubmitting()).toBe(false);
    expect(component.isSubmitted()).toBe(true);
    expect(component.submittedRef()).toBe('INV-REQ-20261122-0001');
  });

  it('should handle API errors and show error banner without crashing', () => {
    projectRequestServiceMock.submitRequest.mockReturnValue(throwError(() => new Error('Server unavailable')));

    component.projectForm.patchValue({
      fullName: 'Valid Name',
      email: 'valid@example.com',
      phone: '+1234567890',
      description: 'Valid project description that satisfies the length requirement.'
    });

    component.onSubmit();

    expect(component.isSubmitting()).toBe(false);
    expect(component.isSubmitted()).toBe(false);
    expect(component.submitError()).toBe('Server unavailable');
  });

  it('should reset form cleanly and return to initial state', () => {
    component.isSubmitted.set(true);
    component.submittedRef.set('INV-REQ-1234');
    component.selectedServiceSlug.set('other');
    component.otherServiceSpec.set('UI/UX Design');
    component.projectForm.patchValue({
      fullName: 'Old Name'
    });

    component.resetForm();

    expect(component.isSubmitted()).toBe(false);
    expect(component.submittedRef()).toBe('');
    expect(component.selectedServiceSlug()).toBe('corporate-website');
    expect(component.otherServiceSpec()).toBe('');
    expect(component.projectForm.get('fullName')?.value).toBe('');
  });

  it('should not show validation errors on blur, and only show errors after clicking submit', () => {
    const compiled = fixture.nativeElement as HTMLElement;
    const fullNameInput = compiled.querySelector('#fullName') as HTMLInputElement;

    fullNameInput.focus();
    fullNameInput.dispatchEvent(new Event('blur'));
    fixture.detectChanges();

    expect(fullNameInput.classList.contains('is-invalid')).toBe(false);
    expect(compiled.querySelectorAll('.field-error-text').length).toBe(0);

    component.onSubmit();
    fixture.detectChanges();

    expect(fullNameInput.classList.contains('is-invalid')).toBe(true);
    expect(compiled.querySelectorAll('.field-error-text').length).toBeGreaterThan(0);
  });

  describe('Service Selection UI & Behavior', () => {
    it('should render exactly 6 service selection cards', () => {
      const cards = fixture.nativeElement.querySelectorAll('.service-select-card');
      expect(cards.length).toBe(6);
    });

    it('should default selection to Web Development (corporate-website)', () => {
      expect(component.selectedServiceSlug()).toBe('corporate-website');
      const selectedCard = fixture.nativeElement.querySelector('.service-select-card.selected');
      expect(selectedCard).toBeTruthy();
      expect(selectedCard.textContent).toContain('Web Development');
    });

    it('should update selected service when another card is clicked', () => {
      const cards = fixture.nativeElement.querySelectorAll('.service-select-card');
      // Second card is Mobile Applications
      cards[1].click();
      fixture.detectChanges();

      expect(component.selectedServiceSlug()).toBe('mobile-app');
      expect(cards[1].classList.contains('selected')).toBe(true);
      expect(cards[0].classList.contains('selected')).toBe(false);
    });

    it('should conditionally show custom service input ONLY when "Other Services" is selected', () => {
      expect(fixture.nativeElement.querySelector('.other-service-container')).toBeNull();

      component.selectService('other');
      fixture.detectChanges();

      const container = fixture.nativeElement.querySelector('.other-service-container');
      expect(container).toBeTruthy();
      const input = fixture.nativeElement.querySelector('.other-service-input') as HTMLInputElement;
      expect(input).toBeTruthy();

      // Switching back to web development hides the optional input
      component.selectService('corporate-website');
      fixture.detectChanges();
      expect(fixture.nativeElement.querySelector('.other-service-container')).toBeNull();
    });

    it('should allow submitting without filling optional "Other Services" description', () => {
      projectRequestServiceMock.submitRequest.mockReturnValue(of({
        id: 'req-100',
        referenceNumber: 'INV-REQ-OTHER-001',
        status: 'New',
        createdAt: new Date().toISOString()
      }));

      component.selectService('other');
      component.projectForm.patchValue({
        fullName: 'Jane Doe',
        email: 'jane@example.com',
        phone: '+1234567890',
        description: 'Need a custom branding and full digital marketing suite.'
      });

      expect(component.projectForm.valid).toBe(true);
      component.onSubmit();

      expect(projectRequestServiceMock.submitRequest).toHaveBeenCalled();
      const payload = projectRequestServiceMock.submitRequest.mock.calls[0][0];
      expect(payload.projectType).toBe('other');
      expect(payload.projectScope).toBe('Other Services');
      expect(component.isSubmitted()).toBe(true);
    });

    it('should attach custom service specification into payload when provided', () => {
      projectRequestServiceMock.submitRequest.mockReturnValue(of({
        id: 'req-101',
        referenceNumber: 'INV-REQ-OTHER-002',
        status: 'New',
        createdAt: new Date().toISOString()
      }));

      component.selectService('other');
      component.updateOtherServiceSpec('UI/UX Design & Brand Identity');
      component.projectForm.patchValue({
        fullName: 'Design Client',
        email: 'design@client.com',
        phone: '+1234567890',
        description: 'Need comprehensive wireframing, design system and high-fidelity prototypes.'
      });

      component.onSubmit();

      expect(projectRequestServiceMock.submitRequest).toHaveBeenCalled();
      const payload = projectRequestServiceMock.submitRequest.mock.calls[0][0];
      expect(payload.projectType).toBe('other');
      expect(payload.projectScope).toBe('UI/UX Design & Brand Identity');
      expect(payload.selectedFeatures).toContain('UI/UX Design & Brand Identity');
    });

    it('should correctly map various service aliases from query parameters', () => {
      const aliasMap: Record<string, string> = {
        'web': 'corporate-website',
        'mobile': 'mobile-app',
        'ai': 'custom-software',
        'saas': 'saas-platform',
        'erp': 'erp-system',
        'other': 'other'
      };

      for (const [param, expectedSlug] of Object.entries(aliasMap)) {
        queryParamsSubject.next({
          get: (key: string) => key === 'service' ? param : null
        });
        fixture.detectChanges();
        expect(component.selectedServiceSlug()).toBe(expectedSlug);
      }
    });
  });
});
