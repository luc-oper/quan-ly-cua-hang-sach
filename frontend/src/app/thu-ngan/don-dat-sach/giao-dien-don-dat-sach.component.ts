import { Component, OnInit, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { MatDialog, MatDialogModule } from '@angular/material/dialog';
import { MatSnackBar, MatSnackBarModule } from '@angular/material/snack-bar';
import { ArrowLeft, CheckCircle2, LucideAngularModule, Plus, Trash2, XCircle } from 'lucide-angular';
import { ApiService } from '../../core/api.service';
import { DonDatSachDto, SachTomTatDto, layThongBaoLoi } from '../../core/models';
import { DataTableColumn, DataTableComponent } from '../../shared/data-table.component';
import { MtButtonComponent } from '../../shared/mt-button.component';
import { NgayVnPipe, TienTePipe } from '../../shared/tien-te.pipe';
import { TrangThaiChipComponent } from '../../shared/trang-thai-chip.component';
import { XacNhanDialogComponent } from '../../shared/xac-nhan-dialog.component';

@Component({
  selector: 'app-giao-dien-don-dat-sach',
  standalone: true,
  imports: [
    FormsModule,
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
    <div class="page-head">
      <div>
        <h2 class="tieu-de-uc">Đơn đặt sách của khách</h2>
        <p class="phu-de-uc">MH13 · UC12 · Thu ngân tiếp nhận đặt trước, giữ sách và hủy đơn (chỉ từ Đã xác nhận)</p>
      </div>
      <app-mt-button [variant]="dangLapMoi() ? 'secondary' : 'primary'" (clicked)="chuyenCheDo()">
        <lucide-icon [img]="dangLapMoi() ? BackIcon : PlusIcon" [size]="16" />
        <span>{{ dangLapMoi() ? 'Quay lại danh sách' : 'Lập đơn đặt sách' }}</span>
      </app-mt-button>
    </div>

    @if (loi()) {
      <div class="banner-thong-bao loi">{{ loi() }}</div>
    }

    <div class="the-noi-dung">
      @if (dangLapMoi()) {
        <div class="luoi-form" style="margin-bottom:16px;">
          <div class="mt-field">
            <label>Tên khách hàng *</label>
            <input class="mt-input" [(ngModel)]="tenKhach" placeholder="Nhập họ tên khách" />
          </div>
          <div class="mt-field">
            <label>Số điện thoại *</label>
            <input class="mt-input" [(ngModel)]="soDienThoai" placeholder="Nhập SĐT liên hệ" />
          </div>
        </div>

        <div class="thanh-cong-cu">
          <select class="mt-select" style="flex:1; min-width:300px;" [(ngModel)]="sachIdThem">
            @for (s of sachs(); track s.id) {
              <option [ngValue]="s.id">{{ s.maSach }} – {{ s.tenSach }} (Khả dụng: {{ s.soLuongKhaDung }})</option>
            }
          </select>
          <input type="number" min="1" class="mt-input" style="width:95px;" [(ngModel)]="soLuongThem" />
          <app-mt-button variant="secondary" (clicked)="themDong()">
            <lucide-icon [img]="PlusIcon" [size]="15" />
            <span>Thêm sách</span>
          </app-mt-button>
        </div>

        <app-data-table
          [columns]="cotTaoMoi"
          [empty]="chiTiets().length === 0"
          emptyMessage="Chưa chọn sách nào cho đơn đặt.">
          @for (d of chiTiets(); track d.sachID) {
            <tr>
              <td>{{ d.ten }}</td>
              <td class="can-phai">{{ d.soLuong }}</td>
              <td class="can-phai">{{ d.giaBan | tienTe }}</td>
              <td class="can-phai so-tien">{{ (d.giaBan * d.soLuong) | tienTe }}</td>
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
            <span>Lưu Mới lập</span>
          </app-mt-button>
          <app-mt-button variant="primary" [disabled]="chiTiets().length === 0" (clicked)="luuDon(true)">
            <lucide-icon [img]="CheckIcon" [size]="15" />
            <span>Lưu &amp; xác nhận giữ sách</span>
          </app-mt-button>
        </div>
      } @else {
        <app-data-table
          [columns]="cotDanhSach"
          [empty]="danhSach().length === 0"
          emptyMessage="Chưa có đơn đặt sách nào.">
          @for (d of danhSach(); track d.id) {
            <tr>
              <td><strong>{{ d.maDon }}</strong></td>
              <td>{{ d.tenKhach }}</td>
              <td>{{ d.soDienThoai }}</td>
              <td>{{ d.ngayLap | ngayVn }}</td>
              <td class="can-phai so-tien">{{ d.tongTienDuKien | tienTe }}</td>
              <td><app-trang-thai-chip [trangThai]="d.trangThai" /></td>
              <td class="can-phai">
                <div class="row-actions">
                  @if (d.trangThai === 'MoiLap') {
                    <app-mt-button variant="primary" size="sm" (clicked)="xacNhan(d)">
                      <lucide-icon [img]="CheckIcon" [size]="14" />
                      <span>Xác nhận &amp; giữ</span>
                    </app-mt-button>
                  }
                  @if (d.trangThai === 'DaXacNhan') {
                    <app-mt-button variant="danger" size="sm" (clicked)="huyDon(d)">
                      <lucide-icon [img]="CancelIcon" [size]="14" />
                      <span>Hủy đơn</span>
                    </app-mt-button>
                  }
                </div>
              </td>
            </tr>
          }
        </app-data-table>
      }
    </div>
  `,
  styles: [`
    .page-head { display: flex; justify-content: space-between; align-items: flex-start; gap: 16px; flex-wrap: wrap; margin-bottom: 12px; }
    .mt-field { display: flex; flex-direction: column; gap: 6px; }
    .mt-field label { font-size: 12.5px; font-weight: 600; color: var(--text-secondary); }
    .action-row { display: flex; gap: 10px; margin-top: 16px; }
    .row-actions { display: inline-flex; gap: 6px; justify-content: flex-end; }
  `]
})
export class GiaoDienDonDatSachComponent implements OnInit {
  readonly PlusIcon = Plus;
  readonly BackIcon = ArrowLeft;
  readonly TrashIcon = Trash2;
  readonly CheckIcon = CheckCircle2;
  readonly CancelIcon = XCircle;

  readonly danhSach = signal<DonDatSachDto[]>([]);
  readonly sachs = signal<SachTomTatDto[]>([]);
  readonly dangLapMoi = signal(false);
  readonly chiTiets = signal<{ sachID: number; ten: string; giaBan: number; soLuong: number }[]>([]);
  readonly loi = signal('');

  readonly cotTaoMoi: DataTableColumn[] = [
    { label: 'Đầu sách' },
    { label: 'SL', align: 'right', width: '70px' },
    { label: 'Đơn giá', align: 'right', width: '115px' },
    { label: 'Thành tiền', align: 'right', width: '125px' },
    { label: '', align: 'right', width: '56px' }
  ];
  readonly cotDanhSach: DataTableColumn[] = [
    { label: 'Mã đơn', width: '150px' },
    { label: 'Khách hàng' },
    { label: 'SĐT', width: '120px' },
    { label: 'Ngày lập', width: '110px' },
    { label: 'Tổng dự kiến', align: 'right', width: '130px' },
    { label: 'Trạng thái', width: '155px' },
    { label: 'Thao tác', align: 'right', width: '165px' }
  ];

  tenKhach = '';
  soDienThoai = '';
  sachIdThem = 0;
  soLuongThem = 1;

  constructor(private api: ApiService, private dialog: MatDialog, private snack: MatSnackBar) {}

  ngOnInit(): void {
    this.tai();
    this.api.traCuuSach({ trangThai: 'DangKinhDoanh', kichThuocTrang: 100 }).subscribe((r) => {
      this.sachs.set(r.danhSach);
      if (r.danhSach[0]) this.sachIdThem = r.danhSach[0].id;
    });
  }

  tai(): void {
    this.api.layDonDatSach().subscribe((r) => this.danhSach.set(r));
  }

  chuyenCheDo(): void {
    this.dangLapMoi.update((v) => !v);
    this.chiTiets.set([]);
    this.tenKhach = '';
    this.soDienThoai = '';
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
    this.chiTiets.update((list) => [...list, { sachID: s.id, ten: `${s.maSach} – ${s.tenSach}`, giaBan: s.giaBan, soLuong: this.soLuongThem }]);
  }

  xoaDong(sachId: number): void {
    this.chiTiets.update((list) => list.filter((x) => x.sachID !== sachId));
  }

  luuDon(xacNhanNgay: boolean): void {
    this.loi.set('');
    this.api.lapDonDatSach({
      tenKhach: this.tenKhach,
      soDienThoai: this.soDienThoai,
      chiTiets: this.chiTiets().map((c) => ({ sachID: c.sachID, soLuong: c.soLuong })),
      xacNhanNgay
    }).subscribe({
      next: (don) => {
        this.snack.open(`Đã lập đơn đặt sách ${don.maDon}.`, 'Đóng', { duration: 3000 });
        this.dangLapMoi.set(false);
        this.tai();
      },
      error: (err) => this.loi.set(layThongBaoLoi(err))
    });
  }

  xacNhan(d: DonDatSachDto): void {
    this.loi.set('');
    this.api.xacNhanDonDatSach(d.id).subscribe({
      next: () => {
        this.snack.open(`Đã xác nhận & giữ sách cho đơn ${d.maDon}.`, 'Đóng', { duration: 3000 });
        this.tai();
      },
      error: (err) => {
        this.loi.set(layThongBaoLoi(err));
        this.tai();
      }
    });
  }

  huyDon(d: DonDatSachDto): void {
    const ref = this.dialog.open(XacNhanDialogComponent, {
      data: {
        tieuDe: 'Hủy đơn đặt sách',
        noiDung: `Hủy đơn ${d.maDon} của khách "${d.tenKhach}" và giải phóng toàn bộ số lượng sách đang giữ?`,
        nhanDongY: 'Hủy đơn & giải phóng giữ',
        nguyHiem: true
      }
    });
    ref.afterClosed().subscribe((ok) => {
      if (!ok) return;
      this.loi.set('');
      this.api.huyDonDatSach(d.id).subscribe({
        next: () => {
          this.snack.open(`Đã hủy đơn ${d.maDon}.`, 'Đóng', { duration: 3000 });
          this.tai();
        },
        error: (err) => this.loi.set(layThongBaoLoi(err))
      });
    });
  }
}
