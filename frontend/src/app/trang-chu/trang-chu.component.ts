import { Component, OnInit, signal } from '@angular/core';
import { RouterLink } from '@angular/router';
import {
  ArrowRight,
  BookOpen,
  ClipboardCheck,
  FileText,
  LucideAngularModule,
  MapPin,
  PackageCheck,
  ShoppingBag,
  ShoppingCart,
  Users
} from 'lucide-angular';
import { forkJoin } from 'rxjs';
import { ApiService } from '../core/api.service';
import { AuthService } from '../core/auth.service';
import { NhanVaiTro, TongQuanDto, VaiTro } from '../core/models';
import { DataTableColumn, DataTableComponent } from '../shared/data-table.component';
import { MtButtonComponent } from '../shared/mt-button.component';
import { StatCardComponent } from '../shared/stat-card.component';
import { TrangThaiChipComponent } from '../shared/trang-thai-chip.component';
import { NgayVnPipe } from '../shared/tien-te.pipe';

interface HangDoiItem {
  ma: string;
  loai: string;
  moTa: string;
  ngay: string;
  trangThai: string;
  tab: string;
}

@Component({
  selector: 'app-trang-chu',
  standalone: true,
  imports: [
    RouterLink,
    LucideAngularModule,
    StatCardComponent,
    DataTableComponent,
    TrangThaiChipComponent,
    MtButtonComponent,
    NgayVnPipe
  ],
  template: `
    <div class="dashboard">
      <div class="dash-head">
        <div>
          <h2 class="tieu-de-uc">Xin chào, {{ auth.nguoiDung()?.hoTen }}</h2>
          <p class="phu-de-uc">MH02 · Tổng quan vận hành Mộc Thư · {{ tenVaiTro }}</p>
        </div>
        @if (vaiTro === VaiTro.BanQuanLy) {
          <a routerLink="/quan-ly/phe-duyet">
            <app-mt-button variant="primary">
              <span>Trung tâm phê duyệt</span>
              <lucide-icon [img]="ArrowRightIcon" [size]="16" />
            </app-mt-button>
          </a>
        }
        @if (vaiTro === VaiTro.ThuNgan) {
          <a routerLink="/thu-ngan/ban-hang">
            <app-mt-button variant="primary">
              <lucide-icon [img]="ShoppingCartIcon" [size]="16" />
              <span>Mở quầy POS</span>
            </app-mt-button>
          </a>
        }
      </div>

      @if (tongQuan(); as tq) {
        <div class="stat-grid">
          @if (vaiTro === VaiTro.BanQuanLy) {
            <app-stat-card
              label="Đơn đặt NCC chờ duyệt"
              [value]="tq.donDatNCCChoDuyet"
              subtitle="UC09 · Xem & phê duyệt →"
              tone="warning"
              [icon]="FileTextIcon"
              linkTo="/quan-ly/phe-duyet"
              [queryParams]="{ tab: 'don-dat' }" />

            <app-stat-card
              label="Phiếu nhập chờ duyệt"
              [value]="tq.phieuNhapChoDuyet"
              subtitle="UC11 · Phê duyệt & cộng tồn →"
              tone="brand"
              [icon]="PackageCheckIcon"
              linkTo="/quan-ly/phe-duyet"
              [queryParams]="{ tab: 'phieu-nhap' }" />

            <app-stat-card
              label="Phiếu kiểm kê chờ duyệt"
              [value]="tq.phieuKiemKeChoDuyet"
              subtitle="UC15 · Rà soát biến động →"
              tone="info"
              [icon]="ClipboardCheckIcon"
              linkTo="/quan-ly/phe-duyet"
              [queryParams]="{ tab: 'kiem-ke' }" />

            <app-stat-card
              label="Tài khoản đang hoạt động"
              [value]="tq.taiKhoanHoatDong"
              subtitle="UC02 · Quản lý phân quyền →"
              tone="success"
              [icon]="UsersIcon"
              linkTo="/quan-ly/tai-khoan" />
          }

          @if (vaiTro === VaiTro.NhanVienKho) {
            <app-stat-card
              label="Đầu sách đang kinh doanh"
              [value]="tq.tongDauSach"
              subtitle="UC03–UC07 · Sách & tồn kho →"
              tone="brand"
              [icon]="BookOpenIcon"
              linkTo="/kho/sach" />

            <app-stat-card
              label="Sách chưa có vị trí kệ"
              [value]="tq.sachChuaCoViTri"
              subtitle="UC05 · Thiết lập vị trí →"
              tone="warning"
              [icon]="MapPinIcon"
              linkTo="/kho/sach"
              [queryParams]="{ tab: 'vi-tri' }" />

            <app-stat-card
              label="Đơn NCC có thể tiếp nhận"
              [value]="tq.donDatNCCCoTheNhan"
              subtitle="UC10 · Tiếp nhận hàng →"
              tone="info"
              [icon]="PackageCheckIcon"
              linkTo="/kho/phieu-nhap" />

            <app-stat-card
              label="Phiếu kiểm kê chờ duyệt"
              [value]="tq.phieuKiemKeChoDuyet"
              subtitle="UC14 · Kiểm kê kho →"
              tone="success"
              [icon]="ClipboardCheckIcon"
              linkTo="/kho/kiem-ke" />
          }

          @if (vaiTro === VaiTro.ThuNgan) {
            <app-stat-card
              label="Đầu sách đang kinh doanh"
              [value]="tq.tongDauSach"
              subtitle="UC07 · Tra cứu tồn khả dụng →"
              tone="brand"
              [icon]="BookOpenIcon"
              linkTo="/thu-ngan/tra-cuu" />

            <app-stat-card
              label="Đơn đặt sách đã xác nhận"
              [value]="tq.donDatSachDaXacNhan"
              subtitle="UC12 · Chờ khách thanh toán →"
              tone="warning"
              [icon]="ShoppingBagIcon"
              linkTo="/thu-ngan/don-dat-sach" />

            <app-stat-card
              label="Bán hàng tại quầy"
              value="POS · K80"
              subtitle="UC13 · Quét mã & in hóa đơn →"
              tone="success"
              [icon]="ShoppingCartIcon"
              linkTo="/thu-ngan/ban-hang" />
          }
        </div>
      }

      @if (vaiTro === VaiTro.BanQuanLy) {
        <div class="the-noi-dung" style="margin-top: 22px;">
          <div class="queue-header">
            <div>
              <h3>Hàng đợi chứng từ cần xử lý ưu tiên</h3>
              <p>Tổng hợp đơn đặt NCC, phiếu nhập và phiếu kiểm kê đang chờ Ban Quản lý phê duyệt</p>
            </div>
            <a routerLink="/quan-ly/phe-duyet">
              <app-mt-button variant="secondary" size="sm">Xem tất cả</app-mt-button>
            </a>
          </div>

          <app-data-table
            [columns]="cotHangDoi"
            [empty]="hangDoi().length === 0"
            emptyMessage="Hiện không có chứng từ nào đang chờ phê duyệt.">
            @for (item of hangDoi(); track item.ma) {
              <tr>
                <td><strong>{{ item.ma }}</strong></td>
                <td>{{ item.loai }}</td>
                <td class="text-sec">{{ item.moTa }}</td>
                <td>{{ item.ngay | ngayVn }}</td>
                <td><app-trang-thai-chip [trangThai]="item.trangThai" /></td>
                <td class="can-phai">
                  <a routerLink="/quan-ly/phe-duyet" [queryParams]="{ tab: item.tab }">
                    <app-mt-button variant="secondary" size="sm">Xem &amp; duyệt</app-mt-button>
                  </a>
                </td>
              </tr>
            }
          </app-data-table>
        </div>
      }
    </div>
  `,
  styles: [`
    .dash-head {
      display: flex;
      justify-content: space-between;
      align-items: flex-start;
      gap: 16px;
      margin-bottom: 18px;
      flex-wrap: wrap;
    }
    .dash-head a {
      text-decoration: none;
    }
    .stat-grid {
      display: grid;
      grid-template-columns: repeat(auto-fit, minmax(240px, 1fr));
      gap: 18px;
    }
    .queue-header {
      display: flex;
      justify-content: space-between;
      align-items: center;
      gap: 16px;
      margin-bottom: 16px;
      flex-wrap: wrap;
    }
    .queue-header h3 {
      margin: 0 0 4px 0;
      font-size: 16px;
      font-weight: 700;
      color: var(--text-primary);
    }
    .queue-header p {
      margin: 0;
      font-size: 13px;
      color: var(--text-secondary);
    }
    .queue-header a {
      text-decoration: none;
    }
    .text-sec {
      color: var(--text-secondary);
    }
  `]
})
export class TrangChuComponent implements OnInit {
  readonly VaiTro = VaiTro;
  readonly FileTextIcon = FileText;
  readonly PackageCheckIcon = PackageCheck;
  readonly ClipboardCheckIcon = ClipboardCheck;
  readonly UsersIcon = Users;
  readonly BookOpenIcon = BookOpen;
  readonly MapPinIcon = MapPin;
  readonly ShoppingBagIcon = ShoppingBag;
  readonly ShoppingCartIcon = ShoppingCart;
  readonly ArrowRightIcon = ArrowRight;

