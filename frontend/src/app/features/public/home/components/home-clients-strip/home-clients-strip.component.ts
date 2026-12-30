import { Component, OnInit, inject, signal, computed } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterLink } from '@angular/router';
import { ShowcaseClientsService } from '../../../../../core/services/showcase-clients.service';
import { ShowcaseClient } from '../../../../../core/models/showcase-client.model';
import { LocalizationService } from '../../../../../core/services/localization.service';

@Component({
  selector: 'app-home-clients-strip',
  standalone: true,
  imports: [CommonModule, RouterLink],
  templateUrl: './home-clients-strip.component.html',
  styleUrl: './home-clients-strip.component.scss'
})
export class HomeClientsStripComponent implements OnInit {
  private readonly clientsService = inject(ShowcaseClientsService);
  readonly loc = inject(LocalizationService);

  readonly clients = signal<ShowcaseClient[]>([]);
  readonly brokenLogos = signal<Record<string, boolean>>({});

  readonly visibleClients = computed(() =>
    this.clients()
      .filter(c => c.isPublished !== false && !!c.logoUrl && !this.brokenLogos()[c.id])
      .slice(0, 8)
  );

  ngOnInit(): void {
    this.clientsService.getPublishedClients().subscribe({
      next: (list) => {
        const sorted = [...(list || [])].sort((a, b) => (a.displayOrder ?? 0) - (b.displayOrder ?? 0));
        this.clients.set(sorted);
      },
      error: () => {
        this.clients.set([]);
      }
    });
  }

  onLogoError(id: string): void {
    this.brokenLogos.update(map => ({ ...map, [id]: true }));
  }

  isSafeUrl(url: string | null | undefined): boolean {
    if (!url) return false;
    return /^https?:\/\//i.test(url.trim());
  }
}
