import { Component, OnInit, signal } from '@angular/core';
import { MatButtonModule } from '@angular/material/button';
import { MatDialog, MatDialogModule } from '@angular/material/dialog';
import { MatSnackBar, MatSnackBarModule } from '@angular/material/snack-bar';
import { ApiService } from '../../core/api.service';
import { PhieuNhapDto, layThongBaoLoi } from '../../core/models';
import { NgayVnPipe, TienTePipe } from '../../shared/tien-te.pipe';
import { TrangThaiChipComponent } from '../../shared/trang-thai-chip.component';
import { XacNhanDialogComponent } from '../../shared/xac-nhan-dialog.component';
import { TuChoiDialogComponent } from '../../shared/tu-choi-dialog.component';

@Component({
  selector: 'app-giao-dien-duyet-phieu-nhap',
  standalone: true,
  imports: [MatButtonModule, MatDialogModule, MatSnackBarModule, NgayVnPipe, TienTePipe, TrangThaiChipComponent],
  template: `
    <p class="phu-de-uc">MH16 · UC11 · Phê duyệt phiếu nhập hàng (cộng tồn kho & ghi lịch sử)</p>
    @if (loi()) {
      <div class="banner-thong-bao loi">{{ loi() }}</div>
    }
    <div class="bo-cuc-hai-cot">
      <div class="the-noi-dung">
        <h4 style="margin:0 0 12px 0;">Chờ duyệt ({{ danhSach().length }})</h4>
        @if (danhSach().length === 0) {
          <p style="color:var(--chu-phu);">Không có phiếu nhập nào đang chờ duyệt.</p>
        }
        @for (p of danhSach(); track p.id) {
          <div class="muc-cho" [class.chon]="dangChon()?.id === p.id" (click)="dangChon.set(p)">
            <div style="display:flex; justify-content:space-between; align-items:center;">
              <strong>{{ p.maPhieu }}</strong>
              <app-trang-thai-chip [trangThai]="p.trangThai" />
            </div>
            <div style="font-size:12.5px; color:var(--chu-phu); margin-top:4px;">
              Đơn {{ p.maDonDatNCC }} · <span class="so-tien">{{ p.tongTienNhap | tienTe }}</span>
            </div>
          </div>
        }
      </div>

      <div class="the-noi-dung">
        @if (dangChon(); as p) {
          <div style="display:flex; justify-content:space-between; align-items:center; margin-bottom:10px;">
            <div>
              <h3 style="margin:0;">{{ p.maPhieu }} (theo {{ p.maDonDatNCC }})</h3>
              <div style="font-size:13px; color:var(--chu-phu);">
                NCC: {{ p.tenNCC }} · Người lập: {{ p.tenNguoiLap }} · Ngày lập: {{ p.ngayLap | ngayVn }}
              </div>
            </div>
            <span class="so-tien" style="font-size:18px;">{{ p.tongTienNhap | tienTe }}</span>
          </div>

          @if (p.ghiChuChenhLech) {
            <div class="banner-thong-bao canh-bao">
              ⚠ Ghi chú chênh lệch: {{ p.ghiChuChenhLech }}
            </div>
          }

          <table class="bang-du-lieu" style="margin-bottom:14px;">
            <thead>
              <tr>
                <th>Mã sách</th>
                <th>Tên sách</th>
                <th class="can-phai">Thực nhận</th>
                <th class="can-phai">Đơn giá</th>
                <th class="can-phai">Chiết khấu</th>
                <th class="can-phai">Thành tiền</th>
                <th class="can-phai">Tồn → Sau duyệt</th>
              </tr>
            </thead>
            <tbody>
              @for (c of p.chiTiets; track c.id) {
                <tr>
                  <td>{{ c.maSach }}</td>
                  <td>{{ c.tenSach }}</td>
                  <td class="can-phai"><strong>{{ c.soLuongThucNhan }}</strong></td>
                  <td class="can-phai">{{ c.donGiaNhap | tienTe }}</td>
                  <td class="can-phai">{{ c.chietKhau | tienTe }}</td>
                  <td class="can-phai so-tien">{{ c.thanhTien | tienTe }}</td>
                  <td class="can-phai">{{ c.tonHienTai }} → <strong>{{ c.tonHienTai + c.soLuongThucNhan }}</strong></td>
                </tr>
              }
            </tbody>
          </table>

          <div class="banner-thong-bao thong-tin">
            ⓘ Phê duyệt sẽ chuyển qua Đã duyệt, cộng tồn kho một lần, ghi lịch sử biến động và kết thúc ở Đã cập nhật tồn (trong cùng giao dịch).
          </div>

          <div style="display:flex; gap:10px; justify-content:flex-end;">
            <button mat-stroked-button color="warn" (click)="tuChoi(p)">Từ chối</button>
            <button mat-flat-button class="nut-chinh" (click)="pheDuyet(p)">Phê duyệt & cộng tồn</button>
          </div>
        } @else {
          <p style="color:var(--chu-phu);">Chọn một phiếu nhập bên trái để kiểm tra và phê duyệt.</p>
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
export class GiaoDienDuyetPhieuNhapComponent implements OnInit {
  readonly danhSach = signal<PhieuNhapDto[]>([]);
  readonly dangChon = signal<PhieuNhapDto | null>(null);
  readonly loi = signal('');

  constructor(private api: ApiService, private dialog: MatDialog, private snack: MatSnackBar) {}

  ngOnInit(): void { this.tai(); }

  tai(): void {
    this.api.layDuyetPhieuNhap().subscribe((res) => {
      this.danhSach.set(res);
      this.dangChon.set(res[0] ?? null);
    });
  }

  pheDuyet(p: PhieuNhapDto): void {
    const ref = this.dialog.open(XacNhanDialogComponent, {
      data: {
        tieuDe: 'Phê duyệt phiếu nhập',
        noiDung: `Phê duyệt phiếu ${p.maPhieu}? Tồn kho sẽ được cộng ngay và không thể hoàn tác.`,
        nhanDongY: 'Phê duyệt & cộng tồn'
      }
    });
    ref.afterClosed().subscribe((ok) => {
      if (!ok) return;
      this.loi.set('');
      this.api.pheDuyetPhieuNhap(p.id).subscribe({
        next: () => {
          this.snack.open(`Phiếu ${p.maPhieu} đã cập nhật tồn kho thành công.`, 'Đóng', { duration: 3500 });
          this.tai();
        },
        error: (err) => this.loi.set(layThongBaoLoi(err))
      });
    });
  }

  tuChoi(p: PhieuNhapDto): void {
    const ref = this.dialog.open(TuChoiDialogComponent, { data: { tieuDe: `Từ chối phiếu ${p.maPhieu}` } });
    ref.afterClosed().subscribe((lyDo: string | null) => {
      if (!lyDo) return;
      this.loi.set('');
      this.api.tuChoiPhieuNhap(p.id, lyDo).subscribe({
        next: () => {
          this.snack.open(`Đã từ chối phiếu ${p.maPhieu}.`, 'Đóng', { duration: 3000 });
          this.tai();
        },
        error: (err) => this.loi.set(layThongBaoLoi(err))
      });
    });
  }
}
