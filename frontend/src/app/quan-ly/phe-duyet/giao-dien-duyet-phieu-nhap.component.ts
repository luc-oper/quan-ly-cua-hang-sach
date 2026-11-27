import { Component, OnInit, signal } from '@angular/core';
import { MatDialog, MatDialogModule } from '@angular/material/dialog';
import { MatSnackBar, MatSnackBarModule } from '@angular/material/snack-bar';
import { AlertTriangle, CheckCircle2, Info, LucideAngularModule, XCircle } from 'lucide-angular';
import { ApiService } from '../../core/api.service';
import { PhieuNhapDto, layThongBaoLoi } from '../../core/models';
import { DataTableColumn, DataTableComponent } from '../../shared/data-table.component';
import { MtButtonComponent } from '../../shared/mt-button.component';
import { NgayVnPipe, TienTePipe } from '../../shared/tien-te.pipe';
import { TrangThaiChipComponent } from '../../shared/trang-thai-chip.component';
import { TuChoiDialogComponent } from '../../shared/tu-choi-dialog.component';
import { XacNhanDialogComponent } from '../../shared/xac-nhan-dialog.component';

@Component({
  selector: 'app-giao-dien-duyet-phieu-nhap',
  standalone: true,
  imports: [
    MatDialogModule,
    MatSnackBarModule,
    LucideAngularModule,
    DataTableComponent,
    MtButtonComponent,
    NgayVnPipe,
    TienTePipe,
    TrangThaiChipComponent
  ],
  template: `
    @if (loi()) {
      <div class="banner-thong-bao loi">{{ loi() }}</div>
    }

    <div class="bo-cuc-hai-cot">
      <div class="the-noi-dung">
        <div class="panel-title">
          <h4>Phiếu nhập chờ duyệt</h4>
          <span class="count-pill">{{ danhSach().length }}</span>
        </div>

        @if (danhSach().length === 0) {
          <p class="empty-note">Không có phiếu nhập nào đang chờ duyệt.</p>
        }

        <div class="queue-list">
          @for (p of danhSach(); track p.id) {
            <button
              type="button"
              class="queue-card"
              [class.queue-card--active]="dangChon()?.id === p.id"
              (click)="dangChon.set(p)">
              <div class="queue-card__top">
                <strong>{{ p.maPhieu }}</strong>
                <app-trang-thai-chip [trangThai]="p.trangThai" />
              </div>
              <div class="queue-card__meta">Đơn {{ p.maDonDatNCC }} · {{ p.tenNCC }}</div>
              <div class="queue-card__meta so-tien">{{ p.tongTienNhap | tienTe }}</div>
            </button>
          }
        </div>
      </div>

      <div class="the-noi-dung">
        @if (dangChon(); as p) {
          <div class="detail-head">
            <div>
              <h3>{{ p.maPhieu }} (theo {{ p.maDonDatNCC }})</h3>
              <p>NCC: {{ p.tenNCC }} · Người lập: {{ p.tenNguoiLap }} · Ngày lập: {{ p.ngayLap | ngayVn }}</p>
            </div>
            <div class="total-highlight">{{ p.tongTienNhap | tienTe }}</div>
          </div>

          @if (p.ghiChuChenhLech) {
            <div class="banner-thong-bao canh-bao">
              <lucide-icon [img]="AlertIcon" [size]="18" />
              <span>Ghi chú chênh lệch: {{ p.ghiChuChenhLech }}</span>
            </div>
          }

          <app-data-table [columns]="cotChiTiet" [empty]="p.chiTiets.length === 0">
            @for (c of p.chiTiets; track c.id) {
              <tr>
                <td><strong>{{ c.maSach }}</strong></td>
                <td>{{ c.tenSach }}</td>
                <td class="can-phai"><strong>{{ c.soLuongThucNhan }}</strong></td>
                <td class="can-phai">{{ c.donGiaNhap | tienTe }}</td>
                <td class="can-phai">{{ c.chietKhau | tienTe }}</td>
                <td class="can-phai so-tien">{{ c.thanhTien | tienTe }}</td>
                <td class="can-phai">{{ c.tonHienTai }} → <strong>{{ c.tonHienTai + c.soLuongThucNhan }}</strong></td>
              </tr>
            }
          </app-data-table>

          <div class="banner-thong-bao thong-tin" style="margin-top:16px;">
            <lucide-icon [img]="InfoIcon" [size]="18" />
            <span>Phê duyệt sẽ chuyển qua Đã duyệt, cộng tồn kho một lần, ghi lịch sử biến động và kết thúc ở Đã cập nhật tồn trong cùng giao dịch.</span>
          </div>

          <div class="action-row">
            <app-mt-button variant="danger" (clicked)="tuChoi(p)">
              <lucide-icon [img]="RejectIcon" [size]="16" />
              <span>Từ chối</span>
            </app-mt-button>
            <app-mt-button variant="primary" (clicked)="pheDuyet(p)">
              <lucide-icon [img]="CheckIcon" [size]="16" />
              <span>Phê duyệt &amp; cộng tồn</span>
            </app-mt-button>
          </div>
        } @else {
          <p class="empty-note">Chọn một phiếu nhập bên trái để kiểm tra và phê duyệt.</p>
        }
      </div>
    </div>
  `,
  styles: [`
    .panel-title { display: flex; justify-content: space-between; align-items: center; margin-bottom: 14px; }
    .panel-title h4 { margin: 0; font-size: 15px; font-weight: 700; color: var(--text-primary); }
    .count-pill { padding: 2px 9px; border-radius: var(--radius-chip); background: var(--brand-100); color: var(--brand-700); font-size: 12px; font-weight: 700; }
    .queue-list { display: flex; flex-direction: column; gap: 10px; }
    .queue-card { width: 100%; text-align: left; padding: 14px; border-radius: var(--radius-control); border: 1px solid var(--line); background: var(--bg-surface); cursor: pointer; font-family: inherit; }
    .queue-card:hover { background: var(--bg-subtle); }
    .queue-card--active { border-color: var(--brand-600); background: var(--brand-50); }
    .queue-card__top { display: flex; justify-content: space-between; align-items: center; gap: 8px; margin-bottom: 6px; color: var(--text-primary); }
    .queue-card__meta { font-size: 12px; color: var(--text-secondary); line-height: 1.5; }
    .detail-head { display: flex; justify-content: space-between; align-items: flex-start; gap: 12px; margin-bottom: 16px; flex-wrap: wrap; }
    .detail-head h3 { margin: 0 0 4px 0; font-size: 18px; font-weight: 700; color: var(--text-primary); }
    .detail-head p { margin: 0; font-size: 13px; color: var(--text-secondary); }
    .total-highlight { font-size: 20px; font-weight: 700; color: var(--brand-700); }
    .action-row { display: flex; justify-content: flex-end; gap: 10px; margin-top: 16px; }
    .empty-note { color: var(--text-muted); margin: 0; font-size: 13.5px; }
  `]
})
export class GiaoDienDuyetPhieuNhapComponent implements OnInit {
  readonly InfoIcon = Info;
  readonly AlertIcon = AlertTriangle;
  readonly CheckIcon = CheckCircle2;
  readonly RejectIcon = XCircle;

  readonly danhSach = signal<PhieuNhapDto[]>([]);
  readonly dangChon = signal<PhieuNhapDto | null>(null);
  readonly loi = signal('');

  readonly cotChiTiet: DataTableColumn[] = [
    { label: 'Mã sách', width: '90px' },
    { label: 'Tên sách' },
    { label: 'Thực nhận', align: 'right', width: '95px' },
    { label: 'Đơn giá', align: 'right', width: '105px' },
    { label: 'Chiết khấu', align: 'right', width: '100px' },
    { label: 'Thành tiền', align: 'right', width: '115px' },
    { label: 'Tồn → Sau', align: 'right', width: '105px' }
  ];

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
