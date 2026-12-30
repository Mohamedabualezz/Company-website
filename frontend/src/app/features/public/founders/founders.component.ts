import { Component, OnInit, inject, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FounderService } from '../../../core/services/founder.service';
import { FounderProfile } from '../../../core/models/founder.model';
import { LocalizationService } from '../../../core/services/localization.service';
import { SiteContactService } from '../../../core/services/site-contact.service';
import { SiteHeroService } from '../../../core/services/site-hero.service';

@Component({
  selector: 'app-founders',
  standalone: true,
  imports: [CommonModule],
  templateUrl: './founders.component.html',
  styleUrl: './founders.component.scss'
})
export class FoundersComponent implements OnInit {
  private readonly founderService = inject(FounderService);
  readonly loc = inject(LocalizationService);
  readonly siteContact = inject(SiteContactService);
  readonly siteHero = inject(SiteHeroService);

  readonly founders = signal<FounderProfile[]>([]);
  readonly isLoading = signal<boolean>(true);
  readonly error = signal<string | null>(null);
  readonly brokenPhotos = signal<Record<string, boolean>>({});

  ngOnInit(): void {
    this.siteHero.ensureLoaded();
    this.loadFounders();
  }

  loadFounders(): void {
    this.isLoading.set(true);
    this.error.set(null);

    this.founderService.getPublished().subscribe({
      next: (items) => {
        this.founders.set(items);
        this.isLoading.set(false);
      },
      error: () => {
        this.error.set(
          this.loc.isRtl()
            ? 'تعذر تحميل بيانات المؤسسين حالياً. يرجى المحاولة مرة أخرى.'
            : 'Unable to load founders right now. Please try again.'
        );
        this.isLoading.set(false);
      }
    });
  }

  onPhotoError(id: string): void {
    this.brokenPhotos.update(curr => ({ ...curr, [id]: true }));
  }

  nameOf(f: FounderProfile): string {
    return this.loc.isRtl() ? f.nameAr : f.nameEn;
  }

  roleOf(f: FounderProfile): string {
    return this.loc.isRtl() ? f.roleAr : f.roleEn;
  }

  bioOf(f: FounderProfile): string | null {
    return this.loc.isRtl() ? (f.bioAr || f.bioEn) : (f.bioEn || f.bioAr);
  }

  educationOf(f: FounderProfile): string | null {
    return this.loc.isRtl() ? (f.educationAr || f.educationEn) : (f.educationEn || f.educationAr);
  }

  initialsOf(f: FounderProfile): string {
    const name = this.nameOf(f).trim();
    if (!name) return 'F';
    const parts = name.split(/\s+/).filter(Boolean);
    return parts.length >= 2
      ? `${parts[0][0]}${parts[1][0]}`.toUpperCase()
      : parts[0].slice(0, 2).toUpperCase();
  }
}
