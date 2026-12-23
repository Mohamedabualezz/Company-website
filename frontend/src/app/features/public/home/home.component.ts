import { Component, OnInit, signal, inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterLink } from '@angular/router';
import { HomeHeroComponent } from './components/home-hero/home-hero.component';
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
  imports: [CommonModule, RouterLink, HomeHeroComponent, HomeServicesComponent, HomeMethodologyComponent],
  templateUrl: './home.component.html',
  styleUrl: './home.component.scss'
})
export class HomeComponent implements OnInit {
  private readonly portfolioService = inject(PortfolioService);
  readonly loc = inject(LocalizationService);
  readonly siteHero = inject(SiteHeroService);
  readonly startModal = inject(StartProjectModalService);

  featuredProjects = signal<PortfolioProject[]>([]);
  brokenImages = signal<Record<string, boolean>>({});

  handleImageError(id: string): void {
    this.brokenImages.update(map => ({ ...map, [id]: true }));
  }

  formatCategory(category: string): string {
    if (!category) return '';
    const mapEn: Record<string, string> = {
      Web: 'Web App',
      Mobile: 'Mobile App',
      AI: 'AI Solution',
      SaaS: 'SaaS Platform',
      ERP: 'ERP System'
    };
    const mapAr: Record<string, string> = {
      Web: 'تطبيق ويب',
      Mobile: 'تطبيق موبايل',
      AI: 'حلول AI',
      SaaS: 'منصة SaaS',
      ERP: 'نظام ERP'
    };
    return (this.loc.isRtl() ? mapAr : mapEn)[category] || category;
  }

  readonly aboutAssurances = [
    {
      icon: 'target',
      titleEn: 'Tailored to Your Goals',
      titleAr: 'حلول مفصلة لأهداف مشروعك'
    },
    {
      icon: 'clock',
      titleEn: 'Clear Milestones & On-Time Launch',
      titleAr: 'التزام تام بالمواعيد والوضوح'
    },
    {
      icon: 'shield',
      titleEn: 'Ongoing Support After Launch',
      titleAr: 'دعم حقيقي ومستمر بعد الإطلاق'
    }
  ];

  readonly aboutPillars = [
    {
      num: '01',
      icon: 'compass',
      titleEn: 'A Partner Who Understands Your Business',
      titleAr: 'شريك يفهم طبيعة عملك وأهدافك',
      descEn: 'We start by understanding your customers and market goals so every feature adds real commercial value.',
      descAr: 'نبدأ بفهم مشروعك وعملائك وسوقك لنقدم لك حلولاً عملية تزيد مبيعاتك وتختصر وقت فريقك.'
    },
    {
      num: '02',
      icon: 'trending',
      titleEn: 'Smooth Experience Built to Grow',
      titleAr: 'تجربة راقية جاهزة لنمو مشروعك',
      descEn: 'Fast, intuitive digital products your clients love using — ready to scale as your orders and branches expand.',
      descAr: 'نصمم لك منصة سريعة وسهلة الاستخدام تترك انطباعاً احترافياً وتستوعب توسعك المستقبلي بكل سلاسة.'
    },
    {
      num: '03',
      icon: 'handshake',
      titleEn: 'Full Clarity & Peace of Mind',
      titleAr: 'التزام واضح وراحة بال مستمرة',
      descEn: 'Stay updated at every milestone with direct founder communication and reliable care long after launch day.',
      descAr: 'تتابع معنا خطوة بخطوة بوضوح تام في الجداول والتكلفة، مع دعم مستمر يحافظ على استقرار عملك.'
    }
  ];

  ngOnInit(): void {
    this.siteHero.ensureLoaded();
    this.portfolioService.getProjects().subscribe({
      next: (projects) => {
        const featured = projects.filter(p => p.isFeatured);
        this.featuredProjects.set(featured.length > 0 ? featured.slice(0, 3) : projects.slice(0, 3));
      },
      error: () => {
        // Retain empty state or fail gracefully without breaking Home experience
      }
    });
  }
}
