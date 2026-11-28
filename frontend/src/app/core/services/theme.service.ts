import { Injectable, signal, computed, effect } from '@angular/core';

export type ThemeMode = 'light' | 'dark';

const THEME_STORAGE_KEY = 'invox_theme_preference';

@Injectable({
  providedIn: 'root'
})
export class ThemeService {
  /**
   * Reactive signal representing the active theme ('light' or 'dark').
   */
  readonly currentTheme = signal<ThemeMode>(this.resolveInitialTheme());

  /**
   * Computed boolean convenience helper.
   */
  readonly isDarkMode = computed(() => this.currentTheme() === 'dark');

  constructor() {
    // Apply the active theme class and data-attribute to <html> immediately
    this.applyTheme(this.currentTheme());

    // Listen for OS system preference changes if user has not explicitly set a manual preference
    if (typeof window !== 'undefined' && window.matchMedia) {
      window.matchMedia('(prefers-color-scheme: dark)').addEventListener('change', (e) => {
        const stored = this.getStoredTheme();
        if (!stored) {
          this.setTheme(e.matches ? 'dark' : 'light', false);
        }
      });
    }
  }

  /**
   * Toggles between 'light' and 'dark' mode.
   */
  toggleTheme(): void {
    const nextTheme: ThemeMode = this.currentTheme() === 'dark' ? 'light' : 'dark';
    this.setTheme(nextTheme, true);
  }

  /**
   * Sets the theme explicitly.
   * @param theme 'light' | 'dark'
   * @param persist Whether to save in localStorage (default true)
   */
  setTheme(theme: ThemeMode, persist: boolean = true): void {
    this.currentTheme.set(theme);
    this.applyTheme(theme);

    if (persist && typeof window !== 'undefined' && window.localStorage) {
      try {
        localStorage.setItem(THEME_STORAGE_KEY, theme);
      } catch {
        // Storage quota / sandbox safety
      }
    }
  }

  private resolveInitialTheme(): ThemeMode {
    const stored = this.getStoredTheme();
    if (stored === 'dark' || stored === 'light') {
      return stored;
    }

    // Check system OS preference
    if (typeof window !== 'undefined' && window.matchMedia) {
      const prefersDark = window.matchMedia('(prefers-color-scheme: dark)').matches;
      if (prefersDark) {
        return 'dark';
      }
    }

    // Default to 'light' to preserve signature INVOX white-and-blue branding
    return 'light';
  }

  private getStoredTheme(): string | null {
    if (typeof window === 'undefined' || !window.localStorage) {
      return null;
    }
    try {
      return localStorage.getItem(THEME_STORAGE_KEY);
    } catch {
      return null;
    }
  }

  private applyTheme(theme: ThemeMode): void {
    if (typeof document === 'undefined') {
      return;
    }

    const root = document.documentElement;
    root.setAttribute('data-theme', theme);
    root.classList.remove('theme-light', 'theme-dark');
    root.classList.add(`theme-${theme}`);

    // Update browser theme-color meta tag if present
    const metaThemeColor = document.querySelector('meta[name="theme-color"]');
    if (metaThemeColor) {
      metaThemeColor.setAttribute('content', theme === 'dark' ? '#0C0D0F' : '#FFFFFF');
    }
  }
}
