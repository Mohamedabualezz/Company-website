import { Component, OnInit, inject } from '@angular/core';
import { RouterLink } from '@angular/router';
import { LocalizationService } from '../../../core/services/localization.service';
import { SiteContactService } from '../../../core/services/site-contact.service';
import { SiteHeroService } from '../../../core/services/site-hero.service';

@Component({
  selector: 'app-footer',
  standalone: true,
  imports: [RouterLink],
  templateUrl: './footer.component.html',
  styleUrl: './footer.component.scss'
})
export class FooterComponent implements OnInit {
  readonly loc = inject(LocalizationService);
  readonly siteContact = inject(SiteContactService);
  readonly siteHero = inject(SiteHeroService);
  readonly currentYear = new Date().getFullYear();

  ngOnInit(): void {
    this.siteContact.ensureLoaded();
    this.siteHero.ensureLoaded();
  }
}
