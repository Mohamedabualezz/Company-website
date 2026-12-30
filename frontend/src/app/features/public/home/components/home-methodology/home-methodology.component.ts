import {
  Component,
  AfterViewInit,
  DestroyRef,
  ElementRef,
  OnInit,
  ViewChild,
  computed,
  inject,
  signal
} from '@angular/core';
import { CommonModule } from '@angular/common';
import { LocalizationService } from '../../../../../core/services/localization.service';
import { SiteHeroService } from '../../../../../core/services/site-hero.service';

export interface MethodologyStage {
  step: string;
  phaseEn: string;
  phaseAr: string;
  titleEn: string;
  titleAr: string;
  descEn: string;
  descAr: string;
  deliverableEn: string;
  deliverableAr: string;
  calloutEn: string;
  calloutAr: string;
  deliverableIcon: 'doc' | 'layout' | 'code' | 'rocket' | 'chart';
  calloutIcon: 'target' | 'pen' | 'code' | 'flask' | 'trending';
}

const AUTO_ADVANCE_MS = 3200;
const CURSOR_GLIDE_MS = 560;
const CLICK_PULSE_MS = 380;

@Component({
  selector: 'app-home-methodology',
  standalone: true,
  imports: [CommonModule],
  templateUrl: './home-methodology.component.html',
  styleUrl: './home-methodology.component.scss'
})
export class HomeMethodologyComponent implements OnInit, AfterViewInit {
  readonly loc = inject(LocalizationService);
  readonly siteHero = inject(SiteHeroService);
  private readonly destroyRef = inject(DestroyRef);

  @ViewChild('sectionEl') sectionEl?: ElementRef<HTMLElement>;

  readonly activeIndex = signal<number>(0);
  readonly cursorIndex = signal<number>(0);
  readonly isCursorClicking = signal<boolean>(false);
  readonly flipToggle = signal<number>(0);
  readonly transitionDir = signal<'next' | 'prev'>('next');
  readonly isRevealed = signal<boolean>(false);
  readonly isAutoPlaying = signal<boolean>(true);
  readonly isHovered = signal<boolean>(false);
  readonly autoCycleKey = signal<number>(0);

  readonly stages = computed(() => this.siteHero.homeSections().methodologyStages);
  readonly activeStage = computed(() => this.stages()[this.activeIndex()] ?? this.stages()[0]);
  readonly progressPercent = computed(() => {
    const count = this.stages().length;
    if (count <= 1) return 100;
    return Math.round((this.activeIndex() / (count - 1)) * 100);
  });

  // Center position (percentage) of each step column inside a 5-column grid (10%, 30%, 50%, 70%, 90%)
  readonly cursorOffsetPercent = computed(() => 10 + this.cursorIndex() * 20);
  readonly isTimerRunning = computed(() => this.isAutoPlaying() && !this.isHovered() && this.isRevealed());
  readonly showVirtualCursor = computed(() => this.isAutoPlaying() && !this.isHovered() && this.isRevealed() && !this.reducedMotion);

  private observer: IntersectionObserver | null = null;
  private autoTimer: ReturnType<typeof setInterval> | null = null;
  private glideTimeout: ReturnType<typeof setTimeout> | null = null;
  private clickTimeout: ReturnType<typeof setTimeout> | null = null;
  private reducedMotion = false;

  constructor() {
    this.destroyRef.onDestroy(() => {
      this.observer?.disconnect();
      this.observer = null;
      this.stopAllTimers();
    });
  }

  ngOnInit(): void {
    this.siteHero.ensureLoaded();
    this.reducedMotion =
      typeof window !== 'undefined' &&
      typeof window.matchMedia === 'function' &&
      window.matchMedia('(prefers-reduced-motion: reduce)').matches;

    if (this.reducedMotion) {
      this.isAutoPlaying.set(false);
    }
  }

  ngAfterViewInit(): void {
    if (
      typeof window === 'undefined' ||
      this.reducedMotion ||
      typeof IntersectionObserver === 'undefined' ||
      !this.sectionEl?.nativeElement
    ) {
      this.isRevealed.set(true);
      if (!this.reducedMotion && typeof window !== 'undefined') {
        this.startTimer();
      }
      return;
    }

    this.observer = new IntersectionObserver(
      entries => {
        if (entries.some(e => e.isIntersecting)) {
          this.isRevealed.set(true);
          this.startTimer();
          this.observer?.disconnect();
          this.observer = null;
        }
      },
      { threshold: 0.05, rootMargin: '0px 0px -24px 0px' }
    );
    this.observer.observe(this.sectionEl.nativeElement);
  }

