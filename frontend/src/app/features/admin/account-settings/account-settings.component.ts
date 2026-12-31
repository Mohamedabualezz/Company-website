import { Component, DestroyRef, inject, signal, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { HttpClient } from '@angular/common/http';
import { FormBuilder, ReactiveFormsModule, Validators, AbstractControl, ValidationErrors } from '@angular/forms';
import { AdminAuthService } from '../../../core/services/admin-auth.service';
import { AdminI18nService } from '../../../core/services/admin-i18n.service';
import { AdminAccount } from '../../../core/models/admin.model';
import { environment } from '../../../../environments/environment';

interface TestEmailResult {
  succeeded: boolean;
  isConfigured: boolean;
  recipient: string;
  smtpHost: string;
  smtpPort: number;
  enableSsl: boolean;
  fromAddress: string;
  message: string;
  errorType?: string | null;
  errorMessage?: string | null;
  innerErrorMessage?: string | null;
}

export function passwordsMatchValidator(control: AbstractControl): ValidationErrors | null {
  const newPassword = control.get('newPassword')?.value;
  const confirmNewPassword = control.get('confirmNewPassword')?.value;
  if (newPassword && confirmNewPassword && newPassword !== confirmNewPassword) {
    return { passwordMismatch: true };
  }
  return null;
}

export function createAccountPasswordsMatchValidator(control: AbstractControl): ValidationErrors | null {
  const password = control.get('password')?.value;
  const confirmPassword = control.get('confirmPassword')?.value;
  if (password && confirmPassword && password !== confirmPassword) {
    return { passwordMismatch: true };
  }
  return null;
}

export function requireLetterValidator(control: AbstractControl): ValidationErrors | null {
  const value = (control.value ?? '') as string;
  if (!value) {
    return null;
  }
  return /\p{L}/u.test(value) ? null : { requiresLetter: true };
}

export function optionalPhoneValidator(control: AbstractControl): ValidationErrors | null {
  const raw = (control.value ?? '').toString().trim();
  if (!raw) {
    return null;
  }
  if (raw.length <= 32 && /^[+0-9\s\-()]+$/.test(raw)) {
    const digits = raw.replace(/\D/g, '');
    if (digits.length >= 7 && digits.length <= 20) {
      return null;
    }
  }
  return { invalidPhone: true };
}

@Component({
  selector: 'app-account-settings',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule],
  templateUrl: './account-settings.component.html',
  styleUrl: './account-settings.component.scss'
})
export class AccountSettingsComponent implements OnInit {
  private readonly fb = inject(FormBuilder);
  private readonly http = inject(HttpClient);
  private readonly destroyRef = inject(DestroyRef);
  readonly authService = inject(AdminAuthService);
  readonly i18n = inject(AdminI18nService);
  private readonly pendingTimers: ReturnType<typeof setTimeout>[] = [];

  readonly currentUser = this.authService.currentUser;

  // Profile Form State
  readonly isSavingProfile = signal(false);
  readonly profileSubmitAttempted = signal(false);
  readonly profileSuccess = signal<string | null>(null);
  readonly profileError = signal<string | null>(null);

  // Password Form State
  readonly isSavingPassword = signal(false);
  readonly passwordSubmitAttempted = signal(false);
  readonly passwordSuccess = signal<string | null>(null);
  readonly passwordError = signal<string | null>(null);
  readonly showCurrentPass = signal(false);
  readonly showNewPass = signal(false);
  readonly showConfirmPass = signal(false);

  // Email Form State
  readonly isSavingEmail = signal(false);
  readonly emailSubmitAttempted = signal(false);
  readonly emailSuccess = signal<string | null>(null);
  readonly emailError = signal<string | null>(null);
  readonly showEmailPass = signal(false);

  // SMTP Diagnostic Test State
  readonly isTestingEmail = signal(false);
  readonly testEmailResult = signal<TestEmailResult | null>(null);
  readonly testEmailHttpError = signal<string | null>(null);

  // Admin / Founder Accounts Management State
  readonly adminAccounts = signal<AdminAccount[]>([]);
  readonly isLoadingAccounts = signal(false);
  readonly accountsError = signal<string | null>(null);
  readonly accountsSuccess = signal<string | null>(null);
  readonly showCreateAccountForm = signal(false);
  readonly isCreatingAccount = signal(false);
  readonly createAccountSubmitAttempted = signal(false);
  readonly createAccountError = signal<string | null>(null);
  readonly showNewAdminPass = signal(false);
  readonly showNewAdminConfirmPass = signal(false);
  readonly busyAccountId = signal<string | null>(null);
  readonly confirmDeleteAccountId = signal<string | null>(null);

