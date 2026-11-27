import { Component, OnInit, signal } from '@angular/core';
import { MatButtonModule } from '@angular/material/button';
import { MatDialog, MatDialogModule } from '@angular/material/dialog';
import { MatSnackBar, MatSnackBarModule } from '@angular/material/snack-bar';
import { ApiService } from '../../core/api.service';
import { DonDatNCCDto, layThongBaoLoi } from '../../core/models';
import { NgayVnPipe } from '../../shared/tien-te.pipe';
import { TrangThaiChipComponent } from '../../shared/trang-thai-chip.component';
import { XacNhanDialogComponent } from '../../shared/xac-nhan-dialog.component';
import { TuChoiDialogComponent } from '../../shared/tu-choi-dialog.component';

@Component({
  selector: 'app-giao-dien-duyet-don-dat',
  standalone: true,
  imports: [MatButtonModule, MatDialogModule, MatSnackBarModule, NgayVnPipe, TrangThaiChipComponent],
  template: `
    <p class="phu-de-uc">MH15 · UC09 · Phê duyệt đơn đặt hàng nhà cung cấp</p>
    @if (loi()) {
      <div class="banner-thong-bao loi">{{ loi() }}</div>
    }
    <div class="bo-cuc-hai-cot">
      <div class="the-noi-dung">
        <h4 style="margin:0 0 12px 0;">Chờ duyệt ({{ danhSach().length }})</h4>
        @if (danhSach().length === 0) {
          <p style="color:var(--chu-phu);">Không có đơn đặt NCC nào đang chờ duyệt.</p>
        }
        @for (d of danhSach(); track d.id) {
          <div class="muc-cho" [class.chon]="dangChon()?.id === d.id" (click)="dangChon.set(d)">
            <div style="display:flex; justify-content:space-between; align-items:center;">
              <strong>{{ d.maDon }}</strong>
              <app-trang-thai-chip [trangThai]="d.trangThai" />
            </div>
            <div style="font-size:12.5px; color:var(--chu-phu); margin-top:4px;">
              {{ d.tenNCC }} · {{ d.ngayLap | ngayVn }} · {{ d.chiTiets.length }} sách
            </div>
          </div>
        }
      </div>

      <div class="the-noi-dung">
        @if (dangChon(); as d) {
          <div style="display:flex; justify-content:space-between; align-items:center; margin-bottom:12px;">
            <div>
              <h3 style="margin:0;">{{ d.maDon }}</h3>
              <div style="font-size:13px; color:var(--chu-phu);">
                NCC: {{ d.tenNCC }} · Người lập: {{ d.tenNguoiLap }} · Ngày lập: {{ d.ngayLap | ngayVn }}
              </div>
            </div>
            <app-trang-thai-chip [trangThai]="d.trangThai" />
          </div>

          <table class="bang-du-lieu" style="margin-bottom:14px;">
            <thead>
              <tr>
                <th>Mã sách</th>
                <th>Tên sách</th>
                <th class="can-phai">SL đặt</th>
                <th class="can-phai">Tồn hiện tại</th>
              </tr>
            </thead>
            <tbody>
              @for (c of d.chiTiets; track c.id) {
                <tr>
                  <td>{{ c.maSach }}</td>
                  <td>{{ c.tenSach }}</td>
                  <td class="can-phai"><strong>{{ c.soLuongDat }}</strong></td>
                  <td class="can-phai">{{ c.soLuongTonHienTai }}</td>
                </tr>
              }
            </tbody>
          </table>

          <div class="banner-thong-bao thong-tin">
            ⓘ Phê duyệt đơn đặt NCC không làm thay đổi tồn kho.
          </div>

          <div style="display:flex; gap:10px; justify-content:flex-end;">
            <button mat-stroked-button color="warn" (click)="tuChoi(d)">Từ chối</button>
            <button mat-flat-button class="nut-chinh" (click)="pheDuyet(d)">Phê duyệt đơn</button>
          </div>
        } @else {
          <p style="color:var(--chu-phu);">Chọn một đơn đặt NCC bên trái để xem chi tiết và phê duyệt.</p>
        }
      </div>
    </div>
  `,
  styles: [`
    .muc-cho {
      padding: 10px 12px;
      border: 1px solid var(--vien);
      border-radius: 8px;
      margin-bottom: 8px;
      cursor: pointer;
    }
    .muc-cho.chon {
      border-color: var(--mau-chinh);
      background: #f0fdfa;
    }
  `]
})
export class GiaoDienDuyetDonDatComponent implements OnInit {
  readonly danhSach = signal<DonDatNCCDto[]>([]);
  readonly dangChon = signal<DonDatNCCDto | null>(null);
  readonly loi = signal('');

  constructor(private api: ApiService, private dialog: MatDialog, private snack: MatSnackBar) {}

  ngOnInit(): void { this.tai(); }

  tai(): void {
    this.api.layDuyetDonDat().subscribe((res) => {
      this.danhSach.set(res);
      this.dangChon.set(res[0] ?? null);
    });
  }

  pheDuyet(d: DonDatNCCDto): void {
    const ref = this.dialog.open(XacNhanDialogComponent, {
      data: {
        tieuDe: 'Phê duyệt đơn đặt NCC',
        noiDung: `Xác nhận phê duyệt đơn ${d.maDon} gửi ${d.tenNCC}?`,
        nhanDongY: 'Phê duyệt'
      }
    });
    ref.afterClosed().subscribe((ok) => {
      if (!ok) return;
      this.loi.set('');
      this.api.pheDuyetDonDat(d.id).subscribe({
        next: () => {
          this.snack.open(`Đã phê duyệt đơn ${d.maDon}.`, 'Đóng', { duration: 3000 });
          this.tai();
        },
        error: (err) => this.loi.set(layThongBaoLoi(err))
      });
    });
  }

  tuChoi(d: DonDatNCCDto): void {
    const ref = this.dialog.open(TuChoiDialogComponent, { data: { tieuDe: `Từ chối đơn ${d.maDon}` } });
    ref.afterClosed().subscribe((lyDo: string | null) => {
      if (!lyDo) return;
      this.loi.set('');
      this.api.tuChoiDonDat(d.id, lyDo).subscribe({
        next: () => {
          this.snack.open(`Đã từ chối đơn ${d.maDon}.`, 'Đóng', { duration: 3000 });
          this.tai();
        },
        error: (err) => this.loi.set(layThongBaoLoi(err))
      });
    });
  }
}
