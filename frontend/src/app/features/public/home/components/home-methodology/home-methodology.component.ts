import {
  Component,
  OnInit,
  computed,
  inject,
  signal
} from '@angular/core';
import { CommonModule } from '@angular/common';
import { LocalizationService } from '../../../../../core/services/localization.service';
import { SiteHeroService } from '../../../../../core/services/site-hero.service';

export interface MethodologyStage {
  step: string;
  phaseEn: string;
  phaseAr: string;
  titleEn: string;
  titleAr: string;
  descEn: string;
  descAr: string;
  deliverableEn: string;
  deliverableAr: string;
  calloutEn: string;
  calloutAr: string;
  deliverableIcon: 'doc' | 'layout' | 'code' | 'rocket' | 'chart';
  calloutIcon: 'target' | 'pen' | 'code' | 'flask' | 'trending';
}

interface CodeGlyph {
  text: string;
  top: string;
  left: string;
  size: string;
  rotate: string;
  opacity: number;
}

const CODE_GLYPHS: CodeGlyph[] = [
  { text: '</>', top: '4%', left: '3%', size: '1.65rem', rotate: '-10deg', opacity: 0.2 },
  { text: 'const', top: '7%', left: '14%', size: '0.95rem', rotate: '4deg', opacity: 0.16 },
  { text: '{ }', top: '5%', left: '26%', size: '1.5rem', rotate: '8deg', opacity: 0.18 },
  { text: '=>', top: '9%', left: '38%', size: '1.35rem', rotate: '-6deg', opacity: 0.17 },
  { text: 'async', top: '4%', left: '51%', size: '0.95rem', rotate: '3deg', opacity: 0.15 },
  { text: 'API', top: '8%', left: '63%', size: '1.1rem', rotate: '-8deg', opacity: 0.16 },
  { text: '[ ]', top: '5%', left: '75%', size: '1.45rem', rotate: '10deg', opacity: 0.18 },
  { text: '0101', top: '7%', left: '86%', size: '1rem', rotate: '-5deg', opacity: 0.17 },
  { text: 'import', top: '14%', left: '92%', size: '0.9rem', rotate: '7deg', opacity: 0.15 },

  { text: 'fn()', top: '20%', left: '4%', size: '1.15rem', rotate: '6deg', opacity: 0.17 },
  { text: '&&', top: '23%', left: '18%', size: '1.25rem', rotate: '-12deg', opacity: 0.16 },
  { text: 'await', top: '18%', left: '31%', size: '0.92rem', rotate: '5deg', opacity: 0.15 },
  { text: '<T>', top: '21%', left: '44%', size: '1.25rem', rotate: '-4deg', opacity: 0.18 },
  { text: '===', top: '19%', left: '58%', size: '1.15rem', rotate: '9deg', opacity: 0.16 },
  { text: 'JSON', top: '24%', left: '71%', size: '0.95rem', rotate: '-7deg', opacity: 0.16 },
  { text: '||', top: '20%', left: '84%', size: '1.4rem', rotate: '12deg', opacity: 0.17 },
  { text: '//', top: '28%', left: '95%', size: '1.4rem', rotate: '-8deg', opacity: 0.19 },

  { text: 'class', top: '34%', left: '2%', size: '0.95rem', rotate: '-5deg', opacity: 0.16 },
  { text: '()', top: '38%', left: '11%', size: '1.5rem', rotate: '11deg', opacity: 0.18 },
  { text: 'return', top: '35%', left: '24%', size: '0.9rem', rotate: '-3deg', opacity: 0.14 },
  { text: 'git', top: '41%', left: '36%', size: '1.05rem', rotate: '8deg', opacity: 0.15 },
  { text: '++', top: '37%', left: '48%', size: '1.35rem', rotate: '-9deg', opacity: 0.17 },
  { text: 'SQL', top: '39%', left: '61%', size: '1.05rem', rotate: '5deg', opacity: 0.16 },
  { text: '::', top: '36%', left: '74%', size: '1.45rem', rotate: '-6deg', opacity: 0.18 },
  { text: 'HTTP', top: '42%', left: '87%', size: '0.95rem', rotate: '4deg', opacity: 0.16 },

  { text: '!=', top: '50%', left: '4%', size: '1.35rem', rotate: '7deg', opacity: 0.18 },
  { text: 'type', top: '55%', left: '15%', size: '0.92rem', rotate: '-8deg', opacity: 0.16 },
  { text: 'try{}', top: '52%', left: '28%', size: '1.1rem', rotate: '6deg', opacity: 0.17 },
  { text: '0x1F', top: '56%', left: '41%', size: '0.95rem', rotate: '-4deg', opacity: 0.15 },
  { text: 'export', top: '51%', left: '54%', size: '0.9rem', rotate: '8deg', opacity: 0.15 },
  { text: '< />', top: '57%', left: '67%', size: '1.35rem', rotate: '-10deg', opacity: 0.19 },
  { text: 'REST', top: '53%', left: '80%', size: '0.95rem', rotate: '6deg', opacity: 0.16 },
  { text: ';', top: '59%', left: '92%', size: '1.75rem', rotate: '-7deg', opacity: 0.19 },

  { text: 'let', top: '67%', left: '3%', size: '1rem', rotate: '-6deg', opacity: 0.16 },
  { text: '=> {}', top: '71%', left: '14%', size: '1.15rem', rotate: '5deg', opacity: 0.17 },
  { text: '/**/', top: '68%', left: '26%', size: '1.15rem', rotate: '-9deg', opacity: 0.16 },
  { text: 'new', top: '73%', left: '38%', size: '0.95rem', rotate: '7deg', opacity: 0.15 },
  { text: '1011', top: '69%', left: '50%', size: '0.95rem', rotate: '-5deg', opacity: 0.16 },
  { text: 'var', top: '74%', left: '62%', size: '0.95rem', rotate: '9deg', opacity: 0.15 },
  { text: 'MAP', top: '68%', left: '75%', size: '1rem', rotate: '-8deg', opacity: 0.15 },
  { text: '[]', top: '73%', left: '87%', size: '1.4rem', rotate: '6deg', opacity: 0.18 },

  { text: 'func', top: '83%', left: '5%', size: '1rem', rotate: '8deg', opacity: 0.16 },
  { text: '&&', top: '87%', left: '17%', size: '1.25rem', rotate: '-7deg', opacity: 0.17 },
  { text: 'null', top: '82%', left: '30%', size: '0.95rem', rotate: '4deg', opacity: 0.15 },
  { text: '{}', top: '88%', left: '43%', size: '1.5rem', rotate: '-11deg', opacity: 0.19 },
  { text: 'void', top: '84%', left: '56%', size: '0.95rem', rotate: '6deg', opacity: 0.15 },
  { text: 'enum', top: '89%', left: '69%', size: '0.95rem', rotate: '-5deg', opacity: 0.15 },
  { text: 'CLI', top: '83%', left: '82%', size: '1.05rem', rotate: '9deg', opacity: 0.16 },
  { text: '</>', top: '88%', left: '91%', size: '1.5rem', rotate: '-6deg', opacity: 0.2 }
];

