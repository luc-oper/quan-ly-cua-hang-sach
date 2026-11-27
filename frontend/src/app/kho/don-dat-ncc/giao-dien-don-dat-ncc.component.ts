import { Component, OnInit, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { MatSnackBar, MatSnackBarModule } from '@angular/material/snack-bar';
import { ArrowLeft, Eye, LucideAngularModule, Plus, Send, Trash2, Truck, X } from 'lucide-angular';
import { ApiService } from '../../core/api.service';
import { DonDatNCCDto, NhaCungCapItem, SachTomTatDto, layThongBaoLoi } from '../../core/models';
import { DataTableColumn, DataTableComponent } from '../../shared/data-table.component';
import { MtButtonComponent } from '../../shared/mt-button.component';
import { NgayVnPipe } from '../../shared/tien-te.pipe';
import { TrangThaiChipComponent } from '../../shared/trang-thai-chip.component';

@Component({
  selector: 'app-giao-dien-don-dat-ncc',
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
    <div class="page-head">
      <div>
        <h2 class="tieu-de-uc">Đơn đặt hàng nhà cung cấp</h2>
        <p class="phu-de-uc">MH10 · UC08 · Nhân viên kho lập đơn, gửi duyệt và gửi đơn đã duyệt tới nhà cung cấp</p>
      </div>
      <app-mt-button [variant]="dangTaoMoi() ? 'secondary' : 'primary'" (clicked)="chuyenCheDo()">
        <lucide-icon [img]="dangTaoMoi() ? BackIcon : PlusIcon" [size]="16" />
        <span>{{ dangTaoMoi() ? 'Quay lại danh sách' : 'Lập đơn đặt NCC' }}</span>
      </app-mt-button>
    </div>

    @if (loi()) {
      <div class="banner-thong-bao loi">{{ loi() }}</div>
    }

    <div class="the-noi-dung">
      @if (dangTaoMoi()) {
        <div class="step-section">
          <div class="step-title">1. Chọn nhà cung cấp</div>
          <select class="mt-select" style="min-width:340px;" [(ngModel)]="nccId">
            @for (n of nccs(); track n.id) {
              <option [ngValue]="n.id">{{ n.maNCC }} – {{ n.tenNCC }}</option>
            }
          </select>
        </div>

        <div class="step-section">
          <div class="step-title">2. Chọn đầu sách &amp; số lượng đặt</div>
          <div class="thanh-cong-cu">
            <select class="mt-select" style="flex:1; min-width:300px;" [(ngModel)]="sachIdThem">
              @for (s of sachs(); track s.id) {
                <option [ngValue]="s.id">{{ s.maSach }} – {{ s.tenSach }} (Tồn: {{ s.soLuongTon }})</option>
              }
            </select>
            <input type="number" min="1" class="mt-input" style="width:110px;" [(ngModel)]="soLuongThem" placeholder="SL đặt" />
            <app-mt-button variant="secondary" (clicked)="themDong()">
              <lucide-icon [img]="PlusIcon" [size]="15" />
              <span>Thêm dòng</span>
            </app-mt-button>
          </div>

          <app-data-table
            [columns]="cotTaoMoi"
            [empty]="chiTiets().length === 0"
            emptyMessage="Chưa có dòng sách nào trong đơn.">
            @for (d of chiTiets(); track d.sachID) {
              <tr>
                <td>{{ d.ten }}</td>
                <td class="can-phai"><strong>{{ d.soLuongDat }}</strong></td>
                <td class="can-phai">
                  <app-mt-button variant="ghost" size="sm" (clicked)="xoaDong(d.sachID)">
                    <lucide-icon [img]="TrashIcon" [size]="15" />
                  </app-mt-button>
                </td>
              </tr>
            }
          </app-data-table>

          <div class="action-row">
            <app-mt-button variant="secondary" [disabled]="chiTiets().length === 0" (clicked)="luuDon(false)">
              <span>Lưu Mới tạo</span>
            </app-mt-button>
            <app-mt-button variant="primary" [disabled]="chiTiets().length === 0" (clicked)="luuDon(true)">
              <lucide-icon [img]="SendIcon" [size]="15" />
              <span>Lưu &amp; gửi duyệt ngay</span>
            </app-mt-button>
          </div>
        </div>
      } @else {
        <app-data-table
          [columns]="cotDanhSach"
          [empty]="danhSach().length === 0"
          emptyMessage="Chưa có đơn đặt hàng NCC nào.">
          @for (d of danhSach(); track d.id) {
            <tr>
              <td><strong>{{ d.maDon }}</strong></td>
              <td>{{ d.tenNCC }}</td>
              <td>{{ d.ngayLap | ngayVn }}</td>
              <td><app-trang-thai-chip [trangThai]="d.trangThai" /></td>
              <td class="can-giua">{{ d.chiTiets.length }}</td>
              <td class="can-phai">
                <div class="row-actions">
                  <app-mt-button variant="ghost" size="sm" (clicked)="dangXem.set(d)">
                    <lucide-icon [img]="EyeIcon" [size]="14" />
                    <span>Chi tiết</span>
                  </app-mt-button>
                  @if (d.trangThai === 'MoiTao') {
                    <app-mt-button variant="secondary" size="sm" (clicked)="guiDuyet(d)">
                      <lucide-icon [img]="SendIcon" [size]="14" />
                      <span>Gửi duyệt</span>
                    </app-mt-button>
                  }
                  @if (d.trangThai === 'DaDuyet') {
                    <app-mt-button variant="primary" size="sm" (clicked)="guiNCC(d)">
                      <lucide-icon [img]="TruckIcon" [size]="14" />
                      <span>Gửi NCC</span>
                    </app-mt-button>
                  }
                </div>
              </td>
            </tr>
          }
        </app-data-table>
      }
    </div>

    @if (dangXem(); as d) {
      <div class="the-noi-dung">
        <div class="detail-head">
          <div>
            <h3>Chi tiết {{ d.maDon }} – {{ d.tenNCC }}</h3>
            <p>Ngày lập: {{ d.ngayLap | ngayVn }} · Người lập: {{ d.tenNguoiLap }}</p>
          </div>
          <app-mt-button variant="ghost" size="sm" (clicked)="dangXem.set(null)">
            <lucide-icon [img]="CloseIcon" [size]="15" />
            <span>Đóng</span>
          </app-mt-button>
        </div>

        @if (d.lyDoTuChoi) {
          <div class="banner-thong-bao loi">Lý do từ chối: {{ d.lyDoTuChoi }}</div>
        }

        <app-data-table [columns]="cotChiTiet" [empty]="d.chiTiets.length === 0">
          @for (c of d.chiTiets; track c.id) {
            <tr>
              <td><strong>{{ c.maSach }}</strong></td>
              <td>{{ c.tenSach }}</td>
              <td class="can-phai">{{ c.soLuongDat }}</td>
              <td class="can-phai">{{ c.soLuongDaNhan }}</td>
              <td class="can-phai"><strong>{{ c.soLuongConLai }}</strong></td>
            </tr>
          }
        </app-data-table>
      </div>
    }
  `,
  styles: [`
    .page-head { display: flex; justify-content: space-between; align-items: flex-start; gap: 16px; flex-wrap: wrap; margin-bottom: 12px; }
    .step-section { margin-bottom: 20px; }
    .step-title { font-size: 14px; font-weight: 700; color: var(--text-primary); margin-bottom: 10px; }
    .action-row { display: flex; gap: 10px; margin-top: 16px; }
    .row-actions { display: inline-flex; gap: 6px; justify-content: flex-end; }
    .detail-head { display: flex; justify-content: space-between; align-items: flex-start; gap: 12px; margin-bottom: 14px; }
    .detail-head h3 { margin: 0 0 4px 0; font-size: 17px; color: var(--text-primary); }
    .detail-head p { margin: 0; font-size: 13px; color: var(--text-secondary); }
  `]
})
export class GiaoDienDonDatNCCComponent implements OnInit {
  readonly PlusIcon = Plus;
  readonly BackIcon = ArrowLeft;
  readonly TrashIcon = Trash2;
  readonly SendIcon = Send;
  readonly TruckIcon = Truck;
  readonly EyeIcon = Eye;
  readonly CloseIcon = X;

  readonly danhSach = signal<DonDatNCCDto[]>([]);
  readonly nccs = signal<NhaCungCapItem[]>([]);
  readonly sachs = signal<SachTomTatDto[]>([]);
  readonly dangTaoMoi = signal(false);
  readonly dangXem = signal<DonDatNCCDto | null>(null);
  readonly chiTiets = signal<{ sachID: number; ten: string; soLuongDat: number }[]>([]);
  readonly loi = signal('');

  readonly cotTaoMoi: DataTableColumn[] = [
    { label: 'Đầu sách' },
    { label: 'Số lượng đặt', align: 'right', width: '130px' },
    { label: '', align: 'right', width: '60px' }
  ];
  readonly cotDanhSach: DataTableColumn[] = [
    { label: 'Mã đơn', width: '155px' },
    { label: 'Nhà cung cấp' },
    { label: 'Ngày lập', width: '115px' },
    { label: 'Trạng thái', width: '175px' },
    { label: 'Đầu sách', align: 'center', width: '95px' },
    { label: 'Thao tác', align: 'right', width: '210px' }
  ];
  readonly cotChiTiet: DataTableColumn[] = [
    { label: 'Mã sách', width: '95px' },
    { label: 'Tên sách' },
    { label: 'SL đặt', align: 'right', width: '90px' },
    { label: 'Đã nhận', align: 'right', width: '95px' },
    { label: 'Còn lại', align: 'right', width: '95px' }
  ];

  nccId = 0;
  sachIdThem = 0;
  soLuongThem = 10;

  constructor(private api: ApiService, private snack: MatSnackBar) {}

  ngOnInit(): void {
    this.tai();
    this.api.layNhaCungCap().subscribe((r) => { this.nccs.set(r); if (r[0]) this.nccId = r[0].id; });
    this.api.traCuuSach({ trangThai: 'DangKinhDoanh', kichThuocTrang: 100 }).subscribe((r) => {
      this.sachs.set(r.danhSach);
      if (r.danhSach[0]) this.sachIdThem = r.danhSach[0].id;
    });
  }

  tai(): void {
    this.api.layDonDatNCC().subscribe((r) => this.danhSach.set(r));
  }

  chuyenCheDo(): void {
    this.dangTaoMoi.update((v) => !v);
    this.chiTiets.set([]);
    this.loi.set('');
  }

  themDong(): void {
    const s = this.sachs().find((x) => x.id === this.sachIdThem);
    if (!s || this.soLuongThem <= 0) return;
    if (this.chiTiets().some((x) => x.sachID === s.id)) {
      this.loi.set('Sách này đã có trong đơn.');
      return;
    }
    this.loi.set('');
    this.chiTiets.update((list) => [...list, { sachID: s.id, ten: `${s.maSach} – ${s.tenSach}`, soLuongDat: this.soLuongThem }]);
  }

  xoaDong(sachId: number): void {
    this.chiTiets.update((list) => list.filter((x) => x.sachID !== sachId));
  }

  luuDon(guiDuyetNgay: boolean): void {
    this.loi.set('');
    this.api.lapDonDatNCC({
      nhaCungCapID: this.nccId,
      chiTiets: this.chiTiets().map((c) => ({ sachID: c.sachID, soLuongDat: c.soLuongDat })),
      guiDuyetNgay
    }).subscribe({
      next: (don) => {
        this.snack.open(`Đã lập đơn ${don.maDon}.`, 'Đóng', { duration: 3000 });
        this.dangTaoMoi.set(false);
        this.chiTiets.set([]);
        this.tai();
      },
      error: (err) => this.loi.set(layThongBaoLoi(err))
    });
  }

  guiDuyet(d: DonDatNCCDto): void {
    this.api.guiDuyetDonDatNCC(d.id).subscribe({
      next: () => { this.snack.open(`Đã gửi duyệt ${d.maDon}.`, 'Đóng', { duration: 2500 }); this.tai(); },
      error: (err) => this.loi.set(layThongBaoLoi(err))
    });
  }

  guiNCC(d: DonDatNCCDto): void {
    this.api.guiNCC(d.id).subscribe({
      next: () => { this.snack.open(`Đã chuyển ${d.maDon} sang Đã gửi NCC.`, 'Đóng', { duration: 2500 }); this.tai(); },
      error: (err) => this.loi.set(layThongBaoLoi(err))
    });
  }
}
