import { ComponentFixture, TestBed } from '@angular/core/testing';
import { provideRouter } from '@angular/router';
import { provideHttpClient } from '@angular/common/http';
import { provideHttpClientTesting, HttpTestingController } from '@angular/common/http/testing';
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

  it('should ignore stale localStorage hero cache and remain empty until live settings arrive', async () => {
    localStorage.setItem(
      'invox_hero_settings_v1',
      JSON.stringify({ backgroundImageUrl: 'https://cdn.example.com/uploads/hero/cached-hero.webp', titleEn: 'Stale Title' })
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
    expect(cachedFixture.nativeElement.querySelector('.invox-hero-heading')).toBeNull();
    expect(localStorage.getItem('invox_hero_settings_v1')).toBeNull();
  });

  it('should keep hero background empty when API fails (no default fallback image)', () => {
    const httpTesting = TestBed.inject(HttpTestingController);
    const req = httpTesting.expectOne(r => r.url.includes('/api/site-settings/hero'));
    req.flush('Server Error', { status: 500, statusText: 'Internal Server Error' });
    fixture.detectChanges();
    const stage = fixture.nativeElement.querySelector('.invox-hero-stage') as HTMLElement;
    expect(stage.style.backgroundImage).toBe('none');
    httpTesting.verify();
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

    vidFixture.componentInstance.onVideoReady();
    vidFixture.detectChanges();
    expect(vidFixture.componentInstance.videoReady()).toBe(true);

    // Re-applying settings with the same video URL must not reset videoReady
    siteHero.heroSettings.set({ ...siteHero.heroSettings() });
    vidFixture.detectChanges();
    expect(vidFixture.componentInstance.videoReady()).toBe(true);

    vidFixture.componentInstance.onVideoError();
    vidFixture.detectChanges();
    expect(vidFixture.nativeElement.querySelector('video.invox-hero-video')).toBeNull();
    expect(stage.style.backgroundImage).toContain('old-poster.webp');
  });

  it('should create the cleaned home hero component', () => {
    expect(component).toBeTruthy();
  });

  it('should render hero fields only when saved values exist and hide them when empty', () => {
    const compiled = fixture.nativeElement as HTMLElement;
    expect(compiled.querySelector('.invox-hero-stage')).toBeTruthy();
    expect(compiled.querySelector('.invox-hero-heading')).toBeNull();
    expect(compiled.querySelector('.invox-hero-lead')).toBeNull();
    expect(compiled.querySelector('.invox-hero-bottom-actions')).toBeNull();

    component.siteHero.heroSettings.set({
      ...component.siteHero.heroSettings(),
      titleAr: 'عنوان تجريبي',
      titleEn: 'Test Hero Title',
      subtitleAr: 'وصف تجريبي قصير للموقع',
      subtitleEn: 'Short test hero subtitle text',
      primaryCtaAr: 'ابدأ',
      primaryCtaEn: 'Start',
      secondaryCtaAr: 'أعمالنا',
      secondaryCtaEn: 'Work',
      homeSectionsJson: JSON.stringify({
        heroMicrocopyAr: 'رد خلال 24 ساعة',
        heroMicrocopyEn: 'Reply within 24h'
      })
    });
    fixture.detectChanges();

    expect(compiled.querySelector('.invox-hero-shell')).toBeTruthy();
    expect(compiled.querySelector('.invox-hero-pitch')).toBeTruthy();
    expect(compiled.querySelector('.invox-hero-heading')).toBeTruthy();
    expect(compiled.querySelector('.invox-hero-lead')).toBeTruthy();
    expect(compiled.querySelector('.invox-hero-btn-primary')).toBeTruthy();
    const secondaryBtn = compiled.querySelector('.invox-hero-btn-secondary') as HTMLAnchorElement;
    expect(secondaryBtn).toBeTruthy();
    expect(secondaryBtn.getAttribute('href')).toContain('/projects');
    expect(secondaryBtn.textContent?.trim()).toBeTruthy();

    expect(compiled.querySelectorAll('.invox-guarantee-card').length).toBe(0);
    expect(compiled.querySelector('.invox-hero-badge')).toBeNull();
    expect(compiled.querySelector('.invox-hero-heading')?.getAttribute('aria-label')?.trim()).toBeTruthy();
    expect(compiled.querySelector('.invox-typing-cursor')).toBeTruthy();
    expect(compiled.querySelector('.invox-hero-microcopy')?.textContent?.trim()).toBeTruthy();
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

  it('should show hero hanging zigzag notification with custom color when enabled and hide when disabled', () => {
    const compiled = fixture.nativeElement as HTMLElement;
    expect(compiled.querySelector('.invox-hero-hanging-slot')).toBeNull();

    const siteHero = component.siteHero;
    siteHero.heroSettings.set({
      ...siteHero.heroSettings(),
      homeSectionsJson: JSON.stringify({
        heroBannerEnabled: true,
        heroBannerTextAr: 'خصم خاص 20%',
        heroBannerTextEn: '20% Special Offer',
        heroBannerColor: '#FDE047'
      })
    });
    locService.setLanguage('ar');
    fixture.detectChanges();

    const banner = compiled.querySelector('.invox-hero-hanging-slot') as HTMLElement;
    expect(banner).toBeTruthy();
    expect(banner.querySelector('.invox-hanging-rope')).toBeTruthy();
    expect(banner.querySelector('.invox-rope-tie')).toBeTruthy();
    expect(banner.querySelectorAll('.zigzag-edge').length).toBe(4);
    expect(banner.querySelector('.invox-hanging-inner')).toBeTruthy();
    expect(banner.querySelector('.invox-hanging-icon')).toBeNull();
    expect(banner.textContent).toContain('خصم خاص 20%');
    expect(banner.classList.contains('is-light-bg')).toBe(true);
    expect(banner.style.getPropertyValue('--hero-banner-bg').toLowerCase()).toBe('#fde047');

    locService.setLanguage('en');
    fixture.detectChanges();
    expect(banner.textContent).toContain('20% Special Offer');
  });
});
