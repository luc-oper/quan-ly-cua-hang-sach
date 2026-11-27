import { Component, Input } from '@angular/core';

export interface DataTableColumn {
  label: string;
  align?: 'left' | 'center' | 'right';
  width?: string;
}

@Component({
  selector: 'app-data-table',
  standalone: true,
  template: `
    <div class="dt-wrap">
      <table class="dt-table">
        <thead>
          <tr>
            @for (col of columns; track col.label) {
              <th
                [style.width]="col.width || null"
                [class.dt-right]="col.align === 'right'"
                [class.dt-center]="col.align === 'center'">
                {{ col.label }}
              </th>
            }
          </tr>
        </thead>
        <tbody>
          <ng-content />
        </tbody>
      </table>
      @if (empty) {
        <div class="dt-empty">{{ emptyMessage }}</div>
      }
    </div>
  `,
  styles: [`
    .dt-wrap {
      width: 100%;
      overflow-x: auto;
      border: 1px solid var(--line);
      border-radius: var(--radius-control);
      background: var(--bg-surface);
    }
    .dt-table {
      width: 100%;
      border-collapse: collapse;
      font-size: 13.5px;
    }
    .dt-table thead th {
      text-align: left;
      padding: 12px 16px;
      background: var(--bg-subtle);
      color: var(--text-secondary);
      font-size: 12px;
      font-weight: 600;
      letter-spacing: 0.02em;
      text-transform: uppercase;
      border-bottom: 1px solid var(--line);
      white-space: nowrap;
    }
    .dt-table :where(td) {
      padding: 14px 16px;
      border-bottom: 1px solid var(--line);
      color: var(--text-primary);
      vertical-align: middle;
    }
    .dt-table :where(tbody tr:last-child td) {
      border-bottom: none;
    }
    .dt-table :where(tbody tr:hover td) {
      background: var(--brand-50);
    }
    .dt-right {
      text-align: right !important;
    }
    .dt-center {
      text-align: center !important;
    }
    .dt-empty {
      padding: 28px 16px;
      text-align: center;
      color: var(--text-muted);
      font-size: 13.5px;
    }
  `]
})
export class DataTableComponent {
  @Input() columns: DataTableColumn[] = [];
  @Input() empty = false;
  @Input() emptyMessage = 'Không có dữ liệu phù hợp.';
}
