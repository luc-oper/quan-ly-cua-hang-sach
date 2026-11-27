import { Component, OnInit, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { MatSnackBar, MatSnackBarModule } from '@angular/material/snack-bar';
import { AlertTriangle, BookPlus, CheckCircle2, LucideAngularModule, MapPin, SearchCheck } from 'lucide-angular';
import { ApiService } from '../../core/api.service';
import { NxbItem, SachTomTatDto, TheLoaiItem, ViTriItem, layThongBaoLoi } from '../../core/models';
import { MtButtonComponent } from '../../shared/mt-button.component';

@Component({
  selector: 'app-giao-dien-them-sach',
  standalone: true,
  imports: [FormsModule, MatSnackBarModule, LucideAngularModule, MtButtonComponent],
  template: `
    <div class="the-noi-dung">
      @if (loi()) {
        <div class="banner-thong-bao loi">{{ loi() }}</div>
      }
      @if (canhBaoTrung()) {
        <div class="banner-thong-bao canh-bao">
          <lucide-icon [img]="AlertIcon" [size]="18" />
          <span>{{ canhBaoTrung() }}</span>
        </div>
      }

      @if (!sachVuaTao()) {
        <div class="step-head">
          <span class="step-badge">Bước 1 / 2 · UC03</span>
          <h3>Nhập thông tin đầu sách mới</h3>
        </div>

        <div class="luoi-form">
          <div class="mt-field">
            <label for="themMaVach">Mã vạch (để trống để tự sinh EAN-13)</label>
            <input id="themMaVach" class="mt-input" [(ngModel)]="form.maVach" placeholder="Quét hoặc nhập mã vạch" />
          </div>
          <div class="mt-field">
            <label for="themTenSach">Tên sách *</label>
            <input id="themTenSach" class="mt-input" [(ngModel)]="form.tenSach" placeholder="Nhập tên sách" />
          </div>
          <div class="mt-field">
            <label for="themTacGia">Tác giả *</label>
            <input id="themTacGia" class="mt-input" [(ngModel)]="form.tacGia" placeholder="Nhập tên tác giả" />
          </div>
          <div class="mt-field">
            <label for="themTheLoai">Thể loại *</label>
            <select id="themTheLoai" class="mt-select" [(ngModel)]="form.theLoaiID">
              @for (tl of theLoais(); track tl.id) {
                <option [ngValue]="tl.id">{{ tl.tenTheLoai }}</option>
              }
            </select>
          </div>
          <div class="mt-field">
            <label for="themNxb">Nhà xuất bản *</label>
            <select id="themNxb" class="mt-select" [(ngModel)]="form.nhaXuatBanID">
              @for (n of nxbs(); track n.id) {
                <option [ngValue]="n.id">{{ n.tenNXB }}</option>
              }
            </select>
          </div>
          <div class="mt-field">
            <label for="themNamXb">Năm xuất bản *</label>
            <input id="themNamXb" type="number" class="mt-input" [(ngModel)]="form.namXuatBan" />
          </div>
          <div class="mt-field">
            <label for="themGiaBan">Giá bán (VNĐ) *</label>
            <input id="themGiaBan" type="number" class="mt-input" [(ngModel)]="form.giaBan" />
          </div>
        </div>

        <div class="action-row">
          <app-mt-button variant="secondary" (clicked)="kiemTraTrung()">
            <lucide-icon [img]="ScanIcon" [size]="16" />
            <span>Kiểm tra trùng đầu sách</span>
          </app-mt-button>
          <app-mt-button variant="primary" (clicked)="luuSach()">
            <lucide-icon [img]="BookPlusIcon" [size]="16" />
            <span>Lưu sách &amp; gán vị trí (UC05)</span>
          </app-mt-button>
        </div>
      } @else {
        <div class="banner-thong-bao thanh-cong">
          <lucide-icon [img]="CheckIcon" [size]="18" />
          <span>Đã thêm đầu sách <strong>{{ sachVuaTao()!.maSach }}</strong> – {{ sachVuaTao()!.tenSach }} (tồn kho khởi tạo: 0).</span>
        </div>

        <div class="step-head">
          <span class="step-badge">Bước 2 / 2 · UC05 («include»)</span>
          <h3>Thiết lập vị trí lưu trữ chính</h3>
        </div>

        <div class="luoi-form">
          <div class="mt-field">
            <label for="themViTri">Chọn vị trí kệ</label>
            <select id="themViTri" class="mt-select" [(ngModel)]="viTriChon">
              <option [ngValue]="null">-- Chọn vị trí lưu trữ --</option>
              @for (vt of viTris(); track vt.id) {
                <option [ngValue]="vt.id">{{ vt.maViTri }} – {{ vt.khuVuc }} · {{ vt.dayKe }} · {{ vt.nganKe }}</option>
              }
            </select>
          </div>
        </div>

        <div class="action-row">
          <app-mt-button variant="primary" [disabled]="!viTriChon" (clicked)="ganViTri()">
            <lucide-icon [img]="MapPinIcon" [size]="16" />
            <span>Lưu vị trí kệ</span>
          </app-mt-button>
          <app-mt-button variant="secondary" (clicked)="themTiep()">
            <span>Bỏ qua (thiết lập sau) &amp; thêm sách khác</span>
          </app-mt-button>
        </div>
      }
    </div>
  `,
  styles: [`
    .step-head { margin-bottom: 16px; }
    .step-badge { display: inline-block; padding: 3px 10px; border-radius: var(--radius-chip); background: var(--brand-50); color: var(--brand-700); font-size: 12px; font-weight: 600; margin-bottom: 6px; }
    .step-head h3 { margin: 0; font-size: 16px; font-weight: 700; color: var(--text-primary); }
    .mt-field { display: flex; flex-direction: column; gap: 6px; }
    .mt-field label { font-size: 12.5px; font-weight: 600; color: var(--text-secondary); }
    .action-row { display: flex; gap: 10px; margin-top: 18px; flex-wrap: wrap; }
  `]
})
export class GiaoDienThemSachComponent implements OnInit {
  readonly BookPlusIcon = BookPlus;
  readonly ScanIcon = SearchCheck;
  readonly CheckIcon = CheckCircle2;
  readonly AlertIcon = AlertTriangle;
  readonly MapPinIcon = MapPin;

  readonly theLoais = signal<TheLoaiItem[]>([]);
  readonly nxbs = signal<NxbItem[]>([]);
  readonly viTris = signal<ViTriItem[]>([]);
  readonly sachVuaTao = signal<SachTomTatDto | null>(null);
  readonly loi = signal('');
  readonly canhBaoTrung = signal('');

  viTriChon: number | null = null;
  form = {
    maVach: '',
    tenSach: '',
    tacGia: '',
    theLoaiID: 0,
    nhaXuatBanID: 0,
    namXuatBan: 2026,
    giaBan: 85000
  };

  constructor(private api: ApiService, private snack: MatSnackBar) {}

  ngOnInit(): void {
    this.api.layTheLoai().subscribe((r) => { this.theLoais.set(r); if (r[0]) this.form.theLoaiID = r[0].id; });
    this.api.layNxb().subscribe((r) => { this.nxbs.set(r); if (r[0]) this.form.nhaXuatBanID = r[0].id; });
    this.api.layViTri().subscribe((r) => this.viTris.set(r));
  }

  kiemTraTrung(): void {
    this.loi.set('');
    this.canhBaoTrung.set('');
    this.api.kiemTraSachTonTai({
      maVach: this.form.maVach || null,
      tenSach: this.form.tenSach,
      tacGia: this.form.tacGia,
      nhaXuatBanID: this.form.nhaXuatBanID,
      namXuatBan: this.form.namXuatBan
    }).subscribe({
      next: (res) => {
        if (res.tonTai) this.canhBaoTrung.set(res.thongBao || 'Đầu sách đã tồn tại.');
        else this.snack.open('Chưa có đầu sách trùng trong danh mục.', 'Đóng', { duration: 2500 });
      },
      error: (err) => this.loi.set(layThongBaoLoi(err))
    });
  }

  luuSach(): void {
    this.loi.set('');
    this.canhBaoTrung.set('');
    this.api.themSach({
      maVach: this.form.maVach || null,
      tenSach: this.form.tenSach,
      tacGia: this.form.tacGia,
      theLoaiID: this.form.theLoaiID,
      nhaXuatBanID: this.form.nhaXuatBanID,
      namXuatBan: this.form.namXuatBan,
      giaBan: this.form.giaBan,
      viTriLuuTruID: null
    }).subscribe({
      next: (s) => {
        this.sachVuaTao.set(s);
        this.snack.open(`Đã tạo đầu sách ${s.maSach}.`, 'Đóng', { duration: 3000 });
      },
      error: (err) => this.loi.set(layThongBaoLoi(err))
    });
  }

  ganViTri(): void {
    const s = this.sachVuaTao();
    if (!s || !this.viTriChon) return;
    this.api.capNhatViTri(s.maSach, this.viTriChon).subscribe({
      next: () => {
        this.snack.open(`Đã thiết lập vị trí cho ${s.maSach}.`, 'Đóng', { duration: 3000 });
        this.themTiep();
      },
      error: (err) => this.loi.set(layThongBaoLoi(err))
    });
  }

  themTiep(): void {
    this.sachVuaTao.set(null);
    this.viTriChon = null;
    this.form.maVach = '';
    this.form.tenSach = '';
    this.form.tacGia = '';
    this.loi.set('');
    this.canhBaoTrung.set('');
  }
}
