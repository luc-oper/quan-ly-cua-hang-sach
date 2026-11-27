namespace QuanLyCuaHangSach.BLL.Dto;

public record TaoPhieuKiemKeRequest(string? KhuVuc);

public record DongKiemKeInput(
    int SachID,
    int SoLuongThucDem,
    string? GiaiTrinh);

public record CapNhatKiemKeRequest(IReadOnlyList<DongKiemKeInput> ChiTiets);

public record ChiTietKiemKeDto(
    int Id,
    int SachID,
    string MaSach,
    string TenSach,
    string? MaViTri,
    int SoLuongMoc,
    int SoLuongThucDem,
    int ChenhLech,
    string? GiaiTrinh,
    int TonHienTai);

public record PhieuKiemKeDto(
    int Id,
    string MaPhieu,
    DateOnly NgayKiemKe,
    string TrangThai,
    string? KetQuaXuLy,
    DateOnly? NgayDuyet,
    string? LyDoTuChoi,
    int NguoiLapID,
    string TenNguoiLap,
    int? NguoiDuyetID,
    string? TenNguoiDuyet,
    IReadOnlyList<ChiTietKiemKeDto> ChiTiets);

public record BienDongPhatHienDto(
    int SachID,
    string MaSach,
    string TenSach,
    int SoLuongMoc,
    int TonHienTai,
    string LyDo);

public record RaSoatBienDongResponse(
    bool CoBienDong,
    string ThongBao,
    IReadOnlyList<BienDongPhatHienDto> ChiTiets);
