import {
  Component,
  OnInit,
  OnDestroy,
  ElementRef,
  effect,
  inject,
  signal,
  computed,
  viewChild,
  NgZone
} from '@angular/core';
import { CommonModule } from '@angular/common';
import { PartnersService } from '../../../../../core/services/partners.service';
import { LocalizationService } from '../../../../../core/services/localization.service';
import { SiteHeroService } from '../../../../../core/services/site-hero.service';
import { Partner } from '../../../../../core/models/partner.model';

interface OrbitCardStyle {
  transform: string;
  opacity: number;
  zIndex: number;
  isFront: boolean;
}

@Component({
  selector: 'app-home-partners',
  standalone: true,
  imports: [CommonModule],
  templateUrl: './home-partners.component.html',
  styleUrl: './home-partners.component.scss'
})
export class HomePartnersComponent implements OnInit, OnDestroy {
  private readonly partnersService = inject(PartnersService);
  private readonly ngZone = inject(NgZone);
  readonly loc = inject(LocalizationService);
  readonly siteHero = inject(SiteHeroService);

  private readonly sectionEl = viewChild<ElementRef<HTMLElement>>('sectionEl');

  readonly partners = signal<Partner[]>([]);
  readonly brokenLogos = signal<Record<string, boolean>>({});
  readonly orbitAngle = signal<number>(0); // Continuous radians (increases smoothly every frame)
  readonly isRevealed = signal<boolean>(false);
  readonly viewportWidth = signal<number>(typeof window !== 'undefined' ? window.innerWidth : 1280);

  readonly isCarousel = computed(() => this.partners().length >= 3);

  readonly activeIndex = computed(() => {
    const count = this.partners().length;
    if (count === 0) return 0;
    const step = (Math.PI * 2) / count;
    const raw = Math.round(this.orbitAngle() / step);
    return ((raw % count) + count) % count;
  });

  readonly cardStyles = computed<OrbitCardStyle[]>(() => {
    const list = this.partners();
    const count = list.length;
    if (count < 3) {
      return list.map(() => ({
        transform: '',
        opacity: 1,
        zIndex: 2,
        isFront: true
      }));
    }

    const angle = this.orbitAngle();
    const vw = this.viewportWidth();

    // Responsive 3D ellipse radii tuned for desktop, tablet, and compact mobile cards
    let radiusX = 360;
    let radiusZ = 210;
    let maxTilt = 36;
    let dropY = 26;
    let minScale = 0.62;
    let maxScale = 1.08;

    if (vw <= 600) {
      radiusX = 198;
      radiusZ = 135;
      maxTilt = 42;
      dropY = 18;
      minScale = 0.6;
      maxScale = 1.0;
    } else if (vw <= 900) {
      radiusX = 240;
      radiusZ = 165;
      maxTilt = 38;
      dropY = 22;
      minScale = 0.62;
      maxScale = 1.02;
    }

    const step = (Math.PI * 2) / count;
    // Match the visual orbital travel direction to the pagination dots in both RTL (right→left) and LTR (left→right)
    const dirSign = this.loc.isRtl() ? 1 : -1;

    return list.map((_, idx) => {
      // Relative angle where 0 = front center popping out of the screen
      const rel = idx * step - angle;
      const cosA = Math.cos(rel); // +1 front, -1 back
      const sinA = Math.sin(rel); // -1 left, +1 right
      const depth = (cosA + 1) / 2; // 0 (back) .. 1 (front)

      const x = dirSign * sinA * radiusX;
      const z = (cosA - 0.15) * radiusZ; // pulls active card boldly forward out of screen
      const y = (1 - depth) * dropY - depth * 10;
      const rotY = -dirSign * sinA * maxTilt;
      const scale = minScale + Math.pow(depth, 1.15) * (maxScale - minScale);
      const opacity = 0.28 + Math.pow(depth, 1.25) * 0.72;
      const zIndex = Math.round(depth * 100);

      return {
        transform: `translate3d(${x.toFixed(1)}px, ${y.toFixed(1)}px, ${z.toFixed(1)}px) rotateY(${rotY.toFixed(1)}deg) scale(${scale.toFixed(3)})`,
        opacity: Number(opacity.toFixed(3)),
        zIndex,
        isFront: depth > 0.88
      };
    });
  });

  private rafId: number | null = null;
  private lastFrameTime: number | null = null;
  private observer: IntersectionObserver | null = null;
  private visibilityObserver: IntersectionObserver | null = null;
  private isInViewport = false;
  private isPageHidden = false;
  private reducedMotion = false;
  private readonly onResize = (): void => {
    if (typeof window !== 'undefined') {
      this.viewportWidth.set(window.innerWidth);
    }
  };
  private readonly onVisibilityChange = (): void => {
    if (typeof document === 'undefined') return;
    this.isPageHidden = document.hidden;
    this.syncOrbitPlayback();
  };

  // Continuous rotation speed (radians/sec): full orbit every ~11s -> steady, lively, silky smooth
  private readonly angularSpeed = (Math.PI * 2) / 11;

