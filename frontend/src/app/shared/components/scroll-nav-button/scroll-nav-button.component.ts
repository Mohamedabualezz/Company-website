import { Component, HostListener, OnInit, inject, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { LocalizationService } from '../../../core/services/localization.service';

@Component({
  selector: 'app-scroll-nav-button',
  standalone: true,
  imports: [CommonModule],
  template: `
    <button
      type="button"
      class="scroll-nav-circle"
      [class.is-up]="showUpArrow()"
      [attr.aria-label]="showUpArrow()
        ? (loc.isRtl() ? 'الانتقال إلى أعلى الصفحة' : 'Scroll to top')
        : (loc.isRtl() ? 'الانتقال إلى أسفل الصفحة' : 'Scroll to bottom')"
      [title]="showUpArrow()
        ? (loc.isRtl() ? 'أعلى الصفحة' : 'Scroll to top')
        : (loc.isRtl() ? 'أسفل الصفحة' : 'Scroll to bottom')"
      (click)="handleClick()">
      <svg
        class="scroll-arrow-svg"
        viewBox="0 0 24 24"
        fill="none"
        stroke="currentColor"
        stroke-width="2.6"
        stroke-linecap="round"
        stroke-linejoin="round"
        aria-hidden="true">
        <polyline points="6 9 12 15 18 9"></polyline>
      </svg>
    </button>
  `,
  styles: [`
    :host {
      position: fixed;
      inset-inline-end: max(22px, env(safe-area-inset-right));
      bottom: max(22px, env(safe-area-inset-bottom));
      z-index: 950;
      pointer-events: none;
    }

    :host-context([dir="rtl"]) {
      inset-inline-end: max(22px, env(safe-area-inset-left));
    }

    .scroll-nav-circle {
      pointer-events: auto;
      width: 48px;
      height: 48px;
      border-radius: 50%;
      border: 1px solid rgba(255, 255, 255, 0.28);
      background-color: #E63946;
      color: #FFFFFF;
      display: inline-flex;
      align-items: center;
      justify-content: center;
      cursor: pointer;
      padding: 0;
      box-shadow: 0 12px 26px -6px rgba(230, 57, 70, 0.58), 0 4px 12px rgba(15, 31, 53, 0.24);
      transition: transform 180ms ease, background-color 180ms ease, box-shadow 180ms ease;
    }

    .scroll-nav-circle:hover {
      background-color: #D62839;
      transform: translateY(-2px);
      box-shadow: 0 16px 32px -6px rgba(230, 57, 70, 0.72), 0 6px 16px rgba(15, 31, 53, 0.28);
    }

    .scroll-nav-circle:active {
      background-color: #C92A37;
      transform: scale(0.93);
    }

    .scroll-nav-circle:focus-visible {
      outline: 2px solid #FFFFFF;
      outline-offset: 2px;
    }

    .scroll-arrow-svg {
      width: 22px;
      height: 22px;
      transition: transform 280ms cubic-bezier(0.22, 1, 0.36, 1);
      transform: rotate(0deg);
    }

    .scroll-nav-circle.is-up .scroll-arrow-svg {
      transform: rotate(180deg);
    }

    @media (prefers-reduced-motion: reduce) {
      .scroll-nav-circle,
      .scroll-arrow-svg {
        transition: none;
      }
    }

    @media (max-width: 767px) {
      :host {
        inset-inline-end: max(12px, env(safe-area-inset-right));
        bottom: max(14px, env(safe-area-inset-bottom));
      }

      :host-context([dir="rtl"]) {
        inset-inline-end: max(12px, env(safe-area-inset-left));
      }

      .scroll-nav-circle {
        width: 42px;
        height: 42px;
      }

      .scroll-arrow-svg {
        width: 20px;
        height: 20px;
      }
    }
  `]
})
export class ScrollNavButtonComponent implements OnInit {
  readonly loc = inject(LocalizationService);
  readonly showUpArrow = signal<boolean>(false);

  ngOnInit(): void {
    this.updateScrollState();
  }

  @HostListener('window:scroll')
  @HostListener('window:resize')
  onViewportChange(): void {
    this.updateScrollState();
  }

  handleClick(): void {
    if (typeof window === 'undefined') return;
    if (this.showUpArrow()) {
      window.scrollTo({ top: 0, behavior: 'smooth' });
    } else {
      const maxScroll = Math.max(
        document.documentElement.scrollHeight,
        document.body.scrollHeight
      );
      window.scrollTo({ top: maxScroll, behavior: 'smooth' });
    }
  }

  private updateScrollState(): void {
    if (typeof window === 'undefined') return;
    const scrollTop = window.scrollY || document.documentElement.scrollTop || 0;
    this.showUpArrow.set(scrollTop > 120);
  }
}
