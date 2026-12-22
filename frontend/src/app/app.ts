import { Component, inject, signal, OnInit } from '@angular/core';
import { Router, RouterOutlet, NavigationEnd } from '@angular/router';
import { filter } from 'rxjs/operators';
import { HeaderComponent } from './shared/components/header/header.component';
import { FooterComponent } from './shared/components/footer/footer.component';
import { StartProjectModalComponent } from './shared/components/start-project-modal/start-project-modal.component';
import { ThemeService } from './core/services/theme.service';

@Component({
  selector: 'app-root',
  standalone: true,
  imports: [RouterOutlet, HeaderComponent, FooterComponent, StartProjectModalComponent],
  templateUrl: './app.html',
  styleUrl: './app.scss'
})
export class App implements OnInit {
  private readonly router = inject(Router);
  readonly themeService = inject(ThemeService);
  readonly isAdminRoute = signal<boolean>(false);

  ngOnInit(): void {
    this.updateAdminState(this.router.url);

    this.router.events
      .pipe(filter((event): event is NavigationEnd => event instanceof NavigationEnd))
      .subscribe(event => {
        this.updateAdminState(event.urlAfterRedirects || event.url);
      });
  }

  private updateAdminState(url: string): void {
    this.isAdminRoute.set(url.startsWith('/admin'));
  }
}
