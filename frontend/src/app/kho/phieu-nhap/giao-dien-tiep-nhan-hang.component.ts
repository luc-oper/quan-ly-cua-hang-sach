import { Component, OnInit, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { MatSnackBar, MatSnackBarModule } from '@angular/material/snack-bar';
import { ArrowLeft, LucideAngularModule, PackagePlus, Send } from 'lucide-angular';
import { ApiService } from '../../core/api.service';
import { DonDatNCCDto, PhieuNhapDto, layThongBaoLoi } from '../../core/models';
import { DataTableColumn, DataTableComponent } from '../../shared/data-table.component';
import { MtButtonComponent } from '../../shared/mt-button.component';
import { NgayVnPipe, TienTePipe } from '../../shared/tien-te.pipe';
import { TrangThaiChipComponent } from '../../shared/trang-thai-chip.component';

interface DongNhapForm {
  sachID: number;
  maSach: string;
  tenSach: string;
  conLai: number;
  soLuongThucNhan: number;
  donGiaNhap: number;
  chietKhau: number;
}

@Component({
  selector: 'app-giao-dien-tiep-nhan-hang',
  standalone: true,
  imports: [
    FormsModule,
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
        <h2 class="tieu-de-uc">Tiếp nhận hàng &amp; lập phiếu nhập</h2>
        <p class="phu-de-uc">MH11 · UC10 · Nhân viên kho đối chiếu hàng thực nhận (tồn kho chỉ cộng sau khi Ban Quản lý duyệt ở UC11)</p>
      </div>
      <app-mt-button [variant]="dangLapPhieu() ? 'secondary' : 'primary'" (clicked)="chuyenCheDo()">
        <lucide-icon [img]="dangLapPhieu() ? BackIcon : PackageIcon" [size]="16" />
        <span>{{ dangLapPhieu() ? 'Quay lại danh sách' : 'Tiếp nhận & lập phiếu nhập' }}</span>
      </app-mt-button>
    </div>

    @if (loi()) {
      <div class="banner-thong-bao loi">{{ loi() }}</div>
    }

    <div class="the-noi-dung">
      @if (dangLapPhieu()) {
        <div class="mt-field" style="max-width:440px; margin-bottom:16px;">
          <label>Chọn đơn đặt NCC (Đã gửi NCC / Đã nhận một phần)</label>
          <select class="mt-select" [ngModel]="donChonId()" (ngModelChange)="chonDon($event)">
            <option [ngValue]="null">-- Chọn đơn đặt NCC --</option>
            @for (d of donCoTheNhan(); track d.id) {
              <option [ngValue]="d.id">{{ d.maDon }} – {{ d.tenNCC }}</option>
            }
          </select>
        </div>

        @if (dongNhaps.length > 0) {
          <app-data-table [columns]="cotNhap" [empty]="false">
            @for (r of dongNhaps; track r.sachID) {
              <tr>
                <td><strong>{{ r.maSach }}</strong> – {{ r.tenSach }}</td>
                <td class="can-phai">{{ r.conLai }}</td>
                <td class="can-phai"><input type="number" min="0" [max]="r.conLai" class="mt-input num-in" [(ngModel)]="r.soLuongThucNhan" /></td>
                <td class="can-phai"><input type="number" min="0" class="mt-input price-in" [(ngModel)]="r.donGiaNhap" /></td>
                <td class="can-phai"><input type="number" min="0" class="mt-input price-in" [(ngModel)]="r.chietKhau" /></td>
                <td class="can-phai so-tien">{{ (r.soLuongThucNhan * r.donGiaNhap - r.chietKhau) | tienTe }}</td>
              </tr>
            }
          </app-data-table>

          <div class="summary-bar">
            <div class="mt-field" style="flex:1; min-width:300px;">
              <label>Ghi chú chênh lệch (bắt buộc khi thực nhận khác số còn phải nhận)</label>
              <input class="mt-input" [(ngModel)]="ghiChuChenhLech" placeholder="Nhập lý do giao thiếu hoặc chênh lệch..." />
            </div>
            <div class="total-box">
              <span>Tổng tiền nhập</span>
              <strong>{{ tongTienNhap() | tienTe }}</strong>
            </div>
          </div>

          <div class="action-row">
            <app-mt-button variant="secondary" (clicked)="luuPhieu(false)">Lưu Mới lập</app-mt-button>
            <app-mt-button variant="primary" (clicked)="luuPhieu(true)">
              <lucide-icon [img]="SendIcon" [size]="15" />
              <span>Lưu &amp; gửi duyệt</span>
            </app-mt-button>
          </div>
        }
      } @else {
        <app-data-table
          [columns]="cotDanhSach"
          [empty]="danhSach().length === 0"
          emptyMessage="Chưa có phiếu nhập hàng nào.">
          @for (p of danhSach(); track p.id) {
            <tr>
              <td><strong>{{ p.maPhieu }}</strong></td>
              <td>{{ p.maDonDatNCC }}</td>
              <td>{{ p.tenNCC }}</td>
              <td>{{ p.ngayLap | ngayVn }}</td>
              <td class="can-phai so-tien">{{ p.tongTienNhap | tienTe }}</td>
              <td><app-trang-thai-chip [trangThai]="p.trangThai" /></td>
              <td class="can-phai">
                @if (p.trangThai === 'MoiLap') {
                  <app-mt-button variant="secondary" size="sm" (clicked)="guiDuyet(p)">
                    <lucide-icon [img]="SendIcon" [size]="14" />
                    <span>Gửi duyệt</span>
                  </app-mt-button>
                }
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
    .num-in { width: 76px; height: 34px; text-align: right; padding: 0 8px; }
    .price-in { width: 108px; height: 34px; text-align: right; padding: 0 8px; }
    .summary-bar { display: flex; justify-content: space-between; align-items: flex-end; gap: 18px; flex-wrap: wrap; margin-top: 16px; }
    .total-box { text-align: right; }
    .total-box span { display: block; font-size: 12.5px; color: var(--text-secondary); }
    .total-box strong { font-size: 22px; color: var(--brand-700); }
    .action-row { display: flex; gap: 10px; margin-top: 16px; }
  `]
})
export class GiaoDienTiepNhanHangComponent implements OnInit {
  readonly PackageIcon = PackagePlus;
  readonly BackIcon = ArrowLeft;
  readonly SendIcon = Send;

  readonly danhSach = signal<PhieuNhapDto[]>([]);
  readonly donCoTheNhan = signal<DonDatNCCDto[]>([]);
  readonly dangLapPhieu = signal(false);
  readonly donChonId = signal<number | null>(null);
  readonly loi = signal('');

  readonly cotNhap: DataTableColumn[] = [
    { label: 'Đầu sách' },
    { label: 'Còn phải nhận', align: 'right', width: '115px' },
    { label: 'Thực nhận', align: 'right', width: '95px' },
    { label: 'Đơn giá nhập', align: 'right', width: '125px' },
    { label: 'Chiết khấu', align: 'right', width: '125px' },
    { label: 'Thành tiền', align: 'right', width: '125px' }
  ];
  readonly cotDanhSach: DataTableColumn[] = [
    { label: 'Mã phiếu', width: '145px' },
    { label: 'Đơn đặt NCC', width: '150px' },
    { label: 'Nhà cung cấp' },
    { label: 'Ngày lập', width: '110px' },
    { label: 'Tổng tiền', align: 'right', width: '125px' },
    { label: 'Trạng thái', width: '165px' },
    { label: 'Thao tác', align: 'right', width: '125px' }
  ];

  dongNhaps: DongNhapForm[] = [];
  ghiChuChenhLech = '';

  constructor(private api: ApiService, private snack: MatSnackBar) {}

  ngOnInit(): void { this.tai(); }

  tai(): void {
    this.api.layPhieuNhap().subscribe((r) => this.danhSach.set(r));
    this.api.layDonCoTheNhan().subscribe((r) => this.donCoTheNhan.set(r));
  }

  chuyenCheDo(): void {
    this.dangLapPhieu.update((v) => !v);
    this.donChonId.set(null);
    this.dongNhaps = [];
    this.ghiChuChenhLech = '';
    this.loi.set('');
  }

  chonDon(id: number | null): void {
    this.donChonId.set(id);
    const don = this.donCoTheNhan().find((d) => d.id === id);
    this.dongNhaps = (don?.chiTiets ?? [])
      .filter((c) => c.soLuongConLai > 0)
      .map((c) => ({
        sachID: c.sachID,
        maSach: c.maSach,
        tenSach: c.tenSach,
        conLai: c.soLuongConLai,
        soLuongThucNhan: c.soLuongConLai,
        donGiaNhap: 60000,
        chietKhau: 0
      }));
  }

  tongTienNhap(): number {
    return this.dongNhaps.reduce((sum, r) => sum + (r.soLuongThucNhan * r.donGiaNhap - r.chietKhau), 0);
  }

  luuPhieu(guiDuyetNgay: boolean): void {
    const donId = this.donChonId();
    if (!donId) return;
    this.loi.set('');
    this.api.lapPhieuNhap({
      donDatNCCID: donId,
      ghiChuChenhLech: this.ghiChuChenhLech || null,
      chiTiets: this.dongNhaps.map((r) => ({
        sachID: r.sachID,
        soLuongThucNhan: r.soLuongThucNhan,
        donGiaNhap: r.donGiaNhap,
        chietKhau: r.chietKhau
      })),
      guiDuyetNgay
    }).subscribe({
      next: (p) => {
        this.snack.open(`Đã lập phiếu nhập ${p.maPhieu}.`, 'Đóng', { duration: 3000 });
        this.dangLapPhieu.set(false);
        this.tai();
      },
      error: (err) => this.loi.set(layThongBaoLoi(err))
    });
  }

  guiDuyet(p: PhieuNhapDto): void {
    this.loi.set('');
    this.api.guiDuyetPhieuNhap(p.id).subscribe({
      next: () => { this.snack.open(`Đã gửi duyệt ${p.maPhieu}.`, 'Đóng', { duration: 2500 }); this.tai(); },
      error: (err) => this.loi.set(layThongBaoLoi(err))
    });
  }
}
