import { Component, OnInit, computed, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { MatSnackBar, MatSnackBarModule } from '@angular/material/snack-bar';
import { LucideAngularModule, MapPin, Search } from 'lucide-angular';
import { ApiService } from '../../core/api.service';
import { SachTomTatDto, ViTriItem, layThongBaoLoi } from '../../core/models';
import { MtButtonComponent } from '../../shared/mt-button.component';

@Component({
  selector: 'app-giao-dien-vi-tri-luu-tru',
  standalone: true,
  imports: [FormsModule, MatSnackBarModule, LucideAngularModule, MtButtonComponent],
  template: `
    <div class="the-noi-dung">
      <p class="phu-de-uc">MH07 · UC05 · Thiết lập / thay đổi vị trí lưu trữ chính (Khu vực → Dãy kệ → Ngăn kệ)</p>
      @if (loi()) {
        <div class="banner-thong-bao loi">{{ loi() }}</div>
      }

      <div class="thanh-cong-cu">
        <input
          class="mt-input"
          style="min-width:260px;"
          [(ngModel)]="maSachTim"
          (keyup.enter)="taiSach()"
          placeholder="Nhập mã sách (vd: S00038)" />
        <app-mt-button variant="primary" (clicked)="taiSach()">
          <lucide-icon [img]="SearchIcon" [size]="15" />
          <span>Tải sách</span>
        </app-mt-button>
      </div>

      @if (sach(); as s) {
        <div class="banner-thong-bao thong-tin">
          <lucide-icon [img]="MapPinIcon" [size]="18" />
          <span><strong>{{ s.maSach }}</strong> – {{ s.tenSach }} · Vị trí hiện tại: <strong>{{ s.moTaViTri || 'Chưa gán vị trí' }}</strong></span>
        </div>

        <div class="luoi-form">
          <div class="mt-field">
            <label>Khu vực</label>
            <select class="mt-select" [ngModel]="khuVuc()" (ngModelChange)="chonKhuVuc($event)">
              @for (kv of dsKhuVuc(); track kv) {
                <option [value]="kv">{{ kv }}</option>
              }
            </select>
          </div>
          <div class="mt-field">
            <label>Dãy kệ</label>
            <select class="mt-select" [ngModel]="dayKe()" (ngModelChange)="chonDayKe($event)">
              @for (dk of dsDayKe(); track dk) {
                <option [value]="dk">{{ dk }}</option>
              }
            </select>
          </div>
          <div class="mt-field">
            <label>Ngăn kệ</label>
            <select class="mt-select" [(ngModel)]="viTriIdChon">
              @for (vt of dsNganKe(); track vt.id) {
                <option [ngValue]="vt.id">{{ vt.nganKe }} ({{ vt.maViTri }})</option>
              }
            </select>
          </div>
        </div>

        <div style="margin-top:18px;">
          <app-mt-button variant="primary" [disabled]="!viTriIdChon" (clicked)="capNhat()">
            <lucide-icon [img]="MapPinIcon" [size]="16" />
            <span>Cập nhật vị trí</span>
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
export class GiaoDienViTriLuuTruComponent implements OnInit {
  readonly SearchIcon = Search;
  readonly MapPinIcon = MapPin;

  readonly viTris = signal<ViTriItem[]>([]);
  readonly sach = signal<SachTomTatDto | null>(null);
  readonly khuVuc = signal('');
  readonly dayKe = signal('');
  readonly loi = signal('');
  viTriIdChon: number | null = null;
  maSachTim = 'S00038';

  readonly dsKhuVuc = computed(() => [...new Set(this.viTris().map((v) => v.khuVuc))]);
  readonly dsDayKe = computed(() => [...new Set(this.viTris().filter((v) => v.khuVuc === this.khuVuc()).map((v) => v.dayKe))]);
  readonly dsNganKe = computed(() => this.viTris().filter((v) => v.khuVuc === this.khuVuc() && v.dayKe === this.dayKe()));

  constructor(private api: ApiService, private snack: MatSnackBar) {}

  ngOnInit(): void {
    this.api.layViTri().subscribe((r) => this.viTris.set(r));
  }

  chonKhuVuc(kv: string): void {
    this.khuVuc.set(kv);
    const dk = this.dsDayKe()[0] ?? '';
    this.dayKe.set(dk);
    this.viTriIdChon = this.dsNganKe()[0]?.id ?? null;
  }

  chonDayKe(dk: string): void {
    this.dayKe.set(dk);
    this.viTriIdChon = this.dsNganKe()[0]?.id ?? null;
  }

  taiSach(): void {
    this.loi.set('');
    this.api.laySachTheoMa(this.maSachTim).subscribe({
      next: (s) => {
        this.sach.set(s);
        const vt = this.viTris().find((v) => v.id === s.viTriLuuTruID);
        if (vt) {
          this.khuVuc.set(vt.khuVuc);
          this.dayKe.set(vt.dayKe);
          this.viTriIdChon = vt.id;
        } else if (this.dsKhuVuc().length > 0) {
          this.chonKhuVuc(this.dsKhuVuc()[0]);
        }
      },
      error: (err) => {
        this.sach.set(null);
        this.loi.set(layThongBaoLoi(err));
      }
    });
  }

  capNhat(): void {
    const s = this.sach();
    if (!s || !this.viTriIdChon) return;
    this.loi.set('');
    this.api.capNhatViTri(s.maSach, this.viTriIdChon).subscribe({
      next: (updated) => {
        this.sach.set(updated);
        this.snack.open(`Đã cập nhật vị trí sách ${updated.maSach} sang ${updated.moTaViTri}.`, 'Đóng', { duration: 3000 });
      },
      error: (err) => this.loi.set(layThongBaoLoi(err))
    });
  }
}
