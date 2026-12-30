import { ComponentFixture, TestBed } from '@angular/core/testing';
import { provideHttpClient } from '@angular/common/http';
import { provideHttpClientTesting } from '@angular/common/http/testing';
import { HomeMethodologyComponent } from './home-methodology.component';

describe('HomeMethodologyComponent', () => {
  let fixture: ComponentFixture<HomeMethodologyComponent>;
  let component: HomeMethodologyComponent;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [HomeMethodologyComponent],
      providers: [provideHttpClient(), provideHttpClientTesting()]
    }).compileComponents();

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

  it('should switch active stage on click and update tabpanel aria linkage', () => {
    const tabs = fixture.nativeElement.querySelectorAll('[role="tab"]') as NodeListOf<HTMLButtonElement>;
    tabs[2].click();
    fixture.detectChanges();

    expect(component.activeIndex()).toBe(2);
    expect(tabs[2].getAttribute('aria-selected')).toBe('true');
    const panel = fixture.nativeElement.querySelector('[role="tabpanel"]') as HTMLElement;
    expect(panel.getAttribute('aria-labelledby')).toBe('methodology-tab-2');
    expect(panel.textContent).toContain('Development & Build');
    expect(panel.textContent).toContain('Stage 3 of 5');
    expect(component.progressPercent()).toBe(50);
  });

  it('should toggle auto-advance play/pause state and expose virtual cursor', () => {
    const cursor = fixture.nativeElement.querySelector('.virtual-cursor');
    expect(cursor).toBeTruthy();

    const toggle = fixture.nativeElement.querySelector('.autoplay-toggle') as HTMLButtonElement;
    expect(component.isAutoPlaying()).toBe(true);
    toggle.click();
    fixture.detectChanges();
    expect(component.isAutoPlaying()).toBe(false);
    expect(component.showVirtualCursor()).toBe(false);
  });

  it('should compute cursor offset percentages for each step', () => {
    expect(component.cursorOffsetPercent()).toBe(10);
    component.selectStage(2);
    expect(component.cursorOffsetPercent()).toBe(50);
    component.selectStage(4);
    expect(component.cursorOffsetPercent()).toBe(90);
  });

  it('should support keyboard arrow navigation across tabs', () => {
    const event = new KeyboardEvent('keydown', { key: 'ArrowRight' });
    component.onTabKeydown(event, 0);
    expect(component.activeIndex()).toBe(1);

    const endEvent = new KeyboardEvent('keydown', { key: 'End' });
    component.onTabKeydown(endEvent, 1);
    expect(component.activeIndex()).toBe(4);
  });
});
