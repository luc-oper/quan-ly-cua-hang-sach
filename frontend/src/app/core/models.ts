export const VaiTro = {
  NhanVienKho: 'NhanVienKho',
  ThuNgan: 'ThuNgan',
  BanQuanLy: 'BanQuanLy'
} as const;

export const NhanVaiTro: Record<string, string> = {
  NhanVienKho: 'Nhân viên kho',
  ThuNgan: 'Thu ngân',
  BanQuanLy: 'Ban Quản lý'
};

export interface ThongTinPhien {
  id: number;
  maTaiKhoan: string;
  tenDangNhap: string;
  hoTen: string;
  vaiTro: string;
  trangThai: string;
}

export interface DangNhapResponse {
  token: string;
  nguoiDung: ThongTinPhien;
}

export interface TaiKhoanDto {
  id: number;
  maTaiKhoan: string;
  tenDangNhap: string;
  hoTen: string;
  vaiTro: string;
  trangThai: string;
  soLanSaiMatKhau: number;
}

export interface TheLoaiItem { id: number; maTheLoai: string; tenTheLoai: string; }
export interface NxbItem { id: number; maNXB: string; tenNXB: string; }
export interface NhaCungCapItem { id: number; maNCC: string; tenNCC: string; diaChi: string; soDienThoai: string; }
export interface ViTriItem { id: number; maViTri: string; khuVuc: string; dayKe: string; nganKe: string; }

export interface TongQuanDto {
  tongDauSach: number;
  sachChuaCoViTri: number;
  donDatNCCChoDuyet: number;
  donDatNCCCoTheNhan: number;
  phieuNhapChoDuyet: number;
  phieuKiemKeChoDuyet: number;
  donDatSachDaXacNhan: number;
  taiKhoanHoatDong: number;
}

export interface SachTomTatDto {
  id: number;
  maSach: string;
  maVach: string;
  tenSach: string;
  tacGia: string;
  namXuatBan: number;
  giaBan: number;
  trangThaiKinhDoanh: string;
  theLoaiID: number;
  tenTheLoai: string;
  nhaXuatBanID: number;
  tenNXB: string;
  viTriLuuTruID: number | null;
  maViTri: string | null;
  moTaViTri: string | null;
  soLuongTon: number;
  soLuongGiu: number;
  soLuongKhaDung: number;
}

export interface KetQuaPhanTrang<T> {
  danhSach: T[];
  tongSo: number;
  trang: number;
  kichThuocTrang: number;
}

export interface LichSuBienDongDto {
  maBienDong: string;
  loaiBienDong: string;
  soLuongThayDoi: number;
  tonTruoc: number;
  tonSau: number;
  thoiGian: string;
  maChungTu: string;
}

export interface SachChiTietDto {
  thongTin: SachTomTatDto;
  lichSuBienDongGanDay: LichSuBienDongDto[];
}

export interface ChiTietDonDatNCCDto {
  id: number;
  sachID: number;
  maSach: string;
  tenSach: string;
  soLuongDat: number;
  soLuongDaNhan: number;
  soLuongConLai: number;
  soLuongTonHienTai: number;
}

export interface DonDatNCCDto {
  id: number;
  maDon: string;
  ngayLap: string;
  trangThai: string;
  ngayDuyet: string | null;
  lyDoTuChoi: string | null;
  nhaCungCapID: number;
  tenNCC: string;
  nguoiLapID: number;
  tenNguoiLap: string;
  nguoiDuyetID: number | null;
  tenNguoiDuyet: string | null;
  chiTiets: ChiTietDonDatNCCDto[];
}

export interface ChiTietPhieuNhapDto {
  id: number;
  sachID: number;
  maSach: string;
  tenSach: string;
  soLuongDat: number;
  soLuongDaNhanTruocDo: number;
  soLuongThucNhan: number;
  donGiaNhap: number;
  chietKhau: number;
  thanhTien: number;
  tonHienTai: number;
}

export interface PhieuNhapDto {
  id: number;
  maPhieu: string;
  ngayLap: string;
  tongTienNhap: number;
  trangThai: string;
  ghiChuChenhLech: string | null;
  ngayDuyet: string | null;
  lyDoTuChoi: string | null;
  donDatNCCID: number;
  maDonDatNCC: string;
  tenNCC: string;
  nguoiLapID: number;
  tenNguoiLap: string;
  nguoiDuyetID: number | null;
  tenNguoiDuyet: string | null;
  chiTiets: ChiTietPhieuNhapDto[];
}

export interface ChiTietDonDatSachDto {
  id: number;
  sachID: number;
  maSach: string;
  tenSach: string;
  giaBan: number;
  soLuong: number;
  thanhTien: number;
  soLuongKhaDung: number;
}

export interface DonDatSachDto {
  id: number;
  maDon: string;
  tenKhach: string;
  soDienThoai: string;
  ngayLap: string;
  trangThai: string;
  nguoiLapID: number;
  tenNguoiLap: string;
  tongTienDuKien: number;
  chiTiets: ChiTietDonDatSachDto[];
}

export interface HoaDonDto {
  id: number;
  maHoaDon: string;
  ngayLap: string;
  tongTien: number;
  hinhThucThanhToan: string;
  tienKhachDua: number;
  tienThua: number;
  donDatSachID: number | null;
  maDonDatSach: string | null;
  nguoiLapID: number;
  tenNguoiLap: string;
  chiTiets: {
    id: number;
    sachID: number;
    maSach: string;
    tenSach: string;
    soLuong: number;
    donGia: number;
    thanhTien: number;
  }[];
}

export interface ChiTietKiemKeDto {
  id: number;
  sachID: number;
  maSach: string;
  tenSach: string;
  maViTri: string | null;
  soLuongMoc: number;
  soLuongThucDem: number;
  chenhLech: number;
  giaiTrinh: string | null;
  tonHienTai: number;
}

export interface PhieuKiemKeDto {
  id: number;
  maPhieu: string;
  ngayKiemKe: string;
  trangThai: string;
  ketQuaXuLy: string | null;
  ngayDuyet: string | null;
  lyDoTuChoi: string | null;
  nguoiLapID: number;
  tenNguoiLap: string;
  nguoiDuyetID: number | null;
  tenNguoiDuyet: string | null;
  chiTiets: ChiTietKiemKeDto[];
}

export interface RaSoatBienDongResponse {
  coBienDong: boolean;
  thongBao: string;
  chiTiets: {
    sachID: number;
    maSach: string;
    tenSach: string;
    soLuongMoc: number;
    tonHienTai: number;
    lyDo: string;
  }[];
}

export function layThongBaoLoi(err: unknown, macDinh = 'Đã xảy ra lỗi, vui lòng thử lại.'): string {
  const e = err as { error?: { thongBao?: string; title?: string }; message?: string };
  return e?.error?.thongBao || e?.error?.title || e?.message || macDinh;
}
