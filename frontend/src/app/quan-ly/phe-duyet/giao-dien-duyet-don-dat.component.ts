import { Component, OnInit, signal } from '@angular/core';
import { MatDialog, MatDialogModule } from '@angular/material/dialog';
import { MatSnackBar, MatSnackBarModule } from '@angular/material/snack-bar';
import { CheckCircle2, Info, LucideAngularModule, XCircle } from 'lucide-angular';
import { ApiService } from '../../core/api.service';
import { DonDatNCCDto, layThongBaoLoi } from '../../core/models';
import { DataTableColumn, DataTableComponent } from '../../shared/data-table.component';
import { MtButtonComponent } from '../../shared/mt-button.component';
import { NgayVnPipe } from '../../shared/tien-te.pipe';
import { TrangThaiChipComponent } from '../../shared/trang-thai-chip.component';
import { TuChoiDialogComponent } from '../../shared/tu-choi-dialog.component';
import { XacNhanDialogComponent } from '../../shared/xac-nhan-dialog.component';

@Component({
  selector: 'app-giao-dien-duyet-don-dat',
  standalone: true,
  imports: [
    MatDialogModule,
    MatSnackBarModule,
    LucideAngularModule,
    DataTableComponent,
    MtButtonComponent,
    NgayVnPipe,
    TrangThaiChipComponent
  ],
  template: `
    @if (loi()) {
      <div class="banner-thong-bao loi">{{ loi() }}</div>
    }

    <div class="bo-cuc-hai-cot">
      <div class="the-noi-dung">
        <div class="panel-title">
          <h4>Đơn đặt NCC chờ duyệt</h4>
          <span class="count-pill">{{ danhSach().length }}</span>
        </div>

        @if (danhSach().length === 0) {
          <p class="empty-note">Không có đơn đặt NCC nào đang chờ duyệt.</p>
        }

        <div class="queue-list">
          @for (d of danhSach(); track d.id) {
            <button
              type="button"
              class="queue-card"
              [class.queue-card--active]="dangChon()?.id === d.id"
              (click)="dangChon.set(d)">
              <div class="queue-card__top">
                <strong>{{ d.maDon }}</strong>
                <app-trang-thai-chip [trangThai]="d.trangThai" />
              </div>
              <div class="queue-card__meta">{{ d.tenNCC }}</div>
              <div class="queue-card__meta">{{ d.ngayLap | ngayVn }} · {{ d.chiTiets.length }} đầu sách</div>
            </button>
          }
        </div>
      </div>

      <div class="the-noi-dung">
        @if (dangChon(); as d) {
          <div class="detail-head">
            <div>
              <h3>{{ d.maDon }}</h3>
              <p>NCC: {{ d.tenNCC }} · Người lập: {{ d.tenNguoiLap }} · Ngày lập: {{ d.ngayLap | ngayVn }}</p>
            </div>
            <app-trang-thai-chip [trangThai]="d.trangThai" />
          </div>

          <app-data-table [columns]="cotChiTiet" [empty]="d.chiTiets.length === 0">
            @for (c of d.chiTiets; track c.id) {
              <tr>
                <td><strong>{{ c.maSach }}</strong></td>
                <td>{{ c.tenSach }}</td>
                <td class="can-phai"><strong>{{ c.soLuongDat }}</strong></td>
                <td class="can-phai text-sec">{{ c.soLuongTonHienTai }}</td>
              </tr>
            }
          </app-data-table>

          <div class="banner-thong-bao thong-tin" style="margin-top:16px;">
            <lucide-icon [img]="InfoIcon" [size]="18" />
            <span>Phê duyệt đơn đặt NCC không làm thay đổi tồn kho.</span>
          </div>

          <div class="action-row">
            <app-mt-button variant="danger" (clicked)="tuChoi(d)">
              <lucide-icon [img]="RejectIcon" [size]="16" />
              <span>Từ chối</span>
            </app-mt-button>
            <app-mt-button variant="primary" (clicked)="pheDuyet(d)">
              <lucide-icon [img]="CheckIcon" [size]="16" />
              <span>Phê duyệt đơn</span>
            </app-mt-button>
          </div>
        } @else {
          <p class="empty-note">Chọn một đơn đặt NCC bên trái để xem chi tiết và phê duyệt.</p>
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
    .detail-head { display: flex; justify-content: space-between; align-items: flex-start; gap: 12px; margin-bottom: 16px; }
    .detail-head h3 { margin: 0 0 4px 0; font-size: 18px; font-weight: 700; color: var(--text-primary); }
    .detail-head p { margin: 0; font-size: 13px; color: var(--text-secondary); }
    .text-sec { color: var(--text-secondary); }
    .action-row { display: flex; justify-content: flex-end; gap: 10px; margin-top: 16px; }
    .empty-note { color: var(--text-muted); margin: 0; font-size: 13.5px; }
  `]
})
export class GiaoDienDuyetDonDatComponent implements OnInit {
  readonly InfoIcon = Info;
  readonly CheckIcon = CheckCircle2;
  readonly RejectIcon = XCircle;

  readonly danhSach = signal<DonDatNCCDto[]>([]);
  readonly dangChon = signal<DonDatNCCDto | null>(null);
  readonly loi = signal('');

  readonly cotChiTiet: DataTableColumn[] = [
    { label: 'Mã sách', width: '95px' },
    { label: 'Tên sách' },
    { label: 'SL đặt', align: 'right', width: '90px' },
    { label: 'Tồn hiện tại', align: 'right', width: '110px' }
  ];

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
