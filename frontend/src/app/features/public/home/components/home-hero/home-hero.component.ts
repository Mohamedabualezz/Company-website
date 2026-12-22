import { Component, inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterLink } from '@angular/router';
import { LocalizationService } from '../../../../../core/services/localization.service';
import { ThemeService } from '../../../../../core/services/theme.service';
import { StartProjectModalService } from '../../../../../core/services/start-project-modal.service';

@Component({
  selector: 'app-home-hero',
  standalone: true,
  imports: [CommonModule, RouterLink],
  templateUrl: './home-hero.component.html',
  styleUrl: './home-hero.component.scss'
})
export class HomeHeroComponent {
  readonly loc = inject(LocalizationService);
  readonly theme = inject(ThemeService);
  readonly startModal = inject(StartProjectModalService);
}
