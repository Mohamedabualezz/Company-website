import { Injectable, inject, signal } from '@angular/core';
import { Subject } from 'rxjs';
import {
  HubConnection,
  HubConnectionBuilder,
  HubConnectionState,
  LogLevel
} from '@microsoft/signalr';
import { environment } from '../../../environments/environment';
import { AdminAuthService } from './admin-auth.service';
import { RealtimeNotificationPayload } from '../models/admin.model';

export type SignalRConnectionStatus = 'disconnected' | 'connecting' | 'connected' | 'reconnecting';

export interface ToastAlert {
  id: string;
  type: 'project-request' | 'contact-message' | 'info';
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
  private readonly toastTimers = new Map<string, ReturnType<typeof setTimeout>>();

  // Connection State
  readonly connectionStatus = signal<SignalRConnectionStatus>('disconnected');

  // Real-time Event Streams for subscribers (overview, lists, etc.)
  readonly projectRequestReceived$ = new Subject<RealtimeNotificationPayload>();
  readonly contactMessageReceived$ = new Subject<RealtimeNotificationPayload>();
  readonly anyNotification$ = new Subject<RealtimeNotificationPayload>();

  // In-app live toast notifications list
  readonly activeToasts = signal<ToastAlert[]>([]);

  /**
   * Starts the SignalR hub connection if authenticated and not already connected.
   */
  startConnection(): void {
    if (!this.authService.isAuthenticated()) {
      return;
    }

    if (this.hubConnection && (
      this.hubConnection.state === HubConnectionState.Connected ||
      this.hubConnection.state === HubConnectionState.Connecting ||
      this.hubConnection.state === HubConnectionState.Reconnecting
    )) {
      return; // Prevent duplicate connections
    }

    if (this.isConnecting) {
      return;
    }

    this.isConnecting = true;
    this.connectionStatus.set('connecting');

    this.hubConnection = new HubConnectionBuilder()
      .withUrl(this.hubUrl, {
        accessTokenFactory: () => {
          return this.authService.getAccessToken() || '';
        }
      })
      .withAutomaticReconnect([0, 2000, 5000, 10000, 30000])
      .configureLogging(LogLevel.Warning)
      .build();

    // Register Hub Events
    this.hubConnection.on('NewProjectRequestReceived', (data: RealtimeNotificationPayload) => {
      this.handleNewProjectRequest(data);
    });

    this.hubConnection.on('NewContactMessageReceived', (data: RealtimeNotificationPayload) => {
      this.handleNewContactMessage(data);
    });

    // Lifecycle Handlers
    this.hubConnection.onreconnecting(() => {
      this.connectionStatus.set('reconnecting');
    });

    this.hubConnection.onreconnected(() => {
      this.connectionStatus.set('connected');
    });

    this.hubConnection.onclose(() => {
      this.connectionStatus.set('disconnected');
      this.isConnecting = false;
    });

    const conn = this.hubConnection;
    conn
      .start()
      .then(() => {
        if (this.hubConnection !== conn) {
          return;
        }
        this.connectionStatus.set('connected');
        this.isConnecting = false;
      })
      .catch(() => {
        if (this.hubConnection !== conn) {
          return;
        }
        this.connectionStatus.set('disconnected');
        this.isConnecting = false;
      });
  }

  /**
   * Stops and tears down the SignalR hub connection cleanly.
   */
  stopConnection(): void {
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
      title: payload.title || 'New Project Request',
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
      title: payload.title || 'New Contact Inquiry',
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
