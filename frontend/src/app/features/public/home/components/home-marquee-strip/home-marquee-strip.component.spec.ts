import { ComponentFixture, TestBed } from '@angular/core/testing';
import { provideHttpClient } from '@angular/common/http';
import { provideHttpClientTesting } from '@angular/common/http/testing';
import { HomeMarqueeStripComponent } from './home-marquee-strip.component';
import { LocalizationService } from '../../../../../core/services/localization.service';
import { SiteHeroService } from '../../../../../core/services/site-hero.service';

describe('HomeMarqueeStripComponent', () => {
  let fixture: ComponentFixture<HomeMarqueeStripComponent>;
  let locService: LocalizationService;
  let siteHero: SiteHeroService;

  beforeEach(async () => {
    localStorage.clear();
    await TestBed.configureTestingModule({
      imports: [HomeMarqueeStripComponent],
      providers: [provideHttpClient(), provideHttpClientTesting()]
    }).compileComponents();

    fixture = TestBed.createComponent(HomeMarqueeStripComponent);
    locService = TestBed.inject(LocalizationService);
    siteHero = TestBed.inject(SiteHeroService);
    fixture.detectChanges();
  });

  afterEach(() => {
    localStorage.clear();
  });

  it('should render nothing when empty and render two identical halves when items exist', () => {
    expect(fixture.nativeElement.querySelector('.features-marquee-strip')).toBeNull();

    siteHero.heroSettings.set({
      ...siteHero.heroSettings(),
      homeSectionsJson: JSON.stringify({
        featuresMarqueeEnabled: true,
        featuresMarqueeItems: [
          { textAr: 'سرعة فائقة', textEn: 'Blazing Fast' },
          { textAr: 'أمان عالي', textEn: 'High Security' }
        ]
      })
    });
    fixture.detectChanges();

    const halves = fixture.nativeElement.querySelectorAll('.marquee-half');
    expect(halves.length).toBe(2);
    expect(halves[0].textContent).toBe(halves[1].textContent);
    expect(fixture.nativeElement.querySelector('.features-marquee-strip')).toBeTruthy();
  });

  it('should display custom items in Arabic and English and hide when disabled', () => {
    siteHero.heroSettings.set({
      ...siteHero.heroSettings(),
      homeSectionsJson: JSON.stringify({
        featuresMarqueeEnabled: true,
        featuresMarqueeItems: [
          { textAr: 'سرعة فائقة', textEn: 'Blazing Fast' },
          { textAr: 'أمان عالي', textEn: 'High Security' }
        ]
      })
    });
    locService.setLanguage('ar');
    fixture.detectChanges();
    expect(fixture.nativeElement.textContent).toContain('سرعة فائقة');

    locService.setLanguage('en');
    fixture.detectChanges();
    expect(fixture.nativeElement.textContent).toContain('Blazing Fast');

    siteHero.heroSettings.set({
      ...siteHero.heroSettings(),
      homeSectionsJson: JSON.stringify({
        featuresMarqueeEnabled: false,
        featuresMarqueeItems: [{ textAr: 'سرعة فائقة', textEn: 'Blazing Fast' }]
      })
    });
    fixture.detectChanges();
    expect(fixture.nativeElement.querySelector('.features-marquee-strip')).toBeNull();
  });
});
