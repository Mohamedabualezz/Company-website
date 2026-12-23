import { Injectable, inject, signal } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { firstValueFrom } from 'rxjs';
import { environment } from '../../../environments/environment';

export interface PushPublicKeyResponse {
  enabled: boolean;
  publicKey: string | null;
}

export interface PushStatusResponse {
  enabled: boolean;
  isSubscribed: boolean;
  deviceCount: number;
}

@Injectable({
  providedIn: 'root'
})
export class WebPushService {
  private readonly http = inject(HttpClient);
  private readonly apiUrl = `${environment.apiUrl}/push`;

  readonly isSupported = signal<boolean>(this.detectSupport());
  readonly permission = signal<NotificationPermission | 'unsupported'>(this.readPermission());
  readonly isInitialized = signal<boolean>(false);
  readonly serverEnabled = signal<boolean>(false);
  readonly isSubscribed = signal<boolean>(false);
  readonly deviceCount = signal<number>(0);
  readonly isBusy = signal<boolean>(false);
  readonly errorKey = signal<string | null>(null);

  private publicKey: string | null = null;
  private swRegistration: ServiceWorkerRegistration | null = null;

  /**
   * Checks browser capability, server VAPID availability, and current subscription state.
   */
  async initialize(): Promise<void> {
    this.isSupported.set(this.detectSupport());
    this.permission.set(this.readPermission());
    this.errorKey.set(null);

    if (!this.isSupported()) {
      this.isInitialized.set(true);
      return;
    }

    try {
      const keyRes = await firstValueFrom(
        this.http.get<PushPublicKeyResponse>(`${this.apiUrl}/public-key`)
      );
      this.serverEnabled.set(Boolean(keyRes.enabled && keyRes.publicKey));
      this.publicKey = keyRes.publicKey;

      if (!this.serverEnabled()) {
        this.isSubscribed.set(false);
        this.isInitialized.set(true);
        return;
      }

      const registration = await this.ensureServiceWorker();
      const existingSub = await registration.pushManager.getSubscription();
      const endpoint = existingSub?.endpoint;

      const status = await firstValueFrom(
        this.http.get<PushStatusResponse>(`${this.apiUrl}/status`, {
          params: endpoint ? { endpoint } : {}
        })
      );

      this.serverEnabled.set(status.enabled);
      this.deviceCount.set(status.deviceCount);

      if (existingSub && !status.isSubscribed && this.readPermission() === 'granted') {
        // Subscription exists in browser but was not yet saved for the current user
        this.isSubscribed.set(false);
      } else {
        this.isSubscribed.set(Boolean(existingSub && status.isSubscribed));
      }
    } catch {
      // Fail quietly during background initialization
    } finally {
      this.isInitialized.set(true);
    }
  }

  /**
   * Requests notification permission (if needed) and registers this device for Web Push.
   */
  async subscribe(): Promise<boolean> {
    if (!this.isSupported()) {
      this.errorKey.set('unsupported');
      return false;
    }

    this.isBusy.set(true);
    this.errorKey.set(null);

    try {
      if (!this.publicKey) {
        const keyRes = await firstValueFrom(
          this.http.get<PushPublicKeyResponse>(`${this.apiUrl}/public-key`)
        );
        this.serverEnabled.set(Boolean(keyRes.enabled && keyRes.publicKey));
        this.publicKey = keyRes.publicKey;
      }

      if (!this.serverEnabled() || !this.publicKey) {
        this.errorKey.set('notConfigured');
        return false;
      }

      let perm = Notification.permission;
      if (perm === 'default') {
        perm = await Notification.requestPermission();
      }
      this.permission.set(perm);

      if (perm !== 'granted') {
        this.errorKey.set(perm === 'denied' ? 'denied' : 'dismissed');
        return false;
      }

      const registration = await this.ensureServiceWorker();
      let subscription = await registration.pushManager.getSubscription();

      if (!subscription) {
        subscription = await registration.pushManager.subscribe({
          userVisibleOnly: true,
          applicationServerKey: this.urlBase64ToUint8Array(this.publicKey)
        });
      }

      const json = subscription.toJSON();
      const p256dh = json.keys?.['p256dh'];
      const auth = json.keys?.['auth'];
      if (!json.endpoint || !p256dh || !auth) {
        this.errorKey.set('failed');
        return false;
      }

      const status = await firstValueFrom(
        this.http.post<PushStatusResponse>(`${this.apiUrl}/subscribe`, {
          endpoint: json.endpoint,
          keys: { p256dh, auth }
        })
      );

      this.isSubscribed.set(status.isSubscribed);
      this.deviceCount.set(status.deviceCount);
      return true;
    } catch {
      this.errorKey.set('failed');
      return false;
    } finally {
      this.isBusy.set(false);
    }
  }

