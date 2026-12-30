import { ComponentFixture, TestBed } from '@angular/core/testing';
import { provideRouter } from '@angular/router';
import { provideHttpClient } from '@angular/common/http';
import { provideHttpClientTesting } from '@angular/common/http/testing';
import { HomeHeroComponent } from './home-hero.component';
import { LocalizationService } from '../../../../../core/services/localization.service';
import { ThemeService } from '../../../../../core/services/theme.service';

describe('HomeHeroComponent', () => {
  let component: HomeHeroComponent;
  let fixture: ComponentFixture<HomeHeroComponent>;
  let locService: LocalizationService;
  let themeService: ThemeService;

  beforeEach(async () => {
    localStorage.clear();
    await TestBed.configureTestingModule({
      imports: [HomeHeroComponent],
      providers: [provideRouter([]), provideHttpClient(), provideHttpClientTesting()]
    }).compileComponents();

    fixture = TestBed.createComponent(HomeHeroComponent);
    component = fixture.componentInstance;
    locService = TestBed.inject(LocalizationService);
    themeService = TestBed.inject(ThemeService);
    fixture.detectChanges();
  });

  afterEach(() => {
    localStorage.clear();
  });

  it('should not render the fallback hero image before settings are loaded', () => {
    const compiled = fixture.nativeElement as HTMLElement;
    const stage = compiled.querySelector('.invox-hero-stage') as HTMLElement;
    expect(stage.style.backgroundImage).toBe('none');
  });

  it('should not flash stale cached hero background image before live settings arrive', async () => {
    localStorage.setItem(
      'invox_hero_settings_v1',
      JSON.stringify({ backgroundImageUrl: 'https://cdn.example.com/uploads/hero/old-hero.webp' })
    );
    TestBed.resetTestingModule();
    await TestBed.configureTestingModule({
      imports: [HomeHeroComponent],
      providers: [provideRouter([]), provideHttpClient(), provideHttpClientTesting()]
    }).compileComponents();
    const cachedFixture = TestBed.createComponent(HomeHeroComponent);
    cachedFixture.detectChanges();
    const stage = cachedFixture.nativeElement.querySelector('.invox-hero-stage') as HTMLElement;
    expect(stage.style.backgroundImage).toBe('none');
  });

  it('should render background video without flashing old image and fall back on error', async () => {
    TestBed.resetTestingModule();
    await TestBed.configureTestingModule({
      imports: [HomeHeroComponent],
      providers: [provideRouter([]), provideHttpClient(), provideHttpClientTesting()]
    }).compileComponents();

    const vidFixture = TestBed.createComponent(HomeHeroComponent);
    const siteHero = vidFixture.componentInstance.siteHero;
    siteHero.heroSettings.set({
      ...siteHero.heroSettings(),
      backgroundImageUrl: 'https://cdn.example.com/uploads/hero/old-poster.webp',
      backgroundVideoUrl: 'https://cdn.example.com/uploads/hero/loop.mp4'
    });
    siteHero.hasBackgroundReady.set(true);
    vidFixture.detectChanges();

    const stage = vidFixture.nativeElement.querySelector('.invox-hero-stage') as HTMLElement;
    expect(stage.style.backgroundImage).toBe('none');

    const videoEl = vidFixture.nativeElement.querySelector('video.invox-hero-video') as HTMLVideoElement;
    expect(videoEl).toBeTruthy();
    expect(videoEl.getAttribute('src')).toBe('https://cdn.example.com/uploads/hero/loop.mp4');
    expect(videoEl.getAttribute('poster')).toBeNull();
    expect(videoEl.muted).toBe(true);
    expect(videoEl.volume).toBe(0);

    // Enforces mute if browser or script attempts to unmute
    videoEl.muted = false;
    videoEl.volume = 1;
    videoEl.dispatchEvent(new Event('volumechange'));
    expect(videoEl.muted).toBe(true);
    expect(videoEl.volume).toBe(0);

    vidFixture.componentInstance.onVideoError();
    vidFixture.detectChanges();
    expect(vidFixture.nativeElement.querySelector('video.invox-hero-video')).toBeNull();
    expect(stage.style.backgroundImage).toContain('old-poster.webp');
  });

  it('should create the cleaned home hero component', () => {
    expect(component).toBeTruthy();
  });

  it('should render the clean hero section layout, pitch, and guarantees', () => {
    const compiled = fixture.nativeElement as HTMLElement;
    expect(compiled.querySelector('.invox-hero-stage')).toBeTruthy();
    expect(compiled.querySelector('.invox-hero-shell')).toBeTruthy();
    expect(compiled.querySelector('.invox-hero-pitch')).toBeTruthy();
    expect(compiled.querySelector('.invox-hero-heading')).toBeTruthy();
    expect(compiled.querySelector('.invox-hero-lead')).toBeTruthy();
    expect(compiled.querySelector('.invox-hero-btn-primary')).toBeTruthy();
    const secondaryBtn = compiled.querySelector('.invox-hero-btn-secondary') as HTMLAnchorElement;
    expect(secondaryBtn).toBeTruthy();
    expect(secondaryBtn.getAttribute('href')).toContain('/projects');
    expect(secondaryBtn.textContent).toContain('View Our Projects');

    const guaranteeCards = compiled.querySelectorAll('.invox-guarantee-card');
    expect(guaranteeCards.length).toBe(4);

    // Eyebrow badge removed, typewriter headline reserves full text, and micro-copy is visible
    expect(compiled.querySelector('.invox-hero-badge')).toBeNull();
    const heading = compiled.querySelector('.invox-hero-heading');
    expect(heading?.getAttribute('aria-label')?.trim()).toBeTruthy();
    expect(compiled.querySelector('.invox-typing-cursor')).toBeTruthy();
    expect(compiled.querySelector('.invox-hero-microcopy')?.textContent).toContain('Free consultation');
  });

  it('should confirm the laptop visual asset and old CSS showcase are deleted', () => {
    const compiled = fixture.nativeElement as HTMLElement;
    expect(compiled.querySelector('.invox-laptop-image')).toBeNull();
    expect(compiled.querySelector('.invox-hero-visual')).toBeNull();
    expect(compiled.querySelector('.invox-hero-showcase')).toBeNull();
    expect(compiled.querySelector('.invox-laptop-device')).toBeNull();
    expect(compiled.querySelector('.invox-laptop-screen')).toBeNull();
    expect(compiled.querySelector('.invox-screen-workspace')).toBeNull();
    expect(compiled.querySelector('.invox-laptop-deck')).toBeNull();
    expect(compiled.querySelector('.invox-device-ground-shadow')).toBeNull();
  });

  it('should support Arabic RTL mode and adapt direction naturally', () => {
    locService.setLanguage('ar');
    fixture.detectChanges();
    const compiled = fixture.nativeElement as HTMLElement;
    const stage = compiled.querySelector('.invox-hero-stage');
    expect(stage?.getAttribute('aria-label')).toBe('القسم الرئيسي - إنفوكس');

    // Switch back to English
    locService.setLanguage('en');
    fixture.detectChanges();
    expect(stage?.getAttribute('aria-label')).toBe('Home Hero Section - INVOX');
  });
});
