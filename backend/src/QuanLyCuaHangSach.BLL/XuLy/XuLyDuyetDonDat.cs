using Microsoft.EntityFrameworkCore;
using QuanLyCuaHangSach.BLL.Dto;
using QuanLyCuaHangSach.DAL;
using QuanLyCuaHangSach.DAL.Entities;
using QuanLyCuaHangSach.DAL.HangSo;

namespace QuanLyCuaHangSach.BLL.XuLy;

public class XuLyDuyetDonDat
{
    private readonly AppDbContext _db;

    public XuLyDuyetDonDat(AppDbContext db)
    {
        _db = db;
    }

    public async Task<IReadOnlyList<DonDatNCCDto>> LayDanhSachChoDuyetAsync(CancellationToken ct = default)
    {
        var list = await XuLyDonDatNCC.TaoQueryChiTiet(_db)
            .Where(x => x.TrangThai == TrangThai.DonDatNCC.ChoDuyet)
            .OrderBy(x => x.NgayLap)
            .ThenBy(x => x.ID)
            .ToListAsync(ct);

        return list.Select(XuLyDonDatNCC.MapDto).ToList();
    }

    public async Task<DonDatNCCDto> XemChiTietAsync(int id, CancellationToken ct = default)
    {
        var don = await XuLyDonDatNCC.TaoQueryChiTiet(_db).FirstOrDefaultAsync(x => x.ID == id, ct)
            ?? throw new LoiNghiepVu(MaLoiChuan.KHONG_TIM_THAY, "Không tìm thấy đơn đặt NCC.", 404);
        return XuLyDonDatNCC.MapDto(don);
    }

    public void KiemTraChoDuyet(DonDatNCC don)
    {
        if (don.TrangThai != TrangThai.DonDatNCC.ChoDuyet)
            throw new LoiNghiepVu(MaLoiChuan.TRANG_THAI, "Chứng từ không còn ở trạng thái ChoDuyet, không thể thực hiện thao tác.", 409);
    }

    public async Task<DonDatNCCDto> PheDuyetAsync(int id, int nguoiDuyetId, CancellationToken ct = default)
    {
        var don = await _db.DonDatNCCs.FirstOrDefaultAsync(x => x.ID == id, ct)
            ?? throw new LoiNghiepVu(MaLoiChuan.KHONG_TIM_THAY, "Không tìm thấy đơn đặt NCC.", 404);

        KiemTraChoDuyet(don);

        don.TrangThai = TrangThai.DonDatNCC.DaDuyet;
        don.NgayDuyet = DateOnly.FromDateTime(DateTime.Now);
        don.NguoiDuyetID = nguoiDuyetId;
        don.LyDoTuChoi = null;

        await _db.SaveChangesAsync(ct);
        return await XemChiTietAsync(id, ct);
    }

    public async Task<DonDatNCCDto> TuChoiAsync(int id, string lyDo, int nguoiDuyetId, CancellationToken ct = default)
    {
        var lyDoChuan = lyDo?.Trim() ?? string.Empty;
        if (lyDoChuan.Length < 5 || lyDoChuan.Length > 255)
            throw new LoiNghiepVu(MaLoiChuan.LY_DO, "Vui lòng nhập lý do từ chối (5–255 ký tự).");

        var don = await _db.DonDatNCCs.FirstOrDefaultAsync(x => x.ID == id, ct)
            ?? throw new LoiNghiepVu(MaLoiChuan.KHONG_TIM_THAY, "Không tìm thấy đơn đặt NCC.", 404);

        KiemTraChoDuyet(don);

        don.TrangThai = TrangThai.DonDatNCC.BiTuChoi;
        don.NgayDuyet = DateOnly.FromDateTime(DateTime.Now);
        don.NguoiDuyetID = nguoiDuyetId;
        don.LyDoTuChoi = lyDoChuan;

        await _db.SaveChangesAsync(ct);
        return await XemChiTietAsync(id, ct);
    }
}
