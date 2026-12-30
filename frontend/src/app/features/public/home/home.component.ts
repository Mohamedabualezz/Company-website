import {
  Component,
  OnInit,
  AfterViewInit,
  DestroyRef,
  ElementRef,
  ViewChild,
  computed,
  signal,
  inject
} from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterLink } from '@angular/router';
import { HomeHeroComponent } from './components/home-hero/home-hero.component';
import { HomeClientsStripComponent } from './components/home-clients-strip/home-clients-strip.component';
import { HomeServicesComponent } from './components/home-services/home-services.component';
import { HomeMethodologyComponent } from './components/home-methodology/home-methodology.component';
import { PortfolioService } from '../../../core/services/portfolio.service';
import { PortfolioProject } from '../../../core/models/portfolio.model';
import { LocalizationService } from '../../../core/services/localization.service';
import { SiteHeroService } from '../../../core/services/site-hero.service';
import { StartProjectModalService } from '../../../core/services/start-project-modal.service';

export type { ServiceCard } from './components/home-services/home-services.component';
export type { MethodologyStage } from './components/home-methodology/home-methodology.component';

@Component({
  selector: 'app-home',
  standalone: true,
  imports: [
    CommonModule,
    RouterLink,
    HomeHeroComponent,
    HomeClientsStripComponent,
    HomeServicesComponent,
    HomeMethodologyComponent
  ],
  templateUrl: './home.component.html',
  styleUrl: './home.component.scss'
})
export class HomeComponent implements OnInit, AfterViewInit {
  private readonly portfolioService = inject(PortfolioService);
  private readonly destroyRef = inject(DestroyRef);
  readonly loc = inject(LocalizationService);
  readonly siteHero = inject(SiteHeroService);
  readonly startModal = inject(StartProjectModalService);

  @ViewChild('projectsSectionEl') projectsSectionEl?: ElementRef<HTMLElement>;
  @ViewChild('aboutSectionEl') aboutSectionEl?: ElementRef<HTMLElement>;

  readonly allProjects = signal<PortfolioProject[]>([]);
  readonly activeProjectCategory = signal<string>('all');
  readonly projectsLoading = signal<boolean>(true);
  readonly projectsRevealed = signal<boolean>(false);
  readonly brokenImages = signal<Record<string, boolean>>({});
  readonly aboutRevealed = signal<boolean>(false);
  readonly skeletonItems = [1, 2, 3];

  readonly projectCategories = computed(() => {
    const unique = new Set<string>();
    for (const p of this.allProjects()) {
      if (p.category?.trim()) unique.add(p.category.trim());
    }
    return unique.size >= 2 ? ['all', ...Array.from(unique)] : [];
  });

  readonly featuredProjects = computed(() => {
    const projects = this.allProjects();
    const cat = this.activeProjectCategory();
    if (cat !== 'all') {
      return projects.filter(p => p.category === cat).slice(0, 3);
    }
    const featured = projects.filter(p => p.isFeatured);
    return featured.length > 0 ? featured.slice(0, 3) : projects.slice(0, 3);
  });

  private projectsObserver: IntersectionObserver | null = null;
  private aboutObserver: IntersectionObserver | null = null;

  constructor() {
    this.destroyRef.onDestroy(() => {
      this.projectsObserver?.disconnect();
      this.projectsObserver = null;
      this.aboutObserver?.disconnect();
      this.aboutObserver = null;
    });
  }

  selectProjectCategory(category: string): void {
    this.activeProjectCategory.set(category);
  }

  handleImageError(id: string): void {
    this.brokenImages.update(map => ({ ...map, [id]: true }));
  }

  formatCategory(category: string): string {
    if (!category) return '';
    if (category === 'all') {
      return this.loc.isRtl() ? 'الكل' : 'All';
    }
    const mapEn: Record<string, string> = {
      Web: 'Web App',
      Mobile: 'Mobile App',
      AI: 'AI Solution',
      SaaS: 'SaaS Platform',
      ERP: 'ERP System'
    };
    const mapAr: Record<string, string> = {
      Web: 'تطبيق ويب',
      Mobile: 'تطبيق هاتف',
      AI: 'حلول AI',
      SaaS: 'منصة SaaS',
      ERP: 'نظام ERP'
    };
    return (this.loc.isRtl() ? mapAr : mapEn)[category] || category;
  }

  getTopTechnologies(proj: PortfolioProject): string[] {
    if (!Array.isArray(proj.technologies)) {
      return [];
    }
    return proj.technologies
      .map(t => (t || '').trim())
      .filter(Boolean)
      .slice(0, 3);
  }

