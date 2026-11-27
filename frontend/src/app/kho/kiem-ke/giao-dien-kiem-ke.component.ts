import { Component, OnInit, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { MatSnackBar, MatSnackBarModule } from '@angular/material/snack-bar';
import { ClipboardPlus, Eye, LucideAngularModule, Save, Send, X } from 'lucide-angular';
import { ApiService } from '../../core/api.service';
import { PhieuKiemKeDto, layThongBaoLoi } from '../../core/models';
import { DataTableColumn, DataTableComponent } from '../../shared/data-table.component';
import { MtButtonComponent } from '../../shared/mt-button.component';
import { NgayVnPipe } from '../../shared/tien-te.pipe';
import { TrangThaiChipComponent } from '../../shared/trang-thai-chip.component';

@Component({
  selector: 'app-giao-dien-kiem-ke',
  standalone: true,
  imports: [
    FormsModule,
    MatSnackBarModule,
    LucideAngularModule,
    DataTableComponent,
    MtButtonComponent,
    NgayVnPipe,
    TrangThaiChipComponent
  ],
  template: `
    <h2 class="tieu-de-uc">Lập phiếu kiểm kê &amp; đối chiếu tồn</h2>
    <p class="phu-de-uc">MH12 · UC14 · Nhân viên kho chụp mốc tồn theo khu vực, nhập thực đếm và gửi Ban Quản lý phê duyệt</p>

    @if (loi()) {
      <div class="banner-thong-bao loi">{{ loi() }}</div>
    }

    <div class="the-noi-dung">
      <div class="thanh-cong-cu">
        <select class="mt-select" style="min-width:280px;" [(ngModel)]="khuVucChon">
          <option value="">Toàn bộ cửa hàng (gồm sách chưa gán vị trí)</option>
          <option value="Khu A">Khu A</option>
          <option value="Khu B">Khu B</option>
          <option value="Khu C">Khu C</option>
          <option value="Khu D">Khu D</option>
        </select>
        <app-mt-button variant="primary" (clicked)="chupMoc()">
          <lucide-icon [img]="CreateIcon" [size]="16" />
          <span>Tạo phiếu &amp; chụp số liệu mốc</span>
        </app-mt-button>
      </div>

      <app-data-table
        [columns]="cotDanhSach"
        [empty]="danhSach().length === 0"
        emptyMessage="Chưa có phiếu kiểm kê nào.">
        @for (p of danhSach(); track p.id) {
          <tr>
            <td><strong>{{ p.maPhieu }}</strong></td>
            <td>{{ p.ngayKiemKe | ngayVn }}</td>
            <td><app-trang-thai-chip [trangThai]="p.trangThai" /></td>
            <td class="can-giua">{{ p.chiTiets.length }}</td>
            <td class="text-sec">{{ p.ketQuaXuLy || p.lyDoTuChoi || '–' }}</td>
            <td class="can-phai">
              <div class="row-actions">
                <app-mt-button variant="ghost" size="sm" (clicked)="moPhieu(p)">
                  <lucide-icon [img]="EyeIcon" [size]="14" />
                  <span>{{ coTheSua(p) ? 'Nhập thực đếm' : 'Xem' }}</span>
                </app-mt-button>
                @if (p.trangThai === 'DaDoiChieu') {
                  <app-mt-button variant="primary" size="sm" (clicked)="guiDuyet(p)">
                    <lucide-icon [img]="SendIcon" [size]="14" />
                    <span>Gửi duyệt</span>
                  </app-mt-button>
                }
              </div>
            </td>
          </tr>
        }
      </app-data-table>
    </div>

    @if (phieuDangMo(); as p) {
      <div class="the-noi-dung">
        <div class="detail-head">
          <div>
            <h3>{{ p.maPhieu }} (Ngày mốc: {{ p.ngayKiemKe | ngayVn }})</h3>
            <p>Nhập số thực đếm và giải trình bắt buộc đối với các dòng có chênh lệch</p>
          </div>
          <app-mt-button variant="ghost" size="sm" (clicked)="phieuDangMo.set(null)">
            <lucide-icon [img]="CloseIcon" [size]="15" />
            <span>Đóng</span>
          </app-mt-button>
        </div>

        <app-data-table [columns]="cotChiTiet" [empty]="dongKiemKes.length === 0">
          @for (d of dongKiemKes; track d.sachID) {
            <tr>
              <td><strong>{{ d.maSach }}</strong></td>
              <td>{{ d.tenSach }}</td>
              <td class="can-phai">{{ d.soLuongMoc }}</td>
              <td class="can-phai">
                @if (coTheSua(p)) {
                  <input type="number" min="0" class="mt-input num-in" [(ngModel)]="d.soLuongThucDem" />
                } @else {
                  {{ d.soLuongThucDem }}
                }
              </td>
              <td class="can-phai">
                <span class="delta-pill" [class.delta-pill--diff]="(d.soLuongThucDem - d.soLuongMoc) !== 0" [class.delta-pill--ok]="(d.soLuongThucDem - d.soLuongMoc) === 0">
                  {{ (d.soLuongThucDem - d.soLuongMoc) > 0 ? '+' + (d.soLuongThucDem - d.soLuongMoc) : (d.soLuongThucDem - d.soLuongMoc) }}
                </span>
              </td>
              <td>
                @if (coTheSua(p)) {
                  <input type="text" class="mt-input" style="width:100%; height:34px;" [(ngModel)]="d.giaiTrinh" placeholder="Nhập giải trình nếu lệch..." />
                } @else {
                  <span class="text-sec">{{ d.giaiTrinh || '–' }}</span>
                }
              </td>
            </tr>
          }
        </app-data-table>

        @if (coTheSua(p)) {
          <div class="action-row">
            <app-mt-button variant="primary" (clicked)="luuDoiChieu(p)">
              <lucide-icon [img]="SaveIcon" [size]="16" />
              <span>Lưu đối chiếu (Đã đối chiếu)</span>
            </app-mt-button>
          </div>
        }
      </div>
    }
  `,
  styles: [`
    .row-actions { display: inline-flex; gap: 6px; justify-content: flex-end; }
    .text-sec { color: var(--text-secondary); }
    .detail-head { display: flex; justify-content: space-between; align-items: flex-start; gap: 12px; margin-bottom: 14px; }
    .detail-head h3 { margin: 0 0 4px 0; font-size: 17px; color: var(--text-primary); }
    .detail-head p { margin: 0; font-size: 13px; color: var(--text-secondary); }
    .num-in { width: 76px; height: 34px; text-align: right; padding: 0 8px; }
    .delta-pill { display: inline-block; padding: 2px 10px; border-radius: var(--radius-chip); font-size: 12px; font-weight: 700; }
    .delta-pill--diff { background: var(--danger-bg); color: var(--danger); }
    .delta-pill--ok { background: var(--success-bg); color: var(--success); }
    .action-row { display: flex; justify-content: flex-end; margin-top: 16px; }
  `]
})
export class GiaoDienKiemKeComponent implements OnInit {
  readonly CreateIcon = ClipboardPlus;
  readonly EyeIcon = Eye;
  readonly SendIcon = Send;
  readonly SaveIcon = Save;
  readonly CloseIcon = X;

  readonly danhSach = signal<PhieuKiemKeDto[]>([]);
  readonly phieuDangMo = signal<PhieuKiemKeDto | null>(null);
  readonly loi = signal('');

  readonly cotDanhSach: DataTableColumn[] = [
    { label: 'Mã phiếu', width: '150px' },
    { label: 'Ngày kiểm kê', width: '115px' },
    { label: 'Trạng thái', width: '175px' },
    { label: 'Đầu sách', align: 'center', width: '90px' },
    { label: 'Kết quả / Lý do' },
    { label: 'Thao tác', align: 'right', width: '215px' }
  ];
  readonly cotChiTiet: DataTableColumn[] = [
    { label: 'Mã sách', width: '95px' },
    { label: 'Tên sách' },
    { label: 'Số mốc', align: 'right', width: '85px' },
    { label: 'Thực đếm', align: 'right', width: '95px' },
    { label: 'Chênh lệch', align: 'right', width: '105px' },
    { label: 'Giải trình' }
  ];

  khuVucChon = 'Khu A';
  dongKiemKes: { sachID: number; maSach: string; tenSach: string; soLuongMoc: number; soLuongThucDem: number; giaiTrinh: string }[] = [];

  constructor(private api: ApiService, private snack: MatSnackBar) {}

  ngOnInit(): void { this.tai(); }

  tai(): void {
    this.api.layPhieuKiemKe().subscribe((r) => this.danhSach.set(r));
  }

  coTheSua(p: PhieuKiemKeDto): boolean {
    return p.trangThai === 'MoiLap' || p.trangThai === 'DaDoiChieu';
  }

  chupMoc(): void {
    this.loi.set('');
    this.api.taoPhieuKiemKe(this.khuVucChon || null).subscribe({
      next: (p) => {
        this.snack.open(`Đã chụp số liệu mốc: ${p.maPhieu}.`, 'Đóng', { duration: 3000 });
        this.tai();
        this.moPhieu(p);
      },
      error: (err) => this.loi.set(layThongBaoLoi(err))
    });
  }

  moPhieu(p: PhieuKiemKeDto): void {
    this.phieuDangMo.set(p);
    this.dongKiemKes = p.chiTiets.map((c) => ({
      sachID: c.sachID,
      maSach: c.maSach,
      tenSach: c.tenSach,
      soLuongMoc: c.soLuongMoc,
      soLuongThucDem: c.soLuongThucDem,
      giaiTrinh: c.giaiTrinh ?? ''
    }));
  }

  luuDoiChieu(p: PhieuKiemKeDto): void {
    this.loi.set('');
    this.api.capNhatKiemKe(
      p.id,
      this.dongKiemKes.map((d) => ({
        sachID: d.sachID,
        soLuongThucDem: d.soLuongThucDem,
        giaiTrinh: d.giaiTrinh || null
      }))
    ).subscribe({
      next: (updated) => {
        this.snack.open(`Đã lưu đối chiếu cho ${updated.maPhieu}.`, 'Đóng', { duration: 3000 });
        this.phieuDangMo.set(updated);
        this.tai();
      },
      error: (err) => this.loi.set(layThongBaoLoi(err))
    });
  }

  guiDuyet(p: PhieuKiemKeDto): void {
    this.loi.set('');
    this.api.guiDuyetKiemKe(p.id).subscribe({
      next: () => {
        this.snack.open(`Đã gửi duyệt phiếu ${p.maPhieu}.`, 'Đóng', { duration: 3000 });
        this.phieuDangMo.set(null);
        this.tai();
      },
      error: (err) => this.loi.set(layThongBaoLoi(err))
    });
  }
}
