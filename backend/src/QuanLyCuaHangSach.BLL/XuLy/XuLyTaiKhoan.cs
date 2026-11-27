using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using QuanLyCuaHangSach.BLL.DichVu;
using QuanLyCuaHangSach.BLL.Dto;
using QuanLyCuaHangSach.DAL;
using QuanLyCuaHangSach.DAL.Entities;
using QuanLyCuaHangSach.DAL.HangSo;

namespace QuanLyCuaHangSach.BLL.XuLy;

public class XuLyTaiKhoan
{
    private static readonly HashSet<string> VaiTroHopLe =
    [
        VaiTro.NhanVienKho,
        VaiTro.ThuNgan,
        VaiTro.BanQuanLy
    ];

    private readonly AppDbContext _db;
    private readonly SinhMaChungTu _sinhMa;
    private readonly IPasswordHasher<TaiKhoan> _passwordHasher;

    public XuLyTaiKhoan(AppDbContext db, SinhMaChungTu sinhMa, IPasswordHasher<TaiKhoan> passwordHasher)
    {
        _db = db;
        _sinhMa = sinhMa;
        _passwordHasher = passwordHasher;
    }

    public async Task<IReadOnlyList<TaiKhoanDto>> LayDanhSachAsync(CancellationToken ct = default)
    {
        return await _db.TaiKhoans
            .OrderBy(x => x.MaTaiKhoan)
            .Select(x => new TaiKhoanDto(
                x.ID,
                x.MaTaiKhoan,
                x.TenDangNhap,
                x.HoTen,
                x.VaiTro,
                x.TrangThai,
                x.SoLanSaiMatKhau))
            .ToListAsync(ct);
    }

    public async Task<bool> KiemTraTrungTenDangNhapAsync(string tenDangNhap, CancellationToken ct = default)
    {
        var tenChuan = tenDangNhap.Trim().ToLower();
        return await _db.TaiKhoans.AnyAsync(x => x.TenDangNhap.ToLower() == tenChuan, ct);
    }

    public async Task<TaiKhoanDto> TaoTaiKhoanAsync(TaoTaiKhoanRequest req, CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(req.TenDangNhap) || req.TenDangNhap.Trim().Length < 3)
            throw new LoiNghiepVu(MaLoiChuan.DU_LIEU, "Dữ liệu không hợp lệ: tên đăng nhập tối thiểu 3 ký tự.");

        if (string.IsNullOrWhiteSpace(req.MatKhau) || req.MatKhau.Length < 6)
            throw new LoiNghiepVu(MaLoiChuan.DU_LIEU, "Dữ liệu không hợp lệ: mật khẩu tối thiểu 6 ký tự.");

        if (string.IsNullOrWhiteSpace(req.HoTen))
            throw new LoiNghiepVu(MaLoiChuan.DU_LIEU, "Dữ liệu không hợp lệ: họ tên không được để trống.");

        if (!VaiTroHopLe.Contains(req.VaiTro))
            throw new LoiNghiepVu(MaLoiChuan.DU_LIEU, "Dữ liệu không hợp lệ: vai trò không tồn tại.");

        if (await KiemTraTrungTenDangNhapAsync(req.TenDangNhap, ct))
            throw new LoiNghiepVu(MaLoiChuan.TK_TRUNG, "Tên đăng nhập đã tồn tại.", 409);

        var tk = new TaiKhoan
        {
            MaTaiKhoan = await _sinhMa.SinhMaTaiKhoanAsync(ct),
            TenDangNhap = req.TenDangNhap.Trim(),
            HoTen = req.HoTen.Trim(),
            VaiTro = req.VaiTro,
            TrangThai = TrangThai.TaiKhoan.HoatDong,
            SoLanSaiMatKhau = 0
        };
        tk.MatKhauMaHoa = _passwordHasher.HashPassword(tk, req.MatKhau);

        _db.TaiKhoans.Add(tk);
        await _db.SaveChangesAsync(ct);