  /**
   * Unsubscribes this browser from Web Push notifications.
   */
  async unsubscribe(): Promise<boolean> {
    if (!this.isSupported()) {
      return false;
    }

    this.isBusy.set(true);
    this.errorKey.set(null);

    try {
      const registration = await this.ensureServiceWorker();
      const subscription = await registration.pushManager.getSubscription();
      if (subscription) {
        const endpoint = subscription.endpoint;
        await subscription.unsubscribe().catch(() => {});
        const status = await firstValueFrom(
          this.http.post<PushStatusResponse>(`${this.apiUrl}/unsubscribe`, { endpoint })
        );
        this.isSubscribed.set(false);
        this.deviceCount.set(status.deviceCount);
      } else {
        this.isSubscribed.set(false);
      }
      return true;
    } catch {
      this.errorKey.set('failed');
      return false;
    } finally {
      this.isBusy.set(false);
    }
  }

  /**
   * Unsubscribes the current browser endpoint before clearing auth state on explicit logout.
   */
  async unsubscribeSilently(): Promise<void> {
    if (!this.isSupported()) {
      return;
    }

    try {
      const registration = await navigator.serviceWorker.getRegistration('/sw.js');
      const subscription = await registration?.pushManager.getSubscription();
      if (!subscription) {
        return;
      }

      const endpoint = subscription.endpoint;
      await firstValueFrom(
        this.http.post(`${this.apiUrl}/unsubscribe`, { endpoint })
      ).catch(() => {});
      await subscription.unsubscribe().catch(() => {});
      this.isSubscribed.set(false);
    } catch {
      // Ignore cleanup errors during logout
    }
  }

  /**
   * Sends a test push notification to all devices subscribed for the current user.
   */
  async sendTest(): Promise<number> {
    this.isBusy.set(true);
    this.errorKey.set(null);

    try {
      const res = await firstValueFrom(
        this.http.post<{ delivered: number }>(`${this.apiUrl}/test`, {})
      );
      return res.delivered;
    } catch {
      this.errorKey.set('testFailed');
      return 0;
    } finally {
      this.isBusy.set(false);
    }
  }

  private async ensureServiceWorker(): Promise<ServiceWorkerRegistration> {
    if (this.swRegistration) {
      return this.swRegistration;
    }

    const registration = await navigator.serviceWorker.register('/sw.js', { scope: '/' });
    this.swRegistration = await navigator.serviceWorker.ready;
    return this.swRegistration || registration;
  }

  private detectSupport(): boolean {
    return (
      typeof window !== 'undefined' &&
      typeof navigator !== 'undefined' &&
      'serviceWorker' in navigator &&
      'PushManager' in window &&
      'Notification' in window
    );
  }

  private readPermission(): NotificationPermission | 'unsupported' {
    if (!this.detectSupport()) {
      return 'unsupported';
    }
    return Notification.permission;
  }

  private urlBase64ToUint8Array(base64String: string): Uint8Array<ArrayBuffer> {
    const padding = '='.repeat((4 - (base64String.length % 4)) % 4);
    const base64 = (base64String + padding).replace(/-/g, '+').replace(/_/g, '/');
    const rawData = window.atob(base64);
    const buffer = new ArrayBuffer(rawData.length);
    const outputArray = new Uint8Array(buffer);
    for (let i = 0; i < rawData.length; ++i) {
      outputArray[i] = rawData.charCodeAt(i);
    }
    return outputArray;
  }
}
