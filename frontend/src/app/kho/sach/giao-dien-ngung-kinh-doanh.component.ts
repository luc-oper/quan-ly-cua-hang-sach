import { Component, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { MatDialog, MatDialogModule } from '@angular/material/dialog';
import { MatSnackBar, MatSnackBarModule } from '@angular/material/snack-bar';
import { AlertTriangle, Ban, LucideAngularModule, Search } from 'lucide-angular';
import { ApiService } from '../../core/api.service';
import { SachTomTatDto, layThongBaoLoi } from '../../core/models';
import { MtButtonComponent } from '../../shared/mt-button.component';
import { TrangThaiChipComponent } from '../../shared/trang-thai-chip.component';
import { XacNhanDialogComponent } from '../../shared/xac-nhan-dialog.component';

@Component({
  selector: 'app-giao-dien-ngung-kinh-doanh',
  standalone: true,
  imports: [
    FormsModule,
    MatDialogModule,
    MatSnackBarModule,
    LucideAngularModule,
    MtButtonComponent,
    TrangThaiChipComponent
  ],
  template: `
    <div class="the-noi-dung">
      <p class="phu-de-uc">MH08 · UC06 · Ngừng kinh doanh đầu sách (chuyển trạng thái một chiều)</p>
      @if (loi()) {
        <div class="banner-thong-bao loi">{{ loi() }}</div>
      }

      <div class="thanh-cong-cu">
        <input
          class="mt-input"
          style="min-width:260px;"
          [(ngModel)]="maSachTim"
          (keyup.enter)="taiSach()"
          placeholder="Nhập mã sách cần ngừng kinh doanh" />
        <app-mt-button variant="primary" (clicked)="taiSach()">
          <lucide-icon [img]="SearchIcon" [size]="15" />
          <span>Tải sách</span>
        </app-mt-button>
      </div>

      @if (sach(); as s) {
        <div class="book-summary">
          <div>
            <div class="book-summary__title"><strong>{{ s.maSach }}</strong> – {{ s.tenSach }}</div>
            <div class="book-summary__sub">{{ s.tacGia }} · Tồn: {{ s.soLuongTon }} · Giữ: {{ s.soLuongGiu }}</div>
          </div>
          <app-trang-thai-chip [trangThai]="s.trangThaiKinhDoanh" />
        </div>

        <div class="banner-thong-bao canh-bao">
          <lucide-icon [img]="AlertIcon" [size]="18" />
          <span>Sau khi ngừng kinh doanh, sách vẫn tra cứu được nhưng không thể đặt nhập, đặt trước hoặc bán trực tiếp (không có thao tác kinh doanh lại).</span>
        </div>

        <app-mt-button
          variant="danger"
          [disabled]="s.trangThaiKinhDoanh !== 'DangKinhDoanh'"
          (clicked)="xacNhanNgung(s)">
          <lucide-icon [img]="BanIcon" [size]="16" />
          <span>Ngừng kinh doanh sách này</span>
        </app-mt-button>
      }
    </div>
  `,
  styles: [`
    .book-summary {
      display: flex;
      justify-content: space-between;
      align-items: center;
      gap: 12px;
      padding: 16px;
      border-radius: var(--radius-control);
      border: 1px solid var(--line);
      background: var(--bg-subtle);
      margin-bottom: 16px;
    }
    .book-summary__title {
      font-size: 14.5px;
      color: var(--text-primary);
    }
    .book-summary__sub {
      font-size: 12.5px;
      color: var(--text-secondary);
      margin-top: 4px;
    }
  `]
})
export class GiaoDienNgungKinhDoanhComponent {
  readonly SearchIcon = Search;
  readonly AlertIcon = AlertTriangle;
  readonly BanIcon = Ban;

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
