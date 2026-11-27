namespace QuanLyCuaHangSach.BLL.Dto;

public record TuChoiRequest(string LyDo);

public record DongDonDatNCCInput(int SachID, int SoLuongDat);

public record LapDonDatNCCRequest(
    int NhaCungCapID,
    IReadOnlyList<DongDonDatNCCInput> ChiTiets,
    bool GuiDuyetNgay = false);

public record SuaDonDatNCCRequest(
    int NhaCungCapID,
    IReadOnlyList<DongDonDatNCCInput> ChiTiets);

public record ChiTietDonDatNCCDto(
    int Id,
    int SachID,
    string MaSach,
    string TenSach,
    int SoLuongDat,
    int SoLuongDaNhan,
    int SoLuongConLai,
    int SoLuongTonHienTai);

public record DonDatNCCDto(
    int Id,
    string MaDon,
    DateOnly NgayLap,
    string TrangThai,
    DateOnly? NgayDuyet,
    string? LyDoTuChoi,
    int NhaCungCapID,
    string TenNCC,
    int NguoiLapID,
    string TenNguoiLap,
    int? NguoiDuyetID,
    string? TenNguoiDuyet,
    IReadOnlyList<ChiTietDonDatNCCDto> ChiTiets);

public record DongPhieuNhapInput(
    int SachID,
    int SoLuongThucNhan,
    decimal DonGiaNhap,
    decimal ChietKhau);

public record LapPhieuNhapRequest(
    int DonDatNCCID,
    string? GhiChuChenhLech,
    IReadOnlyList<DongPhieuNhapInput> ChiTiets,
    bool GuiDuyetNgay = false);

public record SuaPhieuNhapRequest(
    string? GhiChuChenhLech,
    IReadOnlyList<DongPhieuNhapInput> ChiTiets);

public record ChiTietPhieuNhapDto(
    int Id,
    int SachID,
    string MaSach,
    string TenSach,
    int SoLuongDat,
    int SoLuongDaNhanTruocDo,
    int SoLuongThucNhan,
    decimal DonGiaNhap,
    decimal ChietKhau,
    decimal ThanhTien,
    int TonHienTai);

public record PhieuNhapDto(
    int Id,
    string MaPhieu,
    DateOnly NgayLap,
    decimal TongTienNhap,
    string TrangThai,
    string? GhiChuChenhLech,
    DateOnly? NgayDuyet,
    string? LyDoTuChoi,
    int DonDatNCCID,
    string MaDonDatNCC,
    string TenNCC,
    int NguoiLapID,
    string TenNguoiLap,
    int? NguoiDuyetID,
    string? TenNguoiDuyet,
    IReadOnlyList<ChiTietPhieuNhapDto> ChiTiets);
