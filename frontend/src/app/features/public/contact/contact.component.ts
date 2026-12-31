import { Component, signal, inject, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ReactiveFormsModule, FormBuilder, FormGroup, Validators } from '@angular/forms';
import { nonWhitespaceValidator, optionalPhoneValidator } from '../../../core/validators/form-validators';
import { RouterLink, ActivatedRoute } from '@angular/router';
import { ContactService } from '../../../core/services/contact.service';
import { LocalizationService } from '../../../core/services/localization.service';
import { SiteContactService } from '../../../core/services/site-contact.service';
import { SiteHeroService } from '../../../core/services/site-hero.service';

@Component({
  selector: 'app-contact',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule, RouterLink],
  templateUrl: './contact.component.html',
  styleUrl: './contact.component.scss'
})
export class ContactComponent implements OnInit {
  private readonly fb = inject(FormBuilder);
  private readonly contactService = inject(ContactService);
  private readonly route = inject(ActivatedRoute);
  readonly loc = inject(LocalizationService);
  readonly siteContact = inject(SiteContactService);
  readonly siteHero = inject(SiteHeroService);

  contactForm: FormGroup;
  isSubmitting = signal(false);
  isSubmitted = signal(false);
  submitAttempted = signal(false);
  submitError = signal<string | null>(null);

  constructor() {
    this.contactForm = this.fb.group({
      fullName: ['', [Validators.required, nonWhitespaceValidator, Validators.minLength(2)]],
      email: ['', [Validators.required, Validators.email]],
      phone: ['', [optionalPhoneValidator]],
      subject: ['', [Validators.required, nonWhitespaceValidator, Validators.minLength(3), Validators.maxLength(256)]],
      message: ['', [Validators.required, nonWhitespaceValidator, Validators.minLength(10), Validators.maxLength(2000)]]
    });
  }

  ngOnInit(): void {
    this.siteContact.ensureLoaded();
    this.siteHero.ensureLoaded();
    this.route.fragment.subscribe(fragment => {
      if (fragment === 'consultation' && typeof document !== 'undefined') {
        setTimeout(() => {
          const el = document.getElementById('consultation');
          if (el) {
            el.scrollIntoView({ behavior: 'smooth', block: 'center' });
          }
        }, 100);
      }
    });
  }

  isFieldInvalid(fieldName: string): boolean {
    return this.submitAttempted() && !!this.contactForm.get(fieldName)?.invalid;
  }

  onSubmit(): void {
    this.submitAttempted.set(true);
    if (this.contactForm.invalid) {
      return;
    }

    if (this.isSubmitting()) {
      return;
    }

    this.isSubmitting.set(true);
    this.submitError.set(null);

    const formValues = this.contactForm.value;
    const payload = {
      fullName: formValues.fullName.trim(),
      email: formValues.email.trim(),
      phone: formValues.phone ? formValues.phone.trim() : null,
      subject: formValues.subject.trim(),
      message: formValues.message.trim()
    };

    this.contactService.sendMessage(payload).subscribe({
      next: () => {
        this.isSubmitting.set(false);
        this.isSubmitted.set(true);
        this.submitAttempted.set(false);
        this.submitError.set(null);
        this.contactForm.reset();
      },
      error: (err: Error) => {
        this.isSubmitting.set(false);
        this.submitError.set(err.message || 'Failed to transmit message. Please verify your connection.');
      }
    });
  }

  resetForm(): void {
    this.isSubmitted.set(false);
    this.submitAttempted.set(false);
    this.submitError.set(null);
    this.contactForm.reset();
  }
}
