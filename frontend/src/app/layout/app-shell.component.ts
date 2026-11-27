import { Component, computed } from '@angular/core';
import { RouterLink, RouterLinkActive, RouterOutlet } from '@angular/router';
import {
  BookOpen,
  ClipboardCheck,
  FileText,
  Home,
  LogOut,
  LucideAngularModule,
  LucideIconData,
  PackageCheck,
  Search,
  ShoppingBag,
  ShoppingCart,
  ShieldCheck,
  Users
} from 'lucide-angular';
import { AuthService } from '../core/auth.service';
import { NhanVaiTro, VaiTro } from '../core/models';
import { MtButtonComponent } from '../shared/mt-button.component';

interface NavItem {
  nhan: string;
  duongDan: string;
  icon: LucideIconData;
}

@Component({
  selector: 'app-shell',
  standalone: true,
  imports: [RouterOutlet, RouterLink, RouterLinkActive, LucideAngularModule, MtButtonComponent],
  template: `
    <div class="shell">
      <aside class="shell__sidebar">
        <div class="shell__brand">
          <div class="shell__logo">
            <lucide-icon [img]="BookOpenIcon" [size]="20" />
          </div>
          <div>
            <div class="shell__brand-name">Mộc Thư</div>
            <div class="shell__brand-sub">Quản lý nhà sách</div>
          </div>
        </div>

        <nav class="shell__nav">
          @for (item of menuTheoVaiTro(); track item.duongDan) {
            <a
              class="shell__nav-item"
              [routerLink]="item.duongDan"
              routerLinkActive="shell__nav-item--active"
              [routerLinkActiveOptions]="{ exact: item.duongDan === '/trang-chu' }">
              <lucide-icon [img]="item.icon" [size]="18" />
              <span>{{ item.nhan }}</span>
            </a>
          }
        </nav>

        <div class="shell__user-card">
          <div class="shell__avatar">{{ chuCaiDau() }}</div>
          <div class="shell__user-info">
            <div class="shell__user-name">{{ auth.nguoiDung()?.hoTen }}</div>
            <div class="shell__user-role">{{ tenVaiTro() }}</div>
          </div>
          <button type="button" class="shell__logout-icon" title="Đăng xuất" (click)="auth.dangXuat()">
            <lucide-icon [img]="LogOutIcon" [size]="17" />
          </button>
        </div>
      </aside>

      <div class="shell__main">
        <header class="shell__topbar">
          <div class="shell__topbar-left">
            <span class="shell__topbar-title">Mộc Thư</span>
            <span class="shell__topbar-sep">/</span>
            <span class="shell__topbar-sub">Quản lý nhà sách</span>
            <span class="shell__role-pill">{{ tenVaiTro() }}</span>
          </div>

          <div class="shell__topbar-right">
            <span class="shell__topbar-user">
              {{ auth.nguoiDung()?.hoTen }} · {{ auth.nguoiDung()?.maTaiKhoan }}
            </span>
            <app-mt-button variant="secondary" size="sm" (clicked)="auth.dangXuat()">
              <lucide-icon [img]="LogOutIcon" [size]="15" />
              <span>Đăng xuất</span>
            </app-mt-button>
          </div>
        </header>

        <main class="shell__content">
          <router-outlet />
        </main>
      </div>
    </div>
  `,
  styles: [`
    .shell {
      display: flex;
      min-height: 100vh;
      background: var(--bg-canvas);
    }
    .shell__sidebar {
      width: var(--sidebar-width);
      background: var(--sidebar-bg);
      color: var(--sidebar-text);
      display: flex;
      flex-direction: column;
      padding: 20px 14px;
      flex-shrink: 0;
    }
    .shell__brand {
      display: flex;
      align-items: center;
      gap: 12px;
      padding: 4px 10px 22px 10px;
      border-bottom: 1px solid var(--sidebar-hover);
      margin-bottom: 16px;
    }
    .shell__logo {
      width: 40px;
      height: 40px;
      border-radius: var(--radius-control);
      background: var(--brand-600);
      color: var(--bg-surface);
      display: flex;
      align-items: center;
      justify-content: center;
      flex-shrink: 0;
    }
    .shell__brand-name {
      font-size: 16px;
      font-weight: 700;
      color: var(--bg-surface);
      line-height: 1.2;
    }
    .shell__brand-sub {
      font-size: 11.5px;
      color: var(--sidebar-text);
      margin-top: 2px;
    }
    .shell__nav {
      display: flex;
      flex-direction: column;
      gap: 4px;
      flex: 1;
    }
    .shell__nav-item {
      display: flex;
      align-items: center;
      gap: 11px;
      padding: 11px 12px;
      border-radius: var(--radius-control);
      color: var(--sidebar-text);
      text-decoration: none;
      font-size: 13.5px;
      font-weight: 500;
      transition: background-color 0.15s, color 0.15s;
    }
    .shell__nav-item:hover {
      background: var(--sidebar-hover);
      color: var(--bg-surface);
    }
    .shell__nav-item--active {
      background: var(--brand-700);
      color: var(--bg-surface);
      font-weight: 600;
    }
    .shell__user-card {
      display: flex;
      align-items: center;
      gap: 10px;
      padding: 12px;
      border-radius: var(--radius-control);
      background: var(--sidebar-hover);
      margin-top: 16px;
    }
    .shell__avatar {
      width: 34px;
      height: 34px;
      border-radius: var(--radius-chip);
      background: var(--brand-600);
      color: var(--bg-surface);
      display: flex;
      align-items: center;
      justify-content: center;
      font-size: 13px;
      font-weight: 700;
      flex-shrink: 0;
    }
    .shell__user-info {
      min-width: 0;
      flex: 1;
    }
    .shell__user-name {
      font-size: 12.5px;
      font-weight: 600;
      color: var(--bg-surface);
      white-space: nowrap;
      overflow: hidden;
      text-overflow: ellipsis;
    }
    .shell__user-role {
      font-size: 11px;
      color: var(--sidebar-text);
    }
    .shell__logout-icon {
      border: none;
      background: transparent;
      color: var(--sidebar-text);
      cursor: pointer;
      padding: 6px;
      border-radius: 8px;
      display: inline-flex;
      align-items: center;
      justify-content: center;
    }
    .shell__logout-icon:hover {
      background: var(--sidebar-bg);
      color: var(--bg-surface);
    }
    .shell__main {
      flex: 1;
      display: flex;
      flex-direction: column;
      min-width: 0;
    }
    .shell__topbar {
      height: var(--topbar-height);
      background: var(--bg-surface);
      border-bottom: 1px solid var(--line);
      padding: 0 32px;
      display: flex;
      align-items: center;
      justify-content: space-between;
      gap: 16px;
      flex-shrink: 0;
    }
    .shell__topbar-left {
      display: flex;
      align-items: center;
      gap: 10px;
    }
    .shell__topbar-title {
      font-size: 15px;
      font-weight: 700;
      color: var(--text-primary);
    }
    .shell__topbar-sep {
      color: var(--text-muted);
    }
    .shell__topbar-sub {
      font-size: 13.5px;
      color: var(--text-secondary);
    }
    .shell__role-pill {
      padding: 4px 11px;
      border-radius: var(--radius-chip);
      background: var(--brand-50);
      color: var(--brand-700);
      font-size: 12px;
      font-weight: 600;
    }
    .shell__topbar-right {
      display: flex;
      align-items: center;
      gap: 14px;
    }
    .shell__topbar-user {
      font-size: 13px;
      color: var(--text-secondary);
      font-weight: 500;
    }
    .shell__content {
      padding: var(--content-padding);
      flex: 1;
      min-width: 0;
    }
    @media (max-width: 960px) {
      .shell {
        flex-direction: column;
      }
      .shell__sidebar {
        width: 100%;
        padding: 14px 16px;
      }
      .shell__brand {
        padding: 0 0 12px 0;
        margin-bottom: 10px;
      }
      .shell__nav {
        flex-direction: row;
        flex-wrap: wrap;
        gap: 6px;
      }
      .shell__user-card {
        display: none;
      }
      .shell__topbar {
        height: auto;
        padding: 12px 16px;
        flex-wrap: wrap;
      }
      .shell__content {
        padding: 18px 16px;
      }
    }
  `]
})
export class AppShellComponent {
  readonly BookOpenIcon = BookOpen;
  readonly LogOutIcon = LogOut;

