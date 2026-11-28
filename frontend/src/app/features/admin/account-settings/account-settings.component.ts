import { Component, inject, signal, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormBuilder, ReactiveFormsModule, Validators, AbstractControl, ValidationErrors } from '@angular/forms';
import { AdminAuthService } from '../../../core/services/admin-auth.service';

export function passwordsMatchValidator(control: AbstractControl): ValidationErrors | null {
  const newPassword = control.get('newPassword')?.value;
  const confirmNewPassword = control.get('confirmNewPassword')?.value;
  if (newPassword && confirmNewPassword && newPassword !== confirmNewPassword) {
    return { passwordMismatch: true };
  }
  return null;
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
  readonly authService = inject(AdminAuthService);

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

  readonly profileForm = this.fb.group({
    fullName: ['', [Validators.required, Validators.minLength(2), Validators.maxLength(100)]]
  });

  readonly passwordForm = this.fb.group({
    currentPassword: ['', [Validators.required]],
    newPassword: ['', [Validators.required, Validators.minLength(6)]],
    confirmNewPassword: ['', [Validators.required]]
  }, { validators: passwordsMatchValidator });

  readonly emailForm = this.fb.group({
    newEmail: ['', [Validators.required, Validators.email]],
    currentPassword: ['', [Validators.required]]
  });

  ngOnInit(): void {
    const user = this.currentUser();
    if (user) {
      this.profileForm.patchValue({ fullName: user.fullName });
    }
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

  onUpdateProfile(): void {
    this.profileSubmitAttempted.set(true);
    if (this.profileForm.invalid) {
      return;
    }

    this.isSavingProfile.set(true);
    this.profileSuccess.set(null);
    this.profileError.set(null);

    const { fullName } = this.profileForm.getRawValue();

    this.authService.updateProfile({ fullName: fullName! }).subscribe({
      next: () => {
        this.isSavingProfile.set(false);
        this.profileSubmitAttempted.set(false);
        this.profileSuccess.set('Profile name successfully updated.');
        setTimeout(() => this.profileSuccess.set(null), 5000);
      },
      error: (err) => {
        this.isSavingProfile.set(false);
        this.profileError.set(err.error?.message || 'Unable to update profile name. Please try again.');
      }
    });
  }

  onChangePassword(): void {
    this.passwordSubmitAttempted.set(true);
    if (this.passwordForm.invalid) {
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
        this.passwordSuccess.set('Password successfully changed. Your active session has been renewed.');
        this.passwordForm.reset();
        setTimeout(() => this.passwordSuccess.set(null), 6000);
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
            this.passwordError.set('Incorrect current password or invalid new password format.');
          }
        } else {
          this.passwordError.set('Failed to update password. Please check your credentials.');
        }
      }
    });
  }

  onChangeEmail(): void {
    this.emailSubmitAttempted.set(true);
    if (this.emailForm.invalid) {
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
        this.emailSuccess.set(`Email address successfully updated to ${newEmail}. Session updated.`);
        this.emailForm.reset();
        setTimeout(() => this.emailSuccess.set(null), 6000);
      },
      error: (err) => {
        this.isSavingEmail.set(false);
        if (err.status === 400) {
          this.emailError.set(err.error?.message || 'The specified email address is invalid or already in use.');
        } else {
          this.emailError.set('Failed to update email address. Please verify your password and try again.');
        }
      }
    });
  }
}
