using Microsoft.EntityFrameworkCore;
using QuanLyCuaHangSach.BLL.Dto;
using QuanLyCuaHangSach.DAL;
using QuanLyCuaHangSach.DAL.Entities;
using QuanLyCuaHangSach.DAL.HangSo;

namespace QuanLyCuaHangSach.BLL.XuLy;

public class XuLyNgungKinhDoanh
{
    private readonly AppDbContext _db;

    public XuLyNgungKinhDoanh(AppDbContext db)
    {
        _db = db;
    }

    public async Task<Sach> TruyVanSachAsync(string maSach, CancellationToken ct = default)
    {
        var sach = await _db.Sachs
            .Include(x => x.TheLoai)
            .Include(x => x.NhaXuatBan)
            .Include(x => x.ViTriLuuTru)
            .Include(x => x.TonKho)
            .FirstOrDefaultAsync(x => x.MaSach == maSach.Trim(), ct);

        if (sach is null)
            throw new LoiNghiepVu(MaLoiChuan.KHONG_TIM_THAY, $"Không tìm thấy sách {maSach}.", 404);

        return sach;
    }

    public void KiemTraTrangThai(Sach sach)
    {
        if (sach.TrangThaiKinhDoanh != TrangThai.Sach.DangKinhDoanh)
            throw new LoiNghiepVu(MaLoiChuan.SACH_DA_NGUNG, "Sách không hợp lệ hoặc đã ngừng kinh doanh.", 409);
    }

    public async Task<SachTomTatDto> DoiTrangThaiNgungAsync(string maSach, CancellationToken ct = default)
    {
        var sach = await TruyVanSachAsync(maSach, ct);
        KiemTraTrangThai(sach);

        sach.TrangThaiKinhDoanh = TrangThai.Sach.NgungKinhDoanh;
        await _db.SaveChangesAsync(ct);

        return XuLyTraCuu.MapTomTat(sach);
    }
}
