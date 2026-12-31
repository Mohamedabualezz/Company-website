import { Component, input } from '@angular/core';

@Component({
  selector: 'app-service-artwork',
  standalone: true,
  template: `
    <div class="artwork-wrap" [class.is-showcase]="size() === 'showcase'" aria-hidden="true">
      @switch (serviceId()) {
        @case ('web') {
          <svg viewBox="0 0 130 110" fill="none" class="service-art-svg">
            <path d="M18 32L96 14C100 13 104 16 104 20V74C104 78 101 82 96 83L18 98C14 99 10 96 10 91V40C10 35 14 33 18 32Z" class="art-fill-soft art-stroke"/>
            <path d="M26 24L108 6C112 5 116 8 116 12V68C116 72 113 76 108 77L26 92C22 93 18 90 18 85V32C18 28 22 25 26 24Z" class="art-fill-mid art-stroke-strong"/>
            <circle cx="30" cy="34" r="2.2" class="art-dot"/>
            <circle cx="38" cy="32" r="2.2" class="art-dot"/>
            <path d="M46 46L39 51L46 54M56 44L63 47L56 52M53 42L49 56" class="art-stroke-strong" stroke-width="1.6" stroke-linecap="round"/>
            <line x1="72" y1="42" x2="98" y2="36" class="art-stroke" stroke-width="2" stroke-linecap="round"/>
            <line x1="40" y1="66" x2="88" y2="56" class="art-stroke" stroke-width="2" stroke-linecap="round"/>
            <line x1="40" y1="74" x2="74" y2="67" class="art-stroke-muted" stroke-width="2" stroke-linecap="round"/>
            <path d="M26 98L108 82" class="art-glow-line" stroke-width="2" stroke-linecap="round"/>
          </svg>
        }
        @case ('mobile') {
          <svg viewBox="0 0 130 110" fill="none" class="service-art-svg">
            <g transform="rotate(-10 65 55)">
              <rect x="38" y="10" width="54" height="90" rx="10" class="art-fill-mid art-stroke-strong"/>
              <rect x="44" y="18" width="42" height="72" rx="6" class="art-fill-soft art-stroke"/>
              <line x1="58" y1="14" x2="72" y2="14" class="art-stroke-strong" stroke-width="2" stroke-linecap="round"/>
              <rect x="50" y="30" width="13" height="13" rx="3" class="art-tile art-stroke"/>
              <rect x="67" y="30" width="13" height="13" rx="3" class="art-tile art-stroke"/>
              <rect x="50" y="47" width="13" height="13" rx="3" class="art-tile art-stroke"/>
              <rect x="67" y="47" width="13" height="13" rx="3" class="art-tile art-stroke"/>
              <line x1="50" y1="72" x2="80" y2="72" class="art-stroke-muted" stroke-width="2" stroke-linecap="round"/>
            </g>
          </svg>
        }
        @case ('ai') {
          <svg viewBox="0 0 130 110" fill="none" class="service-art-svg">
            <polygon points="65,98 20,78 65,58 110,78" class="art-fill-soft art-stroke"/>
            <polygon points="65,83 20,63 65,43 110,63" class="art-fill-soft art-stroke"/>
            <polygon points="65,68 20,48 65,28 110,48" class="art-fill-mid art-stroke-strong"/>
            <polygon points="65,56 42,46 65,36 88,46" class="art-tile art-stroke-strong"/>
            <text x="65" y="50" text-anchor="middle" class="art-ai-label">AI</text>
            <path d="M65 20V28M50 24L55 31M80 24L75 31" class="art-stroke-strong" stroke-width="1.6" stroke-linecap="round"/>
          </svg>
        }
        @case ('saas') {
          <svg viewBox="0 0 130 110" fill="none" class="service-art-svg">
            <polygon points="65,102 22,84 65,66 108,84" class="art-fill-soft art-stroke"/>
            <polygon points="65,91 32,77 65,63 98,77" class="art-fill-mid art-stroke-strong"/>
            <path d="M40 62C30 62 24 55 24 47C24 39 30 33 38 32C41 21 51 14 63 14C76 14 87 22 89 34C98 35 104 42 104 50C104 57 98 62 90 62H40Z" class="art-fill-mid art-stroke-strong"/>
            <path d="M65 50V30M57 38L65 30L73 38" class="art-glow-line" stroke-width="2.6" stroke-linecap="round" stroke-linejoin="round"/>
          </svg>
        }
        @case ('erp') {
          <svg viewBox="0 0 130 110" fill="none" class="service-art-svg">
            <polygon points="65,102 20,84 65,66 110,84" class="art-fill-soft art-stroke"/>
            <polygon points="65,92 30,78 65,64 100,78" class="art-fill-mid art-stroke-strong"/>
            <rect x="40" y="62" width="10" height="16" rx="2" class="art-tile art-stroke"/>
            <rect x="54" y="52" width="10" height="26" rx="2" class="art-tile art-stroke"/>
            <rect x="68" y="42" width="10" height="36" rx="2" class="art-tile art-stroke-strong"/>
            <rect x="82" y="30" width="10" height="48" rx="2" class="art-fill-mid art-stroke-strong"/>
            <path d="M36 52C52 46 68 35 88 18M79 17L89 17L88 27" class="art-glow-line" stroke-width="2.2" stroke-linecap="round" stroke-linejoin="round"/>
          </svg>
        }
      }
    </div>
  `,
  styles: [`
    :host {
      display: block;
      width: 100%;
    }

    .artwork-wrap {
      --art-soft: var(--srv-art-soft, rgba(69, 123, 157, 0.08));
      --art-mid: var(--srv-art-mid, rgba(69, 123, 157, 0.16));
      --art-tile: var(--srv-art-tile, #F1FAEE);
      --art-stroke: var(--srv-art-stroke, rgba(69, 123, 157, 0.48));
      --art-strong: var(--srv-art-strong, #457B9D);
      --art-muted: var(--srv-art-muted, rgba(69, 123, 157, 0.25));
      --art-glow: var(--srv-art-glow, #1D3557);

      display: flex;
      align-items: center;
      justify-content: center;
      width: 100%;

      &.is-showcase {
        max-width: 260px;
        margin: 0 auto;
        filter: drop-shadow(0 16px 28px rgba(69, 123, 157, 0.14));
      }
    }

    :host-context([data-theme="dark"]) .artwork-wrap {
      --art-soft: rgba(69, 123, 157, 0.14);
      --art-mid: rgba(69, 123, 157, 0.24);
      --art-tile: rgba(69, 123, 157, 0.2);
      --art-stroke: rgba(168, 218, 220, 0.45);
      --art-strong: #A8DADC;
      --art-muted: rgba(168, 218, 220, 0.28);
      --art-glow: #A8DADC;

      &.is-showcase {
        filter: drop-shadow(0 18px 34px rgba(69, 123, 157, 0.28));
      }
    }

    .service-art-svg {
      width: 100%;
      height: auto;
      display: block;
    }

    .art-fill-soft { fill: var(--art-soft); }
    .art-fill-mid { fill: var(--art-mid); }
    .art-tile { fill: var(--art-tile); }
    .art-stroke { stroke: var(--art-stroke); stroke-width: 1.35; }
    .art-stroke-strong { stroke: var(--art-strong); stroke-width: 1.65; }
    .art-stroke-muted { stroke: var(--art-muted); }
    .art-glow-line { stroke: var(--art-glow); }
    .art-dot { fill: var(--art-strong); }
    .art-ai-label {
      fill: var(--art-strong);
      font-size: 10px;
      font-weight: 800;
    }
  `]
})
export class ServiceArtworkComponent {
  serviceId = input.required<string>();
  size = input<'compact' | 'showcase'>('compact');
}
