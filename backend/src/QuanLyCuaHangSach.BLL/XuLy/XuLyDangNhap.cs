using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using QuanLyCuaHangSach.BLL.Dto;
using QuanLyCuaHangSach.DAL;
using QuanLyCuaHangSach.DAL.Entities;
using QuanLyCuaHangSach.DAL.HangSo;

namespace QuanLyCuaHangSach.BLL.XuLy;

public class XuLyDangNhap
{
    private const int SoLanSaiToiDa = 5;

    private readonly AppDbContext _db;
    private readonly IPasswordHasher<TaiKhoan> _passwordHasher;

    public XuLyDangNhap(AppDbContext db, IPasswordHasher<TaiKhoan> passwordHasher)
    {
        _db = db;
        _passwordHasher = passwordHasher;
    }

    public async Task<TaiKhoan> DoiChieuTaiKhoanAsync(string tenDangNhap, string matKhau, CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(tenDangNhap) || string.IsNullOrWhiteSpace(matKhau))
            throw new LoiNghiepVu(MaLoiChuan.DN_SAI, "Sai tên đăng nhập hoặc mật khẩu.", 401);

        var tenChuan = tenDangNhap.Trim();
        var tk = await _db.TaiKhoans.FirstOrDefaultAsync(x => x.TenDangNhap == tenChuan, ct);
        if (tk is null)
            throw new LoiNghiepVu(MaLoiChuan.DN_SAI, "Sai tên đăng nhập hoặc mật khẩu.", 401);

        // Kiểm tra trạng thái trước khi đối chiếu mật khẩu
        KiemTraTrangThai(tk);

        var ketQua = _passwordHasher.VerifyHashedPassword(tk, tk.MatKhauMaHoa, matKhau);
        if (ketQua == PasswordVerificationResult.Failed)
        {
            tk.SoLanSaiMatKhau++;
            if (tk.SoLanSaiMatKhau >= SoLanSaiToiDa)
                tk.TrangThai = TrangThai.TaiKhoan.BiKhoa;

            await _db.SaveChangesAsync(ct);

            if (tk.TrangThai == TrangThai.TaiKhoan.BiKhoa)
                throw new LoiNghiepVu(MaLoiChuan.DN_KHOA, "Tài khoản đã bị khóa. Vui lòng liên hệ Ban Quản lý.", 403);

            throw new LoiNghiepVu(MaLoiChuan.DN_SAI, "Sai tên đăng nhập hoặc mật khẩu.", 401);
        }

        if (tk.SoLanSaiMatKhau > 0)
        {
            tk.SoLanSaiMatKhau = 0;
            await _db.SaveChangesAsync(ct);
        }

        return tk;
    }

    public void KiemTraTrangThai(TaiKhoan taiKhoan)
    {
        if (taiKhoan.TrangThai == TrangThai.TaiKhoan.BiKhoa)
            throw new LoiNghiepVu(MaLoiChuan.DN_KHOA, "Tài khoản đã bị khóa. Vui lòng liên hệ Ban Quản lý.", 403);
    }

    public string XacDinhQuyen(TaiKhoan taiKhoan) => taiKhoan.VaiTro;

    public ThongTinPhienDto TaoPhien(TaiKhoan taiKhoan)
    {
        var quyen = XacDinhQuyen(taiKhoan);
        return new ThongTinPhienDto(
            taiKhoan.ID,
            taiKhoan.MaTaiKhoan,
            taiKhoan.TenDangNhap,
            taiKhoan.HoTen,
            quyen,
            taiKhoan.TrangThai);
    }
}
