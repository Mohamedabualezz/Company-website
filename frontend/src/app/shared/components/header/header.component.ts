import { Component, signal, HostListener, inject, OnInit, OnDestroy } from '@angular/core';
import { NavigationEnd, Router, RouterLink, RouterLinkActive } from '@angular/router';
import { CommonModule } from '@angular/common';
import { Subscription } from 'rxjs';
import { filter } from 'rxjs/operators';
import { LocalizationService } from '../../../core/services/localization.service';
import { ThemeService } from '../../../core/services/theme.service';
import { ClientAuthService } from '../../../core/services/client-auth.service';
import { AdminAuthService } from '../../../core/services/admin-auth.service';
import { StartProjectModalService } from '../../../core/services/start-project-modal.service';
import { SiteHeroService } from '../../../core/services/site-hero.service';
import { ScrollLockService } from '../../../core/services/scroll-lock.service';

@Component({
  selector: 'app-header',
  standalone: true,
  imports: [CommonModule, RouterLink, RouterLinkActive],
  templateUrl: './header.component.html',
  styleUrl: './header.component.scss'
})
export class HeaderComponent implements OnInit, OnDestroy {
  private readonly router = inject(Router);
  private readonly scrollLock = inject(ScrollLockService);
  readonly loc = inject(LocalizationService);
  readonly themeService = inject(ThemeService);
  readonly clientAuth = inject(ClientAuthService);
  readonly adminAuth = inject(AdminAuthService);
  readonly startModal = inject(StartProjectModalService);
  readonly siteHero = inject(SiteHeroService);

  readonly isScrolled = signal(false);
  readonly isMobileMenuOpen = signal(false);

  private isLockHeld = false;
  private readonly sub = new Subscription();

  ngOnInit(): void {
    if (typeof window !== 'undefined') {
      this.isScrolled.set(window.scrollY > 24);
    }

    this.sub.add(
      this.router.events
        .pipe(filter((event): event is NavigationEnd => event instanceof NavigationEnd))
        .subscribe(() => {
          this.closeMobileMenu();
        })
    );
  }

  ngOnDestroy(): void {
    this.sub.unsubscribe();
    this.setScrollLock(false);
  }

  @HostListener('window:scroll')
  onWindowScroll(): void {
    if (typeof window !== 'undefined') {
      this.isScrolled.set(window.scrollY > 24);
    }
  }

  @HostListener('window:resize')
  onWindowResize(): void {
    if (typeof window !== 'undefined' && window.innerWidth > 1024 && this.isMobileMenuOpen()) {
      this.closeMobileMenu();
    }
  }

  @HostListener('document:keydown.escape')
  onEscapeKey(): void {
    if (this.isMobileMenuOpen()) {
      this.closeMobileMenu();
    }
  }

  toggleTheme(): void {
    this.themeService.toggleTheme();
  }

  toggleMobileMenu(): void {
    const next = !this.isMobileMenuOpen();
    this.isMobileMenuOpen.set(next);
    this.setScrollLock(next);
  }

  closeMobileMenu(): void {
    if (this.isMobileMenuOpen()) {
      this.isMobileMenuOpen.set(false);
    }
    this.setScrollLock(false);
  }

  openStartProjectModal(): void {
    this.closeMobileMenu();
    this.startModal.open();
  }

  onLogoClick(event?: Event): void {
    this.closeMobileMenu();
    const path = (this.router.url || '/').split('?')[0].split('#')[0];
    if (path === '/' || path === '') {
      if (typeof window !== 'undefined') {
        window.scrollTo({ top: 0, behavior: 'smooth' });
      }
    }
  }

  private setScrollLock(locked: boolean): void {
    if (locked === this.isLockHeld) {
      return;
    }
    this.isLockHeld = locked;
    if (locked) {
      this.scrollLock.lock();
    } else {
      this.scrollLock.unlock();
    }
  }
}
