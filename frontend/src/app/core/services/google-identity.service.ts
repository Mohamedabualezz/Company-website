import { Injectable, NgZone, inject } from '@angular/core';

declare global {
  interface Window {
    google?: {
      accounts?: {
        id?: {
          initialize: (config: {
            client_id: string;
            callback: (response: { credential?: string }) => void;
          }) => void;
          renderButton: (
            parent: HTMLElement,
            options: Record<string, string | number>
          ) => void;
        };
      };
    };
  }
}

@Injectable({
  providedIn: 'root'
})
export class GoogleIdentityService {
  private readonly ngZone = inject(NgZone);
  private scriptPromise: Promise<void> | null = null;

  loadScript(): Promise<void> {
    if (typeof window === 'undefined' || typeof document === 'undefined') {
      return Promise.reject(new Error('Browser environment required.'));
    }

    if (window.google?.accounts?.id) {
      return Promise.resolve();
    }

    if (this.scriptPromise) {
      return this.scriptPromise;
    }

    this.scriptPromise = new Promise<void>((resolve, reject) => {
      const script = document.createElement('script');
      script.src = 'https://accounts.google.com/gsi/client';
      script.async = true;
      script.defer = true;
      script.onload = () => resolve();
      script.onerror = () => reject(new Error('Failed to load Google Sign-In script.'));
      document.head.appendChild(script);
    });

    return this.scriptPromise;
  }

  async renderButton(
    container: HTMLElement,
    clientId: string,
    isDark: boolean,
    isRtl: boolean,
    onCredential: (idToken: string) => void
  ): Promise<void> {
    await this.loadScript();
    const gsi = window.google?.accounts?.id;
    if (!gsi) return;

    container.innerHTML = '';
    gsi.initialize({
      client_id: clientId,
      callback: (response) => {
        if (response?.credential) {
          this.ngZone.run(() => onCredential(response.credential!));
        }
      }
    });

    gsi.renderButton(container, {
      type: 'standard',
      theme: isDark ? 'filled_black' : 'outline',
      size: 'large',
      shape: 'pill',
      text: 'continue_with',
      locale: isRtl ? 'ar' : 'en',
      width: Math.min(340, container.clientWidth || 300)
    });
  }
}
