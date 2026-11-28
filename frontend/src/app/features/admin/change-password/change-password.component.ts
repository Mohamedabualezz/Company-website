import { Component, inject, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormBuilder, ReactiveFormsModule, Validators, AbstractControl, ValidationErrors } from '@angular/forms';
import { Router } from '@angular/router';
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
  selector: 'app-change-password',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule],
  templateUrl: './change-password.component.html',
  styleUrl: './change-password.component.scss'
})
export class ChangePasswordComponent {
  private readonly fb = inject(FormBuilder);
  private readonly authService = inject(AdminAuthService);
  private readonly router = inject(Router);

  readonly isLoading = signal(false);
  readonly submitAttempted = signal(false);
  readonly errorMessage = signal<string | null>(null);

  readonly showCurrentPassword = signal(false);
  readonly showNewPassword = signal(false);
  readonly showConfirmPassword = signal(false);

  readonly founderUser = this.authService.currentUser;

  readonly passwordForm = this.fb.group({
    currentPassword: ['', [Validators.required]],
    newPassword: ['', [Validators.required, Validators.minLength(6)]],
    confirmNewPassword: ['', [Validators.required]]
  }, { validators: passwordsMatchValidator });

  toggleCurrentPassword(): void {
    this.showCurrentPassword.update(v => !v);
  }

  toggleNewPassword(): void {
    this.showNewPassword.update(v => !v);
  }

  toggleConfirmPassword(): void {
    this.showConfirmPassword.update(v => !v);
  }

  isFieldInvalid(fieldName: string): boolean {
    if (!this.submitAttempted()) return false;
    if (fieldName === 'confirmNewPassword' && this.passwordForm.errors?.['passwordMismatch']) {
      return true;
    }
    return !!this.passwordForm.get(fieldName)?.invalid;
  }

  onSubmit(): void {
    this.submitAttempted.set(true);
    if (this.passwordForm.invalid) {
      return;
    }

    this.isLoading.set(true);
    this.errorMessage.set(null);

    const { currentPassword, newPassword, confirmNewPassword } = this.passwordForm.getRawValue();

    this.authService.changeInitialPassword({
      currentPassword: currentPassword!,
      newPassword: newPassword!,
      confirmNewPassword: confirmNewPassword!
    }).subscribe({
      next: () => {
        this.isLoading.set(false);
        this.router.navigate(['/admin']);
      },
      error: (err) => {
        this.isLoading.set(false);
        if (err.status === 400) {
          if (err.error?.errors) {
            const errs = Object.values(err.error.errors).flat().join(' ');
            this.errorMessage.set(errs);
          } else if (err.error?.message) {
            this.errorMessage.set(err.error.message);
          } else {
            this.errorMessage.set('Password validation failed. Please check your credentials.');
          }
        } else if (err.status === 401) {
          this.errorMessage.set('Session expired or incorrect credentials. Please log in again.');
        } else {
          this.errorMessage.set('An unexpected error occurred while updating your password. Please try again.');
        }
      }
    });
  }

  onLogout(): void {
    this.authService.logout(true);
  }
}
