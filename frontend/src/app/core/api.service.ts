import { Injectable } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { Observable } from 'rxjs';
import {
  DonDatNCCDto,
  DonDatSachDto,
  HoaDonDto,
  KetQuaPhanTrang,
  NhaCungCapItem,
  NxbItem,
  PhieuKiemKeDto,
  PhieuNhapDto,
  RaSoatBienDongResponse,
  SachChiTietDto,
  SachTomTatDto,
  TaiKhoanDto,
  TheLoaiItem,
  TongQuanDto,
  ViTriItem
} from './models';

@Injectable({ providedIn: 'root' })
export class ApiService {
  constructor(private http: HttpClient) {}

  // Danh mục dùng chung
  layTheLoai(): Observable<TheLoaiItem[]> { return this.http.get<TheLoaiItem[]>('/api/danh-muc/the-loai'); }
  layNxb(): Observable<NxbItem[]> { return this.http.get<NxbItem[]>('/api/danh-muc/nxb'); }
  layNhaCungCap(): Observable<NhaCungCapItem[]> { return this.http.get<NhaCungCapItem[]>('/api/danh-muc/nha-cung-cap'); }
  layViTri(): Observable<ViTriItem[]> { return this.http.get<ViTriItem[]>('/api/danh-muc/vi-tri'); }
  layTongQuan(): Observable<TongQuanDto> { return this.http.get<TongQuanDto>('/api/danh-muc/tong-quan'); }

  // UC02 - Tài khoản
  layTaiKhoan(): Observable<TaiKhoanDto[]> { return this.http.get<TaiKhoanDto[]>('/api/tai-khoan'); }
  taoTaiKhoan(body: { tenDangNhap: string; matKhau: string; hoTen: string; vaiTro: string }): Observable<TaiKhoanDto> {
    return this.http.post<TaiKhoanDto>('/api/tai-khoan', body);
  }
  capNhatTaiKhoan(id: number, body: { hoTen: string; vaiTro: string; matKhauMoi?: string | null }): Observable<TaiKhoanDto> {
    return this.http.put<TaiKhoanDto>(`/api/tai-khoan/${id}`, body);
  }
  khoaTaiKhoan(id: number): Observable<TaiKhoanDto> { return this.http.post<TaiKhoanDto>(`/api/tai-khoan/${id}/khoa`, {}); }
  moKhoaTaiKhoan(id: number): Observable<TaiKhoanDto> { return this.http.post<TaiKhoanDto>(`/api/tai-khoan/${id}/mo-khoa`, {}); }

  // UC03–UC07 - Sách & Tra cứu
  traCuuSach(filter: {
    tuKhoa?: string;
    theLoaiId?: number | null;
    nxbId?: number | null;
    khuVuc?: string;
    trangThai?: string;
    trang?: number;
    kichThuocTrang?: number;
  }): Observable<KetQuaPhanTrang<SachTomTatDto>> {
    let params = new HttpParams();
    if (filter.tuKhoa) params = params.set('tuKhoa', filter.tuKhoa);
    if (filter.theLoaiId) params = params.set('theLoaiId', filter.theLoaiId);
    if (filter.nxbId) params = params.set('nxbId', filter.nxbId);
    if (filter.khuVuc) params = params.set('khuVuc', filter.khuVuc);
    if (filter.trangThai) params = params.set('trangThai', filter.trangThai);
    if (filter.trang) params = params.set('trang', filter.trang);
    if (filter.kichThuocTrang) params = params.set('kichThuocTrang', filter.kichThuocTrang);
    return this.http.get<KetQuaPhanTrang<SachTomTatDto>>('/api/tra-cuu', { params });
  }
  xemChiTietSach(maSach: string): Observable<SachChiTietDto> { return this.http.get<SachChiTietDto>(`/api/tra-cuu/${maSach}`); }
  kiemTraSachTonTai(body: { maVach?: string | null; tenSach: string; tacGia: string; nhaXuatBanID: number; namXuatBan: number }): Observable<{ tonTai: boolean; maSachTrung?: string; thongBao?: string }> {
    return this.http.post<{ tonTai: boolean; maSachTrung?: string; thongBao?: string }>('/api/sach/kiem-tra-ton-tai', body);
  }
  themSach(body: { maVach?: string | null; tenSach: string; tacGia: string; theLoaiID: number; nhaXuatBanID: number; namXuatBan: number; giaBan: number; viTriLuuTruID?: number | null }): Observable<SachTomTatDto> {
    return this.http.post<SachTomTatDto>('/api/sach', body);
  }
  laySachTheoMa(maSach: string): Observable<SachTomTatDto> { return this.http.get<SachTomTatDto>(`/api/sach/${maSach}`); }
  capNhatSach(maSach: string, body: { tenSach: string; tacGia: string; theLoaiID: number; nhaXuatBanID: number; namXuatBan: number; giaBan: number }): Observable<SachTomTatDto> {
    return this.http.put<SachTomTatDto>(`/api/sach/${maSach}`, body);
  }
  capNhatViTri(maSach: string, viTriLuuTruID: number): Observable<SachTomTatDto> {
    return this.http.put<SachTomTatDto>(`/api/sach/${maSach}/vi-tri`, { viTriLuuTruID });
  }
  ngungKinhDoanh(maSach: string): Observable<SachTomTatDto> {
    return this.http.post<SachTomTatDto>(`/api/sach/${maSach}/ngung-kinh-doanh`, {});
  }