@Component({
  selector: 'app-home-methodology',
  standalone: true,
  imports: [CommonModule],
  templateUrl: './home-methodology.component.html',
  styleUrl: './home-methodology.component.scss'
})
export class HomeMethodologyComponent implements OnInit {
  readonly loc = inject(LocalizationService);
  readonly siteHero = inject(SiteHeroService);

  readonly activeIndex = signal<number>(0);
  readonly flipToggle = signal<number>(0);
  readonly transitionDir = signal<'next' | 'prev'>('next');
  readonly codeGlyphs = CODE_GLYPHS;

  readonly stages = computed(() => this.siteHero.homeSections().methodologyStages);
  readonly activeStage = computed(() => this.stages()[this.activeIndex()] ?? this.stages()[0]);
  readonly progressPercent = computed(() => {
    const count = this.stages().length;
    if (count <= 1) return 100;
    return Math.round((this.activeIndex() / (count - 1)) * 100);
  });

  ngOnInit(): void {
    this.siteHero.ensureLoaded();
  }

  selectStage(index: number): void {
    if (index < 0 || index >= this.stages().length) return;
    const prev = this.activeIndex();
    if (index === prev) return;
    this.transitionDir.set(index >= prev ? 'next' : 'prev');
    this.activeIndex.set(index);
    this.flipToggle.update(v => v + 1);
  }

  onTabKeydown(event: KeyboardEvent, currentIndex: number): void {
    const isRtl = this.loc.isRtl();
    let nextIndex = currentIndex;

    if (event.key === 'ArrowRight') {
      nextIndex = isRtl ? currentIndex - 1 : currentIndex + 1;
    } else if (event.key === 'ArrowLeft') {
      nextIndex = isRtl ? currentIndex + 1 : currentIndex - 1;
    } else if (event.key === 'Home') {
      nextIndex = 0;
    } else if (event.key === 'End') {
      nextIndex = this.stages().length - 1;
    } else {
      return;
    }

    event.preventDefault();
    if (nextIndex < 0) nextIndex = this.stages().length - 1;
    if (nextIndex >= this.stages().length) nextIndex = 0;
    this.selectStage(nextIndex);

    if (typeof document !== 'undefined') {
      document.getElementById(`methodology-tab-${nextIndex}`)?.focus();
    }
  }
}
