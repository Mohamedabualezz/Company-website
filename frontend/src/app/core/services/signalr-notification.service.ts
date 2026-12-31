import { Injectable, inject, signal } from '@angular/core';
import { Subject } from 'rxjs';
import type { HubConnection } from '@microsoft/signalr';
import { environment } from '../../../environments/environment';
import { AdminAuthService } from './admin-auth.service';
import { RealtimeNotificationPayload } from '../models/admin.model';

export type SignalRConnectionStatus = 'disconnected' | 'connecting' | 'connected' | 'reconnecting';

export interface ToastAlert {
  id: string;
  type: 'project-request' | 'contact-message' | 'info';
  notificationType?: string;
  title: string;
  message: string;
  relatedEntityId?: string | null;
  createdAt: Date;
}

@Injectable({
  providedIn: 'root'
})
export class SignalRNotificationService {
  private readonly authService = inject(AdminAuthService);
  private readonly hubUrl = environment.hubUrl;

  private hubConnection: HubConnection | null = null;
  private isConnecting = false;
  private connectionGeneration = 0;
  private readonly toastTimers = new Map<string, ReturnType<typeof setTimeout>>();

  // Connection State
  readonly connectionStatus = signal<SignalRConnectionStatus>('disconnected');

  // Real-time Event Streams for subscribers (overview, lists, etc.)
  readonly projectRequestReceived$ = new Subject<RealtimeNotificationPayload>();
  readonly contactMessageReceived$ = new Subject<RealtimeNotificationPayload>();
  readonly anyNotification$ = new Subject<RealtimeNotificationPayload>();

  // In-app live toast notifications list
  readonly activeToasts = signal<ToastAlert[]>([]);

  constructor() {
    this.authService.sessionEnded$?.subscribe(() => {
      this.stopConnection();
    });
  }

  /**
   * Starts the SignalR hub connection if authenticated and not already connected.
   * Dynamically imports @microsoft/signalr so public visitors do not download it in the main bundle.
   */
  startConnection(): void {
    if (!this.authService.isAuthenticated()) {
      return;
    }

    if (this.hubConnection) {
      const state = this.hubConnection.state;
      if (state === 'Connected' || state === 'Connecting' || state === 'Reconnecting') {
        return; // Prevent duplicate connections
      }
    }

    if (this.isConnecting) {
      return;
    }

    this.isConnecting = true;
    this.connectionStatus.set('connecting');
    const generation = ++this.connectionGeneration;

    void this.initAndStartConnection(generation);
  }

  private async initAndStartConnection(generation: number): Promise<void> {
    try {
      const { HubConnectionBuilder, LogLevel } = await import('@microsoft/signalr');

      if (generation !== this.connectionGeneration || !this.authService.isAuthenticated()) {
        if (generation === this.connectionGeneration) {
          this.isConnecting = false;
          this.connectionStatus.set('disconnected');
        }
        return;
      }

      const conn = new HubConnectionBuilder()
        .withUrl(this.hubUrl, {
          accessTokenFactory: () => this.authService.getAccessToken() || ''
        })
        .withAutomaticReconnect([0, 2000, 5000, 10000, 30000])
        .configureLogging(LogLevel.Warning)
        .build();

      this.hubConnection = conn;

      // Register Hub Events
      conn.on('NewProjectRequestReceived', (data: RealtimeNotificationPayload) => {
        this.handleNewProjectRequest(data);
      });

      conn.on('NewContactMessageReceived', (data: RealtimeNotificationPayload) => {
        this.handleNewContactMessage(data);
      });

      conn.on('ForceDisconnect', () => {
        this.stopConnection();
        this.authService.logout(true);
      });

      // Lifecycle Handlers
      conn.onreconnecting(() => {
        this.connectionStatus.set('reconnecting');
      });

      conn.onreconnected(() => {
        this.connectionStatus.set('connected');
      });

      conn.onclose(() => {
        this.connectionStatus.set('disconnected');
        this.isConnecting = false;
      });

      await conn.start();

      if (this.hubConnection !== conn || generation !== this.connectionGeneration) {
        await conn.stop().catch(() => {});
        return;
      }
      this.connectionStatus.set('connected');
      this.isConnecting = false;
    } catch {
      if (generation !== this.connectionGeneration) {
        return;
      }
      this.connectionStatus.set('disconnected');
      this.isConnecting = false;
    }
  }

  /**
   * Stops and tears down the SignalR hub connection cleanly.
   */
  stopConnection(): void {
    this.connectionGeneration++;
    if (this.hubConnection) {
      this.hubConnection.stop().catch(() => {});
      this.hubConnection = null;
    }
    for (const timer of this.toastTimers.values()) {
      clearTimeout(timer);
    }
    this.toastTimers.clear();
    this.activeToasts.set([]);
    this.isConnecting = false;
    this.connectionStatus.set('disconnected');
  }

  /**
   * Dismisses a specific live toast alert by ID.
   */
  dismissToast(id: string): void {
    const timer = this.toastTimers.get(id);
    if (timer) {
      clearTimeout(timer);
      this.toastTimers.delete(id);
    }
    this.activeToasts.update(list => list.filter(t => t.id !== id));
  }

  private handleNewProjectRequest(payload: RealtimeNotificationPayload): void {
    this.projectRequestReceived$.next(payload);
    this.anyNotification$.next(payload);
    this.enqueueToast({
      id: payload.id || `pr-${Date.now()}`,
      type: 'project-request',
      title: payload.title || 'طلب مشروع جديد',
      message: payload.message,
      relatedEntityId: payload.relatedEntityId,
      createdAt: new Date()
    });
  }

  private handleNewContactMessage(payload: RealtimeNotificationPayload): void {
    this.contactMessageReceived$.next(payload);
    this.anyNotification$.next(payload);
    this.enqueueToast({
      id: payload.id || `cm-${Date.now()}`,
      type: 'contact-message',
      notificationType: payload.notificationType,
      title: payload.title || 'رسالة تواصل جديدة',
      message: payload.message,
      relatedEntityId: payload.relatedEntityId,
      createdAt: new Date()
    });
  }

  private enqueueToast(toast: ToastAlert): void {
    this.activeToasts.update(current => [toast, ...current.filter(t => t.id !== toast.id)].slice(0, 5));
    const existingTimer = this.toastTimers.get(toast.id);
    if (existingTimer) {
      clearTimeout(existingTimer);
    }
    // Auto-dismiss after 7 seconds
    const timer = setTimeout(() => {
      this.toastTimers.delete(toast.id);
      this.dismissToast(toast.id);
    }, 7000);
    this.toastTimers.set(toast.id, timer);
  }
}
