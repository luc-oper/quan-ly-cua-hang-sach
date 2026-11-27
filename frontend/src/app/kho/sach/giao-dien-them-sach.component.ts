import { Component, OnInit, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { MatButtonModule } from '@angular/material/button';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatSelectModule } from '@angular/material/select';
import { MatSnackBar, MatSnackBarModule } from '@angular/material/snack-bar';
import { ApiService } from '../../core/api.service';
import { NxbItem, SachTomTatDto, TheLoaiItem, ViTriItem, layThongBaoLoi } from '../../core/models';

@Component({
  selector: 'app-giao-dien-them-sach',
  standalone: true,
  imports: [FormsModule, MatButtonModule, MatFormFieldModule, MatInputModule, MatSelectModule, MatSnackBarModule],
  template: `
    <p class="phu-de-uc">MH05 · UC03 («include» UC05) · Thêm đầu sách mới và thiết lập vị trí lưu trữ</p>

    <div class="the-noi-dung">
      @if (loi()) {
        <div class="banner-thong-bao loi">{{ loi() }}</div>
      }
      @if (canhBaoTrung()) {
        <div class="banner-thong-bao canh-bao">⚠ {{ canhBaoTrung() }}</div>
      }

      @if (!sachVuaTao()) {
        <h3 style="margin:0 0 12px 0;">Bước 1: Nhập thông tin đầu sách</h3>
        <div class="luoi-form">
          <mat-form-field appearance="outline">
            <mat-label>Mã vạch (bỏ trống để tự sinh EAN-13)</mat-label>
            <input matInput [(ngModel)]="form.maVach" />
          </mat-form-field>
          <mat-form-field appearance="outline">
            <mat-label>Tên sách *</mat-label>
            <input matInput [(ngModel)]="form.tenSach" required />
          </mat-form-field>
          <mat-form-field appearance="outline">
            <mat-label>Tác giả *</mat-label>
            <input matInput [(ngModel)]="form.tacGia" required />
          </mat-form-field>
          <mat-form-field appearance="outline">
            <mat-label>Thể loại *</mat-label>
            <mat-select [(ngModel)]="form.theLoaiID">
              @for (tl of theLoais(); track tl.id) {
                <mat-option [value]="tl.id">{{ tl.tenTheLoai }}</mat-option>
              }
            </mat-select>
          </mat-form-field>
          <mat-form-field appearance="outline">
            <mat-label>Nhà xuất bản *</mat-label>
            <mat-select [(ngModel)]="form.nhaXuatBanID">
              @for (n of nxbs(); track n.id) {
                <mat-option [value]="n.id">{{ n.tenNXB }}</mat-option>
              }
            </mat-select>
          </mat-form-field>
          <mat-form-field appearance="outline">
            <mat-label>Năm xuất bản *</mat-label>
            <input matInput type="number" [(ngModel)]="form.namXuatBan" />
          </mat-form-field>
          <mat-form-field appearance="outline">
            <mat-label>Giá bán (VNĐ) *</mat-label>
            <input matInput type="number" [(ngModel)]="form.giaBan" />
          </mat-form-field>
        </div>

        <div style="display:flex; gap:10px; margin-top:10px;">
          <button mat-stroked-button (click)="kiemTraTrung()">Kiểm tra đầu sách trùng</button>
          <button mat-flat-button class="nut-chinh" (click)="luuSach()">Lưu sách & chuyển sang gán vị trí</button>
        </div>
      } @else {
        <div class="banner-thong-bao thanh-cong">
          ✅ Đã thêm đầu sách <strong>{{ sachVuaTao()!.maSach }}</strong> – {{ sachVuaTao()!.tenSach }} (tồn kho khởi tạo: 0).
        </div>
        <h3 style="margin:0 0 12px 0;">Bước 2 (UC05): Thiết lập vị trí lưu trữ</h3>
        <div class="luoi-form">
          <mat-form-field appearance="outline">
            <mat-label>Chọn vị trí kệ</mat-label>
            <mat-select [(ngModel)]="viTriChon">
              @for (vt of viTris(); track vt.id) {
                <mat-option [value]="vt.id">{{ vt.maViTri }} – {{ vt.khuVuc }} · {{ vt.dayKe }} · {{ vt.nganKe }}</mat-option>
              }
            </mat-select>
          </mat-form-field>
        </div>
        <div style="display:flex; gap:10px; margin-top:10px;">
          <button mat-flat-button class="nut-chinh" [disabled]="!viTriChon" (click)="ganViTri()">Lưu vị trí kệ</button>
          <button mat-stroked-button (click)="themTiep()">Bỏ qua (thiết lập sau) & thêm sách khác</button>
        </div>
      }
    </div>
  `
})
export class GiaoDienThemSachComponent implements OnInit {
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
