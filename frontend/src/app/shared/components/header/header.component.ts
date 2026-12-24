import { Component, signal, HostListener, inject, OnInit } from '@angular/core';
import { Router, RouterLink, RouterLinkActive } from '@angular/router';
import { CommonModule } from '@angular/common';
import { LocalizationService } from '../../../core/services/localization.service';
import { ThemeService } from '../../../core/services/theme.service';
import { ClientAuthService } from '../../../core/services/client-auth.service';
import { AdminAuthService } from '../../../core/services/admin-auth.service';
import { StartProjectModalService } from '../../../core/services/start-project-modal.service';
import { SiteHeroService } from '../../../core/services/site-hero.service';

@Component({
  selector: 'app-header',
  standalone: true,
  imports: [CommonModule, RouterLink, RouterLinkActive],
  templateUrl: './header.component.html',
  styleUrl: './header.component.scss'
})
export class HeaderComponent implements OnInit {
  private readonly router = inject(Router);
  readonly loc = inject(LocalizationService);
  readonly themeService = inject(ThemeService);
  readonly clientAuth = inject(ClientAuthService);
  readonly adminAuth = inject(AdminAuthService);
  readonly startModal = inject(StartProjectModalService);
  readonly siteHero = inject(SiteHeroService);

  readonly isScrolled = signal(false);
  readonly isMobileMenuOpen = signal(false);

  ngOnInit(): void {
    if (typeof window !== 'undefined') {
      this.isScrolled.set(window.scrollY > 24);
    }
  }

  @HostListener('window:scroll')
  onWindowScroll(): void {
    if (typeof window !== 'undefined') {
      this.isScrolled.set(window.scrollY > 24);
    }
  }

  toggleTheme(): void {
    this.themeService.toggleTheme();
  }

  toggleMobileMenu(): void {
    this.isMobileMenuOpen.update(v => !v);
  }

  closeMobileMenu(): void {
    this.isMobileMenuOpen.set(false);
  }

  openStartProjectModal(): void {
    this.closeMobileMenu();
    this.startModal.open();
  }

  onLogoClick(event?: Event): void {
    this.closeMobileMenu();
    if (this.router.url === '/' || this.router.url === '') {
      if (typeof window !== 'undefined') {
        window.scrollTo({ top: 0, behavior: 'smooth' });
      }
    }
  }
}
