import { Component, OnInit, signal, inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterLink } from '@angular/router';
import { PortfolioService } from '../../../core/services/portfolio.service';
import { PortfolioProject } from '../../../core/models/portfolio.model';
import { LocalizationService } from '../../../core/services/localization.service';
import { SiteHeroService } from '../../../core/services/site-hero.service';

@Component({
  selector: 'app-projects',
  standalone: true,
  imports: [CommonModule, RouterLink],
  templateUrl: './projects.component.html',
  styleUrl: './projects.component.scss'
})
export class ProjectsComponent implements OnInit {
  private readonly portfolioService = inject(PortfolioService);
  readonly loc = inject(LocalizationService);
  readonly siteHero = inject(SiteHeroService);

  selectedCategory = signal<string>('All');
  projects = signal<PortfolioProject[]>([]);
  isLoading = signal<boolean>(true);
  error = signal<string | null>(null);
  brokenImages = signal<Record<string, boolean>>({});

  handleImageError(id: string): void {
    this.brokenImages.update(map => ({ ...map, [id]: true }));
  }

  formatCategory(category: string): string {
    if (!category) return '';
    const mapEn: Record<string, string> = {
      'Web': 'Web Design & Development',
      'Mobile': 'Mobile Applications',
      'AI': 'AI Solutions & Custom Software',
      'SaaS': 'SaaS Cloud Platforms',
      'ERP': 'Enterprise ERP Systems'
    };
    const mapAr: Record<string, string> = {
      'Web': 'تصميم وتطوير تطبيقات الويب',
      'Mobile': 'تطبيقات الهواتف الذكية',
      'AI': 'حلول الذكاء الاصطناعي والأنظمة المخصصة',
      'SaaS': 'المنصات السحابية SaaS',
      'ERP': 'أنظمة إدارة الموارد والمؤسسات ERP'
    };
    const langMap = this.loc.isRtl() ? mapAr : mapEn;
    return langMap[category] || category;
  }

  ngOnInit(): void {
    this.siteHero.ensureLoaded();
    this.loadProjects();
  }

  loadProjects(category?: string): void {
    this.isLoading.set(true);
    this.error.set(null);

    const activeCat = category ?? this.selectedCategory();

    this.portfolioService.getProjects(activeCat).subscribe({
      next: (data) => {
        this.projects.set(data);
        this.isLoading.set(false);
      },
      error: (err: Error) => {
        this.error.set(err.message || (this.loc.isRtl() ? 'معرفناش نحمّل المشاريع من السيرفر.' : 'Unable to load projects from the server.'));
        this.isLoading.set(false);
      }
    });
  }

  setCategory(category: string): void {
    this.selectedCategory.set(category);
    this.loadProjects(category);
  }
}
