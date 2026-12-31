import { Component, ElementRef, HostListener, OnInit, ViewChild, signal, inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { switchMap } from 'rxjs/operators';
import { of } from 'rxjs';
import { ActivatedRoute, RouterLink } from '@angular/router';
import { Meta, Title } from '@angular/platform-browser';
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
  private readonly titleService = inject(Title);
  private readonly metaService = inject(Meta);
  private readonly portfolioService = inject(PortfolioService);
  readonly loc = inject(LocalizationService);

  @ViewChild('galleryTrack') galleryTrack?: ElementRef<HTMLDivElement>;

  project = signal<PortfolioProject | null>(null);
  isLoading = signal(true);
  error = signal<string | null>(null);
  imageLoadError = signal(false);
  activeGalleryIndex = signal(0);
  lightboxUrl = signal<string | null>(null);

  allImages(): string[] {
    const p = this.project();
    if (!p) return [];
    const list: string[] = [];
    if (p.thumbnailUrl) list.push(p.thumbnailUrl);
    for (const img of p.galleryImages || []) {
      if (img && !list.includes(img)) list.push(img);
    }
    return list;
  }

  activeShowcaseImage(): string {
    const list = this.allImages();
    if (list.length === 0) return '';
    return list[this.activeGalleryIndex() % list.length];
  }

  isSvgImage(url?: string | null): boolean {
    if (!url) return false;
    return url.split('?')[0].split('#')[0].toLowerCase().endsWith('.svg');
  }

  selectGalleryImage(index: number, scrollIntoView = true): void {
    const list = this.allImages();
    if (list.length === 0) return;
    const normalized = ((index % list.length) + list.length) % list.length;
    this.imageLoadError.set(false);
    this.activeGalleryIndex.set(normalized);
    if (this.lightboxUrl()) {
      this.lightboxUrl.set(list[normalized]);
    }
    if (scrollIntoView) {
      this.scrollCardIntoView(normalized);
    }
  }

  prevImage(): void {
    this.selectGalleryImage(this.activeGalleryIndex() - 1);
  }

  nextImage(): void {
    this.selectGalleryImage(this.activeGalleryIndex() + 1);
  }

  openLightbox(url: string, index?: number): void {
    if (typeof index === 'number') {
      this.activeGalleryIndex.set(index);
    }
    if (url) this.lightboxUrl.set(url);
  }

  closeLightbox(): void {
    this.lightboxUrl.set(null);
  }

  @HostListener('document:keydown', ['$event'])
  onKeydown(event: KeyboardEvent): void {
    if (!this.lightboxUrl()) return;
    if (event.key === 'Escape') {
      this.closeLightbox();
    } else if (event.key === 'ArrowRight') {
      this.loc.isRtl() ? this.prevImage() : this.nextImage();
    } else if (event.key === 'ArrowLeft') {
      this.loc.isRtl() ? this.nextImage() : this.prevImage();
    }
  }

  private scrollCardIntoView(index: number): void {
    const track = this.galleryTrack?.nativeElement;
    if (!track) return;
    const card = track.querySelector<HTMLElement>(`[data-gallery-idx="${index}"]`);
    if (card && typeof card.scrollIntoView === 'function') {
      card.scrollIntoView({ behavior: 'smooth', inline: 'center', block: 'nearest' });
    }
  }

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
    this.route.paramMap
      .pipe(
        switchMap(params => {
          const slug = params.get('slug');
          if (!slug) {
            this.error.set(this.loc.isRtl() ? 'مفيش رابط مشروع متحدد.' : 'No project identifier was provided.');
            this.isLoading.set(false);
            return of(null);
          }
          this.isLoading.set(true);
          this.error.set(null);
          return this.portfolioService.getProjectBySlug(slug);
        })
      )
      .subscribe({
        next: (data) => {
          if (data === null) return;
          this.project.set(data);
          this.applySeoMeta(data);
          this.activeGalleryIndex.set(0);
          this.imageLoadError.set(false);
          this.isLoading.set(false);
        },
        error: (err) => {
          this.error.set(
            err.message ||
            (this.loc.isRtl() ? 'المشروع ده مش موجود أو اتشال من العرض.' : 'Project not found or is no longer published.')
          );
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
        this.applySeoMeta(data);
        this.activeGalleryIndex.set(0);
        this.imageLoadError.set(false);
        this.isLoading.set(false);
      },
      error: (err) => {
        this.error.set(err.message || (this.loc.isRtl() ? 'المشروع ده مش موجود أو اتشال من العرض.' : 'Project not found or is no longer published.'));
        this.isLoading.set(false);
      }
    });
  }

  private applySeoMeta(project: PortfolioProject): void {
    const title = `${project.title} – INVOX`;
    const desc = (project.shortDescription || project.description || '').slice(0, 160);
    this.titleService.setTitle(title);
    if (desc) {
      this.metaService.updateTag({ name: 'description', content: desc });
      this.metaService.updateTag({ property: 'og:description', content: desc });
    }
    this.metaService.updateTag({ property: 'og:title', content: title });
    if (project.thumbnailUrl) {
      this.metaService.updateTag({ property: 'og:image', content: project.thumbnailUrl });
    }
  }
}