  readonly profileForm = this.fb.group({
    fullName: ['', [Validators.required, Validators.minLength(2), Validators.maxLength(100)]],
    phoneNumber: ['', [optionalPhoneValidator]]
  });

  readonly passwordForm = this.fb.group({
    currentPassword: ['', [Validators.required]],
    newPassword: ['', [Validators.required, Validators.minLength(6), requireLetterValidator]],
    confirmNewPassword: ['', [Validators.required]]
  }, { validators: passwordsMatchValidator });

  readonly emailForm = this.fb.group({
    newEmail: ['', [Validators.required, Validators.email]],
    currentPassword: ['', [Validators.required]]
  });

  readonly testEmailForm = this.fb.group({
    recipient: ['', [Validators.email]]
  });

  readonly createAccountForm = this.fb.group({
    fullName: ['', [Validators.required, Validators.minLength(2), Validators.maxLength(100)]],
    email: ['', [Validators.required, Validators.email]],
    phoneNumber: ['', [optionalPhoneValidator]],
    password: ['', [Validators.required, Validators.minLength(6), requireLetterValidator]],
    confirmPassword: ['', [Validators.required]]
  }, { validators: createAccountPasswordsMatchValidator });

  ngOnInit(): void {
    this.destroyRef.onDestroy(() => {
      for (const id of this.pendingTimers) {
        clearTimeout(id);
      }
      this.pendingTimers.length = 0;
    });

    const user = this.currentUser();
    if (user) {
      this.profileForm.patchValue({ fullName: user.fullName, phoneNumber: user.phoneNumber ?? '' });
      this.testEmailForm.patchValue({ recipient: user.email });
    }

    this.loadAdminAccounts();
  }

  private scheduleBannerClear(setter: (val: string | null) => void, delayMs: number): void {
    const id = setTimeout(() => setter(null), delayMs);
    this.pendingTimers.push(id);
  }

  toggleCurrentPass(): void {
    this.showCurrentPass.update(v => !v);
  }

  toggleNewPass(): void {
    this.showNewPass.update(v => !v);
  }

  toggleConfirmPass(): void {
    this.showConfirmPass.update(v => !v);
  }

  toggleEmailPass(): void {
    this.showEmailPass.update(v => !v);
  }

  toggleNewAdminPass(): void {
    this.showNewAdminPass.update(v => !v);
  }

  toggleNewAdminConfirmPass(): void {
    this.showNewAdminConfirmPass.update(v => !v);
  }

  toggleCreateAccountPanel(): void {
    this.showCreateAccountForm.update(v => !v);
    this.createAccountError.set(null);
    this.createAccountSubmitAttempted.set(false);
    if (!this.showCreateAccountForm()) {
      this.createAccountForm.reset();
    }
  }

  loadAdminAccounts(): void {
    this.isLoadingAccounts.set(true);
    this.accountsError.set(null);

    this.authService.listAdminAccounts().subscribe({
      next: (accounts) => {
        this.adminAccounts.set(accounts);
        this.isLoadingAccounts.set(false);
      },
      error: (err) => {
        this.isLoadingAccounts.set(false);
        this.accountsError.set(
          err.error?.message ||
          (this.i18n.isRtl() ? 'تعذر تحميل قائمة حسابات الأدمن والمؤسسين.' : 'Unable to load admin/founder accounts.')
        );
      }
    });
  }

  onCreateAdminAccount(): void {
    this.createAccountSubmitAttempted.set(true);
    if (this.createAccountForm.invalid || this.isCreatingAccount()) {
      return;
    }

    this.isCreatingAccount.set(true);
    this.createAccountError.set(null);
    this.accountsSuccess.set(null);

    const { fullName, email, phoneNumber, password, confirmPassword } = this.createAccountForm.getRawValue();

    this.authService.createAdminAccount({
      fullName: (fullName || '').trim(),
      email: (email || '').trim(),
      phoneNumber: (phoneNumber || '').trim() || null,
      password: password || '',
      confirmPassword: confirmPassword || ''
    }).subscribe({
      next: (created) => {
        this.isCreatingAccount.set(false);
        this.createAccountSubmitAttempted.set(false);
        this.createAccountForm.reset();
        this.showCreateAccountForm.set(false);
        this.showNewAdminPass.set(false);
        this.showNewAdminConfirmPass.set(false);
        this.adminAccounts.update(list => [...list, created]);
        this.accountsSuccess.set(
          this.i18n.isRtl()
            ? `تم إنشاء حساب الأدمن (${created.email}) بصلاحيات كاملة بنجاح.`
            : `Admin account (${created.email}) created successfully with full permissions.`
        );
        this.scheduleBannerClear((v) => this.accountsSuccess.set(v), 6000);
      },
      error: (err) => {
        this.isCreatingAccount.set(false);
        if (err.error?.errors) {
          const errs = Object.values(err.error.errors).flat().join(' ');
          this.createAccountError.set(errs);
        } else {
          this.createAccountError.set(
            err.error?.message ||
            (this.i18n.isRtl() ? 'تعذر إنشاء الحساب. تأكد من صحة البيانات وأن البريد غير مستخدم.' : 'Failed to create account. Verify the details and ensure the email is unused.')
          );
        }
      }
    });
  }

