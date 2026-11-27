import { Component, OnInit, computed, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { MatSnackBar, MatSnackBarModule } from '@angular/material/snack-bar';
import {
  Banknote,
  Barcode,
  CheckCircle2,
  CreditCard,
  LucideAngularModule,
  Plus,
  Printer,
  RefreshCw,
  Trash2
} from 'lucide-angular';
import { ApiService } from '../../core/api.service';
import { AuthService } from '../../core/auth.service';
import { DonDatSachDto, HoaDonDto, SachTomTatDto, layThongBaoLoi } from '../../core/models';
import { DataTableColumn, DataTableComponent } from '../../shared/data-table.component';
import { MtButtonComponent } from '../../shared/mt-button.component';
import { SegmentedTabItem, SegmentedTabsComponent } from '../../shared/segmented-tabs.component';
import { NgayVnPipe, TienTePipe } from '../../shared/tien-te.pipe';

interface CartRow {
  sachID: number;
  maSach: string;
  tenSach: string;
  donGia: number;
  soLuong: number;
  khaDung: number;
}

@Component({
  selector: 'app-giao-dien-ban-hang',
  standalone: true,
  imports: [
    FormsModule,
    MatSnackBarModule,
    LucideAngularModule,
    DataTableComponent,
    MtButtonComponent,
    SegmentedTabsComponent,
    NgayVnPipe,
    TienTePipe
  ],
  template: `
    <div class="pos-head">
      <div>
        <h2 class="tieu-de-uc">Bán sách &amp; thanh toán tại quầy (POS)</h2>
        <p class="phu-de-uc">MH14 · UC13 · Thu ngân · Quét mã vạch, thanh toán và in hóa đơn khổ K80</p>
      </div>
      @if (hoaDonVuaIn()) {
        <app-mt-button variant="secondary" (clicked)="giaoDichMoi()">
          <lucide-icon [img]="RefreshIcon" [size]="15" />
          <span>Giao dịch mới</span>
        </app-mt-button>
      }
    </div>

    @if (loi()) {
      <div class="banner-thong-bao loi">{{ loi() }}</div>
    }
    @if (hoaDonVuaIn(); as hd) {
      <div class="banner-thong-bao thanh-cong">
        <lucide-icon [img]="CheckIcon" [size]="18" />
        <span>Thanh toán thành công! Hóa đơn <strong>{{ hd.maHoaDon }}</strong> đã lưu và trừ tồn kho.</span>
      </div>
    }

    <div class="pos-layout">
      <!-- Cột trái: Quầy bán hàng -->
      <div class="the-noi-dung pos-left">
        <div class="pos-mode">
          <app-segmented-tabs
            [tabs]="modeTabs"
            [activeKey]="cheDo()"
            (activeKeyChange)="doiCheDo($event)" />
        </div>

        @if (cheDo() === 'TrucTiep') {
          <div class="scan-bar">
            <div class="scan-input-wrap">
              <lucide-icon [img]="BarcodeIcon" [size]="18" class="scan-icon" />
              <input
                type="text"
                class="mt-input scan-input"
                [(ngModel)]="maVachNhap"
                (keyup.enter)="quetMaVach()"
                placeholder="Quét mã vạch hoặc nhập mã sách (vd: S00001)..." />
            </div>
            <app-mt-button variant="primary" (clicked)="quetMaVach()">
              <lucide-icon [img]="PlusIcon" [size]="16" />
              <span>Thêm vào giỏ</span>
            </app-mt-button>
          </div>
        } @else {
          <div class="order-pick">
            <label for="donDatSelect">Chọn đơn đặt sách đã xác nhận</label>
            <select
              id="donDatSelect"
              class="mt-select"
              style="width:100%;"
              [ngModel]="donDatChonId()"
              (ngModelChange)="chonDonDat($event)">
              <option [ngValue]="null">-- Chọn đơn đặt sách --</option>
              @for (d of donDaXacNhan(); track d.id) {
                <option [ngValue]="d.id">{{ d.maDon }} – {{ d.tenKhach }} ({{ d.tongTienDuKien | tienTe }})</option>
              }
            </select>
          </div>
        }

        <app-data-table
          [columns]="cotGioHang"
          [empty]="gioHang().length === 0"
          emptyMessage="Giỏ hàng đang trống. Quét mã vạch hoặc chọn đơn đặt sách để bắt đầu.">
          @for (item of gioHang(); track item.sachID) {
            <tr>
              <td><strong class="code-accent">{{ item.maSach }}</strong></td>
              <td>
                <div class="item-name">{{ item.tenSach }}</div>
                <div class="item-sub">Khả dụng: {{ item.khaDung }}</div>
              </td>
              <td class="can-phai">{{ item.donGia | tienTe }}</td>
              <td class="can-phai">
                @if (cheDo() === 'TrucTiep' && !hoaDonVuaIn()) {
                  <input
                    type="number"
                    min="1"
                    [max]="item.khaDung"
                    class="mt-input qty-input"
                    [ngModel]="item.soLuong"
                    (ngModelChange)="doiSoLuong(item.sachID, $event)" />
                } @else {
                  <strong>{{ item.soLuong }}</strong>
                }
              </td>
              <td class="can-phai so-tien">{{ (item.donGia * item.soLuong) | tienTe }}</td>
              <td class="can-phai">
                @if (cheDo() === 'TrucTiep' && !hoaDonVuaIn()) {
                  <app-mt-button variant="ghost" size="sm" (clicked)="xoaKhoiGio(item.sachID)">
                    <lucide-icon [img]="TrashIcon" [size]="15" />
                  </app-mt-button>
                }
              </td>
            </tr>
          }
        </app-data-table>

        @if (gioHang().length > 0 && !hoaDonVuaIn()) {
          <div class="pay-panel">
            <div class="pay-panel__top">
              <div>
                <div class="pay-label">Phương thức thanh toán</div>
                <div class="pay-methods">
                  <button
                    type="button"
                    class="method-pill"
                    [class.method-pill--active]="hinhThucThanhToan === 'TienMat'"
                    (click)="chonPhuongThucThanhToan('TienMat')">
                    <lucide-icon [img]="BanknoteIcon" [size]="16" />
                    <span>Tiền mặt</span>
                  </button>
                  <button
                    type="button"
                    class="method-pill"
                    [class.method-pill--active]="hinhThucThanhToan === 'ChuyenKhoan'"
                    (click)="chonPhuongThucThanhToan('ChuyenKhoan')">
                    <lucide-icon [img]="CreditCardIcon" [size]="16" />
                    <span>Chuyển khoản</span>
                  </button>
                </div>
              </div>

              <div class="pay-total">
                <div class="pay-label">Tổng thanh toán</div>
                <div class="pay-amount">{{ tongTien() | tienTe }}</div>
              </div>
            </div>

            @if (hinhThucThanhToan === 'TienMat') {
              <div class="cash-row">
                <div class="cash-field">
                  <label for="tienKhachDua">Tiền khách đưa (VNĐ)</label>
                  <input
                    id="tienKhachDua"
                    type="number"
                    class="mt-input"
                    [(ngModel)]="tienKhachDua" />
                </div>
                <div class="change-box">
                  <span>Tiền thừa trả khách</span>
                  <strong>{{ tienThua() | tienTe }}</strong>
                </div>
              </div>
            }

            <label class="confirm-check">
              <input type="checkbox" [(ngModel)]="daNhanTien" />
              <span>Xác nhận đã nhận đủ tiền thanh toán từ khách hàng</span>
            </label>

            <app-mt-button
              class="full-width"
              variant="primary"
              size="lg"
              [fullWidth]="true"
              (clicked)="xacNhanThanhToan()">
              <lucide-icon [img]="CheckIcon" [size]="18" />
              <span>Hoàn tất thanh toán &amp; lập hóa đơn K80</span>
            </app-mt-button>
          </div>
        }
      </div>

      <!-- Cột phải: Xem trước / In hóa đơn K80 -->
      <div class="the-noi-dung pos-right">
        <div class="k80-badge">
          <span>{{ hoaDonVuaIn() ? 'Hóa đơn đã phát hành' : 'Xem trước hóa đơn K80' }}</span>
        </div>

        <div class="hoa-don-k80">
          <div class="k80-head">
            <div class="k80-brand">MỘC THƯ</div>
            <div class="k80-sub">HÓA ĐƠN BÁN LẺ (K80)</div>
            @if (hoaDonVuaIn(); as hd) {
              <div class="k80-meta">Mã HĐ: <strong>{{ hd.maHoaDon }}</strong></div>
              <div class="k80-meta">Ngày: {{ hd.ngayLap | ngayVn:true }}</div>
              <div class="k80-meta">Thu ngân: {{ hd.tenNguoiLap }}</div>
              @if (hd.maDonDatSach) {
                <div class="k80-meta">Theo đơn: {{ hd.maDonDatSach }}</div>
              }
            } @else {
              <div class="k80-meta">Thu ngân: {{ auth.nguoiDung()?.hoTen }}</div>
              <div class="k80-meta">Trạng thái: Chờ thanh toán</div>
            }
          </div>

          <div class="k80-divider"></div>

          @if (hoaDonVuaIn(); as hd) {
            @for (c of hd.chiTiets; track c.id) {
              <div class="k80-line">
                <span>{{ c.tenSach }} (×{{ c.soLuong }})</span>
                <strong>{{ c.thanhTien | tienTe }}</strong>
              </div>
            }
          } @else if (gioHang().length > 0) {
            @for (c of gioHang(); track c.sachID) {
              <div class="k80-line">
                <span>{{ c.tenSach }} (×{{ c.soLuong }})</span>
                <strong>{{ (c.donGia * c.soLuong) | tienTe }}</strong>
              </div>
            }
          } @else {
            <div class="k80-empty">Chưa có sản phẩm trong hóa đơn.</div>
          }

          <div class="k80-divider"></div>

          <div class="k80-line k80-total">
            <span>Tổng cộng:</span>
            <strong>{{ (hoaDonVuaIn()?.tongTien ?? tongTien()) | tienTe }}</strong>
          </div>
          <div class="k80-line">
            <span>Thanh toán:</span>
            <span>{{ (hoaDonVuaIn()?.hinhThucThanhToan ?? hinhThucThanhToan) === 'TienMat' ? 'Tiền mặt' : 'Chuyển khoản' }}</span>
          </div>
          <div class="k80-line">
            <span>Khách đưa:</span>
            <span>{{ (hoaDonVuaIn()?.tienKhachDua ?? (hinhThucThanhToan === 'ChuyenKhoan' ? tongTien() : tienKhachDua)) | tienTe }}</span>
          </div>
          <div class="k80-line">
            <span>Tiền thừa:</span>
            <span>{{ (hoaDonVuaIn()?.tienThua ?? tienThua()) | tienTe }}</span>
          </div>

          <div class="k80-footer">Cảm ơn quý khách đã mua sách tại Mộc Thư!</div>
        </div>

        <app-mt-button
          class="full-width"
          variant="secondary"
          [fullWidth]="true"
          [disabled]="!hoaDonVuaIn()"
          (clicked)="inHoaDon()">
          <lucide-icon [img]="PrinterIcon" [size]="16" />
          <span>In hóa đơn K80</span>
        </app-mt-button>
      </div>
    </div>
  `,
  styles: [`
    .pos-head {
      display: flex;
      justify-content: space-between;
      align-items: flex-start;
      gap: 16px;
      margin-bottom: 12px;
      flex-wrap: wrap;
    }
    .pos-layout {
      display: grid;
      grid-template-columns: 1fr 360px;
      gap: 20px;
      align-items: start;
    }
    .pos-left {
      display: flex;
      flex-direction: column;
      gap: 16px;
    }
    .scan-bar {
      display: flex;
      gap: 10px;
      align-items: center;
    }
    .scan-input-wrap {
      position: relative;
      flex: 1;
      display: flex;
      align-items: center;
    }
    .scan-icon {
      position: absolute;
      left: 13px;
      color: var(--brand-600);
      pointer-events: none;
      display: inline-flex;
    }
    .scan-input {
      width: 100%;
      padding-left: 42px;
    }
    .order-pick {
      display: flex;
      flex-direction: column;
      gap: 6px;
    }
    .order-pick label {
      font-size: 13px;
      font-weight: 600;
      color: var(--text-primary);
    }
    .code-accent {
      color: var(--brand-700);
    }
    .item-name {
      font-weight: 600;
      color: var(--text-primary);
    }
    .item-sub {
      font-size: 11.5px;
      color: var(--text-muted);
    }
    .qty-input {
      width: 72px;
      height: 34px;
      text-align: right;
      padding: 0 10px;
    }
    .pay-panel {
      padding: 18px;
      border-radius: var(--radius-control);
      background: var(--brand-50);
      border: 1px solid var(--brand-100);
      display: flex;
      flex-direction: column;
      gap: 14px;
    }
    .pay-panel__top {
      display: flex;
      justify-content: space-between;
      align-items: flex-start;
      gap: 16px;
      flex-wrap: wrap;
    }
    .pay-label {
      font-size: 12.5px;
      font-weight: 600;
      color: var(--text-secondary);
      margin-bottom: 8px;
    }
    .pay-methods {
      display: flex;
      gap: 8px;
    }
    .method-pill {
      display: inline-flex;
      align-items: center;
      gap: 7px;
      height: 38px;
      padding: 0 14px;
      border-radius: var(--radius-control);
      border: 1px solid var(--line);
      background: var(--bg-surface);
      color: var(--text-secondary);
      font-family: inherit;
      font-size: 13px;
      font-weight: 600;
      cursor: pointer;
    }
    .method-pill--active {
      background: var(--brand-700);
      border-color: var(--brand-700);
      color: var(--bg-surface);
    }
    .pay-total {
      text-align: right;
    }
    .pay-amount {
      font-size: 26px;
      font-weight: 700;
      color: var(--brand-700);
    }
    .cash-row {
      display: grid;
      grid-template-columns: 1fr 1fr;
      gap: 12px;
      align-items: end;
    }
    .cash-field {
      display: flex;
      flex-direction: column;
      gap: 5px;
    }
    .cash-field label {
      font-size: 12.5px;
      font-weight: 600;
      color: var(--text-secondary);
    }
    .change-box {
      height: 42px;
      padding: 0 14px;
      border-radius: var(--radius-control);
      background: var(--bg-surface);
      border: 1px solid var(--line);
      display: flex;
      align-items: center;
      justify-content: space-between;
      font-size: 13px;
      color: var(--text-secondary);
    }
    .change-box strong {
      color: var(--success);
      font-size: 15px;
    }
    .confirm-check {
      display: flex;
      align-items: center;
      gap: 9px;
      font-size: 13.5px;
      font-weight: 600;
      color: var(--text-primary);
      cursor: pointer;
    }
    .pos-right {
      display: flex;
      flex-direction: column;
      gap: 14px;
    }
    .k80-badge {
      font-size: 12px;
      font-weight: 700;
      color: var(--brand-700);
      text-transform: uppercase;
      letter-spacing: 0.04em;
    }
    .hoa-don-k80 {
      padding: 18px;
      border-radius: var(--radius-control);
      border: 1px dashed var(--line);
      background: var(--bg-subtle);
    }
    .k80-head {
      text-align: center;
    }
    .k80-brand {
      font-size: 16px;
      font-weight: 700;
      color: var(--text-primary);
    }
    .k80-sub {
      font-size: 11.5px;
      font-weight: 600;
      color: var(--text-secondary);
      margin-bottom: 6px;
    }
    .k80-meta {
      font-size: 11.5px;
      color: var(--text-secondary);
      line-height: 1.5;
    }
    .k80-divider {
      border-top: 1px dashed var(--text-muted);
      margin: 10px 0;
    }
    .k80-line {
      display: flex;
      justify-content: space-between;
      gap: 8px;
      font-size: 12.5px;
      color: var(--text-primary);
      margin: 4px 0;
    }
    .k80-total {
      font-size: 14px;
      font-weight: 700;
      color: var(--brand-700);
    }
    .k80-empty {
      text-align: center;
      font-size: 12px;
      color: var(--text-muted);
      padding: 10px 0;
    }
    .k80-footer {
      text-align: center;
      font-size: 11.5px;
      color: var(--text-secondary);
      margin-top: 12px;
    }
    @media (max-width: 1080px) {
      .pos-layout {
        grid-template-columns: 1fr;
      }
    }
  `]
})
export class GiaoDienBanHangComponent implements OnInit {
  readonly BarcodeIcon = Barcode;
  readonly PlusIcon = Plus;
  readonly TrashIcon = Trash2;
  readonly BanknoteIcon = Banknote;
  readonly CreditCardIcon = CreditCard;
  readonly CheckIcon = CheckCircle2;
  readonly PrinterIcon = Printer;
  readonly RefreshIcon = RefreshCw;

  readonly modeTabs: SegmentedTabItem[] = [
    { key: 'TrucTiep', label: 'Bán trực tiếp tại quầy' },
    { key: 'TheoDon', label: 'Thanh toán theo đơn đặt sách' }
  ];

  readonly cotGioHang: DataTableColumn[] = [
    { label: 'Mã sách', width: '95px' },
    { label: 'Tên sách' },
    { label: 'Đơn giá', align: 'right', width: '110px' },
    { label: 'SL', align: 'right', width: '90px' },
    { label: 'Thành tiền', align: 'right', width: '120px' },
    { label: '', align: 'right', width: '56px' }
  ];

  readonly cheDo = signal<'TrucTiep' | 'TheoDon'>('TrucTiep');
  readonly donDaXacNhan = signal<DonDatSachDto[]>([]);
  readonly donDatChonId = signal<number | null>(null);
  readonly gioHang = signal<CartRow[]>([]);
  readonly hoaDonVuaIn = signal<HoaDonDto | null>(null);
  readonly loi = signal('');

  maVachNhap = '';
  hinhThucThanhToan = 'TienMat';
  tienKhachDua = 0;
  daNhanTien = false;

  readonly tongTien = computed(() => this.gioHang().reduce((s, i) => s + i.donGia * i.soLuong, 0));

  tienThua(): number {
    if (this.hinhThucThanhToan === 'ChuyenKhoan') return 0;
    return Math.max(0, this.tienKhachDua - this.tongTien());
  }

  constructor(private api: ApiService, public auth: AuthService, private snack: MatSnackBar) {}

  ngOnInit(): void {
    this.taiDonDaXacNhan();
  }

  taiDonDaXacNhan(): void {
    this.api.layDonDatSach('DaXacNhan').subscribe((r) => this.donDaXacNhan.set(r));
  }

  doiCheDo(cd: string): void {
    this.cheDo.set(cd === 'TheoDon' ? 'TheoDon' : 'TrucTiep');
    this.gioHang.set([]);
    this.donDatChonId.set(null);
    this.hoaDonVuaIn.set(null);
    this.loi.set('');
  }

  quetMaVach(): void {
    const mv = this.maVachNhap.trim();
    if (!mv) return;
    this.loi.set('');
    this.api.timSachTheoMaVach(mv).subscribe({
      next: (s: SachTomTatDto) => {
        this.maVachNhap = '';
        if (s.trangThaiKinhDoanh !== 'DangKinhDoanh') {
          this.loi.set(`Sách ${s.maSach} đã ngừng kinh doanh.`);
          return;
        }
        if (s.soLuongKhaDung <= 0) {
          this.loi.set(`Sách ${s.tenSach} hiện hết khả dụng.`);
          return;
        }
        this.gioHang.update((list) => {
          const tonTai = list.find((x) => x.sachID === s.id);
          if (tonTai) {
            return list.map((x) => x.sachID === s.id ? { ...x, soLuong: Math.min(x.khaDung, x.soLuong + 1) } : x);
          }
          return [...list, { sachID: s.id, maSach: s.maSach, tenSach: s.tenSach, donGia: s.giaBan, soLuong: 1, khaDung: s.soLuongKhaDung }];
        });
        this.tienKhachDua = this.tongTien();
      },
      error: (err) => this.loi.set(layThongBaoLoi(err))
    });
  }

  chonDonDat(id: number | null): void {
    this.donDatChonId.set(id);
    const don = this.donDaXacNhan().find((d) => d.id === id);
    this.gioHang.set(
      (don?.chiTiets ?? []).map((c) => ({
        sachID: c.sachID,
        maSach: c.maSach,
        tenSach: c.tenSach,
        donGia: c.giaBan,
        soLuong: c.soLuong,
        khaDung: c.soLuongKhaDung
      }))
    );
    this.tienKhachDua = this.tongTien();
  }

  doiSoLuong(sachId: number, sl: number): void {
    this.gioHang.update((list) => list.map((x) => x.sachID === sachId ? { ...x, soLuong: Math.max(1, Number(sl) || 1) } : x));
    if (this.hinhThucThanhToan === 'ChuyenKhoan') this.tienKhachDua = this.tongTien();
  }

  xoaKhoiGio(sachId: number): void {
    this.gioHang.update((list) => list.filter((x) => x.sachID !== sachId));
  }

  chonPhuongThucThanhToan(pt: string): void {
    this.hinhThucThanhToan = pt;
    if (pt === 'ChuyenKhoan') this.tienKhachDua = this.tongTien();
  }

  xacNhanThanhToan(): void {
    this.loi.set('');
    const isTheoDon = this.cheDo() === 'TheoDon';
    this.api.thanhToan({
      donDatSachID: isTheoDon ? this.donDatChonId() : null,
      chiTiets: isTheoDon ? null : this.gioHang().map((x) => ({ sachID: x.sachID, soLuong: x.soLuong })),
      hinhThucThanhToan: this.hinhThucThanhToan,
      tienKhachDua: this.hinhThucThanhToan === 'ChuyenKhoan' ? this.tongTien() : this.tienKhachDua,
      daNhanTien: this.daNhanTien
    }).subscribe({
      next: (hd) => {
        this.hoaDonVuaIn.set(hd);
        this.snack.open(`Đã lập hóa đơn ${hd.maHoaDon}.`, 'Đóng', { duration: 3500 });
        this.taiDonDaXacNhan();
      },
      error: (err) => this.loi.set(layThongBaoLoi(err))
    });
  }

  inHoaDon(): void {
    window.print();
  }

  giaoDichMoi(): void {
    this.hoaDonVuaIn.set(null);
    this.gioHang.set([]);
    this.donDatChonId.set(null);
    this.daNhanTien = false;
    this.tienKhachDua = 0;
    this.loi.set('');
  }
}
