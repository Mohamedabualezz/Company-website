import { Component, HostListener, effect, inject, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { Router } from '@angular/router';
import { StartProjectModalService } from '../../../core/services/start-project-modal.service';
import { LocalizationService } from '../../../core/services/localization.service';
import { ClientAuthService } from '../../../core/services/client-auth.service';
import { ThemeService } from '../../../core/services/theme.service';
import { GoogleIdentityService } from '../../../core/services/google-identity.service';
import { ScrollLockService } from '../../../core/services/scroll-lock.service';

@Component({
  selector: 'app-start-project-modal',
  standalone: true,
  imports: [CommonModule],
  templateUrl: './start-project-modal.component.html',
  styleUrl: './start-project-modal.component.scss'
})
export class StartProjectModalComponent {
  readonly modalService = inject(StartProjectModalService);
  readonly loc = inject(LocalizationService);
  readonly clientAuth = inject(ClientAuthService);
  readonly themeService = inject(ThemeService);
  private readonly googleIdentity = inject(GoogleIdentityService);
  private readonly scrollLock = inject(ScrollLockService);
  private readonly router = inject(Router);

  readonly googleEnabled = signal<boolean>(false);
  readonly googleLoading = signal<boolean>(false);
  readonly googleError = signal<string | null>(null);
  private configLoaded = false;
  private isLockHeld = false;

  constructor() {
    effect(() => {
      const open = this.modalService.isOpen();
      if (open && !this.configLoaded) {
        this.configLoaded = true;
        this.clientAuth.getAuthConfig().subscribe({
          next: (cfg) => this.googleEnabled.set(cfg.googleEnabled),
          error: () => {
            this.googleEnabled.set(false);
            this.configLoaded = false;
          }
        });
      }
      if (open && !this.isLockHeld) {
        this.isLockHeld = true;
        this.scrollLock.lock();
      } else if (!open && this.isLockHeld) {
        this.isLockHeld = false;
        this.scrollLock.unlock();
      }
    });
  }

  @HostListener('document:keydown.escape')
  onEscapeKey(): void {
    if (this.modalService.isOpen()) {
      this.close();
    }
  }

  startGoogleSignIn(): void {
    this.googleLoading.set(true);
    this.googleError.set(null);
    this.googleIdentity.startLogin('/portal');
  }

  close(): void {
    this.googleError.set(null);
    this.modalService.close();
  }

  goQuickContact(): void {
    this.modalService.close();
    this.router.navigate(['/contact']);
  }

  goGuestProjectBuilder(): void {
    const service = this.modalService.preselectedService();
    this.modalService.close();
    if (service) {
      this.router.navigate(['/start-project'], { queryParams: { service } });
    } else {
      this.router.navigate(['/start-project']);
    }
  }

  goLogin(mode: 'login' | 'register' = 'login'): void {
    this.modalService.close();
    this.router.navigate([mode === 'register' ? '/portal/register' : '/portal/login']);
  }

  goPortal(tab: 'projects' | 'new' = 'projects'): void {
    this.modalService.close();
    this.router.navigate(['/portal'], tab === 'new' ? { queryParams: { tab: 'new' } } : undefined);
  }
}