  onToggleAccountActive(account: AdminAccount): void {
    if (this.busyAccountId()) {
      return;
    }

    this.busyAccountId.set(account.id);
    this.accountsError.set(null);
    this.accountsSuccess.set(null);

    this.authService.toggleAdminAccountActive(account.id).subscribe({
      next: (updated) => {
        this.busyAccountId.set(null);
        this.adminAccounts.update(list => list.map(a => a.id === updated.id ? updated : a));
        this.accountsSuccess.set(
          this.i18n.isRtl()
            ? (updated.isActive ? `تم تفعيل حساب ${updated.email}.` : `تم تعطيل حساب ${updated.email}.`)
            : (updated.isActive ? `Account ${updated.email} has been activated.` : `Account ${updated.email} has been deactivated.`)
        );
        this.scheduleBannerClear((v) => this.accountsSuccess.set(v), 5000);
      },
      error: (err) => {
        this.busyAccountId.set(null);
        this.accountsError.set(
          err.error?.message ||
          (this.i18n.isRtl() ? 'تعذر تحديث حالة الحساب.' : 'Failed to update account status.')
        );
      }
    });
  }

  requestDeleteAccount(accountId: string): void {
    this.confirmDeleteAccountId.set(accountId);
  }

  cancelDeleteAccount(): void {
    this.confirmDeleteAccountId.set(null);
  }

  confirmDeleteAccount(account: AdminAccount): void {
    if (this.busyAccountId()) {
      return;
    }

    this.busyAccountId.set(account.id);
    this.accountsError.set(null);
    this.accountsSuccess.set(null);

    this.authService.deleteAdminAccount(account.id).subscribe({
      next: () => {
        this.busyAccountId.set(null);
        this.confirmDeleteAccountId.set(null);
        this.adminAccounts.update(list => list.filter(a => a.id !== account.id));
        this.accountsSuccess.set(
          this.i18n.isRtl()
            ? `تم حذف حساب ${account.email} نهائياً.`
            : `Account ${account.email} has been permanently deleted.`
        );
        this.scheduleBannerClear((v) => this.accountsSuccess.set(v), 5000);
      },
      error: (err) => {
        this.busyAccountId.set(null);
        this.confirmDeleteAccountId.set(null);
        this.accountsError.set(
          err.error?.message ||
          (this.i18n.isRtl() ? 'تعذر حذف الحساب.' : 'Failed to delete account.')
        );
      }
    });
  }

  isCurrentAccount(account: AdminAccount): boolean {
    const current = this.currentUser();
    return !!current && current.id === account.id;
  }

  onUpdateProfile(): void {
    this.profileSubmitAttempted.set(true);
    if (this.profileForm.invalid || this.isSavingProfile()) {
      return;
    }

    this.isSavingProfile.set(true);
    this.profileSuccess.set(null);
    this.profileError.set(null);

    const { fullName, phoneNumber } = this.profileForm.getRawValue();
    const trimmedName = fullName!.trim();
    const trimmedPhone = (phoneNumber ?? '').trim();

    this.authService.updateProfile({ fullName: trimmedName, phoneNumber: trimmedPhone }).subscribe({
      next: () => {
        this.isSavingProfile.set(false);
        this.profileSubmitAttempted.set(false);
        this.profileForm.patchValue({ fullName: trimmedName, phoneNumber: trimmedPhone });
        this.profileForm.markAsPristine();
        this.profileSuccess.set(
          this.i18n.isRtl() ? 'تم تحديث بيانات الحساب بنجاح.' : 'Profile details successfully updated.'
        );
        this.scheduleBannerClear((v) => this.profileSuccess.set(v), 5000);
      },
      error: (err) => {
        this.isSavingProfile.set(false);
        this.profileError.set(
          err.error?.message ||
          (this.i18n.isRtl() ? 'تعذر تحديث بيانات الحساب. حاول مرة أخرى.' : 'Unable to update profile details. Please try again.')
        );
      }
    });
  }

