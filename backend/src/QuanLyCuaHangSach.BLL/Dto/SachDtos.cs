namespace QuanLyCuaHangSach.BLL.Dto;

public record KiemTraSachTonTaiRequest(
    string? MaVach,
    string TenSach,
    string TacGia,
    int NhaXuatBanID,
    int NamXuatBan);

public record KiemTraSachTonTaiResponse(bool TonTai, string? MaSachTrung, string? ThongBao);

public record ThemSachRequest(
    string? MaVach,
    string TenSach,
    string TacGia,
    int TheLoaiID,
    int NhaXuatBanID,
    int NamXuatBan,
    decimal GiaBan,
    int? ViTriLuuTruID);

public record CapNhatSachRequest(
    string TenSach,
    string TacGia,
    int TheLoaiID,
    int NhaXuatBanID,
    int NamXuatBan,
    decimal GiaBan);

public record CapNhatViTriRequest(int ViTriLuuTruID);

public record TraCuuSachFilter(
    string? TuKhoa,
    int? TheLoaiId,
    int? NxbId,
    string? KhuVuc,
    string? TrangThai,
    int Trang = 1,
    int KichThuocTrang = 20);

public record SachTomTatDto(
    int Id,
    string MaSach,
    string MaVach,
    string TenSach,
    string TacGia,
    int NamXuatBan,
    decimal GiaBan,
    string TrangThaiKinhDoanh,
    int TheLoaiID,
    string TenTheLoai,
    int NhaXuatBanID,
    string TenNXB,
    int? ViTriLuuTruID,
    string? MaViTri,
    string? MoTaViTri,
    int SoLuongTon,
    int SoLuongGiu,
    int SoLuongKhaDung);

public record KetQuaPhanTrangDto<T>(
    IReadOnlyList<T> DanhSach,
    int TongSo,
    int Trang,
    int KichThuocTrang);

public record LichSuBienDongDto(
    string MaBienDong,
    string LoaiBienDong,
    int SoLuongThayDoi,
    int TonTruoc,
    int TonSau,
    DateTime ThoiGian,
    string MaChungTu);

public record SachChiTietDto(
    SachTomTatDto ThongTin,
    IReadOnlyList<LichSuBienDongDto> LichSuBienDongGanDay);
