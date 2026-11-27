import { Component, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { Router } from '@angular/router';
import { BookOpen, CheckCircle2, Lock, LucideAngularModule, ShieldAlert, User } from 'lucide-angular';
import { AuthService } from '../core/auth.service';
import { layThongBaoLoi } from '../core/models';
import { MtButtonComponent } from '../shared/mt-button.component';

@Component({
  selector: 'app-giao-dien-dang-nhap',
  standalone: true,
  imports: [FormsModule, LucideAngularModule, MtButtonComponent],
  template: `
    <div class="login-page">
      <section class="login-brand">
        <div class="login-brand__top">
          <div class="login-brand__logo">
            <lucide-icon [img]="BookOpenIcon" [size]="24" />
          </div>
          <div>
            <div class="login-brand__name">Mộc Thư</div>
            <div class="login-brand__sub">Quản lý nhà sách</div>
          </div>
        </div>

        <div class="login-brand__hero">
          <h1>Vận hành kho sách,<br />bán lẻ POS &amp; kiểm kê<br />trong một nền tảng.</h1>
          <p>
            Chuẩn hóa quy trình nghiệp vụ từ đặt hàng nhà cung cấp, tiếp nhận nhập kho,
            bán lẻ tại quầy K80 đến đối chiếu kiểm kê và phê duyệt hai lớp.
          </p>

          <ul class="login-brand__list">
            <li>
              <lucide-icon [img]="CheckIcon" [size]="17" />
              <span>Kiểm soát tồn kho &amp; lịch sử biến động chặt chẽ (UC11 · UC13 · UC15)</span>
            </li>
            <li>
              <lucide-icon [img]="CheckIcon" [size]="17" />
              <span>Quầy thu ngân POS quét mã vạch &amp; in hóa đơn khổ K80</span>
            </li>
            <li>
              <lucide-icon [img]="CheckIcon" [size]="17" />
              <span>Phân quyền rõ ràng cho Ban Quản lý, Nhân viên kho và Thu ngân</span>
            </li>
          </ul>
        </div>

        <div class="login-brand__footer">
          Mộc Thư · Hệ thống quản lý cửa hàng sách (Nhóm 8)
        </div>
      </section>

      <section class="login-main">
        <div class="login-card">
          <div class="login-card__header">
            <span class="login-card__badge">UC01 · Xác thực hệ thống</span>
            <h2>Đăng nhập vào Mộc Thư</h2>
            <p>Nhập tên đăng nhập và mật khẩu được Ban Quản lý cấp để bắt đầu phiên làm việc.</p>
          </div>

          @if (loi()) {
            <div class="banner-thong-bao loi">
              <lucide-icon [img]="ShieldAlertIcon" [size]="18" />
              <span>{{ loi() }}</span>
            </div>
          }

          <form (ngSubmit)="dangNhap()" class="login-form">
            <div class="login-field">
              <label for="tenDangNhap">Tên đăng nhập</label>
              <div class="login-input-wrap">
                <lucide-icon [img]="UserIcon" [size]="17" class="login-input-icon" />
                <input
                  id="tenDangNhap"
                  type="text"
                  class="mt-input login-input"
                  [(ngModel)]="tenDangNhap"
                  name="tenDangNhap"
                  placeholder="Nhập tên đăng nhập"
                  required
                  autocomplete="username" />
              </div>
            </div>

            <div class="login-field">
              <label for="matKhau">Mật khẩu</label>
              <div class="login-input-wrap">
                <lucide-icon [img]="LockIcon" [size]="17" class="login-input-icon" />
                <input
                  id="matKhau"
                  type="password"
                  class="mt-input login-input"
                  [(ngModel)]="matKhau"
                  name="matKhau"
                  placeholder="Nhập mật khẩu"
                  required
                  autocomplete="current-password" />
              </div>
            </div>

            <app-mt-button
              class="full-width"
              type="submit"
              variant="primary"
              size="lg"
              [fullWidth]="true"
              [disabled]="dangGui()">
              {{ dangGui() ? 'Đang xác thực...' : 'Đăng nhập' }}
            </app-mt-button>
          </form>

          <div class="login-note">
            <lucide-icon [img]="ShieldAlertIcon" [size]="16" />
            <span>Lưu ý bảo mật: Tài khoản sẽ tự động bị khóa sau 5 lần nhập sai mật khẩu liên tiếp.</span>
          </div>
        </div>
      </section>
    </div>
  `,
  styles: [`
    .login-page {
      min-height: 100vh;
      display: grid;
      grid-template-columns: 520px 1fr;
      background: var(--bg-canvas);
    }
    .login-brand {
      background: var(--sidebar-bg);
      color: var(--bg-surface);
      padding: 48px 44px;
      display: flex;
      flex-direction: column;
      justify-content: space-between;
      gap: 32px;
    }
    .login-brand__top {
      display: flex;
      align-items: center;
      gap: 14px;
    }
    .login-brand__logo {
      width: 46px;
      height: 46px;
      border-radius: var(--radius-control);
      background: var(--brand-600);
      color: var(--bg-surface);
      display: flex;
      align-items: center;
      justify-content: center;
    }
    .login-brand__name {
      font-size: 20px;
      font-weight: 700;
      color: var(--bg-surface);
    }
    .login-brand__sub {
      font-size: 12.5px;
      color: var(--sidebar-text);
    }
    .login-brand__hero h1 {
      margin: 0 0 16px 0;
      font-size: 32px;
      line-height: 1.25;
      font-weight: 700;
      color: var(--bg-surface);
    }
    .login-brand__hero p {
      margin: 0 0 24px 0;
      font-size: 14px;
      line-height: 1.65;
      color: var(--sidebar-text);
    }
    .login-brand__list {
      list-style: none;
      margin: 0;
      padding: 0;
      display: flex;
      flex-direction: column;
      gap: 12px;
    }
    .login-brand__list li {
      display: flex;
      align-items: center;
      gap: 10px;
      font-size: 13.5px;
      color: var(--brand-100);
    }
    .login-brand__footer {
      font-size: 12px;
      color: var(--sidebar-text);
    }
    .login-main {
      display: flex;
      align-items: center;
      justify-content: center;
      padding: 32px;
    }
    .login-card {
      width: 100%;
      max-width: 440px;
      background: var(--bg-surface);
      border: 1px solid var(--line);
      border-radius: var(--radius-card);
      box-shadow: var(--shadow-card);
      padding: 36px;
    }
    .login-card__header {
      margin-bottom: 24px;
    }
    .login-card__badge {
      display: inline-block;
      padding: 4px 11px;
      border-radius: var(--radius-chip);
      background: var(--brand-50);
      color: var(--brand-700);
      font-size: 12px;
      font-weight: 600;
      margin-bottom: 12px;
    }
    .login-card__header h2 {
      margin: 0 0 6px 0;
      font-size: 23px;
      font-weight: 700;
      color: var(--text-primary);
    }
    .login-card__header p {
      margin: 0;
      font-size: 13.5px;
      color: var(--text-secondary);
      line-height: 1.5;
    }
    .login-form {
      display: flex;
      flex-direction: column;
      gap: 16px;
    }
    .login-field {
      display: flex;
      flex-direction: column;
      gap: 6px;
    }
    .login-field label {
      font-size: 13px;
      font-weight: 600;
      color: var(--text-primary);
    }
    .login-input-wrap {
      position: relative;
      display: flex;
      align-items: center;
    }
    .login-input-icon {
      position: absolute;
      left: 13px;
      color: var(--text-muted);
      pointer-events: none;
      display: inline-flex;
    }
    .login-input {
      width: 100%;
      padding-left: 40px;
      height: 44px;
    }
    .login-note {
      margin-top: 20px;
      padding: 12px 14px;
      border-radius: var(--radius-control);
      background: var(--bg-subtle);
      color: var(--text-secondary);
      font-size: 12.5px;
      line-height: 1.5;
      display: flex;
      align-items: flex-start;
      gap: 8px;
    }
    @media (max-width: 960px) {
      .login-page {
        grid-template-columns: 1fr;
      }
      .login-brand {
        display: none;
      }
    }
  `]
})
export class GiaoDienDangNhapComponent {
  readonly BookOpenIcon = BookOpen;
  readonly UserIcon = User;
  readonly LockIcon = Lock;
  readonly ShieldAlertIcon = ShieldAlert;
  readonly CheckIcon = CheckCircle2;

  tenDangNhap = '';
  matKhau = '';
  readonly dangGui = signal(false);
  readonly loi = signal('');

  constructor(private auth: AuthService, private router: Router) {
    if (this.auth.daDangNhap()) {
      this.router.navigate(['/trang-chu']);
    }
  }

  dangNhap(): void {
    this.loi.set('');
    this.dangGui.set(true);
    this.auth.dangNhap(this.tenDangNhap, this.matKhau).subscribe({
      next: () => {
        this.dangGui.set(false);
        this.router.navigate(['/trang-chu']);
      },
      error: (err) => {
        this.dangGui.set(false);
        this.loi.set(layThongBaoLoi(err, 'Sai tên đăng nhập hoặc mật khẩu.'));
      }
    });
  }
}
