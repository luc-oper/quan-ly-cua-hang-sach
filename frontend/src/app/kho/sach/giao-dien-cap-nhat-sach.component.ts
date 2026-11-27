import { Component, OnInit, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { MatButtonModule } from '@angular/material/button';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatSelectModule } from '@angular/material/select';
import { MatSnackBar, MatSnackBarModule } from '@angular/material/snack-bar';
import { ApiService } from '../../core/api.service';
import { NxbItem, SachTomTatDto, TheLoaiItem, layThongBaoLoi } from '../../core/models';

@Component({
  selector: 'app-giao-dien-cap-nhat-sach',
  standalone: true,
  imports: [FormsModule, MatButtonModule, MatFormFieldModule, MatInputModule, MatSelectModule, MatSnackBarModule],
  template: `
    <p class="phu-de-uc">MH06 · UC04 · Cập nhật thông tin sách (không sửa mã sách)</p>
    <div class="the-noi-dung">
      @if (loi()) {
        <div class="banner-thong-bao loi">{{ loi() }}</div>
      }
      <div class="thanh-cong-cu">
        <mat-form-field appearance="outline" style="min-width:260px;">
          <mat-label>Nhập mã sách (vd: S00001)</mat-label>
          <input matInput [(ngModel)]="maSachTim" (keyup.enter)="taiSach()" />
        </mat-form-field>
        <button mat-flat-button class="nut-chinh" (click)="taiSach()">Tải thông tin</button>
      </div>

      @if (sach(); as s) {
        <div class="luoi-form">
          <mat-form-field appearance="outline">
            <mat-label>Mã sách (chỉ đọc)</mat-label>
            <input matInput [value]="s.maSach" disabled />
          </mat-form-field>
          <mat-form-field appearance="outline">
            <mat-label>Tên sách</mat-label>
            <input matInput [(ngModel)]="form.tenSach" />
          </mat-form-field>
          <mat-form-field appearance="outline">
            <mat-label>Tác giả</mat-label>
            <input matInput [(ngModel)]="form.tacGia" />
          </mat-form-field>
          <mat-form-field appearance="outline">
            <mat-label>Thể loại</mat-label>
            <mat-select [(ngModel)]="form.theLoaiID">
              @for (tl of theLoais(); track tl.id) {
                <mat-option [value]="tl.id">{{ tl.tenTheLoai }}</mat-option>
              }
            </mat-select>
          </mat-form-field>
          <mat-form-field appearance="outline">
            <mat-label>Nhà xuất bản</mat-label>
            <mat-select [(ngModel)]="form.nhaXuatBanID">
              @for (n of nxbs(); track n.id) {
                <mat-option [value]="n.id">{{ n.tenNXB }}</mat-option>
              }
            </mat-select>
          </mat-form-field>
          <mat-form-field appearance="outline">
            <mat-label>Năm xuất bản</mat-label>
            <input matInput type="number" [(ngModel)]="form.namXuatBan" />
          </mat-form-field>
          <mat-form-field appearance="outline">
            <mat-label>Giá bán (VNĐ)</mat-label>
            <input matInput type="number" [(ngModel)]="form.giaBan" />
          </mat-form-field>
        </div>
        <button mat-flat-button class="nut-chinh" (click)="luu()">Lưu cập nhật</button>
      }
    </div>
  `
})
export class GiaoDienCapNhatSachComponent implements OnInit {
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
