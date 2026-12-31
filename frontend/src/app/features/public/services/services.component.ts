import { Component, computed, effect, signal, inject, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterLink, ActivatedRoute } from '@angular/router';
import { LocalizationService } from '../../../core/services/localization.service';
import { SiteHeroService } from '../../../core/services/site-hero.service';
import { ServiceArtworkComponent } from '../../../shared/components/service-artwork/service-artwork.component';
import { EditableErpModuleItem, EditableServicePageItem } from '../../../core/models/home-sections.model';

@Component({
  selector: 'app-services',
  standalone: true,
  imports: [CommonModule, RouterLink, ServiceArtworkComponent],
  templateUrl: './services.component.html',
  styleUrl: './services.component.scss'
})
export class ServicesComponent implements OnInit {
  private readonly route = inject(ActivatedRoute);
  readonly loc = inject(LocalizationService);
  readonly siteHero = inject(SiteHeroService);

  readonly selectedService = signal<string>('web');
  private pendingDeepLinkId: string | null = null;
  private scrollTimer: ReturnType<typeof setTimeout> | null = null;

  readonly pageConfig = computed(() => this.siteHero.homeSections());

  readonly servicesList = computed<EditableServicePageItem[]>(() => {
    const cfg = this.pageConfig();
    const hiddenHomeIds = new Set(
      (cfg.servicesCards ?? [])
        .filter(card => card.isVisible === false)
        .map(card => card.id)
    );
    return (cfg.servicesPageItems ?? []).filter(
      item => item.isVisible !== false && !hiddenHomeIds.has(item.id)
    );
  });

  readonly erpModules = computed<EditableErpModuleItem[]>(() =>
    (this.pageConfig().servicesPageErpModules ?? []).filter(mod => mod.isVisible !== false)
  );

  readonly showErpShowcase = computed<boolean>(() =>
    this.pageConfig().servicesPageShowErpModules !== false && this.erpModules().length > 0
  );

  constructor() {
    effect(() => {
      const visible = this.servicesList();
      if (this.pendingDeepLinkId && visible.some(s => s.id === this.pendingDeepLinkId)) {
        const target = this.pendingDeepLinkId;
        this.pendingDeepLinkId = null;
        this.selectService(target, false);
        return;
      }
      if (visible.length > 0 && !visible.some(s => s.id === this.selectedService())) {
        this.selectedService.set(visible[0].id);
      }
    });
  }

  ngOnInit(): void {
    this.siteHero.ensureLoaded();

    this.route.queryParamMap.subscribe(params => {
      const serviceParam = params.get('service');
      if (!serviceParam) return;
      if (this.servicesList().some(s => s.id === serviceParam)) {
        this.pendingDeepLinkId = null;
        this.selectService(serviceParam, false);
      } else {
        this.pendingDeepLinkId = serviceParam;
      }
    });

    this.route.fragment.subscribe(fragment => {
      if (!fragment) return;
      if (this.servicesList().some(s => s.id === fragment)) {
        this.pendingDeepLinkId = null;
        this.selectService(fragment, false);
      } else {
        this.pendingDeepLinkId = fragment;
      }
    });
  }

  selectService(id: string, smoothScroll: boolean = true): void {
    this.selectedService.set(id);
    this.scrollToElement(id, smoothScroll);
  }

  private scrollToElement(elementId: string, smoothScroll: boolean = true): void {
    if (typeof document !== 'undefined') {
      if (this.scrollTimer) {
        clearTimeout(this.scrollTimer);
      }
      this.scrollTimer = setTimeout(() => {
        this.scrollTimer = null;
        const element = document.getElementById(elementId);
        if (element) {
          const yOffset = -90;
          const y = element.getBoundingClientRect().top + window.pageYOffset + yOffset;
          window.scrollTo({ top: y, behavior: smoothScroll ? 'smooth' : 'auto' });
        }
      }, 50);
    }
  }
}
