using QuanLyCuaHangSach.DAL.HangSo;

namespace QuanLyCuaHangSach.DAL.Entities;

public class TaiKhoan
{
    public int ID { get; set; }
    public string MaTaiKhoan { get; set; } = string.Empty;
    public string TenDangNhap { get; set; } = string.Empty;
    public string MatKhauMaHoa { get; set; } = string.Empty;
    public string HoTen { get; set; } = string.Empty;
    public string VaiTro { get; set; } = string.Empty;
    public string TrangThai { get; set; } = HangSo.TrangThai.TaiKhoan.HoatDong;
    public int SoLanSaiMatKhau { get; set; }
}
