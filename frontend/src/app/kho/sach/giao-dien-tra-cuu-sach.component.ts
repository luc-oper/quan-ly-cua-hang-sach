import { Component, Input, OnInit, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { ChevronLeft, ChevronRight, Eye, LucideAngularModule, RotateCcw, Search, X } from 'lucide-angular';
import { ApiService } from '../../core/api.service';
import { NxbItem, SachChiTietDto, SachTomTatDto, TheLoaiItem } from '../../core/models';
import { DataTableColumn, DataTableComponent } from '../../shared/data-table.component';
import { MtButtonComponent } from '../../shared/mt-button.component';
import { NgayVnPipe, TienTePipe } from '../../shared/tien-te.pipe';
import { TrangThaiChipComponent } from '../../shared/trang-thai-chip.component';

@Component({
  selector: 'app-giao-dien-tra-cuu-sach',
  standalone: true,
  imports: [
    FormsModule,
    LucideAngularModule,
    DataTableComponent,
    MtButtonComponent,
    TienTePipe,
    NgayVnPipe,
    TrangThaiChipComponent
  ],
  template: `
    @if (hienTieuDeRieng) {
      <h2 class="tieu-de-uc">Tra cứu sách &amp; tồn kho</h2>
      <p class="phu-de-uc">MH09 · UC07 · Tra cứu tồn thực tế, số lượng giữ và khả dụng (chỉ đọc)</p>
    }

    <div class="the-noi-dung">
      <div class="filter-bar">
        <div class="search-box">
          <lucide-icon [img]="SearchIcon" [size]="16" class="search-box__icon" />
          <input
            type="text"
            class="mt-input search-box__input"
            [(ngModel)]="boLoc.tuKhoa"
            (keyup.enter)="timKiem(1)"
            placeholder="Tìm theo mã sách, mã vạch, tên sách hoặc tác giả..." />
        </div>

        <select class="mt-select" [(ngModel)]="boLoc.theLoaiId" (ngModelChange)="timKiem(1)">
          <option [ngValue]="null">Thể loại: Tất cả</option>
          @for (tl of theLoais(); track tl.id) {
            <option [ngValue]="tl.id">{{ tl.tenTheLoai }}</option>
          }
        </select>

        <select class="mt-select" [(ngModel)]="boLoc.nxbId" (ngModelChange)="timKiem(1)">
          <option [ngValue]="null">NXB: Tất cả</option>
          @for (n of nxbs(); track n.id) {
            <option [ngValue]="n.id">{{ n.tenNXB }}</option>
          }
        </select>

        <select class="mt-select" [(ngModel)]="boLoc.trangThai" (ngModelChange)="timKiem(1)">
          <option value="">Trạng thái: Tất cả</option>
          <option value="DangKinhDoanh">Đang kinh doanh</option>
          <option value="NgungKinhDoanh">Ngừng kinh doanh</option>
        </select>

        <app-mt-button variant="primary" (clicked)="timKiem(1)">
          <lucide-icon [img]="SearchIcon" [size]="15" />
          <span>Tìm kiếm</span>
        </app-mt-button>

        <app-mt-button variant="ghost" (clicked)="xoaLoc()">
          <lucide-icon [img]="RotateIcon" [size]="15" />
          <span>Đặt lại</span>
        </app-mt-button>
      </div>

      <div class="meta-bar">
        <span>Hiển thị <strong>{{ danhSach().length }}</strong> / <strong>{{ tongSo() }}</strong> đầu sách</span>
        <span>Trang {{ trang() }} / {{ tongTrang() }}</span>
      </div>

      <app-data-table
        [columns]="cotSach"
        [empty]="danhSach().length === 0"
        emptyMessage="Không có sách phù hợp với tiêu chí tìm kiếm.">
        @for (s of danhSach(); track s.id) {
          <tr>
            <td>
              <div class="code-main">{{ s.maSach }}</div>
              <div class="code-sub">{{ s.maVach }}</div>
            </td>
            <td>
              <div class="book-title">{{ s.tenSach }}</div>
              <div class="book-sub">{{ s.tacGia }} · {{ s.tenNXB }} ({{ s.namXuatBan }})</div>
            </td>
            <td>
              <span [class]="s.moTaViTri ? 'shelf-ok' : 'shelf-missing'">
                {{ s.moTaViTri || 'Chưa gán vị trí' }}
              </span>
            </td>
            <td class="can-phai so-tien">{{ s.giaBan | tienTe }}</td>
            <td class="can-phai">{{ s.soLuongTon }}</td>
            <td class="can-phai text-sec">{{ s.soLuongGiu }}</td>
            <td class="can-phai"><strong class="avail-val">{{ s.soLuongKhaDung }}</strong></td>
            <td><app-trang-thai-chip [trangThai]="s.trangThaiKinhDoanh" /></td>
            <td class="can-phai">
              <app-mt-button variant="ghost" size="sm" (clicked)="xemChiTiet(s.maSach)">
                <lucide-icon [img]="EyeIcon" [size]="15" />
                <span>Chi tiết</span>
              </app-mt-button>
            </td>
          </tr>
        }
      </app-data-table>

      <div class="pager">
        <app-mt-button variant="secondary" size="sm" [disabled]="trang() <= 1" (clicked)="timKiem(trang() - 1)">
          <lucide-icon [img]="PrevIcon" [size]="15" />
          <span>Trang trước</span>
        </app-mt-button>
        <span class="pager__text">Trang {{ trang() }} / {{ tongTrang() }}</span>
        <app-mt-button variant="secondary" size="sm" [disabled]="trang() >= tongTrang()" (clicked)="timKiem(trang() + 1)">
          <span>Trang sau</span>
          <lucide-icon [img]="NextIcon" [size]="15" />
        </app-mt-button>
      </div>
    </div>

    @if (chiTiet(); as ct) {
      <div class="the-noi-dung">
        <div class="detail-head">
          <div>
            <h3>{{ ct.thongTin.maSach }} – {{ ct.thongTin.tenSach }}</h3>
            <p>{{ ct.thongTin.tacGia }} · {{ ct.thongTin.tenTheLoai }} · {{ ct.thongTin.tenNXB }} ({{ ct.thongTin.namXuatBan }})</p>
          </div>
          <app-mt-button variant="ghost" size="sm" (clicked)="chiTiet.set(null)">
            <lucide-icon [img]="CloseIcon" [size]="15" />
            <span>Đóng</span>
          </app-mt-button>
        </div>

        <div class="detail-stats">
          <div class="detail-pill">Vị trí: <strong>{{ ct.thongTin.moTaViTri || 'Chưa gán' }}</strong></div>
          <div class="detail-pill">Tồn thực tế: <strong>{{ ct.thongTin.soLuongTon }}</strong></div>
          <div class="detail-pill">Đang giữ: <strong>{{ ct.thongTin.soLuongGiu }}</strong></div>
          <div class="detail-pill">Khả dụng: <strong>{{ ct.thongTin.soLuongKhaDung }}</strong></div>
        </div>

        <h4 class="sub-heading">Lịch sử biến động kho gần đây</h4>
        <app-data-table
          [columns]="cotBienDong"
          [empty]="ct.lichSuBienDongGanDay.length === 0"
          emptyMessage="Chưa có biến động kho nào cho đầu sách này.">
          @for (ls of ct.lichSuBienDongGanDay; track ls.maBienDong) {
            <tr>
              <td><strong>{{ ls.maBienDong }}</strong></td>
              <td>{{ ls.loaiBienDong }}</td>
              <td class="can-phai"><strong>{{ ls.soLuongThayDoi > 0 ? '+' + ls.soLuongThayDoi : ls.soLuongThayDoi }}</strong></td>
              <td class="can-phai">{{ ls.tonTruoc }} → {{ ls.tonSau }}</td>
              <td>{{ ls.maChungTu }}</td>
              <td>{{ ls.thoiGian | ngayVn:true }}</td>
            </tr>
          }
        </app-data-table>
      </div>
    }
  `,
  styles: [`
    .filter-bar {
      display: flex;
      flex-wrap: wrap;
      gap: 10px;
      align-items: center;
      margin-bottom: 14px;
    }
    .search-box {
      position: relative;
      flex: 1;
      min-width: 260px;
      display: flex;
      align-items: center;
    }
    .search-box__icon {
      position: absolute;
      left: 13px;
      color: var(--text-muted);
      pointer-events: none;
      display: inline-flex;
    }
    .search-box__input {
      width: 100%;
      padding-left: 38px;
    }
    .meta-bar {
      display: flex;
      justify-content: space-between;
      align-items: center;
      font-size: 12.5px;
      color: var(--text-secondary);
      margin-bottom: 12px;
    }
    .code-main {
      font-weight: 700;
      color: var(--text-primary);
    }
    .code-sub {
      font-size: 11.5px;
      color: var(--text-muted);
      margin-top: 2px;
    }
    .book-title {
      font-weight: 600;
      color: var(--text-primary);
    }
    .book-sub {
      font-size: 12px;
      color: var(--text-secondary);
      margin-top: 2px;
    }
    .shelf-ok {
      font-size: 12.5px;
      color: var(--text-secondary);
    }
    .shelf-missing {
      font-size: 12.5px;
      font-weight: 600;
      color: var(--warning);
    }
    .text-sec {
      color: var(--text-secondary);
    }
    .avail-val {
      color: var(--brand-700);
    }
    .pager {
      display: flex;
      justify-content: flex-end;
      align-items: center;
      gap: 12px;
      margin-top: 16px;
    }
    .pager__text {
      font-size: 13px;
      color: var(--text-secondary);
      font-weight: 500;
    }
    .detail-head {
      display: flex;
      justify-content: space-between;
      align-items: flex-start;
      gap: 12px;
      margin-bottom: 14px;
    }
    .detail-head h3 {
      margin: 0 0 4px 0;
      font-size: 17px;
      color: var(--text-primary);
    }
    .detail-head p {
      margin: 0;
      font-size: 13px;
      color: var(--text-secondary);
    }
    .detail-stats {
      display: flex;
      flex-wrap: wrap;
      gap: 10px;
      margin-bottom: 18px;
    }
    .detail-pill {
      padding: 8px 14px;
      border-radius: var(--radius-control);
      background: var(--bg-subtle);
      color: var(--text-secondary);
      font-size: 13px;
    }
    .detail-pill strong {
      color: var(--text-primary);
    }
    .sub-heading {
      margin: 0 0 10px 0;
      font-size: 14px;
      font-weight: 700;
      color: var(--text-primary);
    }
  `]
})
export class GiaoDienTraCuuSachComponent implements OnInit {
  @Input() hienTieuDeRieng = false;

  readonly SearchIcon = Search;
  readonly RotateIcon = RotateCcw;
  readonly EyeIcon = Eye;
  readonly CloseIcon = X;
  readonly PrevIcon = ChevronLeft;
  readonly NextIcon = ChevronRight;

  readonly theLoais = signal<TheLoaiItem[]>([]);
  readonly nxbs = signal<NxbItem[]>([]);
  readonly danhSach = signal<SachTomTatDto[]>([]);
  readonly chiTiet = signal<SachChiTietDto | null>(null);
  readonly tongSo = signal(0);
  readonly trang = signal(1);
  readonly kichThuoc = 12;

  readonly cotSach: DataTableColumn[] = [
    { label: 'Mã sách / Vạch', width: '145px' },
    { label: 'Tên sách & tác giả' },
    { label: 'Vị trí kệ', width: '180px' },
    { label: 'Giá bán', align: 'right', width: '115px' },
    { label: 'Tồn', align: 'right', width: '64px' },
    { label: 'Giữ', align: 'right', width: '64px' },
    { label: 'Khả dụng', align: 'right', width: '90px' },
    { label: 'Trạng thái', width: '160px' },
    { label: 'Thao tác', align: 'right', width: '105px' }
  ];

  readonly cotBienDong: DataTableColumn[] = [
    { label: 'Mã BĐ' },
    { label: 'Loại' },
    { label: 'Thay đổi', align: 'right' },
    { label: 'Tồn trước → sau', align: 'right' },
    { label: 'Chứng từ' },
    { label: 'Thời gian' }
  ];

  boLoc = { tuKhoa: '', theLoaiId: null as number | null, nxbId: null as number | null, trangThai: '' };

  tongTrang(): number { return Math.max(1, Math.ceil(this.tongSo() / this.kichThuoc)); }

  constructor(private api: ApiService) {}

  ngOnInit(): void {
    this.api.layTheLoai().subscribe((r) => this.theLoais.set(r));
    this.api.layNxb().subscribe((r) => this.nxbs.set(r));
    this.timKiem(1);
  }

  timKiem(trangMoi = 1): void {
    this.trang.set(trangMoi);
    this.api.traCuuSach({ ...this.boLoc, trang: trangMoi, kichThuocTrang: this.kichThuoc }).subscribe((res) => {
      this.danhSach.set(res.danhSach);
      this.tongSo.set(res.tongSo);
    });
  }

  xoaLoc(): void {
    this.boLoc = { tuKhoa: '', theLoaiId: null, nxbId: null, trangThai: '' };
    this.timKiem(1);
  }

  xemChiTiet(maSach: string): void {
    this.api.xemChiTietSach(maSach).subscribe((res) => this.chiTiet.set(res));
  }
}
