import { ComponentFixture, TestBed } from '@angular/core/testing';
import { provideHttpClient } from '@angular/common/http';
import { provideHttpClientTesting } from '@angular/common/http/testing';
import { HomeMethodologyComponent } from './home-methodology.component';
import { SiteHeroService } from '../../../../../core/services/site-hero.service';

describe('HomeMethodologyComponent', () => {
  let fixture: ComponentFixture<HomeMethodologyComponent>;
  let component: HomeMethodologyComponent;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [HomeMethodologyComponent],
      providers: [provideHttpClient(), provideHttpClientTesting()]
    }).compileComponents();

    const siteHero = TestBed.inject(SiteHeroService);
    siteHero.heroSettings.set({
      ...siteHero.heroSettings(),
      homeSectionsJson: JSON.stringify({
        methodologyStages: ['01', '02', '03', '04', '05'].map(step => ({
          step,
          phaseAr: `مرحلة ${step}`,
          phaseEn: `Stage ${step}`,
          titleAr: `عنوان ${step}`,
          titleEn: `Title ${step}`,
          descAr: `وصف ${step}`,
          descEn: `Desc ${step}`,
          deliverableAr: `مخرج ${step}`,
          deliverableEn: `Deliverable ${step}`,
          calloutAr: `ملاحظة ${step}`,
          calloutEn: `Callout ${step}`,
          deliverableIcon: 'doc',
          calloutIcon: 'target'
        }))
      })
    });

    fixture = TestBed.createComponent(HomeMethodologyComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should render 5 stepper tabs with stage 01 active by default', () => {
    const tabs = fixture.nativeElement.querySelectorAll('[role="tab"]') as NodeListOf<HTMLButtonElement>;
    expect(tabs.length).toBe(5);
    expect(tabs[0].getAttribute('aria-selected')).toBe('true');
    expect(tabs[1].getAttribute('aria-selected')).toBe('false');
  });

  it('should switch active stage on click and update tabpanel aria linkage with flip animation', () => {
    const tabs = fixture.nativeElement.querySelectorAll('[role="tab"]') as NodeListOf<HTMLButtonElement>;
    tabs[2].click();
    fixture.detectChanges();

    expect(component.activeIndex()).toBe(2);
    expect(component.flipToggle()).toBe(1);
    expect(tabs[2].getAttribute('aria-selected')).toBe('true');
    const panel = fixture.nativeElement.querySelector('[role="tabpanel"]') as HTMLElement;
    expect(panel.getAttribute('aria-labelledby')).toBe('methodology-tab-2');
    expect(component.progressPercent()).toBe(50);
  });

  it('should keep switching manual without auto-play toggle or virtual cursor', () => {
    expect(fixture.nativeElement.querySelector('.virtual-cursor')).toBeNull();
    expect(fixture.nativeElement.querySelector('.autoplay-toggle')).toBeNull();
    expect(fixture.nativeElement.querySelector('.panel-progress-track')).toBeNull();
  });

  it('should support keyboard arrow navigation across tabs', () => {
    const isRtl = component.loc.isRtl();
    const forwardKey = isRtl ? 'ArrowLeft' : 'ArrowRight';
    const event = new KeyboardEvent('keydown', { key: forwardKey });
    component.onTabKeydown(event, 0);
    expect(component.activeIndex()).toBe(1);

    const endEvent = new KeyboardEvent('keydown', { key: 'End' });
    component.onTabKeydown(endEvent, 1);
    expect(component.activeIndex()).toBe(4);
  });
});
