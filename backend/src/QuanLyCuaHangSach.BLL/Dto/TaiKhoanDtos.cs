namespace QuanLyCuaHangSach.BLL.Dto;

public record DangNhapRequest(string TenDangNhap, string MatKhau);

public record ThongTinPhienDto(
    int Id,
    string MaTaiKhoan,
    string TenDangNhap,
    string HoTen,
    string VaiTro,
    string TrangThai);

public record DangNhapResponse(string Token, ThongTinPhienDto NguoiDung);

public record TaiKhoanDto(
    int Id,
    string MaTaiKhoan,
    string TenDangNhap,
    string HoTen,
    string VaiTro,
    string TrangThai,
    int SoLanSaiMatKhau);

public record TaoTaiKhoanRequest(
    string TenDangNhap,
    string MatKhau,
    string HoTen,
    string VaiTro);

public record CapNhatTaiKhoanRequest(
    string HoTen,
    string VaiTro,
    string? MatKhauMoi);
