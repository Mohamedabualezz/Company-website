import { Component, DestroyRef, OnInit, computed, effect, inject, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterLink } from '@angular/router';
import { LocalizationService } from '../../../../../core/services/localization.service';
import { ThemeService } from '../../../../../core/services/theme.service';
import { StartProjectModalService } from '../../../../../core/services/start-project-modal.service';
import { SiteHeroService } from '../../../../../core/services/site-hero.service';

@Component({
  selector: 'app-home-hero',
  standalone: true,
  imports: [CommonModule, RouterLink],
  templateUrl: './home-hero.component.html',
  styleUrl: './home-hero.component.scss'
})
export class HomeHeroComponent implements OnInit {
  readonly loc = inject(LocalizationService);
  readonly theme = inject(ThemeService);
  readonly startModal = inject(StartProjectModalService);
  readonly siteHero = inject(SiteHeroService);
  private readonly destroyRef = inject(DestroyRef);

  readonly heroBgPosterUrl = computed(() => {
    if (!this.siteHero.hasBackgroundReady()) {
      return null;
    }
    const raw = (this.siteHero.heroSettings().backgroundImageUrl || '').trim();
    if (!raw) return null;
    return raw.startsWith('/') || /^https?:\/\//i.test(raw) ? raw : `/${raw}`;
  });

  readonly heroBgVideoUrl = computed(() => {
    if (this.videoFailed() || this.reducedMotion) {
      return null;
    }
    const raw = (this.siteHero.heroSettings().backgroundVideoUrl || '').trim();
    if (!raw) return null;
    const normalized = raw.startsWith('/') || /^https?:\/\//i.test(raw) ? raw : `/${raw}`;
    if (!/^(\/|https?:\/\/)/i.test(normalized)) return null;
    return normalized;
  });

  readonly videoFailed = signal<boolean>(false);
  private reducedMotion = false;

  readonly heroBgImageCss = computed(() => {
    const normalized = this.heroBgPosterUrl();
    if (!normalized) {
      return 'none';
    }
    const safeUrl = normalized.replace(/"/g, '%22').replace(/'/g, '%27');
    return `url("${safeUrl}")`;
  });

  readonly heroOverlayColor = computed(() => {
    const opacity = this.siteHero.heroSettings().overlayOpacity ?? 72;
    const alpha = Math.min(92, Math.max(20, opacity)) / 100;
    return `rgba(15, 31, 53, ${alpha.toFixed(2)})`;
  });

  readonly eyebrow = computed(() => {
    const s = this.siteHero.heroSettings();
    return this.loc.isRtl() ? s.eyebrowAr : s.eyebrowEn;
  });

  readonly heroTitle = computed(() => {
    const s = this.siteHero.heroSettings();
    return this.loc.isRtl() ? s.titleAr : s.titleEn;
  });

  readonly subtitle = computed(() => {
    const s = this.siteHero.heroSettings();
    return this.loc.isRtl() ? s.subtitleAr : s.subtitleEn;
  });

  readonly primaryCta = computed(() => {
    const s = this.siteHero.heroSettings();
    return this.loc.isRtl() ? s.primaryCtaAr : s.primaryCtaEn;
  });

  readonly secondaryCta = computed(() => {
    const s = this.siteHero.heroSettings();
    return this.loc.isRtl() ? s.secondaryCtaAr : s.secondaryCtaEn;
  });

  readonly microCopy = computed(() =>
    this.loc.isRtl()
      ? 'استشارة مجانية • رد خلال 24 ساعة • بدون أي التزام'
      : 'Free consultation • Reply within 24 hours • No commitment'
  );

  readonly highlights = computed(() => {
    const s = this.siteHero.heroSettings();
    return this.loc.isRtl()
      ? [s.highlight1Ar, s.highlight2Ar, s.highlight3Ar, s.highlight4Ar]
      : [s.highlight1En, s.highlight2En, s.highlight3En, s.highlight4En];
  });

  readonly displayedTitle = signal<string>('');
  readonly isTyping = signal<boolean>(false);

  private typingTimer: ReturnType<typeof setTimeout> | null = null;
  private startTimer: ReturnType<typeof setTimeout> | null = null;

  constructor() {
    effect(() => {
      const fullTitle = this.heroTitle();
      this.startTypewriter(fullTitle);
    });

    effect(() => {
      // Reset error state whenever admin updates the video URL
      this.siteHero.heroSettings().backgroundVideoUrl;
      this.videoFailed.set(false);
    });

    this.destroyRef.onDestroy(() => {
      this.clearTimers();
    });
  }

  ngOnInit(): void {
    this.reducedMotion =
      typeof window !== 'undefined' &&
      typeof window.matchMedia === 'function' &&
      window.matchMedia('(prefers-reduced-motion: reduce)').matches;
    this.siteHero.ensureLoaded();
  }

  onVideoError(): void {
    this.videoFailed.set(true);
  }

  enforceMuted(event: Event): void {
    const video = event.target as HTMLVideoElement | null;
    if (!video) return;
    if (!video.muted) video.muted = true;
    if (video.volume !== 0) video.volume = 0;
  }

  private clearTimers(): void {
    if (this.typingTimer) {
      clearTimeout(this.typingTimer);
      this.typingTimer = null;
    }
    if (this.startTimer) {
      clearTimeout(this.startTimer);
      this.startTimer = null;
    }
  }

  private segmentGraphemes(text: string): string[] {
    if (typeof Intl !== 'undefined' && 'Segmenter' in Intl) {
      const segmenter = new Intl.Segmenter(undefined, { granularity: 'grapheme' });
      return Array.from(segmenter.segment(text), s => s.segment);
    }
    return Array.from(text);
  }

  private startTypewriter(fullTitle: string): void {
    this.clearTimers();

    const prefersReducedMotion =
      typeof window !== 'undefined' &&
      typeof window.matchMedia === 'function' &&
      window.matchMedia('(prefers-reduced-motion: reduce)').matches;

    if (typeof window === 'undefined' || prefersReducedMotion) {
      this.displayedTitle.set(fullTitle);
      this.isTyping.set(false);
      return;
    }

    const chars = this.segmentGraphemes(fullTitle);
    let index = 0;
    this.displayedTitle.set('');
    this.isTyping.set(true);

    const eraseNext = () => {
      if (index > 0) {
        index--;
        this.displayedTitle.set(chars.slice(0, index).join(''));
        this.isTyping.set(true);
        this.typingTimer = setTimeout(eraseNext, 28);
      } else {
        this.isTyping.set(false);
        this.typingTimer = setTimeout(typeNext, 350);
      }
    };

    const typeNext = () => {
      if (index < chars.length) {
        index++;
        this.displayedTitle.set(chars.slice(0, index).join(''));
        this.isTyping.set(true);
        const lastChar = chars[index - 1];
        const delay = lastChar === ' ' ? 45 : 65;
        this.typingTimer = setTimeout(typeNext, delay);
      } else {
        // Wait 2 seconds after finishing before erasing and typing again
        this.isTyping.set(false);
        this.typingTimer = setTimeout(eraseNext, 2000);
      }
    };

    this.startTimer = setTimeout(typeNext, 180);
  }
}