        return MapDto(tk);
    }

    public async Task<TaiKhoanDto> CapNhatVaiTroAsync(int id, CapNhatTaiKhoanRequest req, int nguoiThucHienId, CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(req.HoTen))
            throw new LoiNghiepVu(MaLoiChuan.DU_LIEU, "Dữ liệu không hợp lệ: họ tên không được để trống.");

        if (!VaiTroHopLe.Contains(req.VaiTro))
            throw new LoiNghiepVu(MaLoiChuan.DU_LIEU, "Dữ liệu không hợp lệ: vai trò không tồn tại.");

        var tk = await _db.TaiKhoans.FirstOrDefaultAsync(x => x.ID == id, ct)
            ?? throw new LoiNghiepVu(MaLoiChuan.KHONG_TIM_THAY, "Không tìm thấy tài khoản.", 404);

        if (tk.ID == nguoiThucHienId && tk.VaiTro != req.VaiTro)
            throw new LoiNghiepVu(MaLoiChuan.DU_LIEU, "Ban Quản lý không được tự thay đổi vai trò của chính mình.");

        if (tk.VaiTro == VaiTro.BanQuanLy && req.VaiTro != VaiTro.BanQuanLy && tk.TrangThai == TrangThai.TaiKhoan.HoatDong)
        {
            var soBqlHoatDong = await _db.TaiKhoans.CountAsync(
                x => x.VaiTro == VaiTro.BanQuanLy && x.TrangThai == TrangThai.TaiKhoan.HoatDong && x.ID != tk.ID, ct);
            if (soBqlHoatDong < 1)
                throw new LoiNghiepVu(MaLoiChuan.DU_LIEU, "Hệ thống phải luôn còn ít nhất 1 tài khoản Ban Quản lý đang hoạt động.");
        }

        tk.HoTen = req.HoTen.Trim();
        tk.VaiTro = req.VaiTro;

        if (!string.IsNullOrWhiteSpace(req.MatKhauMoi))
        {
            if (req.MatKhauMoi.Length < 6)
                throw new LoiNghiepVu(MaLoiChuan.DU_LIEU, "Dữ liệu không hợp lệ: mật khẩu mới tối thiểu 6 ký tự.");
            tk.MatKhauMaHoa = _passwordHasher.HashPassword(tk, req.MatKhauMoi);
        }

        await _db.SaveChangesAsync(ct);
        return MapDto(tk);
    }

    public async Task<TaiKhoanDto> KhoaMoKhoaAsync(int id, bool khoa, int nguoiThucHienId, CancellationToken ct = default)
    {
        var tk = await _db.TaiKhoans.FirstOrDefaultAsync(x => x.ID == id, ct)
            ?? throw new LoiNghiepVu(MaLoiChuan.KHONG_TIM_THAY, "Không tìm thấy tài khoản.", 404);

        if (khoa)
        {
            if (tk.ID == nguoiThucHienId)
                throw new LoiNghiepVu(MaLoiChuan.DU_LIEU, "Ban Quản lý không được tự khóa tài khoản của chính mình.");

            if (tk.TrangThai == TrangThai.TaiKhoan.BiKhoa)
                throw new LoiNghiepVu(MaLoiChuan.TRANG_THAI, "Chứng từ không còn ở trạng thái HoatDong, không thể thực hiện thao tác.", 409);

            if (tk.VaiTro == VaiTro.BanQuanLy)
            {
                var soBqlHoatDong = await _db.TaiKhoans.CountAsync(
                    x => x.VaiTro == VaiTro.BanQuanLy && x.TrangThai == TrangThai.TaiKhoan.HoatDong && x.ID != tk.ID, ct);
                if (soBqlHoatDong < 1)
                    throw new LoiNghiepVu(MaLoiChuan.DU_LIEU, "Hệ thống phải luôn còn ít nhất 1 tài khoản Ban Quản lý đang hoạt động.");
            }

            tk.TrangThai = TrangThai.TaiKhoan.BiKhoa;
        }
        else
        {
            if (tk.TrangThai == TrangThai.TaiKhoan.HoatDong)
                throw new LoiNghiepVu(MaLoiChuan.TRANG_THAI, "Chứng từ không còn ở trạng thái BiKhoa, không thể thực hiện thao tác.", 409);

            tk.TrangThai = TrangThai.TaiKhoan.HoatDong;
            tk.SoLanSaiMatKhau = 0;
        }

        await _db.SaveChangesAsync(ct);
        return MapDto(tk);
    }

    private static TaiKhoanDto MapDto(TaiKhoan x) =>
        new(x.ID, x.MaTaiKhoan, x.TenDangNhap, x.HoTen, x.VaiTro, x.TrangThai, x.SoLanSaiMatKhau);
}
