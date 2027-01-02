import { Component, DestroyRef, ElementRef, NgZone, OnInit, computed, effect, inject, signal, viewChild } from '@angular/core';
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
  private readonly ngZone = inject(NgZone);

  private readonly heroSectionEl = viewChild<ElementRef<HTMLElement>>('heroSection');
  private readonly heroVideoEl = viewChild<ElementRef<HTMLVideoElement>>('heroVideo');
  private readonly hangingEl = viewChild<ElementRef<HTMLElement>>('hangingBanner');
  private heroObserver: IntersectionObserver | null = null;
  private isHeroVisible = true;
  private readonly onVisibilityChange = (): void => {
    this.syncVideoPlayback();
  };

  readonly activeVideoUrl = computed(() =>
    (this.siteHero.heroSettings().backgroundVideoUrl || '').trim()
  );

  readonly heroBgVideoUrl = computed(() => {
    if (!this.siteHero.hasBackgroundReady() || this.videoFailed() || this.reducedMotion) {
      return null;
    }
    const raw = this.activeVideoUrl();
    if (!raw) return null;
    const normalized = raw.startsWith('/') || /^https?:\/\//i.test(raw) ? raw : `/${raw}`;
    if (!/^(\/|https?:\/\/)/i.test(normalized)) return null;
    return normalized;
  });

  readonly heroBgPosterUrl = computed(() => {
    if (!this.siteHero.hasBackgroundReady()) {
      return null;
    }
    // Never flash the fallback/old background image while a hero video is active
    if (this.heroBgVideoUrl()) {
      return null;
    }
    const raw = (this.siteHero.heroSettings().backgroundImageUrl || '').trim();
    if (!raw) return null;
    return raw.startsWith('/') || /^https?:\/\//i.test(raw) ? raw : `/${raw}`;
  });

  readonly videoFailed = signal<boolean>(false);
  readonly videoReady = signal<boolean>(false);
  private reducedMotion = false;
  private readonly onScrollOrResize = (): void => {
    this.updateHangingGeometry();
  };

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

  readonly subtitleParts = computed(() => {
    const raw = this.subtitle() || '';
    const words = raw.trim().split(/\s+/).filter(Boolean);
    if (words.length < 4) {
      return { before: '', highlight: '', after: raw };
    }
    return {
      before: words.slice(0, 2).join(' '),
      highlight: words.slice(2, 4).join(' '),
      after: words.slice(4).join(' ')
    };
  });

  readonly primaryCta = computed(() => {
    const s = this.siteHero.heroSettings();
    return this.loc.isRtl() ? s.primaryCtaAr : s.primaryCtaEn;
  });

  readonly secondaryCta = computed(() => {
    const s = this.siteHero.heroSettings();
    return this.loc.isRtl() ? s.secondaryCtaAr : s.secondaryCtaEn;
  });

  readonly microCopy = computed(() => {
    const sections = this.siteHero.homeSections();
    return this.loc.isRtl() ? sections.heroMicrocopyAr : sections.heroMicrocopyEn;
  });

  readonly heroBanner = computed(() => {
    const sections = this.siteHero.homeSections();
    const rawColor = (sections.heroBannerColor || '').trim();
    const bgColor = /^#[0-9a-fA-F]{6}$/.test(rawColor) ? rawColor : '#E63946';
    const text = (this.loc.isRtl() ? sections.heroBannerTextAr : sections.heroBannerTextEn)?.trim() || '';
    const textColor = this.getContrastingTextColor(bgColor);
    return {
      enabled: sections.heroBannerEnabled === true && text.length > 0,
      text,
      bgColor,
      textColor,
      isLightBg: textColor === '#0F1F35'
    };
  });

  private getContrastingTextColor(hex: string): string {
    const clean = hex.replace('#', '');
    if (clean.length !== 6) return '#FFFFFF';
    const r = parseInt(clean.slice(0, 2), 16);
    const g = parseInt(clean.slice(2, 4), 16);
    const b = parseInt(clean.slice(4, 6), 16);
    const luminance = (0.299 * r + 0.587 * g + 0.114 * b) / 255;
    return luminance > 0.64 ? '#0F1F35' : '#FFFFFF';
  }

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
      // Reset error/ready state only when the video URL actually changes (avoid flicker when API confirms cached URL)
      this.activeVideoUrl();
      this.videoFailed.set(false);
      this.videoReady.set(false);
    });

    effect(() => {
      const section = this.heroSectionEl()?.nativeElement;
      if (section && typeof IntersectionObserver !== 'undefined') {
        this.heroObserver?.disconnect();
        this.heroObserver = new IntersectionObserver(
          (entries) => {
            this.isHeroVisible = entries.some(e => e.isIntersecting);
            this.syncVideoPlayback();
          },
          { threshold: 0.01 }
        );
        this.heroObserver.observe(section);
      }
    });

    effect(() => {
      // Re-measure badge & rope anchor whenever banner toggles on/off or its text changes
      const banner = this.heroBanner();
      if (banner.enabled && this.hangingEl()) {
        queueMicrotask(() => this.updateHangingGeometry());
      } else {
        const heroEl = this.heroSectionEl()?.nativeElement;
        if (heroEl) {
          heroEl.style.removeProperty('--hero-banner-clearance');
        }
      }
    });

    this.destroyRef.onDestroy(() => {
      this.clearTimers();
      this.heroObserver?.disconnect();
      this.heroObserver = null;
      if (typeof document !== 'undefined') {
        document.removeEventListener('visibilitychange', this.onVisibilityChange);
      }
      if (typeof window !== 'undefined') {
        window.removeEventListener('scroll', this.onScrollOrResize);
        window.removeEventListener('resize', this.onScrollOrResize);
      }
    });
  }

  ngOnInit(): void {
    this.reducedMotion =
      typeof window !== 'undefined' &&
      typeof window.matchMedia === 'function' &&
      window.matchMedia('(prefers-reduced-motion: reduce)').matches;
    if (typeof document !== 'undefined') {
      document.addEventListener('visibilitychange', this.onVisibilityChange);
    }
    if (typeof window !== 'undefined') {
      // Run scroll updates directly outside Angular zone so the rope stays welded to the navbar with zero frame lag
      this.ngZone.runOutsideAngular(() => {
        window.addEventListener('scroll', this.onScrollOrResize, { passive: true });
        window.addEventListener('resize', this.onScrollOrResize, { passive: true });
        if (typeof document !== 'undefined' && 'fonts' in document) {
          document.fonts.ready.then(() => this.updateHangingGeometry()).catch(() => {});
        }
      });
    }
    this.siteHero.ensureLoaded();
  }

  private updateHangingGeometry(): void {
    const heroEl = this.heroSectionEl()?.nativeElement;
    const hanging = this.hangingEl()?.nativeElement;
    if (!heroEl || !hanging || typeof window === 'undefined') return;

    const headerEl = document.querySelector('header.site-header') as HTMLElement | null;
    const navRect = headerEl ? headerEl.getBoundingClientRect() : null;
    const navTop = navRect ? navRect.top : (window.innerWidth <= 767 ? 12 : 16);
    const navBottom = navRect ? navRect.bottom : (window.innerWidth <= 767 ? 70 : 82);
    // Anchor rope center vertically INSIDE the solid navbar pill so there is zero gap and nothing sticks above
    const navAnchorY = Math.round((navTop + navBottom) / 2);

    const badgeEl = hanging.querySelector('.invox-hanging-badge-wrap') as HTMLElement | null;
    const badgeHeight = badgeEl ? badgeEl.offsetHeight : 76;
    const visibleCord = window.innerWidth <= 767 ? 24 : 36;
    // Place the badge dynamically BELOW the navbar + rope so ANY text length grows downward cleanly
    const badgeBottomInHero = Math.round(navBottom + visibleCord + badgeHeight);
    heroEl.style.setProperty('--hero-banner-clearance', `${badgeBottomInHero + 26}px`);

    const heroRect = heroEl.getBoundingClientRect();
    const topInHero = Math.max(navAnchorY, Math.round(navAnchorY - heroRect.top));
    const slotHeight = Math.max(0, badgeBottomInHero - topInHero);
    hanging.style.top = `${topInHero}px`;
    hanging.style.height = `${slotHeight}px`;

    // Hide cleanly once the badge reaches the navbar bottom edge
    hanging.classList.toggle('is-hidden', slotHeight <= badgeHeight - 8);
  }

  private syncVideoPlayback(): void {
    const video = this.heroVideoEl()?.nativeElement;
    if (!video) return;
    const shouldPlay = this.isHeroVisible && !(typeof document !== 'undefined' && document.hidden);
    if (shouldPlay) {
      if (video.paused) {
        video.play().catch(() => {});
      }
    } else if (!video.paused) {
      video.pause();
    }
  }

  onVideoError(): void {
    this.videoFailed.set(true);
    this.videoReady.set(false);
  }

  onVideoReady(): void {
    this.videoReady.set(true);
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
    // Paint the full headline immediately for instant LCP & readability, then cycle the typewriter effect
    let index = chars.length;
    this.displayedTitle.set(fullTitle);
    this.isTyping.set(false);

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
        // Wait 2.5 seconds after finishing before erasing and typing again
        this.isTyping.set(false);
        this.typingTimer = setTimeout(eraseNext, 2500);
      }
    };

    this.startTimer = setTimeout(eraseNext, 2600);
  }
}
