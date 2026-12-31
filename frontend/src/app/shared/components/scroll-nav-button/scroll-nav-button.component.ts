import { Component, HostListener, OnInit, inject, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { LocalizationService } from '../../../core/services/localization.service';

@Component({
  selector: 'app-scroll-nav-button',
  standalone: true,
  imports: [CommonModule],
  template: `
    <div
      class="scroll-nav-pill"
      role="group"
      [attr.aria-label]="loc.isRtl() ? 'التنقل السريع في الصفحة' : 'Quick page scroll'">
      <button
        type="button"
        class="scroll-nav-btn"
        [class.is-dim]="isAtTop()"
        [attr.aria-label]="loc.isRtl() ? 'الانتقال إلى أعلى الصفحة' : 'Scroll to top'"
        [title]="loc.isRtl() ? 'أعلى الصفحة' : 'Scroll to top'"
        (click)="scrollToTop()">
        <svg viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2.5" stroke-linecap="round" stroke-linejoin="round" aria-hidden="true">
          <polyline points="18 15 12 9 6 15"></polyline>
        </svg>
      </button>

      <span class="scroll-nav-divider" aria-hidden="true"></span>

      <button
        type="button"
        class="scroll-nav-btn"
        [class.is-dim]="isAtBottom()"
        [attr.aria-label]="loc.isRtl() ? 'الانتقال إلى أسفل الصفحة' : 'Scroll to bottom'"
        [title]="loc.isRtl() ? 'أسفل الصفحة' : 'Scroll to bottom'"
        (click)="scrollToBottom()">
        <svg viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2.5" stroke-linecap="round" stroke-linejoin="round" aria-hidden="true">
          <polyline points="6 9 12 15 18 9"></polyline>
        </svg>
      </button>
    </div>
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

    .scroll-nav-pill {
      pointer-events: auto;
      display: flex;
      flex-direction: column;
      align-items: center;
      background-color: #E63946;
      border: 1px solid rgba(255, 255, 255, 0.24);
      border-radius: 9999px;
      padding: 4px;
      box-shadow: 0 12px 28px -6px rgba(230, 57, 70, 0.55), 0 4px 12px rgba(15, 31, 53, 0.22);
      transition: transform 180ms ease, box-shadow 180ms ease;
    }

    .scroll-nav-pill:hover {
      box-shadow: 0 14px 32px -6px rgba(230, 57, 70, 0.72), 0 6px 16px rgba(15, 31, 53, 0.28);
    }

    .scroll-nav-btn {
      width: 38px;
      height: 36px;
      border-radius: 9999px;
      border: none;
      background: transparent;
      color: #FFFFFF;
      display: inline-flex;
      align-items: center;
      justify-content: center;
      cursor: pointer;
      padding: 0;
      transition: background-color 160ms ease, opacity 160ms ease, transform 160ms ease;
    }

    .scroll-nav-btn svg {
      width: 19px;
      height: 19px;
    }

    .scroll-nav-btn:hover {
      background-color: rgba(255, 255, 255, 0.2);
      opacity: 1;
    }

    .scroll-nav-btn:active {
      background-color: #C92A37;
      transform: scale(0.92);
    }

    .scroll-nav-btn:focus-visible {
      outline: 2px solid #FFFFFF;
      outline-offset: -2px;
    }

    .scroll-nav-btn.is-dim {
      opacity: 0.45;
    }

    .scroll-nav-divider {
      width: 20px;
      height: 1px;
      background-color: rgba(255, 255, 255, 0.3);
      margin: 2px 0;
    }

    @media (max-width: 767px) {
      :host {
        inset-inline-end: max(12px, env(safe-area-inset-right));
        bottom: max(14px, env(safe-area-inset-bottom));
      }

      :host-context([dir="rtl"]) {
        inset-inline-end: max(12px, env(safe-area-inset-left));
      }

      .scroll-nav-pill {
        padding: 3px;
      }

      .scroll-nav-btn {
        width: 34px;
        height: 34px;
      }

      .scroll-nav-btn svg {
        width: 17px;
        height: 17px;
      }

      .scroll-nav-divider {
        width: 16px;
      }
    }
  `]
})
export class ScrollNavButtonComponent implements OnInit {
  readonly loc = inject(LocalizationService);
  readonly isAtTop = signal<boolean>(true);
  readonly isAtBottom = signal<boolean>(false);

  ngOnInit(): void {
    this.updateScrollState();
  }

  @HostListener('window:scroll')
  @HostListener('window:resize')
  onViewportChange(): void {
    this.updateScrollState();
  }

  scrollToTop(): void {
    if (typeof window === 'undefined') return;
    window.scrollTo({ top: 0, behavior: 'smooth' });
  }

  scrollToBottom(): void {
    if (typeof window === 'undefined') return;
    const maxScroll = Math.max(
      document.documentElement.scrollHeight,
      document.body.scrollHeight
    );
    window.scrollTo({ top: maxScroll, behavior: 'smooth' });
  }

  private updateScrollState(): void {
    if (typeof window === 'undefined') return;
    const scrollTop = window.scrollY || document.documentElement.scrollTop || 0;
    const scrollHeight = Math.max(
      document.documentElement.scrollHeight,
      document.body.scrollHeight
    );
    const clientHeight = window.innerHeight || document.documentElement.clientHeight || 0;

    this.isAtTop.set(scrollTop <= 80);
    this.isAtBottom.set(scrollTop + clientHeight >= scrollHeight - 80);
  }
}