  readonly tenVaiTro = computed(() => NhanVaiTro[this.auth.vaiTro()] ?? this.auth.vaiTro());
  readonly chuCaiDau = computed(() => {
    const ten = this.auth.nguoiDung()?.hoTen?.trim() ?? 'M';
    const parts = ten.split(' ');
    return (parts[parts.length - 1]?.[0] ?? 'M').toUpperCase();
  });

  readonly menuTheoVaiTro = computed<NavItem[]>(() => {
    const role = this.auth.vaiTro();
    const chung: NavItem[] = [{ nhan: 'Trang chủ', duongDan: '/trang-chu', icon: Home }];

    if (role === VaiTro.NhanVienKho) {
      return [
        ...chung,
        { nhan: 'Sách & tồn kho', duongDan: '/kho/sach', icon: BookOpen },
        { nhan: 'Đơn đặt NCC', duongDan: '/kho/don-dat-ncc', icon: FileText },
        { nhan: 'Tiếp nhận hàng', duongDan: '/kho/phieu-nhap', icon: PackageCheck },
        { nhan: 'Kiểm kê kho', duongDan: '/kho/kiem-ke', icon: ClipboardCheck }
      ];
    }
    if (role === VaiTro.ThuNgan) {
      return [
        ...chung,
        { nhan: 'Tra cứu sách', duongDan: '/thu-ngan/tra-cuu', icon: Search },
        { nhan: 'Đơn đặt sách', duongDan: '/thu-ngan/don-dat-sach', icon: ShoppingBag },
        { nhan: 'Bán hàng POS', duongDan: '/thu-ngan/ban-hang', icon: ShoppingCart }
      ];
    }
    if (role === VaiTro.BanQuanLy) {
      return [
        ...chung,
        { nhan: 'Quản lý tài khoản', duongDan: '/quan-ly/tai-khoan', icon: Users },
        { nhan: 'Phê duyệt chứng từ', duongDan: '/quan-ly/phe-duyet', icon: ShieldCheck }
      ];
    }
    return chung;
  });

  constructor(public auth: AuthService) {}
}
