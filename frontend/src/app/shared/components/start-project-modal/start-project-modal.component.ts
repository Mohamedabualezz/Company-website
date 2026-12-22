import { Component, ElementRef, ViewChild, effect, inject, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { Router } from '@angular/router';
import { StartProjectModalService } from '../../../core/services/start-project-modal.service';
import { LocalizationService } from '../../../core/services/localization.service';
import { ClientAuthService } from '../../../core/services/client-auth.service';
import { ThemeService } from '../../../core/services/theme.service';
import { GoogleIdentityService } from '../../../core/services/google-identity.service';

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
  private readonly router = inject(Router);

  @ViewChild('googleBtnContainer') googleBtnContainer?: ElementRef<HTMLDivElement>;

  readonly googleEnabled = signal<boolean>(false);
  readonly googleClientId = signal<string | null>(null);
  readonly googleLoading = signal<boolean>(false);
  readonly googleError = signal<string | null>(null);

  constructor() {
    this.clientAuth.getAuthConfig().subscribe({
      next: (cfg) => {
        this.googleEnabled.set(cfg.googleEnabled);
        this.googleClientId.set(cfg.googleClientId ?? null);
      },
      error: () => {
        this.googleEnabled.set(false);
      }
    });

    effect(() => {
      const open = this.modalService.isOpen();
      const enabled = this.googleEnabled();
      const clientId = this.googleClientId();
      const authenticated = this.clientAuth.isAuthenticated();

      if (open && enabled && clientId && !authenticated) {
        setTimeout(() => this.mountGoogleButton(clientId), 60);
      }
    });
  }

  private mountGoogleButton(clientId: string): void {
    const el = this.googleBtnContainer?.nativeElement;
    if (!el) return;
    this.googleIdentity
      .renderButton(el, clientId, this.themeService.isDarkMode(), this.loc.isRtl(), (idToken) => {
        this.handleGoogleCredential(idToken);
      })
      .catch(() => {
        // Non-fatal if blocked offline
      });
  }

  private handleGoogleCredential(idToken: string): void {
    this.googleLoading.set(true);
    this.googleError.set(null);

    this.clientAuth.googleLogin(idToken).subscribe({
      next: () => {
        this.googleLoading.set(false);
        this.modalService.close();
        this.router.navigate(['/portal']);
      },
      error: (err) => {
        this.googleLoading.set(false);
        this.googleError.set(err.error?.message || (this.loc.isRtl() ? 'تعذر تسجيل الدخول بحساب Google.' : 'Google sign-in failed.'));
      }
    });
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
