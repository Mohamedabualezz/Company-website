import { Component, Input, inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { LocalizationService } from '../../../../../core/services/localization.service';

@Component({
  selector: 'app-service-visual',
  standalone: true,
  imports: [CommonModule],
  templateUrl: './service-visual.component.html',
  styleUrl: './service-visual.component.scss'
})
export class ServiceVisualComponent {
  @Input({ required: true }) serviceId!: string;
  readonly loc = inject(LocalizationService);
}
