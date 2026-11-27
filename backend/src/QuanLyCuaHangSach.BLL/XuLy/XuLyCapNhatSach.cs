using Microsoft.EntityFrameworkCore;
using QuanLyCuaHangSach.BLL.Dto;
using QuanLyCuaHangSach.DAL;
using QuanLyCuaHangSach.DAL.Entities;

namespace QuanLyCuaHangSach.BLL.XuLy;

public class XuLyCapNhatSach
{
    private readonly AppDbContext _db;

    public XuLyCapNhatSach(AppDbContext db)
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

    public async Task KiemTraDuLieuAsync(CapNhatSachRequest req, CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(req.TenSach))
            throw new LoiNghiepVu(MaLoiChuan.DU_LIEU, "Dữ liệu không hợp lệ: tên sách không được để trống.");

        if (string.IsNullOrWhiteSpace(req.TacGia))
            throw new LoiNghiepVu(MaLoiChuan.DU_LIEU, "Dữ liệu không hợp lệ: tác giả không được để trống.");

        if (req.NamXuatBan < 1900 || req.NamXuatBan > DateTime.Now.Year + 1)
            throw new LoiNghiepVu(MaLoiChuan.DU_LIEU, "Dữ liệu không hợp lệ: năm xuất bản không hợp lệ.");

        if (req.GiaBan <= 0)
            throw new LoiNghiepVu(MaLoiChuan.DU_LIEU, "Dữ liệu không hợp lệ: giá bán phải lớn hơn 0.");

        if (!await _db.TheLoais.AnyAsync(x => x.ID == req.TheLoaiID, ct))
            throw new LoiNghiepVu(MaLoiChuan.DU_LIEU, "Dữ liệu không hợp lệ: thể loại không tồn tại.");

        if (!await _db.NhaXuatBans.AnyAsync(x => x.ID == req.NhaXuatBanID, ct))
            throw new LoiNghiepVu(MaLoiChuan.DU_LIEU, "Dữ liệu không hợp lệ: nhà xuất bản không tồn tại.");
    }

    public async Task<SachTomTatDto> LuuThongTinAsync(string maSach, CapNhatSachRequest req, CancellationToken ct = default)
    {
        var sach = await TruyVanSachAsync(maSach, ct);
        await KiemTraDuLieuAsync(req, ct);

        var ten = req.TenSach.Trim().ToLower();
        var tacGia = req.TacGia.Trim().ToLower();
        var trung = await _db.Sachs.FirstOrDefaultAsync(
            s => s.ID != sach.ID
                && s.TenSach.ToLower() == ten
                && s.TacGia.ToLower() == tacGia
                && s.NhaXuatBanID == req.NhaXuatBanID
                && s.NamXuatBan == req.NamXuatBan,
            ct);
        if (trung is not null)
            throw new LoiNghiepVu(MaLoiChuan.SACH_TON_TAI, $"Đầu sách đã tồn tại trong danh mục ({trung.MaSach}).", 409);

        sach.TenSach = req.TenSach.Trim();
        sach.TacGia = req.TacGia.Trim();
        sach.TheLoaiID = req.TheLoaiID;
        sach.NhaXuatBanID = req.NhaXuatBanID;
        sach.NamXuatBan = req.NamXuatBan;
        sach.GiaBan = req.GiaBan;

        await _db.SaveChangesAsync(ct);

        var updated = await TruyVanSachAsync(maSach, ct);
        return XuLyTraCuu.MapTomTat(updated);
    }
}
