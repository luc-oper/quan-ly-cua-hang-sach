import { Component, OnInit, signal } from '@angular/core';
import { MatDialog, MatDialogModule } from '@angular/material/dialog';
import { MatSnackBar, MatSnackBarModule } from '@angular/material/snack-bar';
import { AlertTriangle, CheckCircle2, LucideAngularModule, SearchCheck, XCircle } from 'lucide-angular';
import { ApiService } from '../../core/api.service';
import { PhieuKiemKeDto, RaSoatBienDongResponse, layThongBaoLoi } from '../../core/models';
import { DataTableColumn, DataTableComponent } from '../../shared/data-table.component';
import { MtButtonComponent } from '../../shared/mt-button.component';
import { NgayVnPipe } from '../../shared/tien-te.pipe';
import { TrangThaiChipComponent } from '../../shared/trang-thai-chip.component';
import { TuChoiDialogComponent } from '../../shared/tu-choi-dialog.component';
import { XacNhanDialogComponent } from '../../shared/xac-nhan-dialog.component';

@Component({
  selector: 'app-giao-dien-duyet-kiem-ke',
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
      <!-- Cột trái: Danh sách phiếu kiểm kê chờ duyệt -->
      <div class="the-noi-dung">
        <div class="queue-title">Phiếu kiểm kê chờ duyệt ({{ danhSach().length }})</div>
        @if (danhSach().length === 0) {
          <p class="empty-note">Không có phiếu kiểm kê nào đang chờ phê duyệt.</p>
        }
        <div class="queue-list">
          @for (p of danhSach(); track p.id) {
            <button
              type="button"
              class="queue-item"
              [class.queue-item--active]="dangChon()?.id === p.id"
              (click)="chonPhieu(p)">
              <div class="queue-item__top">
                <strong>{{ p.maPhieu }}</strong>
                <app-trang-thai-chip [trangThai]="p.trangThai" />
              </div>
              <div class="queue-item__meta">
                Ngày mốc: {{ p.ngayKiemKe | ngayVn }} · {{ p.chiTiets.length }} đầu sách
              </div>
            </button>
          }
        </div>
      </div>

      <!-- Cột phải: Chi tiết rà soát & phê duyệt -->
      <div class="the-noi-dung">
        @if (dangChon(); as p) {
          <div class="det-head">
            <div>
              <h3>{{ p.maPhieu }}</h3>
              <p>Ngày kiểm kê: {{ p.ngayKiemKe | ngayVn }} · Người lập: {{ p.tenNguoiLap }}</p>
            </div>
            <app-mt-button variant="secondary" (clicked)="raSoatBienDong(p)">
              <lucide-icon [img]="SearchCheckIcon" [size]="16" />
              <span>Rà soát biến động sau mốc</span>
            </app-mt-button>
          </div>

          @if (ketQuaRaSoat(); as rs) {
            <div class="banner-thong-bao" [class.canh-bao]="rs.coBienDong" [class.thanh-cong]="!rs.coBienDong">
              <lucide-icon [img]="rs.coBienDong ? AlertIcon : CheckIcon" [size]="18" />
              <div>
                <strong>{{ rs.thongBao }}</strong>
                @if (rs.chiTiets.length > 0) {
                  <ul class="bd-list">
                    @for (b of rs.chiTiets; track b.sachID) {
                      <li>{{ b.maSach }} ({{ b.tenSach }}): {{ b.lyDo }}</li>
                    }
                  </ul>
                }
              </div>
            </div>
          }

          <app-data-table [columns]="cotKiemKe" [empty]="p.chiTiets.length === 0">
            @for (c of p.chiTiets; track c.id) {
              <tr>
                <td><strong>{{ c.maSach }}</strong></td>
                <td>{{ c.tenSach }}</td>
                <td class="can-phai">{{ c.soLuongMoc }}</td>
                <td class="can-phai">{{ c.soLuongThucDem }}</td>
                <td class="can-phai">
                  <span [class]="c.chenhLech === 0 ? 'delta-ok' : 'delta-diff'">
                    {{ c.chenhLech > 0 ? '+' + c.chenhLech : c.chenhLech }}
                  </span>
                </td>
                <td class="text-sec">{{ c.giaiTrinh || '–' }}</td>
              </tr>
            }
          </app-data-table>

          <div class="det-actions">
            <app-mt-button variant="danger" (clicked)="tuChoi(p)">
              <lucide-icon [img]="RejectIcon" [size]="16" />
              <span>Từ chối</span>
            </app-mt-button>

            @if (ketQuaRaSoat()?.coBienDong) {
              <app-mt-button variant="danger" (clicked)="pheDuyet(p)">
                <lucide-icon [img]="AlertIcon" [size]="16" />
                <span>Yêu cầu kiểm kê lại</span>
              </app-mt-button>
            } @else {
              <app-mt-button variant="primary" (clicked)="pheDuyet(p)">
                <lucide-icon [img]="CheckIcon" [size]="16" />
                <span>Phê duyệt &amp; điều chỉnh tồn</span>
              </app-mt-button>
            }
          </div>
        } @else {
          <p class="empty-note">Chọn một phiếu kiểm kê bên trái để rà soát biến động và phê duyệt.</p>
        }
      </div>
    </div>
  `,
  styles: [`
    .queue-title {
      font-size: 14.5px;
      font-weight: 700;
      color: var(--text-primary);
      margin-bottom: 14px;
    }
    .queue-list {
      display: flex;
      flex-direction: column;
      gap: 10px;
    }
    .queue-item {
      width: 100%;
      text-align: left;
      padding: 14px;
      border-radius: var(--radius-control);
      border: 1px solid var(--line);
      background: var(--bg-surface);
      cursor: pointer;
      font-family: inherit;
      transition: border-color 0.15s, background-color 0.15s;
    }
    .queue-item:hover {
      background: var(--bg-subtle);
    }
    .queue-item--active {
      border-color: var(--brand-600);
      background: var(--brand-50);
    }
    .queue-item__top {
      display: flex;
      justify-content: space-between;
      align-items: center;
      gap: 8px;
      color: var(--text-primary);
    }
    .queue-item__meta {
      font-size: 12.5px;
      color: var(--text-secondary);
      margin-top: 6px;
    }
    .det-head {
      display: flex;
      justify-content: space-between;
      align-items: flex-start;
      gap: 14px;
      margin-bottom: 16px;
      flex-wrap: wrap;
    }
    .det-head h3 {
      margin: 0 0 4px 0;
      font-size: 19px;
      font-weight: 700;
      color: var(--text-primary);
    }
    .det-head p {
      margin: 0;
      font-size: 13px;
      color: var(--text-secondary);
    }
    .bd-list {
      margin: 6px 0 0 18px;
      padding: 0;
    }
    .delta-ok {
      display: inline-block;
      padding: 3px 10px;
      border-radius: var(--radius-chip);
      background: var(--success-bg);
      color: var(--success);
      font-weight: 700;
      font-size: 12px;
    }
    .delta-diff {
      display: inline-block;
      padding: 3px 10px;
      border-radius: var(--radius-chip);
      background: var(--danger-bg);
      color: var(--danger);
      font-weight: 700;
      font-size: 12px;
    }
    .text-sec {
      color: var(--text-secondary);
    }
    .det-actions {
      display: flex;
      justify-content: flex-end;
      gap: 12px;
      margin-top: 18px;
    }
    .empty-note {
      color: var(--text-muted);
      font-size: 13.5px;
      margin: 0;
    }
  `]
})
export class GiaoDienDuyetKiemKeComponent implements OnInit {
  readonly SearchCheckIcon = SearchCheck;
  readonly CheckIcon = CheckCircle2;
  readonly AlertIcon = AlertTriangle;
  readonly RejectIcon = XCircle;

  readonly cotKiemKe: DataTableColumn[] = [
    { label: 'Mã sách', width: '100px' },
    { label: 'Tên sách' },
    { label: 'Số mốc', align: 'right', width: '90px' },
    { label: 'Thực đếm', align: 'right', width: '95px' },
    { label: 'Chênh lệch', align: 'right', width: '105px' },
    { label: 'Giải trình' }
  ];

  readonly danhSach = signal<PhieuKiemKeDto[]>([]);
  readonly dangChon = signal<PhieuKiemKeDto | null>(null);
  readonly ketQuaRaSoat = signal<RaSoatBienDongResponse | null>(null);
  readonly loi = signal('');

  constructor(private api: ApiService, private dialog: MatDialog, private snack: MatSnackBar) {}

  ngOnInit(): void { this.tai(); }

  tai(): void {
    this.ketQuaRaSoat.set(null);
    this.api.layDuyetKiemKe().subscribe((res) => {
      this.danhSach.set(res);
      if (res[0]) this.chonPhieu(res[0]);
      else this.dangChon.set(null);
    });
  }

  chonPhieu(p: PhieuKiemKeDto): void {
    this.dangChon.set(p);
    this.ketQuaRaSoat.set(null);
    this.loi.set('');
  }

  raSoatBienDong(p: PhieuKiemKeDto): void {
    this.loi.set('');
    this.api.raSoatBienDong(p.id).subscribe({
      next: (res) => this.ketQuaRaSoat.set(res),
      error: (err) => this.loi.set(layThongBaoLoi(err))
    });
  }

  pheDuyet(p: PhieuKiemKeDto): void {
    const coBienDong = this.ketQuaRaSoat()?.coBienDong ?? false;
    const ref = this.dialog.open(XacNhanDialogComponent, {
      data: {
        tieuDe: coBienDong ? 'Yêu cầu kiểm kê lại' : 'Phê duyệt điều chỉnh tồn kho',
        noiDung: coBienDong
          ? `Phiếu ${p.maPhieu} có biến động sau mốc và sẽ chuyển sang Bị từ chối để nhân viên kho kiểm kê lại.`
          : `Xác nhận phê duyệt phiếu ${p.maPhieu} và điều chỉnh tồn kho theo số liệu chênh lệch?`,
        nhanDongY: coBienDong ? 'Yêu cầu kiểm kê lại' : 'Phê duyệt & điều chỉnh',
        nguyHiem: coBienDong
      }
    });
    ref.afterClosed().subscribe((ok) => {
      if (!ok) return;
      this.loi.set('');
      this.api.pheDuyetKiemKe(p.id).subscribe({
        next: () => {
          this.snack.open(`Phiếu ${p.maPhieu} đã duyệt, tồn kho đã điều chỉnh.`, 'Đóng', { duration: 3500 });
          this.tai();
        },
        error: (err) => {
          this.loi.set(layThongBaoLoi(err));
          this.tai();
        }
      });
    });
  }

  tuChoi(p: PhieuKiemKeDto): void {
    const ref = this.dialog.open(TuChoiDialogComponent, { data: { tieuDe: `Từ chối phiếu ${p.maPhieu}` } });
    ref.afterClosed().subscribe((lyDo: string | null) => {
      if (!lyDo) return;
      this.loi.set('');
      this.api.tuChoiKiemKe(p.id, lyDo).subscribe({
        next: () => {
          this.snack.open(`Đã từ chối phiếu ${p.maPhieu}.`, 'Đóng', { duration: 3000 });
          this.tai();
        },
        error: (err) => this.loi.set(layThongBaoLoi(err))
      });
    });
  }
}
