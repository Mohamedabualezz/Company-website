import { Component, signal, inject, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ReactiveFormsModule, FormBuilder, FormGroup, Validators } from '@angular/forms';
import { nonWhitespaceValidator, phoneValidator } from '../../../core/validators/form-validators';
import { RouterLink, ActivatedRoute } from '@angular/router';
import { ProjectRequestService } from '../../../core/services/project-request.service';
import { CreateProjectRequest } from '../../../core/models/project-request.model';
import { LocalizationService } from '../../../core/services/localization.service';
import { SiteContactService } from '../../../core/services/site-contact.service';

export interface ServiceSelectionItem {
  id: string;
  slug: string;
  titleEn: string;
  titleAr: string;
  descEn: string;
  descAr: string;
  icon: 'code' | 'mobile' | 'ai' | 'cloud' | 'erp' | 'other';
}

@Component({
  selector: 'app-project-builder',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule, RouterLink],
  templateUrl: './project-builder.component.html',
  styleUrl: './project-builder.component.scss'
})
export class ProjectBuilderComponent implements OnInit {
  private readonly fb = inject(FormBuilder);
  private readonly projectRequestService = inject(ProjectRequestService);
  private readonly route = inject(ActivatedRoute);
  readonly loc = inject(LocalizationService);
  readonly siteContact = inject(SiteContactService);

  projectForm: FormGroup;
  isSubmitting = signal<boolean>(false);
  isSubmitted = signal<boolean>(false);
  submitAttempted = signal<boolean>(false);
  submittedRef = signal<string>('');
  submitError = signal<string | null>(null);

  // 6 Services defined per specification
  readonly servicesList: ServiceSelectionItem[] = [
    {
      id: 'web',
      slug: 'corporate-website',
      titleEn: 'Web Development',
      titleAr: 'تطوير تطبيقات ومواقع الويب',
      descEn: 'Build fast, secure, and scalable web solutions.',
      descAr: 'تطوير مواقع وتطبيقات ويب سريعة، آمنة، وقابلة للتوسع.',
      icon: 'code'
    },
    {
      id: 'mobile',
      slug: 'mobile-app',
      titleEn: 'Mobile Applications',
      titleAr: 'تطبيقات الهواتف الذكية',
      descEn: 'Design and develop high-quality mobile apps (iOS & Android).',
      descAr: 'تصميم وتطوير تطبيقات عالية الجودة لنظامي iOS وأندرويد.',
      icon: 'mobile'
    },
    {
      id: 'ai',
      slug: 'custom-software',
      titleEn: 'AI Solutions & Custom Software',
      titleAr: 'حلول الذكاء الاصطناعي والأنظمة المخصصة',
      descEn: 'Leverage AI and build tailored software for your business.',
      descAr: 'توظيف الذكاء الاصطناعي وبناء برمجيات مخصصة لأعمالك.',
      icon: 'ai'
    },
    {
      id: 'saas',
      slug: 'saas-platform',
      titleEn: 'SaaS Platforms',
      titleAr: 'المنصات السحابية SaaS',
      descEn: 'End-to-end development for scalable, multi-tenant SaaS products.',
      descAr: 'تطوير شامل لمنتجات ومنصات سحابية متعددة المستأجرين.',
      icon: 'cloud'
    },
    {
      id: 'erp',
      slug: 'erp-system',
      titleEn: 'Enterprise ERP Systems',
      titleAr: 'أنظمة إدارة المؤسسات ERP',
      descEn: 'Custom ERP solutions to automate and manage your business operations.',
      descAr: 'حلول ERP مخصصة لأتمتة وإدارة كافة عمليات منشأتك.',
      icon: 'erp'
    },
    {
      id: 'other',
      slug: 'other',
      titleEn: 'Other Services',
      titleAr: 'خدمات أخرى',
      descEn: 'Need a different service? Tell us what you\'re looking for.',
      descAr: 'تحتاج إلى خدمة مختلفة؟ أخبرنا بما تبحث عنه.',
      icon: 'other'
    }
  ];

  selectedServiceSlug = signal<string>('corporate-website');
  otherServiceSpec = signal<string>('');

  // Live character counter for description
  descCharCount = signal<number>(0);

  constructor() {
    this.projectForm = this.fb.group({
      fullName: ['', [Validators.required, nonWhitespaceValidator, Validators.minLength(2), Validators.maxLength(150)]],
      companyName: ['', [Validators.maxLength(150)]],
      email: ['', [Validators.required, Validators.email, Validators.maxLength(256)]],
      phone: ['', [Validators.required, phoneValidator]],
      description: ['', [Validators.required, nonWhitespaceValidator, Validators.minLength(15), Validators.maxLength(4000)]]
    });

    // Listen to description changes for live character count
    this.projectForm.get('description')?.valueChanges.subscribe(val => {
      this.descCharCount.set((val || '').length);
    });
  }

