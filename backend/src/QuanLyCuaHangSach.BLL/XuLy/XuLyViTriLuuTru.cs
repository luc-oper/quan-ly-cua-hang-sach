using Microsoft.EntityFrameworkCore;
using QuanLyCuaHangSach.BLL.Dto;
using QuanLyCuaHangSach.DAL;
using QuanLyCuaHangSach.DAL.Entities;

namespace QuanLyCuaHangSach.BLL.XuLy;

public class XuLyViTriLuuTru
{
    private readonly AppDbContext _db;

    public XuLyViTriLuuTru(AppDbContext db)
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

    public async Task<ViTriLuuTru> KiemTraViTriAsync(int viTriLuuTruId, CancellationToken ct = default)
    {
        var viTri = await _db.ViTriLuuTrus.FirstOrDefaultAsync(v => v.ID == viTriLuuTruId, ct);
        if (viTri is null)
            throw new LoiNghiepVu(MaLoiChuan.VI_TRI, "Vị trí lưu trữ không hợp lệ. Vị trí cũ được giữ nguyên.");
        return viTri;
    }

    public async Task<SachTomTatDto> CapNhatViTriChinhAsync(string maSach, int viTriLuuTruId, CancellationToken ct = default)
    {
        var sach = await TruyVanSachAsync(maSach, ct);
        var viTri = await KiemTraViTriAsync(viTriLuuTruId, ct);

        sach.ViTriLuuTruID = viTri.ID;
        sach.ViTriLuuTru = viTri;
        await _db.SaveChangesAsync(ct);

        return XuLyTraCuu.MapTomTat(sach);
    }
}