  getExtraTechCount(proj: PortfolioProject): number {
    if (!Array.isArray(proj.technologies)) {
      return 0;
    }
    const validCount = proj.technologies.map(t => (t || '').trim()).filter(Boolean).length;
    return validCount > 3 ? validCount - 3 : 0;
  }

  formatIndex(idx: number): string {
    return String(idx + 1).padStart(2, '0');
  }

  readonly aboutAssurances = [
    {
      icon: 'code',
      titleEn: 'Full Source Code Ownership',
      titleAr: 'ملكية كاملة للكود المصدري'
    },
    {
      icon: 'clock',
      titleEn: 'Weekly Live Progress Demos',
      titleAr: 'عروض تقدم أسبوعية مباشرة'
    },
    {
      icon: 'shield',
      titleEn: 'Post-Launch Warranty & SLA Support',
      titleAr: 'ضمان وصيانة واضحة بعد الإطلاق'
    }
  ];

  readonly aboutPillars = [
    {
      num: '01',
      icon: 'compass',
      titleEn: 'Direct Access to the Founders',
      titleAr: 'تواصل مباشر مع المؤسسين والمهندسين',
      descEn: 'No account-manager layers or lost requirements — you collaborate directly with the senior engineers architecting your product.',
      descAr: 'بدون وسطاء أو ضياع للمتطلبات — تتواصل مباشرة مع المهندسين والمؤسسين المسؤولين عن تصميم وتنفيذ مشروعك.'
    },
    {
      num: '02',
      icon: 'trending',
      titleEn: 'Modular Architecture Built to Scale',
      titleAr: 'معمارية مرنة جاهزة للتوسع والنمو',
      descEn: 'Clean codebases, documented APIs, and automated deployment pipelines ready for more users, branches, and integrations.',
      descAr: 'كود نظيف وواجهات API موثقة وبنية سحابية منظمة تستوعب زيادة العملاء والفروع والتكاملات المستقبلية بسلاسة.'
    },
    {
      num: '03',
      icon: 'handshake',
      titleEn: 'Transparent Milestones & Ownership',
      titleAr: 'وضوح كامل في المواعيد والملكية',
      descEn: 'Clear scope, predictable sprint deliveries, full repository ownership on handover, and responsive maintenance after launch.',
      descAr: 'نطاق عمل محدد، تسليمات مرحلية منتظمة، تسليم كامل للمستودع البرمجي، ودعم فني سريع بعد الإطلاق الرسمي.'
    }
  ];

  ngOnInit(): void {
    this.siteHero.ensureLoaded();
    this.portfolioService.getProjects().subscribe({
      next: (projects) => {
        this.allProjects.set(projects || []);
        this.projectsLoading.set(false);
        setTimeout(() => this.setupProjectsObserver(), 0);
      },
      error: () => {
        this.allProjects.set([]);
        this.projectsLoading.set(false);
      }
    });
  }

  ngAfterViewInit(): void {
    const prefersReducedMotion =
      typeof window !== 'undefined' &&
      typeof window.matchMedia === 'function' &&
      window.matchMedia('(prefers-reduced-motion: reduce)').matches;

    if (
      typeof window === 'undefined' ||
      prefersReducedMotion ||
      typeof IntersectionObserver === 'undefined'
    ) {
      this.projectsRevealed.set(true);
      this.aboutRevealed.set(true);
      return;
    }

    this.setupProjectsObserver();

    if (this.aboutSectionEl?.nativeElement) {
      this.aboutObserver = new IntersectionObserver(
        entries => {
          if (entries.some(e => e.isIntersecting)) {
            this.aboutRevealed.set(true);
            this.aboutObserver?.disconnect();
            this.aboutObserver = null;
          }
        },
        { threshold: 0.05, rootMargin: '0px 0px -24px 0px' }
      );
      this.aboutObserver.observe(this.aboutSectionEl.nativeElement);
    } else {
      this.aboutRevealed.set(true);
    }
  }

  private setupProjectsObserver(): void {
    if (this.projectsRevealed() || this.projectsObserver) return;
    if (
      typeof window === 'undefined' ||
      typeof IntersectionObserver === 'undefined' ||
      !this.projectsSectionEl?.nativeElement
    ) {
      return;
    }
    this.projectsObserver = new IntersectionObserver(
      entries => {
        if (entries.some(e => e.isIntersecting)) {
          this.projectsRevealed.set(true);
          this.projectsObserver?.disconnect();
          this.projectsObserver = null;
        }
      },
      { threshold: 0.05, rootMargin: '0px 0px -24px 0px' }
    );
    this.projectsObserver.observe(this.projectsSectionEl.nativeElement);
  }
}
