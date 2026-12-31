import { AbstractControl, ValidationErrors, Validators } from '@angular/forms';

/**
 * Converts Arabic-Indic (٠-٩) and Persian (۰-۹) digits to ASCII 0-9.
 */
export function toAsciiDigits(value: string): string {
  return value
    .replace(/[٠-٩]/g, d => String(d.charCodeAt(0) - 0x0660))
    .replace(/[۰-۹]/g, d => String(d.charCodeAt(0) - 0x06f0));
}

/**
 * Rejects empty or whitespace-only text values.
 */
export function nonWhitespaceValidator(control: AbstractControl): ValidationErrors | null {
  const raw = (control.value ?? '').toString();
  if (!raw.length) {
    return null;
  }
  return raw.trim().length > 0 ? null : { whitespace: true };
}

/**
 * Validates required phone numbers matching backend PhoneIdentifierHelper:
 * allows digits (including Arabic-Indic), +, spaces, -, (), max 32 chars, 7-20 digits.
 */
export function phoneValidator(control: AbstractControl): ValidationErrors | null {
  const raw = (control.value ?? '').toString().trim();
  if (!raw) {
    return null;
  }
  const ascii = toAsciiDigits(raw);
  if (ascii.length <= 32 && /^[+0-9\s\-()]+$/.test(ascii)) {
    const digits = ascii.replace(/\D/g, '');
    if (digits.length >= 7 && digits.length <= 20) {
      return null;
    }
  }
  return { invalidPhone: true };
}

/**
 * Validates optional phone numbers (passes when empty).
 */
export function optionalPhoneValidator(control: AbstractControl): ValidationErrors | null {
  const raw = (control.value ?? '').toString().trim();
  if (!raw) {
    return null;
  }
  return phoneValidator(control);
}

/**
 * Requires at least one Unicode/ASCII letter (matches backend RequireLetterPasswordValidator).
 */
export function requireLetterValidator(control: AbstractControl): ValidationErrors | null {
  const value = (control.value ?? '').toString();
  if (!value) {
    return null;
  }
  return /\p{L}/u.test(value) ? null : { requiresLetter: true };
}

/**
 * Accepts either a valid email address or a valid phone number.
 */
export function emailOrPhoneValidator(control: AbstractControl): ValidationErrors | null {
  const raw = (control.value ?? '').toString().trim();
  if (!raw) {
    return null;
  }
  if (raw.includes('@')) {
    return Validators.email(control);
  }
  return phoneValidator(control) ? { emailOrPhone: true } : null;
}