  readonly tongQuan = signal<TongQuanDto | null>(null);
  readonly hangDoi = signal<HangDoiItem[]>([]);

  readonly cotHangDoi: DataTableColumn[] = [
    { label: 'Mã chứng từ' },
    { label: 'Loại nghiệp vụ' },
    { label: 'Nội dung tóm tắt' },
    { label: 'Ngày lập' },
    { label: 'Trạng thái' },
    { label: 'Thao tác', align: 'right' }
  ];

  get vaiTro(): string { return this.auth.vaiTro(); }
  get tenVaiTro(): string { return NhanVaiTro[this.vaiTro] ?? this.vaiTro; }

  constructor(public auth: AuthService, private api: ApiService) {}

  ngOnInit(): void {
    this.api.layTongQuan().subscribe((res) => this.tongQuan.set(res));

    if (this.vaiTro === VaiTro.BanQuanLy) {
      forkJoin({
        donDat: this.api.layDuyetDonDat(),
        phieuNhap: this.api.layDuyetPhieuNhap(),
        kiemKe: this.api.layDuyetKiemKe()
      }).subscribe(({ donDat, phieuNhap, kiemKe }) => {
        const items: HangDoiItem[] = [
          ...donDat.map((d) => ({
            ma: d.maDon,
            loai: 'Đơn đặt NCC (UC09)',
            moTa: `${d.tenNCC} · ${d.chiTiets.length} đầu sách`,
            ngay: d.ngayLap,
            trangThai: d.trangThai,
            tab: 'don-dat'
          })),
          ...phieuNhap.map((p) => ({
            ma: p.maPhieu,
            loai: 'Phiếu nhập hàng (UC11)',
            moTa: `Theo ${p.maDonDatNCC} · ${Math.round(p.tongTienNhap).toLocaleString('vi-VN')} ₫`,
            ngay: p.ngayLap,
            trangThai: p.trangThai,
            tab: 'phieu-nhap'
          })),
          ...kiemKe.map((k) => ({
            ma: k.maPhieu,
            loai: 'Phiếu kiểm kê (UC15)',
            moTa: `${k.chiTiets.length} đầu sách đối chiếu`,
            ngay: k.ngayKiemKe,
            trangThai: k.trangThai,
            tab: 'kiem-ke'
          }))
        ];
        this.hangDoi.set(items);
      });
    }
  }
}