  onChangePassword(): void {
    this.passwordSubmitAttempted.set(true);
    if (this.passwordForm.invalid || this.isSavingPassword()) {
      return;
    }

    this.isSavingPassword.set(true);
    this.passwordSuccess.set(null);
    this.passwordError.set(null);

    const { currentPassword, newPassword, confirmNewPassword } = this.passwordForm.getRawValue();

    this.authService.changePassword({
      currentPassword: currentPassword!,
      newPassword: newPassword!,
      confirmNewPassword: confirmNewPassword!
    }).subscribe({
      next: () => {
        this.isSavingPassword.set(false);
        this.passwordSubmitAttempted.set(false);
        this.passwordSuccess.set(
          this.i18n.isRtl()
            ? 'تم تغيير كلمة المرور بنجاح وتجديد جلستك.'
            : 'Password successfully changed. Your active session has been renewed.'
        );
        this.passwordForm.reset();
        this.scheduleBannerClear((v) => this.passwordSuccess.set(v), 6000);
      },
      error: (err) => {
        this.isSavingPassword.set(false);
        if (err.status === 400) {
          if (err.error?.errors) {
            const errs = Object.values(err.error.errors).flat().join(' ');
            this.passwordError.set(errs);
          } else if (err.error?.message) {
            this.passwordError.set(err.error.message);
          } else {
            this.passwordError.set(
              this.i18n.isRtl()
                ? 'كلمة المرور الحالية مش صحيحة أو الجديدة مش مناسبة.'
                : 'Incorrect current password or invalid new password format.'
            );
          }
        } else {
          this.passwordError.set(
            this.i18n.isRtl()
              ? 'معرفناش نغيّر كلمة المرور، تأكد من بياناتك وجرب تاني.'
              : 'Failed to update password. Please check your credentials.'
          );
        }
      }
    });
  }

  onChangeEmail(): void {
    this.emailSubmitAttempted.set(true);
    if (this.emailForm.invalid || this.isSavingEmail()) {
      return;
    }

    this.isSavingEmail.set(true);
    this.emailSuccess.set(null);
    this.emailError.set(null);

    const { newEmail, currentPassword } = this.emailForm.getRawValue();

    this.authService.changeEmail({
      newEmail: newEmail!,
      currentPassword: currentPassword!
    }).subscribe({
      next: () => {
        this.isSavingEmail.set(false);
        this.emailSubmitAttempted.set(false);
        this.emailSuccess.set(
          this.i18n.isRtl()
            ? `تم تحديث الإيميل إلى ${newEmail} وتجديد الجلسة.`
            : `Email address successfully updated to ${newEmail}. Session updated.`
        );
        this.emailForm.reset();
        this.scheduleBannerClear((v) => this.emailSuccess.set(v), 6000);
      },
      error: (err) => {
        this.isSavingEmail.set(false);
        if (err.status === 400) {
          this.emailError.set(
            err.error?.message ||
            (this.i18n.isRtl() ? 'الإيميل ده مش صحيح أو مستخدم قبل كده.' : 'The specified email address is invalid or already in use.')
          );
        } else {
          this.emailError.set(
            this.i18n.isRtl()
              ? 'معرفناش نغيّر الإيميل، تأكد من كلمة المرور وجرب تاني.'
              : 'Failed to update email address. Please verify your password and try again.'
          );
        }
      }
    });
  }

  onSendTestEmail(): void {
    if (this.testEmailForm.invalid || this.isTestingEmail()) {
      return;
    }

    this.isTestingEmail.set(true);
    this.testEmailResult.set(null);
    this.testEmailHttpError.set(null);

    const recipient = (this.testEmailForm.getRawValue().recipient || '').trim();
    const payload = recipient ? { recipient } : {};

    this.http.post<TestEmailResult>(`${environment.apiUrl}/admin/diagnostics/test-email`, payload).subscribe({
      next: (res) => {
        this.isTestingEmail.set(false);
        this.testEmailResult.set(res);
      },
      error: (err) => {
        this.isTestingEmail.set(false);
        this.testEmailHttpError.set(
          err.error?.message ||
          (this.i18n.isRtl() ? 'تعذر تنفيذ اختبار الإرسال. تأكد من رفع آخر نسخة للباك إند.' : 'Could not run SMTP test. Ensure the latest backend is deployed.')
        );
      }
    });
  }
}
