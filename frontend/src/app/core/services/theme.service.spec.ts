import { TestBed } from '@angular/core/testing';
import { ThemeService } from './theme.service';

describe('ThemeService', () => {
  let service: ThemeService;

  beforeEach(() => {
    localStorage.clear();
    document.documentElement.removeAttribute('data-theme');
    document.documentElement.classList.remove('theme-light', 'theme-dark');

    TestBed.configureTestingModule({
      providers: [ThemeService]
    });

    service = TestBed.inject(ThemeService);
  });

  afterEach(() => {
    localStorage.clear();
    document.documentElement.removeAttribute('data-theme');
    document.documentElement.classList.remove('theme-light', 'theme-dark');
  });

  it('should be created and default to light theme if no preference stored', () => {
    expect(service).toBeTruthy();
    expect(service.currentTheme()).toBe('light');
    expect(service.isDarkMode()).toBe(false);
    expect(document.documentElement.getAttribute('data-theme')).toBe('light');
    expect(document.documentElement.classList.contains('theme-light')).toBe(true);
  });

  it('should toggle from light to dark and persist to localStorage', () => {
    service.setTheme('light');
    expect(service.isDarkMode()).toBe(false);

    service.toggleTheme();

    expect(service.currentTheme()).toBe('dark');
    expect(service.isDarkMode()).toBe(true);
    expect(localStorage.getItem('invox_theme_preference')).toBe('dark');
    expect(document.documentElement.getAttribute('data-theme')).toBe('dark');
    expect(document.documentElement.classList.contains('theme-dark')).toBe(true);
  });

  it('should toggle from dark back to light and persist to localStorage', () => {
    service.setTheme('dark');
    expect(service.isDarkMode()).toBe(true);

    service.toggleTheme();

    expect(service.currentTheme()).toBe('light');
    expect(service.isDarkMode()).toBe(false);
    expect(localStorage.getItem('invox_theme_preference')).toBe('light');
    expect(document.documentElement.getAttribute('data-theme')).toBe('light');
    expect(document.documentElement.classList.contains('theme-light')).toBe(true);
  });

  it('should explicitly set theme without persistence when specified', () => {
    service.setTheme('dark', false);

    expect(service.currentTheme()).toBe('dark');
    expect(document.documentElement.getAttribute('data-theme')).toBe('dark');
    expect(localStorage.getItem('invox_theme_preference')).toBeNull();
  });
});
