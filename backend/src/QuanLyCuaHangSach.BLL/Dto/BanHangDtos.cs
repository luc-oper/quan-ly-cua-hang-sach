namespace QuanLyCuaHangSach.BLL.Dto;

public record DongDonDatSachInput(int SachID, int SoLuong);

public record KiemTraKhaDungRequest(IReadOnlyList<DongDonDatSachInput> ChiTiets);

public record KetQuaKhaDungDongDto(
    int SachID,
    string MaSach,
    string TenSach,
    int SoLuongYeuCau,
    int SoLuongKhaDung,
    bool DuKhaDung);

public record KiemTraKhaDungResponse(
    bool TatCaDu,
    IReadOnlyList<KetQuaKhaDungDongDto> ChiTiets);

public record LapDonDatSachRequest(
    string TenKhach,
    string SoDienThoai,
    IReadOnlyList<DongDonDatSachInput> ChiTiets,
    bool XacNhanNgay = false);

public record ChiTietDonDatSachDto(
    int Id,
    int SachID,
    string MaSach,
    string TenSach,
    decimal GiaBan,
    int SoLuong,
    decimal ThanhTien,
    int SoLuongKhaDung);

public record DonDatSachDto(
    int Id,
    string MaDon,
    string TenKhach,
    string SoDienThoai,
    DateOnly NgayLap,
    string TrangThai,
    int NguoiLapID,
    string TenNguoiLap,
    decimal TongTienDuKien,
    IReadOnlyList<ChiTietDonDatSachDto> ChiTiets);

public record DongBanHangInput(int SachID, int SoLuong);

public record TinhTienRequest(
    int? DonDatSachID,
    IReadOnlyList<DongBanHangInput>? ChiTiets);

public record DongTinhTienDto(
    int SachID,
    string MaSach,
    string TenSach,
    int SoLuong,
    decimal DonGia,
    decimal ThanhTien);

public record TinhTienResponse(
    decimal TongTien,
    IReadOnlyList<DongTinhTienDto> ChiTiets);

public record ThanhToanRequest(
    int? DonDatSachID,
    IReadOnlyList<DongBanHangInput>? ChiTiets,
    string HinhThucThanhToan,
    decimal TienKhachDua,
    bool DaNhanTien);

public record ChiTietHoaDonDto(
    int Id,
    int SachID,
    string MaSach,
    string TenSach,
    int SoLuong,
    decimal DonGia,
    decimal ThanhTien);

public record HoaDonDto(
    int Id,
    string MaHoaDon,
    DateTime NgayLap,
    decimal TongTien,
    string HinhThucThanhToan,
    decimal TienKhachDua,
    decimal TienThua,
    int? DonDatSachID,
    string? MaDonDatSach,
    int NguoiLapID,
    string TenNguoiLap,
    IReadOnlyList<ChiTietHoaDonDto> ChiTiets);