  selectStage(index: number, fromUser: boolean = true): void {
    if (index < 0 || index >= this.stages().length) return;
    const prev = this.activeIndex();
    if (index === prev && fromUser) return;

    this.clearSequenceTimers();
    this.cursorIndex.set(index);
    this.transitionDir.set(index >= prev ? 'next' : 'prev');
    this.activeIndex.set(index);
    this.flipToggle.update(v => v + 1);
    this.autoCycleKey.update(k => k + 1);

    if (fromUser && this.isAutoPlaying()) {
      this.startTimer();
    }
  }

  toggleAutoPlay(): void {
    const next = !this.isAutoPlaying();
    this.isAutoPlaying.set(next);
    this.autoCycleKey.update(k => k + 1);
    if (next) {
      this.startTimer();
    } else {
      this.stopAllTimers();
      this.isCursorClicking.set(false);
    }
  }

  onPointerEnter(): void {
    this.isHovered.set(true);
    this.clearSequenceTimers();
    this.isCursorClicking.set(false);
  }

  onPointerLeave(): void {
    this.isHovered.set(false);
    this.cursorIndex.set(this.activeIndex());
    this.autoCycleKey.update(k => k + 1);
    if (this.isAutoPlaying() && this.isRevealed()) {
      this.startTimer();
    }
  }

  onTabKeydown(event: KeyboardEvent, currentIndex: number): void {
    const isRtl = this.loc.isRtl();
    let nextIndex = currentIndex;

    if (event.key === 'ArrowRight') {
      nextIndex = isRtl ? currentIndex - 1 : currentIndex + 1;
    } else if (event.key === 'ArrowLeft') {
      nextIndex = isRtl ? currentIndex + 1 : currentIndex - 1;
    } else if (event.key === 'Home') {
      nextIndex = 0;
    } else if (event.key === 'End') {
      nextIndex = this.stages().length - 1;
    } else {
      return;
    }

    event.preventDefault();
    if (nextIndex < 0) nextIndex = this.stages().length - 1;
    if (nextIndex >= this.stages().length) nextIndex = 0;
    this.selectStage(nextIndex);

    if (typeof document !== 'undefined') {
      document.getElementById(`methodology-tab-${nextIndex}`)?.focus();
    }
  }

  private runAutoStep(targetIndex: number): void {
    this.clearSequenceTimers();
    // 1. Virtual cursor glides smoothly over to the target step card
    this.cursorIndex.set(targetIndex);

    // 2. Upon arrival, cursor clicks -> ripple -> 3D card flip reveals info
    this.glideTimeout = setTimeout(() => {
      if (this.isHovered() || !this.isAutoPlaying() || !this.isRevealed()) return;
      this.isCursorClicking.set(true);

      const prev = this.activeIndex();
      this.transitionDir.set(targetIndex >= prev ? 'next' : 'prev');
      this.activeIndex.set(targetIndex);
      this.flipToggle.update(v => v + 1);
      this.autoCycleKey.update(k => k + 1);

      this.clickTimeout = setTimeout(() => {
        this.isCursorClicking.set(false);
      }, CLICK_PULSE_MS);
    }, CURSOR_GLIDE_MS);
  }

  private startTimer(): void {
    this.stopAllTimers();
    if (this.reducedMotion || !this.isAutoPlaying() || typeof window === 'undefined') {
      return;
    }
    this.autoTimer = setInterval(() => {
      if (this.isHovered() || !this.isAutoPlaying() || !this.isRevealed()) return;
      const next = (this.activeIndex() + 1) % this.stages().length;
      this.runAutoStep(next);
    }, AUTO_ADVANCE_MS);
  }

  private clearSequenceTimers(): void {
    if (this.glideTimeout) {
      clearTimeout(this.glideTimeout);
      this.glideTimeout = null;
    }
    if (this.clickTimeout) {
      clearTimeout(this.clickTimeout);
      this.clickTimeout = null;
    }
  }

  private stopAllTimers(): void {
    this.clearSequenceTimers();
    if (this.autoTimer) {
      clearInterval(this.autoTimer);
      this.autoTimer = null;
    }
  }
}
