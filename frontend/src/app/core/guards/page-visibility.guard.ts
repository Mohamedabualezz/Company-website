import { inject } from '@angular/core';
import { CanActivateFn, Router } from '@angular/router';
import { catchError, map, of } from 'rxjs';
import { SiteHeroService } from '../services/site-hero.service';

export type ToggleablePublicPage = 'services' | 'projects' | 'clients' | 'founders' | 'contact';

function isPageVisible(page: ToggleablePublicPage, heroService: SiteHeroService): boolean {
  const s = heroService.heroSettings();
  switch (page) {
    case 'services': return s.showServices !== false;
    case 'projects': return s.showProjects !== false;
    case 'clients': return s.showClients !== false;
    case 'founders': return s.showFounders !== false;
    case 'contact': return s.showContact !== false;
  }
}

export function pageVisibilityGuard(page: ToggleablePublicPage): CanActivateFn {
  return () => {
    const heroService = inject(SiteHeroService);
    const router = inject(Router);

    if (heroService.isLoaded) {
      return isPageVisible(page, heroService) ? true : router.createUrlTree(['/']);
    }

    const request$ = heroService.getInFlight() ?? heroService.getPublicSettings();
    return request$.pipe(
      map(() => (isPageVisible(page, heroService) ? true : router.createUrlTree(['/']))),
      catchError(() => of(true))
    );
  };
}
