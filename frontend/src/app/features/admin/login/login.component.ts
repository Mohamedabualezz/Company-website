import { Component, inject, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { Router, ActivatedRoute, RouterLink } from '@angular/router';
import { AdminAuthService } from '../../../core/services/admin-auth.service';

@Component({
  selector: 'app-admin-login',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule, RouterLink],
  templateUrl: './login.component.html',
  styleUrl: './login.component.scss'
})
export class LoginComponent {
  private readonly fb = inject(FormBuilder);
  private readonly authService = inject(AdminAuthService);
  private readonly router = inject(Router);
  private readonly route = inject(ActivatedRoute);

  readonly isLoading = signal(false);
  readonly submitAttempted = signal(false);
  readonly errorMessage = signal<string | null>(null);

  readonly loginForm = this.fb.group({
    email: ['', [Validators.required, Validators.email]],
    password: ['', [Validators.required, Validators.minLength(6)]]
  });

  isFieldInvalid(fieldName: string): boolean {
    return this.submitAttempted() && !!this.loginForm.get(fieldName)?.invalid;
  }

  onSubmit(): void {
    this.submitAttempted.set(true);
    if (this.loginForm.invalid) {
      return;
    }

    this.isLoading.set(true);
    this.errorMessage.set(null);

    const { email, password } = this.loginForm.getRawValue();

    // Normalize accidental .cim typos to .com
    let cleanEmail = email ? email.trim() : '';
    if (cleanEmail.toLowerCase().endsWith('.cim')) {
      cleanEmail = cleanEmail.slice(0, -4) + '.com';
    }

    this.authService.login({ email: cleanEmail, password: password! }).subscribe({
      next: () => {
        this.isLoading.set(false);
        const rawReturnUrl = this.route.snapshot.queryParamMap.get('returnUrl') || '/admin';
        const safeReturnUrl = rawReturnUrl.startsWith('/admin') && !rawReturnUrl.startsWith('//') ? rawReturnUrl : '/admin';
        this.router.navigateByUrl(safeReturnUrl);
      },
      error: (err) => {
        this.isLoading.set(false);
        if (err.status === 401) {
          this.errorMessage.set(err.error?.message || 'Invalid email or password.');
        } else if (err.status === 400) {
          this.errorMessage.set('Please check your input and try again.');
        } else {
          this.errorMessage.set('Unable to connect to authentication service. Please verify your connection.');
        }
      }
    });
  }
}
