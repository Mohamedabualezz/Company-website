import { Component, OnInit, signal, inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ActivatedRoute, RouterLink } from '@angular/router';
import { PortfolioService } from '../../../../core/services/portfolio.service';
import { PortfolioProject } from '../../../../core/models/portfolio.model';
import { LocalizationService } from '../../../../core/services/localization.service';

@Component({
  selector: 'app-project-detail',
  standalone: true,
  imports: [CommonModule, RouterLink],
  templateUrl: './project-detail.component.html',
  styleUrl: './project-detail.component.scss'
})
export class ProjectDetailComponent implements OnInit {
  private readonly route = inject(ActivatedRoute);
  private readonly portfolioService = inject(PortfolioService);
  readonly loc = inject(LocalizationService);

  project = signal<PortfolioProject | null>(null);
  isLoading = signal(true);
  error = signal<string | null>(null);
  imageLoadError = signal(false);

  onImageError(): void {
    this.imageLoadError.set(true);
  }

  formatCategory(category?: string | null): string {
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
    this.route.paramMap.subscribe(params => {
      const slug = params.get('slug');
      if (slug) {
        this.loadProject(slug);
      } else {
        this.error.set('No project identifier was provided.');
        this.isLoading.set(false);
      }
    });
  }

  loadProject(slug: string): void {
    this.isLoading.set(true);
    this.error.set(null);

    this.portfolioService.getProjectBySlug(slug).subscribe({
      next: (data) => {
        this.project.set(data);
        this.isLoading.set(false);
      },
      error: (err) => {
        this.error.set(err.message || 'Project not found or is no longer published.');
        this.isLoading.set(false);
      }
    });
  }
}
