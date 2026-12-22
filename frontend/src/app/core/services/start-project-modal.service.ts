import { Injectable, signal } from '@angular/core';

@Injectable({
  providedIn: 'root'
})
export class StartProjectModalService {
  readonly isOpen = signal<boolean>(false);
  readonly preselectedService = signal<string | null>(null);

  open(service?: string | null): void {
    this.preselectedService.set(service ?? null);
    this.isOpen.set(true);
  }

  close(): void {
    this.isOpen.set(false);
    this.preselectedService.set(null);
  }
}
