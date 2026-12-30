import { Component, OnInit, inject, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ShowcaseClientsService } from '../../../core/services/showcase-clients.service';
import { ShowcaseClient } from '../../../core/models/showcase-client.model';
import { LocalizationService } from '../../../core/services/localization.service';
import { SiteHeroService } from '../../../core/services/site-hero.service';

@Component({
  selector: 'app-our-clients',
  standalone: true,
  imports: [CommonModule],
  templateUrl: './our-clients.component.html',
  styleUrl: './our-clients.component.scss'
})
export class OurClientsComponent implements OnInit {
  private readonly clientsService = inject(ShowcaseClientsService);
  readonly loc = inject(LocalizationService);
  readonly siteHero = inject(SiteHeroService);

  readonly clients = signal<ShowcaseClient[]>([]);
  readonly isLoading = signal<boolean>(true);
  readonly error = signal<string | null>(null);
  readonly brokenLogos = signal<Record<string, boolean>>({});

  ngOnInit(): void {
    this.siteHero.ensureLoaded();
    this.loadClients();
  }

  loadClients(): void {
    this.isLoading.set(true);
    this.error.set(null);

    this.clientsService.getPublishedClients().subscribe({
      next: (list) => {
        this.clients.set(list);
        this.isLoading.set(false);
      },
      error: () => {
        this.isLoading.set(false);
        this.error.set(this.loc.isRtl() ? 'تعذر تحميل قائمة العملاء حالياً.' : 'Unable to load clients right now.');
      }
    });
  }

  onLogoError(id: string): void {
    this.brokenLogos.update(m => ({ ...m, [id]: true }));
  }
}