  // UC08 & UC09 - Đơn đặt NCC
  layDonDatNCC(trangThai?: string): Observable<DonDatNCCDto[]> {
    const params = trangThai ? new HttpParams().set('trangThai', trangThai) : undefined;
    return this.http.get<DonDatNCCDto[]>('/api/don-dat-ncc', { params });
  }
  lapDonDatNCC(body: { nhaCungCapID: number; chiTiets: { sachID: number; soLuongDat: number }[]; guiDuyetNgay: boolean }): Observable<DonDatNCCDto> {
    return this.http.post<DonDatNCCDto>('/api/don-dat-ncc', body);
  }
  suaDonDatNCC(id: number, body: { nhaCungCapID: number; chiTiets: { sachID: number; soLuongDat: number }[] }): Observable<DonDatNCCDto> {
    return this.http.put<DonDatNCCDto>(`/api/don-dat-ncc/${id}`, body);
  }
  guiDuyetDonDatNCC(id: number): Observable<DonDatNCCDto> { return this.http.post<DonDatNCCDto>(`/api/don-dat-ncc/${id}/gui-duyet`, {}); }
  guiNCC(id: number): Observable<DonDatNCCDto> { return this.http.post<DonDatNCCDto>(`/api/don-dat-ncc/${id}/gui-ncc`, {}); }

  layDuyetDonDat(): Observable<DonDatNCCDto[]> { return this.http.get<DonDatNCCDto[]>('/api/duyet-don-dat'); }
  pheDuyetDonDat(id: number): Observable<DonDatNCCDto> { return this.http.post<DonDatNCCDto>(`/api/duyet-don-dat/${id}/phe-duyet`, {}); }
  tuChoiDonDat(id: number, lyDo: string): Observable<DonDatNCCDto> { return this.http.post<DonDatNCCDto>(`/api/duyet-don-dat/${id}/tu-choi`, { lyDo }); }

  // UC10 & UC11 - Phiếu nhập
  layDonCoTheNhan(): Observable<DonDatNCCDto[]> { return this.http.get<DonDatNCCDto[]>('/api/phieu-nhap/don-co-the-nhan'); }
  layPhieuNhap(trangThai?: string): Observable<PhieuNhapDto[]> {
    const params = trangThai ? new HttpParams().set('trangThai', trangThai) : undefined;
    return this.http.get<PhieuNhapDto[]>('/api/phieu-nhap', { params });
  }
  lapPhieuNhap(body: { donDatNCCID: number; ghiChuChenhLech?: string | null; chiTiets: { sachID: number; soLuongThucNhan: number; donGiaNhap: number; chietKhau: number }[]; guiDuyetNgay: boolean }): Observable<PhieuNhapDto> {
    return this.http.post<PhieuNhapDto>('/api/phieu-nhap', body);
  }
  guiDuyetPhieuNhap(id: number): Observable<PhieuNhapDto> { return this.http.post<PhieuNhapDto>(`/api/phieu-nhap/${id}/gui-duyet`, {}); }

