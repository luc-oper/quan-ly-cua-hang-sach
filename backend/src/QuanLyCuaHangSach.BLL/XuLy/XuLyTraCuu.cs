using Microsoft.EntityFrameworkCore;
using QuanLyCuaHangSach.BLL.Dto;
using QuanLyCuaHangSach.DAL;
using QuanLyCuaHangSach.DAL.Entities;

namespace QuanLyCuaHangSach.BLL.XuLy;

public class XuLyTraCuu
{
    private readonly AppDbContext _db;

    public XuLyTraCuu(AppDbContext db)
    {
        _db = db;
    }

    public async Task<KetQuaPhanTrangDto<SachTomTatDto>> TimKiemAsync(TraCuuSachFilter filter, CancellationToken ct = default)
    {
        var query = _db.Sachs
            .Include(x => x.TheLoai)
            .Include(x => x.NhaXuatBan)
            .Include(x => x.ViTriLuuTru)
            .Include(x => x.TonKho)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(filter.TuKhoa))
        {
            var kw = filter.TuKhoa.Trim().ToLower();
            query = query.Where(s =>
                s.MaSach.ToLower().Contains(kw)
                || s.MaVach.ToLower().Contains(kw)
                || s.TenSach.ToLower().Contains(kw)
                || s.TacGia.ToLower().Contains(kw));
        }

        if (filter.TheLoaiId.HasValue)
            query = query.Where(s => s.TheLoaiID == filter.TheLoaiId.Value);

        if (filter.NxbId.HasValue)
            query = query.Where(s => s.NhaXuatBanID == filter.NxbId.Value);

        if (!string.IsNullOrWhiteSpace(filter.KhuVuc))
            query = query.Where(s => s.ViTriLuuTru != null && s.ViTriLuuTru.KhuVuc == filter.KhuVuc.Trim());

        if (!string.IsNullOrWhiteSpace(filter.TrangThai))
            query = query.Where(s => s.TrangThaiKinhDoanh == filter.TrangThai.Trim());

        int trang = Math.Max(1, filter.Trang);
        int kichThuoc = Math.Clamp(filter.KichThuocTrang, 1, 100);

        int tongSo = await query.CountAsync(ct);
        var items = await query
            .OrderBy(s => s.MaSach)
            .Skip((trang - 1) * kichThuoc)
            .Take(kichThuoc)
            .ToListAsync(ct);

        return new KetQuaPhanTrangDto<SachTomTatDto>(
            items.Select(MapTomTat).ToList(),
            tongSo,
            trang,
            kichThuoc);
    }

    public async Task<SachChiTietDto> XemChiTietAsync(string maSach, CancellationToken ct = default)
    {
        var sach = await _db.Sachs
            .Include(x => x.TheLoai)
            .Include(x => x.NhaXuatBan)
            .Include(x => x.ViTriLuuTru)
            .Include(x => x.TonKho)
            .FirstOrDefaultAsync(x => x.MaSach == maSach.Trim(), ct);

        if (sach is null)
            throw new LoiNghiepVu(MaLoiChuan.KHONG_TIM_THAY, $"Không tìm thấy sách {maSach}.", 404);

        var lichSu = await _db.LichSuBienDongKhos
            .Where(l => l.SachID == sach.ID)
            .OrderByDescending(l => l.ThoiGian)
            .ThenByDescending(l => l.ID)
            .Take(20)
            .Select(l => new LichSuBienDongDto(
                l.MaBienDong,
                l.LoaiBienDong,
                l.SoLuongThayDoi,
                l.TonTruoc,
                l.TonSau,
                l.ThoiGian,
                l.MaChungTu))
            .ToListAsync(ct);

        return new SachChiTietDto(MapTomTat(sach), lichSu);
    }

    public async Task<int> TinhKhaDungAsync(string maSach, CancellationToken ct = default)
    {
        var sach = await _db.Sachs
            .Include(x => x.TonKho)
            .FirstOrDefaultAsync(x => x.MaSach == maSach.Trim(), ct);

        if (sach?.TonKho is null)
            throw new LoiNghiepVu(MaLoiChuan.KHONG_TIM_THAY, $"Không tìm thấy tồn kho cho sách {maSach}.", 404);

        return sach.TonKho.SoLuongKhaDung();
    }

    public static SachTomTatDto MapTomTat(Sach s)
    {
        int ton = s.TonKho?.SoLuongTon ?? 0;
        int giu = s.TonKho?.SoLuongGiu ?? 0;
        string? moTaViTri = s.ViTriLuuTru is null
            ? null
            : $"{s.ViTriLuuTru.KhuVuc} · {s.ViTriLuuTru.DayKe} · {s.ViTriLuuTru.NganKe}";

        return new SachTomTatDto(
            s.ID,
            s.MaSach,
            s.MaVach,
            s.TenSach,
            s.TacGia,
            s.NamXuatBan,
            s.GiaBan,
            s.TrangThaiKinhDoanh,
            s.TheLoaiID,
            s.TheLoai?.TenTheLoai ?? string.Empty,
            s.NhaXuatBanID,
            s.NhaXuatBan?.TenNXB ?? string.Empty,
            s.ViTriLuuTruID,
            s.ViTriLuuTru?.MaViTri,
            moTaViTri,
            ton,
            giu,
            ton - giu);
    }
}
