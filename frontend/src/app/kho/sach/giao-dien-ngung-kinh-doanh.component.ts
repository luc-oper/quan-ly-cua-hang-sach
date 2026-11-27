import { Component, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { MatButtonModule } from '@angular/material/button';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatDialog, MatDialogModule } from '@angular/material/dialog';
import { MatSnackBar, MatSnackBarModule } from '@angular/material/snack-bar';
import { ApiService } from '../../core/api.service';
import { SachTomTatDto, layThongBaoLoi } from '../../core/models';
import { TrangThaiChipComponent } from '../../shared/trang-thai-chip.component';
import { XacNhanDialogComponent } from '../../shared/xac-nhan-dialog.component';

@Component({
  selector: 'app-giao-dien-ngung-kinh-doanh',
  standalone: true,
  imports: [FormsModule, MatButtonModule, MatFormFieldModule, MatInputModule, MatDialogModule, MatSnackBarModule, TrangThaiChipComponent],
  template: `
    <p class="phu-de-uc">MH08 · UC06 · Ngừng kinh doanh đầu sách (chuyển trạng thái một chiều)</p>
    <div class="the-noi-dung">
      @if (loi()) {
        <div class="banner-thong-bao loi">{{ loi() }}</div>
      }
      <div class="thanh-cong-cu">
        <mat-form-field appearance="outline" style="min-width:260px;">
          <mat-label>Mã sách</mat-label>
          <input matInput [(ngModel)]="maSachTim" (keyup.enter)="taiSach()" />
        </mat-form-field>
        <button mat-flat-button class="nut-chinh" (click)="taiSach()">Tải sách</button>
      </div>

      @if (sach(); as s) {
        <div style="display:flex; justify-content:space-between; align-items:center; padding:12px; border:1px solid var(--vien); border-radius:8px; margin-bottom:14px;">
          <div>
            <div><strong>{{ s.maSach }}</strong> – {{ s.tenSach }}</div>
            <div style="font-size:13px; color:var(--chu-phu);">{{ s.tacGia }} · Tồn: {{ s.soLuongTon }} · Giữ: {{ s.soLuongGiu }}</div>
          </div>
          <app-trang-thai-chip [trangThai]="s.trangThaiKinhDoanh" />
        </div>

        <div class="banner-thong-bao canh-bao">
          ⚠ Sau khi ngừng kinh doanh, sách vẫn tra cứu được nhưng không thể đặt nhập, đặt trước hoặc bán trực tiếp (không có thao tác kinh doanh lại).
        </div>

        <button
          mat-flat-button
          class="nut-nguy-hiem"
          [disabled]="s.trangThaiKinhDoanh !== 'DangKinhDoanh'"
          (click)="xacNhanNgung(s)">
          Ngừng kinh doanh sách này
        </button>
      }
    </div>
  `
})
export class GiaoDienNgungKinhDoanhComponent {
  readonly sach = signal<SachTomTatDto | null>(null);
  readonly loi = signal('');
  maSachTim = '';

  constructor(private api: ApiService, private dialog: MatDialog, private snack: MatSnackBar) {}

  taiSach(): void {
    this.loi.set('');
    this.api.laySachTheoMa(this.maSachTim).subscribe({
      next: (s) => this.sach.set(s),
      error: (err) => {
        this.sach.set(null);
        this.loi.set(layThongBaoLoi(err));
      }
    });
  }

  xacNhanNgung(s: SachTomTatDto): void {
    const ref = this.dialog.open(XacNhanDialogComponent, {
      data: {
        tieuDe: 'Xác nhận ngừng kinh doanh',
        noiDung: `Chuyển sách ${s.maSach} – "${s.tenSach}" sang trạng thái Ngừng kinh doanh? Thao tác này không thể đảo ngược.`,
        nhanDongY: 'Ngừng kinh doanh',
        nguyHiem: true
      }
    });
    ref.afterClosed().subscribe((ok) => {
      if (!ok) return;
      this.loi.set('');
      this.api.ngungKinhDoanh(s.maSach).subscribe({
        next: (updated) => {
          this.sach.set(updated);
          this.snack.open(`Sách ${updated.maSach} đã ngừng kinh doanh.`, 'Đóng', { duration: 3000 });
        },
        error: (err) => this.loi.set(layThongBaoLoi(err))
      });
    });
  }
}
