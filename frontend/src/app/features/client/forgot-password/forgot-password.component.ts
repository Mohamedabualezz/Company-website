import { Component, OnDestroy, inject, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormBuilder, FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';
import { RouterLink } from '@angular/router';
import { ClientAuthService } from '../../../core/services/client-auth.service';
import { LocalizationService } from '../../../core/services/localization.service';

type ResetStep = 'email' | 'otp' | 'password' | 'done';

@Component({
  selector: 'app-forgot-password',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule, RouterLink],
  templateUrl: './forgot-password.component.html',
  styleUrl: './forgot-password.component.scss'
})
export class ForgotPasswordComponent implements OnDestroy {
  private readonly fb = inject(FormBuilder);
  private readonly clientAuth = inject(ClientAuthService);
  readonly loc = inject(LocalizationService);

  readonly step = signal<ResetStep>('email');
  readonly isSubmitting = signal<boolean>(false);
  readonly errorMessage = signal<string | null>(null);
  readonly infoMessage = signal<string | null>(null);
  readonly resendCooldown = signal<number>(0);
  readonly showPassword = signal<boolean>(false);

  private submittedEmail = '';
  private resetToken = '';
  private timerHandle: ReturnType<typeof setInterval> | null = null;

  emailForm: FormGroup = this.fb.group({
    email: ['', [Validators.required, Validators.email, Validators.maxLength(256)]]
  });

  otpForm: FormGroup = this.fb.group({
    otp: ['', [Validators.required, Validators.pattern(/^\d{6}$/)]]
  });

  passwordForm: FormGroup = this.fb.group({
    newPassword: ['', [Validators.required, Validators.minLength(6), Validators.maxLength(100), Validators.pattern(/[A-Za-z\u0600-\u06FF]/)]],
    confirmPassword: ['', [Validators.required]]
  });

  ngOnDestroy(): void {
    this.clearCooldownTimer();
  }

  get currentEmail(): string {
    return this.submittedEmail;
  }

  togglePasswordVisibility(): void {
    this.showPassword.update(v => !v);
  }

  submitEmail(): void {
    if (this.emailForm.invalid) {
      this.emailForm.markAllAsTouched();
      return;
    }

    const email = (this.emailForm.value.email as string).trim().toLowerCase();
    this.isSubmitting.set(true);
    this.errorMessage.set(null);
    this.infoMessage.set(null);

    this.clientAuth.requestPasswordResetOtp(email).subscribe({
      next: (res) => {
        this.isSubmitting.set(false);
        this.submittedEmail = email;
        this.infoMessage.set(res.message);
        this.step.set('otp');
        this.startCooldown(res.resendCooldownSeconds || 60);
      },
      error: (err) => {
        this.isSubmitting.set(false);
        this.errorMessage.set(
          err.error?.message ||
          (this.loc.isRtl() ? 'تعذر إرسال رمز التحقق. حاول مرة أخرى.' : 'Could not send verification code. Please try again.')
        );
      }
    });
  }

  resendOtp(): void {
    if (!this.submittedEmail || this.resendCooldown() > 0 || this.isSubmitting()) {
      return;
    }

    this.isSubmitting.set(true);
    this.errorMessage.set(null);
    this.infoMessage.set(null);

    this.clientAuth.resendPasswordResetOtp(this.submittedEmail).subscribe({
      next: (res) => {
        this.isSubmitting.set(false);
        this.infoMessage.set(res.message);
        this.startCooldown(res.resendCooldownSeconds || 60);
      },
      error: (err) => {
        this.isSubmitting.set(false);
        this.errorMessage.set(
          err.error?.message ||
          (this.loc.isRtl() ? 'تعذر إعادة إرسال الرمز. انتظر لحظة وحاول مجدداً.' : 'Could not resend code. Please wait and try again.')
        );
      }
    });
  }

  submitOtp(): void {
    if (this.otpForm.invalid) {
      this.otpForm.markAllAsTouched();
      return;
    }

    const otp = (this.otpForm.value.otp as string).trim();
    this.isSubmitting.set(true);
    this.errorMessage.set(null);
    this.infoMessage.set(null);

    this.clientAuth.verifyPasswordResetOtp(this.submittedEmail, otp).subscribe({
      next: (res) => {
        this.isSubmitting.set(false);
        this.resetToken = res.resetToken;
        this.infoMessage.set(res.message);
        this.clearCooldownTimer();
        this.step.set('password');
      },
      error: (err) => {
        this.isSubmitting.set(false);
        this.errorMessage.set(
          err.error?.message ||
          (this.loc.isRtl() ? 'رمز التحقق غير صحيح أو منتهي الصلاحية.' : 'Invalid or expired verification code.')
        );
      }
    });
  }

  submitNewPassword(): void {
    if (this.passwordForm.invalid) {
      this.passwordForm.markAllAsTouched();
      return;
    }

    const { newPassword, confirmPassword } = this.passwordForm.value;
    if (newPassword !== confirmPassword) {
      this.errorMessage.set(
        this.loc.isRtl() ? 'كلمتا المرور غير متطابقتين.' : 'Passwords do not match.'
      );
      return;
    }

    this.isSubmitting.set(true);
    this.errorMessage.set(null);
    this.infoMessage.set(null);

    this.clientAuth.confirmPasswordReset({
      email: this.submittedEmail,
      resetToken: this.resetToken,
      newPassword,
      confirmPassword
    }).subscribe({
      next: (res) => {
        this.isSubmitting.set(false);
        this.resetToken = '';
        this.infoMessage.set(res.message);
        this.step.set('done');
      },
      error: (err) => {
        this.isSubmitting.set(false);
        this.errorMessage.set(
          err.error?.message ||
          (this.loc.isRtl() ? 'تعذر تغيير كلمة المرور. يرجى المحاولة مرة أخرى.' : 'Could not reset password. Please try again.')
        );
      }
    });
  }

  changeEmail(): void {
    this.clearCooldownTimer();
    this.errorMessage.set(null);
    this.infoMessage.set(null);
    this.otpForm.reset();
    this.step.set('email');
  }

  private startCooldown(seconds: number): void {
    this.clearCooldownTimer();
    this.resendCooldown.set(Math.max(1, seconds));
    this.timerHandle = setInterval(() => {
      const next = this.resendCooldown() - 1;
      if (next <= 0) {
        this.clearCooldownTimer();
        this.resendCooldown.set(0);
      } else {
        this.resendCooldown.set(next);
      }
    }, 1000);
  }

  private clearCooldownTimer(): void {
    if (this.timerHandle) {
      clearInterval(this.timerHandle);
      this.timerHandle = null;
    }
  }
}
