import { Component, Inject } from '@angular/core';
import { MAT_DIALOG_DATA, MatDialogModule, MatDialogRef } from '@angular/material/dialog';
import { MatButtonModule } from '@angular/material/button';

export interface XacNhanDialogData {
  tieuDe: string;
  noiDung: string;
  nhanDongY?: string;
  nguyHiem?: boolean;
}

@Component({
  selector: 'app-xac-nhan-dialog',
  standalone: true,
  imports: [MatDialogModule, MatButtonModule],
  template: `
    <h2 mat-dialog-title>{{ data.tieuDe }}</h2>
    <mat-dialog-content>
      <p style="margin:0; line-height:1.6;">{{ data.noiDung }}</p>
    </mat-dialog-content>
    <mat-dialog-actions align="end">
      <button mat-button (click)="ref.close(false)">Hủy</button>
      <button
        mat-flat-button
        [class]="data.nguyHiem ? 'nut-nguy-hiem' : 'nut-chinh'"
        (click)="ref.close(true)">
        {{ data.nhanDongY || 'Xác nhận' }}
      </button>
    </mat-dialog-actions>
  `
})
export class XacNhanDialogComponent {
  constructor(
    public ref: MatDialogRef<XacNhanDialogComponent>,
    @Inject(MAT_DIALOG_DATA) public data: XacNhanDialogData
  ) {}
}
