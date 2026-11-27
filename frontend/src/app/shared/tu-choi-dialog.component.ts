import { Component, Inject } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { MAT_DIALOG_DATA, MatDialogModule, MatDialogRef } from '@angular/material/dialog';
import { MatButtonModule } from '@angular/material/button';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';

@Component({
  selector: 'app-tu-choi-dialog',
  standalone: true,
  imports: [FormsModule, MatDialogModule, MatButtonModule, MatFormFieldModule, MatInputModule],
  template: `
    <h2 mat-dialog-title>{{ data?.tieuDe || 'Nhập lý do từ chối' }}</h2>
    <mat-dialog-content>
      <mat-form-field appearance="outline" style="width:100%; min-width:360px; margin-top:8px;">
        <mat-label>Lý do từ chối (5–255 ký tự)</mat-label>
        <textarea matInput rows="3" [(ngModel)]="lyDo" maxlength="255" placeholder="Nhập lý do cụ thể..."></textarea>
        <mat-hint align="end">{{ lyDo.trim().length }}/255</mat-hint>
      </mat-form-field>
    </mat-dialog-content>
    <mat-dialog-actions align="end">
      <button mat-button (click)="ref.close(null)">Hủy</button>
      <button
        mat-flat-button
        class="nut-nguy-hiem"
        [disabled]="lyDo.trim().length < 5"
        (click)="ref.close(lyDo.trim())">
        Xác nhận từ chối
      </button>
    </mat-dialog-actions>
  `
})
export class TuChoiDialogComponent {
  lyDo = '';
  constructor(
    public ref: MatDialogRef<TuChoiDialogComponent>,
    @Inject(MAT_DIALOG_DATA) public data: { tieuDe?: string } | null
  ) {}
}
