import { ComponentFixture, TestBed } from '@angular/core/testing';
import { provideRouter } from '@angular/router';
import { provideHttpClient } from '@angular/common/http';
import { HeaderComponent } from './header.component';
import { ThemeService } from '../../../core/services/theme.service';
import { LocalizationService } from '../../../core/services/localization.service';

describe('HeaderComponent', () => {
  let component: HeaderComponent;
  let fixture: ComponentFixture<HeaderComponent>;
  let themeService: ThemeService;
  let locService: LocalizationService;

  beforeEach(async () => {
    localStorage.clear();
    await TestBed.configureTestingModule({
      imports: [HeaderComponent],
      providers: [
        provideRouter([]),
        provideHttpClient(),
        ThemeService,
        LocalizationService
      ]
    }).compileComponents();

    fixture = TestBed.createComponent(HeaderComponent);
    component = fixture.componentInstance;
    themeService = TestBed.inject(ThemeService);
    locService = TestBed.inject(LocalizationService);
    fixture.detectChanges();
  });

  afterEach(() => {
    localStorage.clear();
  });

  it('should create the header component', () => {
    expect(component).toBeTruthy();
  });

  it('should toggle theme when toggleTheme is called', () => {
    expect(themeService.isDarkMode()).toBe(false);

    component.toggleTheme();
    expect(themeService.isDarkMode()).toBe(true);

    component.toggleTheme();
    expect(themeService.isDarkMode()).toBe(false);
  });

  it('should toggle mobile menu open and closed', () => {
    expect(component.isMobileMenuOpen()).toBe(false);

    component.toggleMobileMenu();
    expect(component.isMobileMenuOpen()).toBe(true);

    component.closeMobileMenu();
    expect(component.isMobileMenuOpen()).toBe(false);
  });

  it('should render theme switch button in header', () => {
    const compiled = fixture.nativeElement as HTMLElement;
    const themeBtn = compiled.querySelector('.theme-switch-btn');
    expect(themeBtn).toBeTruthy();
  });

  it('should render the brand logo image with accessible alt text linking to homepage', () => {
    const compiled = fixture.nativeElement as HTMLElement;
    const logoImg = compiled.querySelector('.brand-logo-img') as HTMLImageElement;
    expect(logoImg).toBeTruthy();
    expect(logoImg.getAttribute('alt')).toBe('INVOX Software Company Logo');
    expect(logoImg.getAttribute('src')).toBe('assets/images/logo/invox-logo.png');
    const logoLink = compiled.querySelector('.brand-logo') as HTMLAnchorElement;
    expect(logoLink).toBeTruthy();
    expect(logoLink.getAttribute('routerLink')).toBe('/');
  });

  it('should close mobile menu and scroll to top when onLogoClick is called', () => {
    component.toggleMobileMenu();
    expect(component.isMobileMenuOpen()).toBe(true);

    component.onLogoClick();
    expect(component.isMobileMenuOpen()).toBe(false);
  });

  it('should lock and unlock document scrolling when mobile menu opens and closes', () => {
    expect(document.body.classList.contains('invox-scroll-locked')).toBe(false);
    expect(document.documentElement.classList.contains('invox-scroll-locked')).toBe(false);

    component.toggleMobileMenu();
    fixture.detectChanges();
    expect(document.body.classList.contains('invox-scroll-locked')).toBe(true);
    expect(document.documentElement.classList.contains('invox-scroll-locked')).toBe(true);
    expect(document.querySelector('.mobile-drawer[data-scroll-lock-allow]')).toBeTruthy();

    component.onEscapeKey();
    fixture.detectChanges();
    expect(component.isMobileMenuOpen()).toBe(false);
    expect(document.body.classList.contains('invox-scroll-locked')).toBe(false);
    expect(document.documentElement.classList.contains('invox-scroll-locked')).toBe(false);

    component.toggleMobileMenu();
    expect(document.body.classList.contains('invox-scroll-locked')).toBe(true);
    component.ngOnDestroy();
    expect(document.body.classList.contains('invox-scroll-locked')).toBe(false);
  });
});
