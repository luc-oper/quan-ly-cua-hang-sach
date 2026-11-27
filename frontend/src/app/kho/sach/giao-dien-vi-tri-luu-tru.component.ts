import { Component, OnInit, computed, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { MatButtonModule } from '@angular/material/button';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatSelectModule } from '@angular/material/select';
import { MatSnackBar, MatSnackBarModule } from '@angular/material/snack-bar';
import { ApiService } from '../../core/api.service';
import { SachTomTatDto, ViTriItem, layThongBaoLoi } from '../../core/models';

@Component({
  selector: 'app-giao-dien-vi-tri-luu-tru',
  standalone: true,
  imports: [FormsModule, MatButtonModule, MatFormFieldModule, MatInputModule, MatSelectModule, MatSnackBarModule],
  template: `
    <p class="phu-de-uc">MH07 · UC05 · Thiết lập / thay đổi vị trí lưu trữ chính (3 cấp: Khu vực – Dãy kệ – Ngăn kệ)</p>
    <div class="the-noi-dung">
      @if (loi()) {
        <div class="banner-thong-bao loi">{{ loi() }}</div>
      }
      <div class="thanh-cong-cu">
        <mat-form-field appearance="outline" style="min-width:260px;">
          <mat-label>Mã sách (vd: S00038)</mat-label>
          <input matInput [(ngModel)]="maSachTim" (keyup.enter)="taiSach()" />
        </mat-form-field>
        <button mat-flat-button class="nut-chinh" (click)="taiSach()">Tải sách</button>
      </div>

      @if (sach(); as s) {
        <div class="banner-thong-bao thong-tin">
          <strong>{{ s.maSach }}</strong> – {{ s.tenSach }} · Vị trí hiện tại: <strong>{{ s.moTaViTri || 'Chưa gán vị trí' }}</strong>
        </div>

        <div class="luoi-form">
          <mat-form-field appearance="outline">
            <mat-label>Khu vực</mat-label>
            <mat-select [ngModel]="khuVuc()" (ngModelChange)="chonKhuVuc($event)">
              @for (kv of dsKhuVuc(); track kv) {
                <mat-option [value]="kv">{{ kv }}</mat-option>
              }
            </mat-select>
          </mat-form-field>

          <mat-form-field appearance="outline">
            <mat-label>Dãy kệ</mat-label>
            <mat-select [ngModel]="dayKe()" (ngModelChange)="chonDayKe($event)">
              @for (dk of dsDayKe(); track dk) {
                <mat-option [value]="dk">{{ dk }}</mat-option>
              }
            </mat-select>
          </mat-form-field>

          <mat-form-field appearance="outline">
            <mat-label>Ngăn kệ</mat-label>
            <mat-select [(ngModel)]="viTriIdChon">
              @for (vt of dsNganKe(); track vt.id) {
                <mat-option [value]="vt.id">{{ vt.nganKe }} ({{ vt.maViTri }})</mat-option>
              }
            </mat-select>
          </mat-form-field>
        </div>

        <button mat-flat-button class="nut-chinh" [disabled]="!viTriIdChon" (click)="capNhat()">Cập nhật vị trí</button>
      }
    </div>
  `
})
export class GiaoDienViTriLuuTruComponent implements OnInit {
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
