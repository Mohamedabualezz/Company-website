import { Component, DestroyRef, OnInit, inject, signal } from '@angular/core';
import { LocalizationService } from '../../../core/services/localization.service';

@Component({
  selector: 'app-brand-loader',
  standalone: true,
  template: `
    <div
      class="brand-loader-screen"
      role="status"
      aria-live="polite"
      [attr.aria-label]="loc.isRtl() ? 'جاري تحميل إنڤوكس' : 'Loading INVOX'"
      [attr.dir]="loc.isRtl() ? 'rtl' : 'ltr'">
      <div class="brand-loader-stage">
        <div class="brand-loader-wordmark" [class.is-en]="!loc.isRtl()">
          <span class="typed-base">{{ typedBase() }}</span>@if (showDot()) {<span class="typed-dot">.</span>}<span class="typed-caret" aria-hidden="true"></span>
        </div>
      </div>
    </div>
  `,
  styles: [`
    .brand-loader-screen {
      position: fixed;
      inset: 0;
      z-index: 9999;
      display: flex;
      align-items: center;
      justify-content: center;
      background-color: #FFFFFF;
      color: #0B1320;
      transition: opacity 0.28s ease;
    }

    :host-context([data-theme="dark"]) .brand-loader-screen,
    :host-context(.theme-dark) .brand-loader-screen {
      background-color: #0B1220;
      color: #FFFFFF;
    }

    .brand-loader-stage {
      display: flex;
      align-items: center;
      justify-content: center;
      padding: 24px;
    }

    .brand-loader-wordmark {
      font-family: 'Alexandria', 'Cairo', sans-serif;
      font-size: clamp(2.6rem, 7vw, 4.4rem);
      font-weight: 900;
      line-height: 1.15;
      letter-spacing: -0.02em;
      display: inline-flex;
      align-items: baseline;
      min-height: 1.2em;
      user-select: none;

      &.is-en {
        font-family: 'Plus Jakarta Sans', sans-serif;
        letter-spacing: -0.04em;
      }
    }

    .typed-base {
      display: inline-block;
    }

    .typed-dot {
      color: #E63946;
      display: inline-block;
      margin-inline-start: 2px;
    }

    .typed-caret {
      display: inline-block;
      width: 3.5px;
      height: 0.82em;
      margin-inline-start: 6px;
      border-radius: 2px;
      background-color: #E63946;
      transform: translateY(0.08em);
      animation: caretBlink 0.72s steps(1, end) infinite;
    }

    @keyframes caretBlink {
      0%, 49% { opacity: 1; }
      50%, 100% { opacity: 0; }
    }

    @media (prefers-reduced-motion: reduce) {
      .typed-caret {
        animation: none;
        opacity: 1;
      }
    }
  `]
})
export class BrandLoaderComponent implements OnInit {
  readonly loc = inject(LocalizationService);
  private readonly destroyRef = inject(DestroyRef);

  readonly typedBase = signal<string>('');
  readonly showDot = signal<boolean>(false);

  private timer: ReturnType<typeof setTimeout> | null = null;
  private destroyed = false;

  ngOnInit(): void {
    this.destroyRef.onDestroy(() => {
      this.destroyed = true;
      if (this.timer) {
        clearTimeout(this.timer);
        this.timer = null;
      }
    });

    const word = this.loc.isRtl() ? 'إنڤوكس' : 'INVOX';
    const chars = Array.from(word);
    const total = chars.length + 1; // +1 for the trailing red dot

    const prefersReducedMotion =
      typeof window !== 'undefined' &&
      typeof window.matchMedia === 'function' &&
      window.matchMedia('(prefers-reduced-motion: reduce)').matches;

    if (typeof window === 'undefined' || prefersReducedMotion) {
      this.typedBase.set(word);
      this.showDot.set(true);
      return;
    }

    let index = 0;
    let deleting = false;

    const tick = (): void => {
      if (this.destroyed) return;

      if (!deleting) {
        index++;
        if (index <= chars.length) {
          this.typedBase.set(chars.slice(0, index).join(''));
          this.showDot.set(false);
          this.timer = setTimeout(tick, 95);
        } else {
          this.typedBase.set(word);
          this.showDot.set(true);
          deleting = true;
          this.timer = setTimeout(tick, 420);
        }
      } else {
        index--;
        if (index >= chars.length) {
          this.showDot.set(false);
          this.timer = setTimeout(tick, 65);
        } else if (index > 0) {
          this.typedBase.set(chars.slice(0, index).join(''));
          this.showDot.set(false);
          this.timer = setTimeout(tick, 65);
        } else {
          this.typedBase.set('');
          this.showDot.set(false);
          deleting = false;
          this.timer = setTimeout(tick, 220);
        }
      }

      if (index > total) index = total;
    };

    // Start immediately with the first character so there is no blank flash
    tick();
  }
}
