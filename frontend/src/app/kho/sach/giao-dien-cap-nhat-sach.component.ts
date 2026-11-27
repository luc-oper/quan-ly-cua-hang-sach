import { Component, OnInit, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { MatSnackBar, MatSnackBarModule } from '@angular/material/snack-bar';
import { LucideAngularModule, Save, Search } from 'lucide-angular';
import { ApiService } from '../../core/api.service';
import { NxbItem, SachTomTatDto, TheLoaiItem, layThongBaoLoi } from '../../core/models';
import { MtButtonComponent } from '../../shared/mt-button.component';

@Component({
  selector: 'app-giao-dien-cap-nhat-sach',
  standalone: true,
  imports: [FormsModule, MatSnackBarModule, LucideAngularModule, MtButtonComponent],
  template: `
    <div class="the-noi-dung">
      <p class="phu-de-uc">MH06 · UC04 · Cập nhật thông tin đầu sách (mã sách giữ nguyên)</p>
      @if (loi()) {
        <div class="banner-thong-bao loi">{{ loi() }}</div>
      }

      <div class="thanh-cong-cu">
        <input
          class="mt-input"
          style="min-width:260px;"
          [(ngModel)]="maSachTim"
          (keyup.enter)="taiSach()"
          placeholder="Nhập mã sách (vd: S00001)" />
        <app-mt-button variant="primary" (clicked)="taiSach()">
          <lucide-icon [img]="SearchIcon" [size]="15" />
          <span>Tải thông tin</span>
        </app-mt-button>
      </div>

      @if (sach(); as s) {
        <div class="luoi-form">
          <div class="mt-field">
            <label>Mã sách (chỉ đọc)</label>
            <input class="mt-input" [value]="s.maSach" disabled />
          </div>
          <div class="mt-field">
            <label>Tên sách *</label>
            <input class="mt-input" [(ngModel)]="form.tenSach" />
          </div>
          <div class="mt-field">
            <label>Tác giả *</label>
            <input class="mt-input" [(ngModel)]="form.tacGia" />
          </div>
          <div class="mt-field">
            <label>Thể loại *</label>
            <select class="mt-select" [(ngModel)]="form.theLoaiID">
              @for (tl of theLoais(); track tl.id) {
                <option [ngValue]="tl.id">{{ tl.tenTheLoai }}</option>
              }
            </select>
          </div>
          <div class="mt-field">
            <label>Nhà xuất bản *</label>
            <select class="mt-select" [(ngModel)]="form.nhaXuatBanID">
              @for (n of nxbs(); track n.id) {
                <option [ngValue]="n.id">{{ n.tenNXB }}</option>
              }
            </select>
          </div>
          <div class="mt-field">
            <label>Năm xuất bản *</label>
            <input type="number" class="mt-input" [(ngModel)]="form.namXuatBan" />
          </div>
          <div class="mt-field">
            <label>Giá bán (VNĐ) *</label>
            <input type="number" class="mt-input" [(ngModel)]="form.giaBan" />
          </div>
        </div>
        <div style="margin-top:18px;">
          <app-mt-button variant="primary" (clicked)="luu()">
            <lucide-icon [img]="SaveIcon" [size]="16" />
            <span>Lưu cập nhật</span>
          </app-mt-button>
        </div>
      }
    </div>
  `,
  styles: [`
    .mt-field { display: flex; flex-direction: column; gap: 6px; }
    .mt-field label { font-size: 12.5px; font-weight: 600; color: var(--text-secondary); }
  `]
})
export class GiaoDienCapNhatSachComponent implements OnInit {
  readonly SearchIcon = Search;
  readonly SaveIcon = Save;

  readonly theLoais = signal<TheLoaiItem[]>([]);
  readonly nxbs = signal<NxbItem[]>([]);
  readonly sach = signal<SachTomTatDto | null>(null);
  readonly loi = signal('');

  maSachTim = 'S00001';
  form = { tenSach: '', tacGia: '', theLoaiID: 0, nhaXuatBanID: 0, namXuatBan: 2024, giaBan: 0 };

  constructor(private api: ApiService, private snack: MatSnackBar) {}

  ngOnInit(): void {
    this.api.layTheLoai().subscribe((r) => this.theLoais.set(r));
    this.api.layNxb().subscribe((r) => this.nxbs.set(r));
  }

  taiSach(): void {
    this.loi.set('');
    this.api.laySachTheoMa(this.maSachTim).subscribe({
      next: (s) => {
        this.sach.set(s);
        this.form = {
          tenSach: s.tenSach,
          tacGia: s.tacGia,
          theLoaiID: s.theLoaiID,
          nhaXuatBanID: s.nhaXuatBanID,
          namXuatBan: s.namXuatBan,
          giaBan: s.giaBan
        };
      },
      error: (err) => {
        this.sach.set(null);
        this.loi.set(layThongBaoLoi(err));
      }
    });
  }

  luu(): void {
    const s = this.sach();
    if (!s) return;
    this.loi.set('');
    this.api.capNhatSach(s.maSach, this.form).subscribe({
      next: (updated) => {
        this.sach.set(updated);
        this.snack.open(`Đã cập nhật thông tin sách ${updated.maSach}.`, 'Đóng', { duration: 3000 });
      },
      error: (err) => this.loi.set(layThongBaoLoi(err))
    });
  }
}
