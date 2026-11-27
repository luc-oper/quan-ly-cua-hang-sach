import { Component, EventEmitter, Input, Output } from '@angular/core';

export type MtButtonVariant = 'primary' | 'secondary' | 'ghost' | 'danger';
export type MtButtonSize = 'sm' | 'md' | 'lg';

@Component({
  selector: 'mt-button',
  standalone: true,
  template: `
    <button
      [type]="type"
      [disabled]="disabled"
      [class]="'mt-btn mt-btn-' + variant + ' mt-btn-' + size + (fullWidth ? ' mt-btn-full' : '')"
      (click)="clicked.emit($event)">
      <ng-content />
    </button>
  `,
  styles: [`
    :host {
      display: inline-block;
    }
    :host([fullWidth="true"]),
    :host(.full-width) {
      display: block;
      width: 100%;
    }
    .mt-btn {
      display: inline-flex;
      align-items: center;
      justify-content: center;
      gap: 8px;
      border-radius: var(--radius-control);
      font-family: inherit;
      font-weight: 600;
      cursor: pointer;
      border: 1px solid transparent;
      transition: background-color 0.15s, border-color 0.15s, color 0.15s, opacity 0.15s;
      white-space: nowrap;
    }
    .mt-btn:disabled {
      opacity: 0.55;
      cursor: not-allowed;
    }
    .mt-btn-sm {
      height: 34px;
      padding: 0 12px;
      font-size: 12.5px;
    }
    .mt-btn-md {
      height: 40px;
      padding: 0 16px;
      font-size: 13.5px;
    }
    .mt-btn-lg {
      height: 46px;
      padding: 0 22px;
      font-size: 14px;
    }
    .mt-btn-full {
      width: 100%;
    }
    .mt-btn-primary {
      background: var(--brand-700);
      color: var(--bg-surface);
    }
    .mt-btn-primary:hover:not(:disabled) {
      background: var(--brand-600);
    }
    .mt-btn-secondary {
      background: var(--bg-surface);
      color: var(--brand-700);
      border-color: var(--brand-100);
    }
    .mt-btn-secondary:hover:not(:disabled) {
      background: var(--brand-50);
      border-color: var(--brand-600);
    }
    .mt-btn-ghost {
      background: transparent;
      color: var(--text-secondary);
      border-color: var(--line);
    }
    .mt-btn-ghost:hover:not(:disabled) {
      background: var(--bg-subtle);
      color: var(--text-primary);
    }
    .mt-btn-danger {
      background: var(--danger-bg);
      color: var(--danger);
      border-color: var(--danger-bg);
    }
    .mt-btn-danger:hover:not(:disabled) {
      background: var(--danger);
      color: var(--bg-surface);
    }
  `]
})
export class ButtonComponent {
  @Input() variant: MtButtonVariant = 'primary';
  @Input() size: MtButtonSize = 'md';
  @Input() type: 'button' | 'submit' = 'button';
  @Input() disabled = false;
  @Input() fullWidth = false;
  @Output() clicked = new EventEmitter<MouseEvent>();
}