  layDuyetPhieuNhap(): Observable<PhieuNhapDto[]> { return this.http.get<PhieuNhapDto[]>('/api/duyet-phieu-nhap'); }
  pheDuyetPhieuNhap(id: number): Observable<PhieuNhapDto> { return this.http.post<PhieuNhapDto>(`/api/duyet-phieu-nhap/${id}/phe-duyet`, {}); }
  tuChoiPhieuNhap(id: number, lyDo: string): Observable<PhieuNhapDto> { return this.http.post<PhieuNhapDto>(`/api/duyet-phieu-nhap/${id}/tu-choi`, { lyDo }); }

  // UC12 - Đơn đặt sách khách
  layDonDatSach(trangThai?: string): Observable<DonDatSachDto[]> {
    const params = trangThai ? new HttpParams().set('trangThai', trangThai) : undefined;
    return this.http.get<DonDatSachDto[]>('/api/don-dat-sach', { params });
  }
  lapDonDatSach(body: { tenKhach: string; soDienThoai: string; chiTiets: { sachID: number; soLuong: number }[]; xacNhanNgay: boolean }): Observable<DonDatSachDto> {
    return this.http.post<DonDatSachDto>('/api/don-dat-sach', body);
  }
  xacNhanDonDatSach(id: number): Observable<DonDatSachDto> { return this.http.post<DonDatSachDto>(`/api/don-dat-sach/${id}/xac-nhan`, {}); }
  huyDonDatSach(id: number): Observable<DonDatSachDto> { return this.http.post<DonDatSachDto>(`/api/don-dat-sach/${id}/huy`, {}); }

  // UC13 - Bán hàng
  timSachTheoMaVach(maVach: string): Observable<SachTomTatDto> {
    return this.http.get<SachTomTatDto>('/api/ban-hang/sach', { params: new HttpParams().set('maVach', maVach) });
  }
  thanhToan(body: { donDatSachID?: number | null; chiTiets?: { sachID: number; soLuong: number }[] | null; hinhThucThanhToan: string; tienKhachDua: number; daNhanTien: boolean }): Observable<HoaDonDto> {
    return this.http.post<HoaDonDto>('/api/ban-hang/thanh-toan', body);
  }
  xemHoaDon(maHoaDon: string): Observable<HoaDonDto> { return this.http.get<HoaDonDto>(`/api/ban-hang/hoa-don/${maHoaDon}`); }

  // UC14 & UC15 - Kiểm kê
  layPhieuKiemKe(trangThai?: string): Observable<PhieuKiemKeDto[]> {
    const params = trangThai ? new HttpParams().set('trangThai', trangThai) : undefined;
    return this.http.get<PhieuKiemKeDto[]>('/api/kiem-ke', { params });
  }
  taoPhieuKiemKe(khuVuc?: string | null): Observable<PhieuKiemKeDto> {
    return this.http.post<PhieuKiemKeDto>('/api/kiem-ke', { khuVuc: khuVuc || null });
  }
  capNhatKiemKe(id: number, chiTiets: { sachID: number; soLuongThucDem: number; giaiTrinh?: string | null }[]): Observable<PhieuKiemKeDto> {
    return this.http.put<PhieuKiemKeDto>(`/api/kiem-ke/${id}`, { chiTiets });
  }
  guiDuyetKiemKe(id: number): Observable<PhieuKiemKeDto> { return this.http.post<PhieuKiemKeDto>(`/api/kiem-ke/${id}/gui-duyet`, {}); }

  layDuyetKiemKe(): Observable<PhieuKiemKeDto[]> { return this.http.get<PhieuKiemKeDto[]>('/api/duyet-kiem-ke'); }
  raSoatBienDong(id: number): Observable<RaSoatBienDongResponse> { return this.http.get<RaSoatBienDongResponse>(`/api/duyet-kiem-ke/${id}/ra-soat-bien-dong`); }
  pheDuyetKiemKe(id: number): Observable<PhieuKiemKeDto> { return this.http.post<PhieuKiemKeDto>(`/api/duyet-kiem-ke/${id}/phe-duyet`, {}); }
  tuChoiKiemKe(id: number, lyDo: string): Observable<PhieuKiemKeDto> { return this.http.post<PhieuKiemKeDto>(`/api/duyet-kiem-ke/${id}/tu-choi`, { lyDo }); }
}
