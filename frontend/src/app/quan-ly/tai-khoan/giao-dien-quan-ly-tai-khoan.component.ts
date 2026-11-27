import { Component, OnInit, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { MatDialog, MatDialogModule } from '@angular/material/dialog';
import { MatSnackBar, MatSnackBarModule } from '@angular/material/snack-bar';
import { Lock, LucideAngularModule, Pencil, ShieldAlert, Unlock, UserPlus } from 'lucide-angular';
import { ApiService } from '../../core/api.service';
import { NhanVaiTro, TaiKhoanDto, VaiTro, layThongBaoLoi } from '../../core/models';
import { DataTableColumn, DataTableComponent } from '../../shared/data-table.component';
import { MtButtonComponent } from '../../shared/mt-button.component';
import { TrangThaiChipComponent } from '../../shared/trang-thai-chip.component';
import { XacNhanDialogComponent } from '../../shared/xac-nhan-dialog.component';

@Component({
  selector: 'app-giao-dien-quan-ly-tai-khoan',
  standalone: true,
  imports: [
    FormsModule,
    MatDialogModule,
    MatSnackBarModule,
    LucideAngularModule,
    DataTableComponent,
    MtButtonComponent,
    TrangThaiChipComponent
  ],
  template: `
    <h2 class="tieu-de-uc">Quản lý tài khoản &amp; phân quyền</h2>
    <p class="phu-de-uc">MH03 · UC02 · Ban Quản lý tạo mới, phân vai trò và khóa/mở khóa tài khoản nhân viên</p>

    <div class="the-noi-dung">
      <div class="form-head">
        <h3>{{ dangSuaId() ? 'Cập nhật tài khoản' : 'Tạo tài khoản nhân viên mới' }}</h3>
        @if (dangSuaId()) {
          <app-mt-button variant="ghost" size="sm" (clicked)="huySua()">Hủy chỉnh sửa</app-mt-button>
        }
      </div>

      @if (loi()) {
        <div class="banner-thong-bao loi">
          <lucide-icon [img]="AlertIcon" [size]="18" />
          <span>{{ loi() }}</span>
        </div>
      }

      <div class="luoi-form">
        @if (!dangSuaId()) {
          <div class="mt-field">
            <label for="tkTenDangNhap">Tên đăng nhập *</label>
            <input id="tkTenDangNhap" class="mt-input" [(ngModel)]="form.tenDangNhap" placeholder="Nhập tên đăng nhập (≥ 3 ký tự)" />
          </div>
        }
        <div class="mt-field">
          <label for="tkHoTen">Họ và tên *</label>
          <input id="tkHoTen" class="mt-input" [(ngModel)]="form.hoTen" placeholder="Nhập họ tên nhân viên" />
        </div>
        <div class="mt-field">
          <label for="tkVaiTro">Vai trò *</label>
          <select id="tkVaiTro" class="mt-select" [(ngModel)]="form.vaiTro">
            <option [value]="VaiTro.NhanVienKho">Nhân viên kho</option>
            <option [value]="VaiTro.ThuNgan">Thu ngân</option>
            <option [value]="VaiTro.BanQuanLy">Ban Quản lý</option>
          </select>
        </div>
        <div class="mt-field">
          <label for="tkMatKhau">{{ dangSuaId() ? 'Đặt lại mật khẩu (bỏ trống nếu giữ nguyên)' : 'Mật khẩu ban đầu (≥ 6 ký tự) *' }}</label>
          <input id="tkMatKhau" type="password" class="mt-input" [(ngModel)]="form.matKhau" placeholder="Nhập mật khẩu" />
        </div>
      </div>

      <div class="form-actions">
        <app-mt-button variant="primary" (clicked)="luu()">
          <lucide-icon [img]="dangSuaId() ? PencilIcon : UserPlusIcon" [size]="16" />
          <span>{{ dangSuaId() ? 'Lưu thay đổi' : 'Tạo tài khoản' }}</span>
        </app-mt-button>
      </div>
    </div>

    <div class="the-noi-dung">
      <app-data-table
        [columns]="cotTaiKhoan"
        [empty]="danhSach().length === 0"
        emptyMessage="Chưa có tài khoản nào.">
        @for (tk of danhSach(); track tk.id) {
          <tr>
            <td><strong>{{ tk.maTaiKhoan }}</strong></td>
            <td>{{ tk.tenDangNhap }}</td>
            <td>{{ tk.hoTen }}</td>
            <td><span class="role-badge">{{ NhanVaiTro[tk.vaiTro] || tk.vaiTro }}</span></td>
            <td><app-trang-thai-chip [trangThai]="tk.trangThai" /></td>
            <td class="can-giua">{{ tk.soLanSaiMatKhau }}</td>
            <td class="can-phai">
              <div class="row-actions">
                <app-mt-button variant="ghost" size="sm" (clicked)="chonSua(tk)">
                  <lucide-icon [img]="PencilIcon" [size]="14" />
                  <span>Sửa</span>
                </app-mt-button>
                @if (tk.trangThai === 'HoatDong') {
                  <app-mt-button variant="danger" size="sm" (clicked)="khoaMoKhoa(tk, true)">
                    <lucide-icon [img]="LockIcon" [size]="14" />
                    <span>Khóa</span>
                  </app-mt-button>
                } @else {
                  <app-mt-button variant="secondary" size="sm" (clicked)="khoaMoKhoa(tk, false)">
                    <lucide-icon [img]="UnlockIcon" [size]="14" />
                    <span>Mở khóa</span>
                  </app-mt-button>
                }
              </div>
            </td>
          </tr>
        }
      </app-data-table>
    </div>
  `,
  styles: [`
    .form-head {
      display: flex;
      justify-content: space-between;
      align-items: center;
      margin-bottom: 16px;
    }
    .form-head h3 {
      margin: 0;
      font-size: 16px;
      font-weight: 700;
      color: var(--text-primary);
    }
    .mt-field {
      display: flex;
      flex-direction: column;
      gap: 6px;
    }
    .mt-field label {
      font-size: 12.5px;
      font-weight: 600;
      color: var(--text-secondary);
    }
    .form-actions {
      margin-top: 16px;
    }
    .role-badge {
      display: inline-block;
      padding: 4px 10px;
      border-radius: var(--radius-chip);
      background: var(--brand-50);
      color: var(--brand-700);
      font-size: 12px;
      font-weight: 600;
    }
    .row-actions {
      display: inline-flex;
      gap: 6px;
      justify-content: flex-end;
    }
  `]
})
export class GiaoDienQuanLyTaiKhoanComponent implements OnInit {
  readonly VaiTro = VaiTro;
  readonly NhanVaiTro = NhanVaiTro;
  readonly UserPlusIcon = UserPlus;
  readonly PencilIcon = Pencil;
  readonly LockIcon = Lock;
  readonly UnlockIcon = Unlock;
  readonly AlertIcon = ShieldAlert;

  readonly danhSach = signal<TaiKhoanDto[]>([]);
  readonly dangSuaId = signal<number | null>(null);
  readonly loi = signal('');

  readonly cotTaiKhoan: DataTableColumn[] = [
    { label: 'Mã TK', width: '90px' },
    { label: 'Tên đăng nhập' },
    { label: 'Họ tên' },
    { label: 'Vai trò' },
    { label: 'Trạng thái' },
    { label: 'Sai MK', align: 'center', width: '80px' },
    { label: 'Thao tác', align: 'right', width: '180px' }
  ];

  form = { tenDangNhap: '', hoTen: '', vaiTro: VaiTro.NhanVienKho as string, matKhau: '' };

  constructor(private api: ApiService, private dialog: MatDialog, private snack: MatSnackBar) {}

  ngOnInit(): void { this.taiDanhSach(); }

  taiDanhSach(): void {
    this.api.layTaiKhoan().subscribe((res) => this.danhSach.set(res));
  }

  chonSua(tk: TaiKhoanDto): void {
    this.dangSuaId.set(tk.id);
    this.form = { tenDangNhap: tk.tenDangNhap, hoTen: tk.hoTen, vaiTro: tk.vaiTro, matKhau: '' };
    this.loi.set('');
  }

  huySua(): void {
    this.dangSuaId.set(null);
    this.form = { tenDangNhap: '', hoTen: '', vaiTro: VaiTro.NhanVienKho, matKhau: '' };
    this.loi.set('');
  }

  luu(): void {
    this.loi.set('');
    const id = this.dangSuaId();
    const obs = id
      ? this.api.capNhatTaiKhoan(id, {
          hoTen: this.form.hoTen,
          vaiTro: this.form.vaiTro,
          matKhauMoi: this.form.matKhau || null
        })
      : this.api.taoTaiKhoan({
          tenDangNhap: this.form.tenDangNhap,
          matKhau: this.form.matKhau,
          hoTen: this.form.hoTen,
          vaiTro: this.form.vaiTro
        });

    obs.subscribe({
      next: () => {
        this.snack.open(id ? 'Đã cập nhật tài khoản.' : 'Đã tạo tài khoản mới.', 'Đóng', { duration: 3000 });
        this.huySua();
        this.taiDanhSach();
      },
      error: (err) => this.loi.set(layThongBaoLoi(err))
    });
  }

  khoaMoKhoa(tk: TaiKhoanDto, khoa: boolean): void {
    const ref = this.dialog.open(XacNhanDialogComponent, {
      data: {
        tieuDe: khoa ? 'Khóa tài khoản' : 'Mở khóa tài khoản',
        noiDung: khoa
          ? `Khóa tài khoản "${tk.tenDangNhap}" (${tk.hoTen})? Phiên đăng nhập hiện tại sẽ lập tức mất hiệu lực.`
          : `Mở khóa tài khoản "${tk.tenDangNhap}" và đặt lại số lần sai mật khẩu về 0?`,
        nhanDongY: khoa ? 'Khóa tài khoản' : 'Mở khóa',
        nguyHiem: khoa
      }
    });

    ref.afterClosed().subscribe((ok) => {
      if (!ok) return;
      const obs = khoa ? this.api.khoaTaiKhoan(tk.id) : this.api.moKhoaTaiKhoan(tk.id);
      obs.subscribe({
        next: () => {
          this.snack.open(khoa ? 'Đã khóa tài khoản.' : 'Đã mở khóa tài khoản.', 'Đóng', { duration: 3000 });
          this.taiDanhSach();
        },
        error: (err) => this.loi.set(layThongBaoLoi(err))
      });
    });
  }
}
