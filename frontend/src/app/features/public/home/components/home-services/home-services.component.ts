import { Component, computed, inject, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterLink } from '@angular/router';
import { LocalizationService } from '../../../../../core/services/localization.service';
import { SiteHeroService } from '../../../../../core/services/site-hero.service';
import { StartProjectModalService } from '../../../../../core/services/start-project-modal.service';
import { ServiceArtworkComponent } from '../../../../../shared/components/service-artwork/service-artwork.component';

export interface ServiceCard {
  id: string;
  titleEn: string;
  titleAr: string;
  descriptionEn: string;
  descriptionAr: string;
  icon: string;
  tagEn: string;
  tagAr: string;
}

@Component({
  selector: 'app-home-services',
  standalone: true,
  imports: [CommonModule, RouterLink, ServiceArtworkComponent],
  templateUrl: './home-services.component.html',
  styleUrl: './home-services.component.scss'
})
export class HomeServicesComponent implements OnInit {
  readonly loc = inject(LocalizationService);
  readonly siteHero = inject(SiteHeroService);
  readonly startModal = inject(StartProjectModalService);

  ngOnInit(): void {
    this.siteHero.ensureLoaded();
  }

  readonly services = computed(() => {
    const hs = this.siteHero.homeSections();
    const hiddenPageIds = new Set(
      (hs.servicesPageItems ?? [])
        .filter(item => item.isVisible === false)
        .map(item => item.id)
    );
    return hs.servicesCards.filter(card => card.isVisible !== false && !hiddenPageIds.has(card.id));
  });
}
