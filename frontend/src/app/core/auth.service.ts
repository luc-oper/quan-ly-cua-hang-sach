import { Injectable, computed, signal } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Router } from '@angular/router';
import { tap } from 'rxjs/operators';
import { Observable } from 'rxjs';
import { DangNhapResponse, ThongTinPhien } from './models';

const KEY_TOKEN = 'mocthu_session_token';
const KEY_USER = 'mocthu_session_user';

@Injectable({ providedIn: 'root' })
export class AuthService {
  private _token: string | null = this.docTokenTuSession();
  private readonly _nguoiDung = signal<ThongTinPhien | null>(this.docNguoiDungTuSession());

  readonly nguoiDung = this._nguoiDung.asReadonly();
  readonly daDangNhap = computed(() => this._nguoiDung() !== null && !!this._token);
  readonly vaiTro = computed(() => this._nguoiDung()?.vaiTro ?? '');

  constructor(private http: HttpClient, private router: Router) {}

  dangNhap(tenDangNhap: string, matKhau: string): Observable<DangNhapResponse> {
    return this.http.post<DangNhapResponse>('/api/dang-nhap', { tenDangNhap, matKhau }).pipe(
      tap((res) => {
        this._token = res.token;
        this._nguoiDung.set(res.nguoiDung);
        try {
          sessionStorage.setItem(KEY_TOKEN, res.token);
          sessionStorage.setItem(KEY_USER, JSON.stringify(res.nguoiDung));
        } catch {
          // Chỉ giữ trong bộ nhớ nếu trình duyệt chặn sessionStorage
        }
      })
    );
  }

  dangXuat(): void {
    this._token = null;
    this._nguoiDung.set(null);
    try {
      sessionStorage.removeItem(KEY_TOKEN);
      sessionStorage.removeItem(KEY_USER);
    } catch {
      // Bỏ qua
    }
    this.router.navigate(['/dang-nhap']);
  }

  layToken(): string | null {
    return this._token;
  }

  private docTokenTuSession(): string | null {
    try {
      return sessionStorage.getItem(KEY_TOKEN);
    } catch {
      return null;
    }
  }

  private docNguoiDungTuSession(): ThongTinPhien | null {
    try {
      const raw = sessionStorage.getItem(KEY_USER);
      return raw ? (JSON.parse(raw) as ThongTinPhien) : null;
    } catch {
      return null;
    }
  }
}
