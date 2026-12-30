import { Injectable, DOCUMENT, inject } from '@angular/core';

@Injectable({
  providedIn: 'root'
})
export class ScrollLockService {
  private readonly document = inject(DOCUMENT);
  private lockCount = 0;
  private lastTouchY = 0;
  private listenersAttached = false;

  private readonly onTouchStart = (event: TouchEvent): void => {
    if (event.touches.length > 0) {
      this.lastTouchY = event.touches[0].clientY;
    }
  };

  private readonly onTouchMove = (event: TouchEvent): void => {
    if (this.lockCount <= 0 || event.touches.length !== 1) {
      return;
    }

    const target = event.target as HTMLElement | null;
    const scrollable = target?.closest('[data-scroll-lock-allow]') as HTMLElement | null;

    if (!scrollable) {
      if (event.cancelable) {
        event.preventDefault();
      }
      return;
    }

    const canScroll = scrollable.scrollHeight > scrollable.clientHeight;
    if (!canScroll) {
      if (event.cancelable) {
        event.preventDefault();
      }
      return;
    }

    const currentY = event.touches[0].clientY;
    const deltaY = currentY - this.lastTouchY;
    this.lastTouchY = currentY;

    const atTop = scrollable.scrollTop <= 0;
    const atBottom = scrollable.scrollTop + scrollable.clientHeight >= scrollable.scrollHeight - 1;

    if ((atTop && deltaY > 0) || (atBottom && deltaY < 0)) {
      if (event.cancelable) {
        event.preventDefault();
      }
    }
  };

  lock(): void {
    this.lockCount += 1;
    if (this.lockCount === 1) {
      this.applyLock();
    }
  }

  unlock(): void {
    if (this.lockCount === 0) {
      return;
    }
    this.lockCount -= 1;
    if (this.lockCount === 0) {
      this.releaseLock();
    }
  }

  private applyLock(): void {
    const html = this.document?.documentElement;
    const body = this.document?.body;
    html?.classList.add('invox-scroll-locked');
    body?.classList.add('invox-scroll-locked');

    if (!this.listenersAttached && typeof this.document?.addEventListener === 'function') {
      this.document.addEventListener('touchstart', this.onTouchStart, { passive: true });
      this.document.addEventListener('touchmove', this.onTouchMove, { passive: false });
      this.listenersAttached = true;
    }
  }

  private releaseLock(): void {
    const html = this.document?.documentElement;
    const body = this.document?.body;
    html?.classList.remove('invox-scroll-locked');
    body?.classList.remove('invox-scroll-locked');

    if (this.listenersAttached && typeof this.document?.removeEventListener === 'function') {
      this.document.removeEventListener('touchstart', this.onTouchStart);
      this.document.removeEventListener('touchmove', this.onTouchMove);
      this.listenersAttached = false;
    }
  }
}
