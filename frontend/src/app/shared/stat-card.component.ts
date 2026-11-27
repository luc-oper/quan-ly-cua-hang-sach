import { Component, Input } from '@angular/core';
import { RouterLink } from '@angular/router';
import { LucideAngularModule, LucideIconData } from 'lucide-angular';

export type StatTone = 'brand' | 'success' | 'warning' | 'danger' | 'info';

@Component({
  selector: 'app-stat-card',
  standalone: true,
  imports: [RouterLink, LucideAngularModule],
  template: `
    <div class="stat-card">
      <div class="stat-card__top">
        <span class="stat-card__label">{{ label }}</span>
        @if (icon) {
          <span class="stat-card__icon" [class]="'stat-card__icon stat-card__icon--' + tone">
            <lucide-icon [img]="icon" [size]="18" />
          </span>
        }
      </div>
      <div class="stat-card__value">{{ value }}</div>
      @if (linkTo) {
        <a
          class="stat-card__link"
          [class]="'stat-card__link stat-card__link--' + tone"
          [routerLink]="linkTo"
          [queryParams]="queryParams">
          {{ subtitle }}
        </a>
      } @else if (subtitle) {
        <div class="stat-card__sub">{{ subtitle }}</div>
      }
    </div>
  `,
  styles: [`
    .stat-card {
      background: var(--bg-surface);
      border: 1px solid var(--line);
      border-radius: var(--radius-card);
      box-shadow: var(--shadow-card);
      padding: 20px 22px;
      display: flex;
      flex-direction: column;
      gap: 10px;
      height: 100%;
    }
    .stat-card__top {
      display: flex;
      align-items: center;
      justify-content: space-between;
      gap: 10px;
    }
    .stat-card__label {
      font-size: 13px;
      font-weight: 500;
      color: var(--text-secondary);
    }
    .stat-card__icon {
      width: 38px;
      height: 38px;
      border-radius: var(--radius-control);
      display: inline-flex;
      align-items: center;
      justify-content: center;
      flex-shrink: 0;
    }
    .stat-card__icon--brand { background: var(--brand-100); color: var(--brand-700); }
    .stat-card__icon--success { background: var(--success-bg); color: var(--success); }
    .stat-card__icon--warning { background: var(--warning-bg); color: var(--warning); }
    .stat-card__icon--danger { background: var(--danger-bg); color: var(--danger); }
    .stat-card__icon--info { background: var(--info-bg); color: var(--info); }
    .stat-card__value {
      font-size: 30px;
      font-weight: 700;
      color: var(--text-primary);
      line-height: 1.15;
    }
    .stat-card__link {
      font-size: 12.5px;
      font-weight: 600;
      text-decoration: none;
    }
    .stat-card__link:hover {
      text-decoration: underline;
    }
    .stat-card__link--brand { color: var(--brand-700); }
    .stat-card__link--success { color: var(--success); }
    .stat-card__link--warning { color: var(--warning); }
    .stat-card__link--danger { color: var(--danger); }
    .stat-card__link--info { color: var(--info); }
    .stat-card__sub {
      font-size: 12.5px;
      color: var(--text-muted);
    }
  `]
})
export class StatCardComponent {
  @Input() label = '';
  @Input() value: string | number = '';
  @Input() subtitle = '';
  @Input() tone: StatTone = 'brand';
  @Input() icon?: LucideIconData;
  @Input() linkTo?: string;
  @Input() queryParams?: Record<string, string>;
}