  ngOnInit(): void {
    // Read route query params (e.g. ?service=web or ?service=corporate-website)
    this.siteContact.ensureLoaded();
    this.route.queryParamMap.subscribe(params => {
      const rawService = params.get('service');
      if (rawService) {
        const normalized = this.resolveServiceSlug(rawService);
        if (normalized) {
          this.selectedServiceSlug.set(normalized);
        }
      }
    });
  }

  selectService(slug: string): void {
    this.selectedServiceSlug.set(slug);
  }

  updateOtherServiceSpec(value: string): void {
    this.otherServiceSpec.set(value);
  }

  getServiceTitle(slug: string): string {
    const item = this.servicesList.find(s => s.slug === slug);
    if (!item) return slug;
    return this.loc.isRtl() ? item.titleAr : item.titleEn;
  }

  getSelectedServiceTitle(): string {
    const title = this.getServiceTitle(this.selectedServiceSlug());
    if (this.selectedServiceSlug() === 'other' && this.otherServiceSpec().trim()) {
      return `${title} (${this.otherServiceSpec().trim()})`;
    }
    return title;
  }

  /**
   * Maps incoming query parameter to standard service slug
   */
  resolveServiceSlug(param: string): string | null {
    const lower = param.toLowerCase().trim();
    const serviceMap: Record<string, string> = {
      'web': 'corporate-website',
      'corporate-website': 'corporate-website',
      'corporate': 'corporate-website',
      'web-development': 'corporate-website',
      'web_development': 'corporate-website',
      'mobile': 'mobile-app',
      'mobile-app': 'mobile-app',
      'mobile-applications': 'mobile-app',
      'mobile_applications': 'mobile-app',
      'app': 'mobile-app',
      'ai': 'custom-software',
      'custom-software': 'custom-software',
      'ai-solutions': 'custom-software',
      'ai_solutions': 'custom-software',
      'custom': 'custom-software',
      'saas': 'saas-platform',
      'saas-platform': 'saas-platform',
      'saas-platforms': 'saas-platform',
      'saas_platforms': 'saas-platform',
      'erp': 'erp-system',
      'erp-system': 'erp-system',
      'erp-systems': 'erp-system',
      'erp_systems': 'erp-system',
      'enterprise-erp': 'erp-system',
      'other': 'other',
      'other-services': 'other',
      'other_services': 'other',
      'something-else': 'other',
      'something_else': 'other',
      'something': 'other',
      'else': 'other',
      'ecommerce-store': 'corporate-website'
    };
    return serviceMap[lower] || null;
  }

  isFieldInvalid(fieldName: string): boolean {
    return this.submitAttempted() && !!this.projectForm.get(fieldName)?.invalid;
  }

  onSubmit(): void {
    this.submitAttempted.set(true);
    if (this.projectForm.invalid) {
      this.scrollToFirstError();
      return;
    }

    if (this.isSubmitting()) {
      return;
    }

    this.isSubmitting.set(true);
    this.submitError.set(null);

    const formVals = this.projectForm.value;
    const projectType = this.selectedServiceSlug() || 'corporate-website';
    const customService = this.otherServiceSpec().trim();

    let projectScope = this.getServiceTitle(projectType);
    if (projectType === 'other' && customService) {
      projectScope = customService.substring(0, 128);
    }

    const payload: CreateProjectRequest = {
      projectType: projectType,
      projectScope: projectScope,
      complexity: 'Intermediate',
      projectDescription: formVals.description.trim(),
      selectedFeatures: customService ? [customService] : [],
      fullName: formVals.fullName.trim(),
      companyName: formVals.companyName ? formVals.companyName.trim() : null,
      email: formVals.email.trim(),
      phone: formVals.phone.trim()
    };

    this.projectRequestService.submitRequest(payload).subscribe({
      next: (response) => {
        this.submittedRef.set(response.referenceNumber);
        this.isSubmitting.set(false);
        this.isSubmitted.set(true);
        this.submitAttempted.set(false);
        this.submitError.set(null);
        if (typeof window !== 'undefined') {
          window.scrollTo({ top: 60, behavior: 'smooth' });
        }
      },
      error: (err: Error) => {
        this.isSubmitting.set(false);
        this.submitError.set(err.message || 'Failed to submit project request. Please try again.');
      }
    });
  }

  resetForm(): void {
    this.isSubmitted.set(false);
    this.submitAttempted.set(false);
    this.submittedRef.set('');
    this.submitError.set(null);
    this.selectedServiceSlug.set('corporate-website');
    this.otherServiceSpec.set('');
    this.projectForm.reset({
      fullName: '',
      companyName: '',
      email: '',
      phone: '',
      description: ''
    });
    this.descCharCount.set(0);
    if (typeof window !== 'undefined') {
      window.scrollTo({ top: 60, behavior: 'smooth' });
    }
  }

  private scrollToFirstError(): void {
    if (typeof document !== 'undefined') {
      setTimeout(() => {
        const invalidControl = document.querySelector('.form-control.is-invalid');
        if (invalidControl) {
          invalidControl.scrollIntoView({ behavior: 'smooth', block: 'center' });
        }
      }, 50);
    }
  }
}