  constructor() {
    effect(() => {
      const ref = this.sectionEl();
      if (ref?.nativeElement) {
        this.attachVisibilityObserver(ref.nativeElement);
        if (!this.isRevealed()) {
          this.attachRevealObserver(ref.nativeElement);
        }
      }
    });
  }

  ngOnInit(): void {
    this.siteHero.ensureLoaded();

    if (typeof window !== 'undefined') {
      this.viewportWidth.set(window.innerWidth);
      window.addEventListener('resize', this.onResize, { passive: true });
      if (typeof document !== 'undefined') {
        this.isPageHidden = document.hidden;
        document.addEventListener('visibilitychange', this.onVisibilityChange);
      }

      if (typeof window.matchMedia === 'function') {
        this.reducedMotion = window.matchMedia('(prefers-reduced-motion: reduce)').matches;
        if (this.reducedMotion) {
          this.isRevealed.set(true);
        }
      }
    }

    this.partnersService.getPublishedPartners().subscribe({
      next: (list) => {
        this.partners.set(list);
        this.orbitAngle.set(0);
        this.syncOrbitPlayback();
      },
      error: () => {
        this.partners.set([]);
      }
    });
  }

  ngOnDestroy(): void {
    this.stopContinuousOrbit();
    this.observer?.disconnect();
    this.observer = null;
    this.visibilityObserver?.disconnect();
    this.visibilityObserver = null;
    if (typeof window !== 'undefined') {
      window.removeEventListener('resize', this.onResize);
    }
    if (typeof document !== 'undefined') {
      document.removeEventListener('visibilitychange', this.onVisibilityChange);
    }
  }

  onLogoError(id: string): void {
    this.brokenLogos.update(prev => ({ ...prev, [id]: true }));
  }

  getPartnerTag(partner: Partner): string | null {
    const value = this.loc.isRtl()
      ? (partner.tagAr || partner.tagEn)
      : (partner.tagEn || partner.tagAr);
    return value?.trim() || null;
  }

  selectPartner(index: number): void {
    const count = this.partners().length;
    if (count < 3) return;
    const step = (Math.PI * 2) / count;
    const current = this.orbitAngle();
    const targetMod = index * step;
    let delta = (targetMod - (current % (Math.PI * 2)));
    while (delta > Math.PI) delta -= Math.PI * 2;
    while (delta < -Math.PI) delta += Math.PI * 2;
    this.orbitAngle.set(current + delta);
  }

  next(): void {
    const count = this.partners().length;
    if (count < 2) return;
    this.orbitAngle.update(a => a + (Math.PI * 2) / count);
  }

  prev(): void {
    const count = this.partners().length;
    if (count < 2) return;
    this.orbitAngle.update(a => a - (Math.PI * 2) / count);
  }

  private attachRevealObserver(el: HTMLElement): void {
    if (this.isRevealed() || typeof IntersectionObserver === 'undefined') {
      this.isRevealed.set(true);
      return;
    }

    const rect = el.getBoundingClientRect();
    if (rect.top < window.innerHeight && rect.bottom > 0) {
      this.isRevealed.set(true);
      return;
    }

    this.observer?.disconnect();
    this.observer = new IntersectionObserver(
      (entries) => {
        if (entries.some(e => e.isIntersecting)) {
          this.isRevealed.set(true);
          this.observer?.disconnect();
          this.observer = null;
        }
      },
      { threshold: 0.08, rootMargin: '0px 0px -40px 0px' }
    );
    this.observer.observe(el);
  }

  private attachVisibilityObserver(el: HTMLElement): void {
    if (typeof IntersectionObserver === 'undefined') {
      this.isInViewport = true;
      this.syncOrbitPlayback();
      return;
    }

    this.visibilityObserver?.disconnect();
    this.visibilityObserver = new IntersectionObserver(
      (entries) => {
        this.isInViewport = entries.some(e => e.isIntersecting);
        this.syncOrbitPlayback();
      },
      { threshold: 0.01, rootMargin: '120px 0px' }
    );
    this.visibilityObserver.observe(el);
  }

  private syncOrbitPlayback(): void {
    if (this.isInViewport && !this.isPageHidden && !this.reducedMotion && this.isCarousel()) {
      this.startContinuousOrbit();
    } else {
      this.stopContinuousOrbit();
    }
  }

  private startContinuousOrbit(): void {
    if (this.rafId !== null) return;
    if (this.reducedMotion || !this.isCarousel() || !this.isInViewport || this.isPageHidden || typeof requestAnimationFrame === 'undefined') {
      return;
    }

    this.lastFrameTime = null;
    this.ngZone.runOutsideAngular(() => {
      const tick = (now: number) => {
        if (this.lastFrameTime !== null) {
          const dt = Math.min((now - this.lastFrameTime) / 1000, 0.08);
          this.orbitAngle.update(a => a + dt * this.angularSpeed);
        }
        this.lastFrameTime = now;
        this.rafId = requestAnimationFrame(tick);
      };
      this.rafId = requestAnimationFrame(tick);
    });
  }

  private stopContinuousOrbit(): void {
    if (this.rafId !== null) {
      cancelAnimationFrame(this.rafId);
      this.rafId = null;
    }
    this.lastFrameTime = null;
  }
}
