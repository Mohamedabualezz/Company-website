import { Component, computed, inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { LocalizationService } from '../../../../../core/services/localization.service';
import { SiteHeroService } from '../../../../../core/services/site-hero.service';

@Component({
  selector: 'app-home-marquee-strip',
  standalone: true,
  imports: [CommonModule],
  templateUrl: './home-marquee-strip.component.html',
  styleUrl: './home-marquee-strip.component.scss'
})
export class HomeMarqueeStripComponent {
  readonly loc = inject(LocalizationService);
  readonly siteHero = inject(SiteHeroService);

  readonly isEnabled = computed(() => this.siteHero.homeSections().featuresMarqueeEnabled !== false);

  readonly items = computed<string[]>(() => {
    const raw = this.siteHero.homeSections().featuresMarqueeItems ?? [];
    const isRtl = this.loc.isRtl();
    return raw
      .map(item => (isRtl ? item.textAr : item.textEn)?.trim() || (isRtl ? item.textEn : item.textAr)?.trim() || '')
      .filter(text => text.length > 0);
  });

  // Repeat items enough times per half-track so the strip never shows an empty gap on wide displays
  readonly trackItems = computed<string[]>(() => {
    const list = this.items();
    if (list.length === 0) return [];
    const repeats = Math.max(2, Math.ceil(12 / list.length));
    const result: string[] = [];
    for (let i = 0; i < repeats; i++) {
      result.push(...list);
    }
    return result;
  });

  readonly durationSeconds = computed(() => {
    const count = this.trackItems().length;
    return Math.max(22, count * 3.2);
  });
}
