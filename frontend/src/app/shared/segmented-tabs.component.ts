import { Component, EventEmitter, Input, Output } from '@angular/core';

export interface SegmentedTabItem {
  key: string;
  label: string;
  badge?: number;
}

@Component({
  selector: 'app-segmented-tabs',
  standalone: true,
  template: `
    <div class="seg-tabs" role="tablist">
      @for (tab of tabs; track tab.key) {
        <button
          type="button"
          role="tab"
          class="seg-tab"
          [class.seg-tab--active]="activeKey === tab.key"
          [attr.aria-selected]="activeKey === tab.key"
          (click)="select(tab.key)">
          <span>{{ tab.label }}</span>
          @if (tab.badge !== undefined && tab.badge !== null) {
            <span class="seg-tab__badge">{{ tab.badge }}</span>
          }
        </button>
      }
    </div>
  `,
  styles: [`
    .seg-tabs {
      display: inline-flex;
      flex-wrap: wrap;
      gap: 4px;
      padding: 5px;
      background: var(--bg-subtle);
      border: 1px solid var(--line);
      border-radius: var(--radius-control);
    }
    .seg-tab {
      display: inline-flex;
      align-items: center;
      gap: 7px;
      min-height: 36px;
      padding: 6px 14px;
      border: none;
      border-radius: 9px;
      background: transparent;
      color: var(--text-secondary);
      font-family: inherit;
      font-size: 13px;
      font-weight: 500;
      white-space: nowrap;
      cursor: pointer;
      transition: background-color 0.15s, color 0.15s, box-shadow 0.15s;
    }
    .seg-tab:hover:not(.seg-tab--active) {
      color: var(--text-primary);
    }
    .seg-tab--active {
      background: var(--bg-surface);
      color: var(--brand-700);
      font-weight: 600;
      box-shadow: var(--shadow-card);
    }
    .seg-tab__badge {
      padding: 1px 7px;
      border-radius: var(--radius-chip);
      font-size: 11px;
      font-weight: 700;
      background: var(--brand-100);
      color: var(--brand-700);
    }
  `]
})
export class SegmentedTabsComponent {
  @Input() tabs: SegmentedTabItem[] = [];
  @Input() activeKey = '';
  @Output() activeKeyChange = new EventEmitter<string>();

  select(key: string): void {
    if (key !== this.activeKey) {
      this.activeKey = key;
      this.activeKeyChange.emit(key);
    }
  }
}
