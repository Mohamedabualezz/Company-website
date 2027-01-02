import { Component, inject, signal, OnInit } from '@angular/core';
import { Location } from '@angular/common';
import {
  Router,
  RouterLink,
  RouterOutlet,
  NavigationEnd,
  NavigationCancel,
  NavigationError,
  NavigationCancellationCode
} from '@angular/router';
import { HeaderComponent } from './shared/components/header/header.component';
import { FooterComponent } from './shared/components/footer/footer.component';
import { StartProjectModalComponent } from './shared/components/start-project-modal/start-project-modal.component';
import { ScrollNavButtonComponent } from './shared/components/scroll-nav-button/scroll-nav-button.component';
import { BrandLoaderComponent } from './shared/components/brand-loader/brand-loader.component';
import { LocalizationService } from './core/services/localization.service';
import { ThemeService } from './core/services/theme.service';
import { SiteHeroService } from './core/services/site-hero.service';
import { SiteContactService } from './core/services/site-contact.service';

@Component({
  selector: 'app-root',
  standalone: true,
  imports: [RouterOutlet, RouterLink, HeaderComponent, FooterComponent, StartProjectModalComponent, ScrollNavButtonComponent, BrandLoaderComponent],
  templateUrl: './app.html',
  styleUrl: './app.scss'
})
export class App implements OnInit {
  private readonly router = inject(Router);
  private readonly location = inject(Location);
  readonly siteHero = inject(SiteHeroService);
  private readonly siteContact = inject(SiteContactService);
  readonly loc = inject(LocalizationService);
  readonly themeService = inject(ThemeService);
  readonly isAdminRoute = signal<boolean>(false);
  readonly isAuthRoute = signal<boolean>(false);
  readonly isHomeRoute = signal<boolean>(false);
  readonly isRouteResolved = signal<boolean>(false);

  ngOnInit(): void {
    if (typeof window !== 'undefined' && 'scrollRestoration' in window.history) {
      window.history.scrollRestoration = 'manual';
    }

    this.siteHero.ensureLoaded();
    this.siteContact.ensureLoaded();
    this.updateRouteState(this.location.path() || this.router.url);

    this.router.events.subscribe(event => {
      if (event instanceof NavigationEnd) {
        this.updateRouteState(event.urlAfterRedirects || event.url);
        this.isRouteResolved.set(true);
      } else if (event instanceof NavigationError) {
        this.isRouteResolved.set(true);
      } else if (
        event instanceof NavigationCancel &&
        event.code !== NavigationCancellationCode.Redirect
      ) {
        this.isRouteResolved.set(true);
      }
    });
  }

  toggleTheme(): void {
    this.themeService.toggleTheme();
  }

  private updateRouteState(url: string): void {
    const path = (url || '/').split('?')[0].split('#')[0];
    const isAdmin =
      (path === '/admin' || path.startsWith('/admin/')) && path !== '/admin/login';
    const isAuth =
      path === '/portal/login' ||
      path === '/portal/register' ||
      path === '/portal/forgot-password' ||
      path === '/admin/login';
    this.isAdminRoute.set(isAdmin);
    this.isAuthRoute.set(isAuth);
    this.isHomeRoute.set(path === '/' || path === '');
  }
}
