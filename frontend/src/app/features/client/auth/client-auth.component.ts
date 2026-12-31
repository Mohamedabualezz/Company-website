import { Component, OnInit, inject, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { AbstractControl, FormBuilder, FormGroup, ReactiveFormsModule, ValidationErrors, Validators } from '@angular/forms';
import { ActivatedRoute, Router, RouterLink } from '@angular/router';
import {
  emailOrPhoneValidator,
  nonWhitespaceValidator,
  phoneValidator,
  requireLetterValidator
} from '../../../core/validators/form-validators';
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

  readonly mode = signal<'login' | 'register'>('login');
  readonly isSubmitting = signal<boolean>(false);
  readonly isGoogleRedirecting = signal<boolean>(false);
  readonly errorMessage = signal<string | null>(null);
  readonly showPassword = signal<boolean>(false);
  readonly regUnlocked = signal<boolean>(false);
  readonly googleEnabled = signal<boolean>(false);

  loginForm!: FormGroup;
  registerForm!: FormGroup;

  ngOnInit(): void {
    const initialMode = this.route.snapshot.data['mode'] === 'register' ? 'register' : 'login';
    this.mode.set(initialMode);

    this.loginForm = this.fb.group({
      identifier: ['', [Validators.required, emailOrPhoneValidator]],
      password: ['', [Validators.required, Validators.minLength(6)]]
    });

    this.registerForm = this.fb.group({
      fullName: ['', [Validators.required, nonWhitespaceValidator, Validators.minLength(2), Validators.maxLength(150)]],
      email: ['', [Validators.required, Validators.email, Validators.maxLength(256)]],
      phone: ['', [Validators.required, phoneValidator]],
      companyName: ['', [Validators.maxLength(150)]],
      password: ['', [Validators.required, Validators.minLength(6), Validators.maxLength(100), requireLetterValidator]]
    });

    this.handleGoogleCallbackFromUrl();

    this.clientAuth.getAuthConfig().subscribe({
      next: (cfg) => {
        this.googleEnabled.set(cfg.googleEnabled);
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

  startGoogleSignIn(): void {
    this.errorMessage.set(null);
    this.isGoogleRedirecting.set(true);
    const returnUrl = this.route.snapshot.queryParamMap.get('returnUrl') || '/portal';
    this.googleIdentity.startLogin(returnUrl);
  }

  private handleGoogleCallbackFromUrl(): void {
    if (typeof window === 'undefined') {
      return;
    }

    const googleError = this.route.snapshot.queryParamMap.get('googleError');
    if (googleError) {
      this.errorMessage.set(this.mapGoogleError(googleError));
      window.history.replaceState({}, document.title, window.location.pathname);
      return;
    }

    const hash = window.location.hash || '';
    const match = hash.match(/exchange=([^&]+)/);
    if (!match) {
      return;
    }

    const exchangeCode = decodeURIComponent(match[1]);
    // Immediately scrub one-time exchange code from browser URL/history
    window.history.replaceState({}, document.title, window.location.pathname);

    this.isSubmitting.set(true);
    this.errorMessage.set(null);

    this.clientAuth.exchangeGoogleCode(exchangeCode).subscribe({
      next: (res) => {
        this.isSubmitting.set(false);
        const target = res.returnUrl && res.returnUrl.startsWith('/portal') ? res.returnUrl : '/portal';
        this.router.navigateByUrl(target);
      },
      error: (err) => {
        this.isSubmitting.set(false);
        this.errorMessage.set(
          err.error?.message ||
          (this.loc.isRtl() ? 'تعذر إكمال تسجيل الدخول بحساب Google. حاول مرة أخرى.' : 'Could not complete Google sign-in. Please try again.')
        );
      }
    });
  }

  private mapGoogleError(code: string): string {
    const isAr = this.loc.isRtl();
    switch (code) {
      case 'google_cancelled':
        return isAr ? 'تم إلغاء تسجيل الدخول بحساب Google.' : 'Google sign-in was cancelled.';
      case 'google_admin_account':
        return isAr
          ? 'هذا البريد خاص بحساب إداري. يرجى تسجيل الدخول بالبريد الإلكتروني وكلمة المرور.'
          : 'This email belongs to an administrative account. Please sign in with email and password.';
      case 'account_disabled':
        return isAr ? 'هذا الحساب معطّل حالياً.' : 'This account is currently deactivated.';
      case 'google_link_requires_verification':
        return isAr
          ? 'يوجد حساب مسجّل بهذا البريد لكن ملكيته غير مؤكدة بعد. سجّل الدخول بكلمة المرور أو استخدم استعادة كلمة المرور لتأكيد البريد أولاً.'
          : 'An account already exists with this email, but its email ownership is not verified yet. Sign in with password or reset your password first.';
      case 'google_invalid_state':
      case 'google_invalid_token':
        return isAr
          ? 'انتهت جلسة التحقق من Google أو لم تعد صالحة. يرجى المحاولة مرة أخرى.'
          : 'Your Google verification session expired or was invalid. Please try again.';
      case 'google_email_unverified':
        return isAr
          ? 'حساب Google هذا لا يحتوي على بريد إلكتروني موثّق.'
          : 'Your Google account email is not verified.';
      case 'google_not_configured':
        return isAr
          ? 'تسجيل الدخول بحساب Google غير مفعّل حالياً على السيرفر.'
          : 'Google sign-in is not currently enabled on this server.';
      default:
        return isAr ? 'تعذر تسجيل الدخول بحساب Google. حاول مرة أخرى.' : 'Google sign-in failed. Please try again.';
    }
  }

  submitLogin(): void {
    if (this.loginForm.invalid) {
      this.loginForm.markAllAsTouched();
      return;
    }

    this.isSubmitting.set(true);
    this.errorMessage.set(null);

    const val = this.loginForm.value;
    this.clientAuth.unifiedLogin({
      identifier: val.identifier.trim(),
      password: val.password
    }).subscribe({
      next: (res) => {
        this.isSubmitting.set(false);
        const returnUrl = this.route.snapshot.queryParamMap.get('returnUrl');
        if (res.accountType === 'Founder') {
          const target = this.isSafeReturnUrl(returnUrl, '/admin') ? returnUrl! : '/admin';
          this.router.navigateByUrl(target);
        } else {
          const target = this.isSafeReturnUrl(returnUrl, '/portal') ? returnUrl! : '/portal';
          this.router.navigateByUrl(target);
        }
      },
      error: (err) => {
        this.isSubmitting.set(false);
        this.errorMessage.set(
          err.error?.message || (this.loc.isRtl() ? 'البريد الإلكتروني أو رقم الهاتف أو كلمة المرور غير صحيحة.' : 'Invalid email, phone number, or password.')
        );
      }
    });
  }

  private isSafeReturnUrl(url: string | null, prefix: '/admin' | '/portal'): boolean {
    if (!url) return false;
    const trimmed = url.trim();
    if (!trimmed.startsWith(prefix) || trimmed.startsWith('//') || trimmed.includes('\\') || trimmed.includes('..')) {
      return false;
    }
    if (prefix === '/portal') {
      return !trimmed.startsWith('/portal/login') &&
        !trimmed.startsWith('/portal/register') &&
        !trimmed.startsWith('/portal/forgot-password');
    }
    return !trimmed.startsWith('/admin/login');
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
