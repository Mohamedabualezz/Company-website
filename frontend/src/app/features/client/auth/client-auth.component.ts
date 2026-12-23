import { Component, ElementRef, OnInit, ViewChild, inject, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormBuilder, FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';
import { ActivatedRoute, Router, RouterLink } from '@angular/router';
import { ClientAuthService } from '../../../core/services/client-auth.service';
import { LocalizationService } from '../../../core/services/localization.service';
import { ThemeService } from '../../../core/services/theme.service';
import { GoogleIdentityService } from '../../../core/services/google-identity.service';

@Component({
  selector: 'app-client-auth',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule, RouterLink],
  templateUrl: './client-auth.component.html',
  styleUrl: './client-auth.component.scss'
})
export class ClientAuthComponent implements OnInit {
  private readonly fb = inject(FormBuilder);
  private readonly route = inject(ActivatedRoute);
  private readonly router = inject(Router);
  private readonly clientAuth = inject(ClientAuthService);
  private readonly googleIdentity = inject(GoogleIdentityService);
  readonly loc = inject(LocalizationService);
  readonly themeService = inject(ThemeService);

  @ViewChild('googleAuthBtn') googleAuthBtn?: ElementRef<HTMLDivElement>;

  readonly mode = signal<'login' | 'register'>('login');
  readonly isSubmitting = signal<boolean>(false);
  readonly errorMessage = signal<string | null>(null);
  readonly showPassword = signal<boolean>(false);
  readonly regUnlocked = signal<boolean>(false);
  readonly googleEnabled = signal<boolean>(false);
  readonly googleClientId = signal<string | null>(null);

  loginForm!: FormGroup;
  registerForm!: FormGroup;

  ngOnInit(): void {
    const initialMode = this.route.snapshot.data['mode'] === 'register' ? 'register' : 'login';
    this.mode.set(initialMode);

    this.loginForm = this.fb.group({
      email: ['', [Validators.required, Validators.email]],
      password: ['', [Validators.required, Validators.minLength(6)]]
    });

    this.registerForm = this.fb.group({
      fullName: ['', [Validators.required, Validators.minLength(2), Validators.maxLength(150)]],
      email: ['', [Validators.required, Validators.email, Validators.maxLength(256)]],
      phone: ['', [Validators.required, Validators.pattern(/^[+0-9\s-]{7,20}$/)]],
      companyName: ['', [Validators.maxLength(150)]],
      password: ['', [Validators.required, Validators.minLength(6), Validators.maxLength(100)]]
    });

    this.clientAuth.getAuthConfig().subscribe({
      next: (cfg) => {
        this.googleEnabled.set(cfg.googleEnabled);
        this.googleClientId.set(cfg.googleClientId ?? null);
        if (cfg.googleEnabled && cfg.googleClientId) {
          setTimeout(() => this.mountGoogleBtn(cfg.googleClientId!), 80);
        }
      },
      error: () => this.googleEnabled.set(false)
    });
  }

  switchMode(newMode: 'login' | 'register'): void {
    this.mode.set(newMode);
    this.errorMessage.set(null);
    this.showPassword.set(false);

    if (newMode === 'register') {
      this.regUnlocked.set(false);
      this.registerForm.reset({
        fullName: '',
        email: '',
        phone: '',
        companyName: '',
        password: ''
      });
    } else {
      this.loginForm.markAsUntouched();
      this.loginForm.markAsPristine();
    }
  }

  unlockRegisterFields(): void {
    if (!this.regUnlocked()) {
      this.regUnlocked.set(true);
    }
  }

  togglePasswordVisibility(): void {
    this.showPassword.update(v => !v);
  }

  private mountGoogleBtn(clientId: string): void {
    const el = this.googleAuthBtn?.nativeElement;
    if (!el) return;
    this.googleIdentity
      .renderButton(el, clientId, this.themeService.isDarkMode(), this.loc.isRtl(), (idToken) => {
        this.isSubmitting.set(true);
        this.errorMessage.set(null);
        this.clientAuth.googleLogin(idToken).subscribe({
          next: () => {
            this.isSubmitting.set(false);
            this.router.navigate(['/portal']);
          },
          error: (err) => {
            this.isSubmitting.set(false);
            this.errorMessage.set(err.error?.message || (this.loc.isRtl() ? 'تعذر الدخول بحساب Google.' : 'Google sign-in failed.'));
          }
        });
      })
      .catch(() => {});
  }

  submitLogin(): void {
    if (this.loginForm.invalid) {
      this.loginForm.markAllAsTouched();
      return;
    }

    this.isSubmitting.set(true);
    this.errorMessage.set(null);

    this.clientAuth.unifiedLogin(this.loginForm.value).subscribe({
      next: (res) => {
        this.isSubmitting.set(false);
        const returnUrl = this.route.snapshot.queryParamMap.get('returnUrl');
        if (res.accountType === 'Founder') {
          const target = returnUrl && returnUrl.startsWith('/admin') ? returnUrl : '/admin';
          this.router.navigateByUrl(target);
        } else {
          const target = returnUrl && returnUrl.startsWith('/portal') ? returnUrl : '/portal';
          this.router.navigateByUrl(target);
        }
      },
      error: (err) => {
        this.isSubmitting.set(false);
        this.errorMessage.set(
          err.error?.message || (this.loc.isRtl() ? 'البريد الإلكتروني أو كلمة المرور غير صحيحة.' : 'Invalid email or password.')
        );
      }
    });
  }

  submitRegister(): void {
    if (this.registerForm.invalid) {
      this.registerForm.markAllAsTouched();
      return;
    }

    this.isSubmitting.set(true);
    this.errorMessage.set(null);

    const val = this.registerForm.value;
    this.clientAuth.register({
      fullName: val.fullName.trim(),
      email: val.email.trim(),
      phone: val.phone.trim(),
      companyName: val.companyName?.trim() || null,
      password: val.password
    }).subscribe({
      next: () => {
        this.isSubmitting.set(false);
        this.router.navigate(['/portal']);
      },
      error: (err) => {
        this.isSubmitting.set(false);
        this.errorMessage.set(
          err.error?.message || (this.loc.isRtl() ? 'تعذر إنشاء الحساب. يرجى المحاولة مرة أخرى.' : 'Registration failed. Please try again.')
        );
      }
    });
  }
}
