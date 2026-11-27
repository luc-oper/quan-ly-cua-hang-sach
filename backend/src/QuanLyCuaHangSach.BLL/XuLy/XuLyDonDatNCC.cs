using Microsoft.EntityFrameworkCore;
using QuanLyCuaHangSach.BLL.DichVu;
using QuanLyCuaHangSach.BLL.Dto;
using QuanLyCuaHangSach.DAL;
using QuanLyCuaHangSach.DAL.Entities;
using QuanLyCuaHangSach.DAL.HangSo;

namespace QuanLyCuaHangSach.BLL.XuLy;

public class XuLyDonDatNCC
{
    private readonly AppDbContext _db;
    private readonly SinhMaChungTu _sinhMa;

    public XuLyDonDatNCC(AppDbContext db, SinhMaChungTu sinhMa)
    {
        _db = db;
        _sinhMa = sinhMa;
    }

    public async Task KiemTraDuLieuAsync(int nhaCungCapId, IReadOnlyList<DongDonDatNCCInput> chiTiets, CancellationToken ct = default)
    {
        if (!await _db.NhaCungCaps.AnyAsync(x => x.ID == nhaCungCapId, ct))
            throw new LoiNghiepVu(MaLoiChuan.DU_LIEU, "Dữ liệu không hợp lệ: nhà cung cấp không tồn tại.");

        if (chiTiets is null || chiTiets.Count == 0)
            throw new LoiNghiepVu(MaLoiChuan.DU_LIEU, "Dữ liệu không hợp lệ: đơn đặt phải có ít nhất 1 đầu sách.");

        var sachIds = chiTiets.Select(c => c.SachID).ToList();
        if (sachIds.Distinct().Count() != sachIds.Count)
            throw new LoiNghiepVu(MaLoiChuan.DU_LIEU, "Dữ liệu không hợp lệ: danh sách sách bị trùng lặp.");

        if (chiTiets.Any(c => c.SoLuongDat <= 0))
            throw new LoiNghiepVu(MaLoiChuan.DU_LIEU, "Dữ liệu không hợp lệ: số lượng đặt phải lớn hơn 0.");

        var sachs = await _db.Sachs.Where(s => sachIds.Contains(s.ID)).ToListAsync(ct);
        if (sachs.Count != sachIds.Count)
            throw new LoiNghiepVu(MaLoiChuan.DU_LIEU, "Dữ liệu không hợp lệ: tồn tại đầu sách không có trong danh mục.");

        var sachNgung = sachs.FirstOrDefault(s => s.TrangThaiKinhDoanh != TrangThai.Sach.DangKinhDoanh);
        if (sachNgung is not null)
            throw new LoiNghiepVu(MaLoiChuan.SACH_DA_NGUNG, $"Sách {sachNgung.MaSach} đã ngừng kinh doanh, không thể đặt nhập.", 409);
    }

    public async Task<DonDatNCCDto> LuuDonAsync(LapDonDatNCCRequest req, int nguoiLapId, CancellationToken ct = default)
    {
        await KiemTraDuLieuAsync(req.NhaCungCapID, req.ChiTiets, ct);

        var ngayLap = DateOnly.FromDateTime(DateTime.Now);
        var don = new DonDatNCC
        {
            MaDon = await _sinhMa.SinhMaDonDatNCCAsync(ngayLap, ct),
            NgayLap = ngayLap,
            TrangThai = req.GuiDuyetNgay ? TrangThai.DonDatNCC.ChoDuyet : TrangThai.DonDatNCC.MoiTao,
            NhaCungCapID = req.NhaCungCapID,
            NguoiLapID = nguoiLapId,
            ChiTiets = req.ChiTiets.Select(c => new ChiTietDonDat
            {
                SachID = c.SachID,
                SoLuongDat = c.SoLuongDat,
                SoLuongDaNhan = 0
            }).ToList()
        };

        _db.DonDatNCCs.Add(don);
        await _db.SaveChangesAsync(ct);

        return await XemChiTietAsync(don.ID, ct);
    }

    public async Task<DonDatNCCDto> SuaDonAsync(int id, SuaDonDatNCCRequest req, CancellationToken ct = default)
    {
        var don = await _db.DonDatNCCs
            .Include(x => x.ChiTiets)
            .FirstOrDefaultAsync(x => x.ID == id, ct)
            ?? throw new LoiNghiepVu(MaLoiChuan.KHONG_TIM_THAY, "Không tìm thấy đơn đặt NCC.", 404);

        if (don.TrangThai != TrangThai.DonDatNCC.MoiTao)
            throw new LoiNghiepVu(MaLoiChuan.TRANG_THAI, "Chứng từ không còn ở trạng thái MoiTao, không thể thực hiện thao tác.", 409);

        await KiemTraDuLieuAsync(req.NhaCungCapID, req.ChiTiets, ct);

        don.NhaCungCapID = req.NhaCungCapID;
        _db.ChiTietDonDats.RemoveRange(don.ChiTiets);
        don.ChiTiets = req.ChiTiets.Select(c => new ChiTietDonDat
        {
            DonDatNCCID = don.ID,
            SachID = c.SachID,
            SoLuongDat = c.SoLuongDat,
            SoLuongDaNhan = 0
        }).ToList();

        await _db.SaveChangesAsync(ct);
        return await XemChiTietAsync(don.ID, ct);
    }

    public async Task<DonDatNCCDto> GuiDuyetAsync(int id, CancellationToken ct = default)
    {
        var don = await _db.DonDatNCCs
            .Include(x => x.ChiTiets)
            .FirstOrDefaultAsync(x => x.ID == id, ct)
            ?? throw new LoiNghiepVu(MaLoiChuan.KHONG_TIM_THAY, "Không tìm thấy đơn đặt NCC.", 404);

        if (don.TrangThai != TrangThai.DonDatNCC.MoiTao)
            throw new LoiNghiepVu(MaLoiChuan.TRANG_THAI, "Chứng từ không còn ở trạng thái MoiTao, không thể thực hiện thao tác.", 409);

        if (don.ChiTiets.Count == 0)
            throw new LoiNghiepVu(MaLoiChuan.PHIEU_THIEU, "Phiếu thiếu thông tin, không thể gửi duyệt: chưa có dòng sách.");

        don.TrangThai = TrangThai.DonDatNCC.ChoDuyet;
        await _db.SaveChangesAsync(ct);
        return await XemChiTietAsync(don.ID, ct);
    }

    public async Task<DonDatNCCDto> GuiNCCAsync(int id, CancellationToken ct = default)
    {
        var don = await _db.DonDatNCCs.FirstOrDefaultAsync(x => x.ID == id, ct)
            ?? throw new LoiNghiepVu(MaLoiChuan.KHONG_TIM_THAY, "Không tìm thấy đơn đặt NCC.", 404);

        if (don.TrangThai != TrangThai.DonDatNCC.DaDuyet)
            throw new LoiNghiepVu(MaLoiChuan.TRANG_THAI, "Chứng từ không còn ở trạng thái DaDuyet, không thể thực hiện thao tác.", 409);

        don.TrangThai = TrangThai.DonDatNCC.DaGuiNCC;
        await _db.SaveChangesAsync(ct);
        return await XemChiTietAsync(don.ID, ct);
    }

    public async Task<IReadOnlyList<DonDatNCCDto>> TraCuuTrangThaiAsync(string? trangThai = null, CancellationToken ct = default)
    {
        var query = TaoQueryChiTiet(_db);
        if (!string.IsNullOrWhiteSpace(trangThai))
            query = query.Where(x => x.TrangThai == trangThai.Trim());

        var list = await query.OrderByDescending(x => x.NgayLap).ThenByDescending(x => x.ID).ToListAsync(ct);
        return list.Select(MapDto).ToList();
    }

    public async Task<DonDatNCCDto> XemChiTietAsync(int id, CancellationToken ct = default)
    {
        var don = await TaoQueryChiTiet(_db).FirstOrDefaultAsync(x => x.ID == id, ct)
            ?? throw new LoiNghiepVu(MaLoiChuan.KHONG_TIM_THAY, "Không tìm thấy đơn đặt NCC.", 404);
        return MapDto(don);
    }

    internal static IQueryable<DonDatNCC> TaoQueryChiTiet(AppDbContext db) =>
        db.DonDatNCCs
            .Include(x => x.NhaCungCap)
            .Include(x => x.NguoiLap)
            .Include(x => x.NguoiDuyet)
            .Include(x => x.ChiTiets)
                .ThenInclude(c => c.Sach)
                    .ThenInclude(s => s.TonKho);

    internal static DonDatNCCDto MapDto(DonDatNCC x) =>
        new(
            x.ID,
            x.MaDon,
            x.NgayLap,
            x.TrangThai,
            x.NgayDuyet,
            x.LyDoTuChoi,
            x.NhaCungCapID,
            x.NhaCungCap?.TenNCC ?? string.Empty,
            x.NguoiLapID,
            x.NguoiLap?.HoTen ?? string.Empty,
            x.NguoiDuyetID,
            x.NguoiDuyet?.HoTen,
            x.ChiTiets.Select(c => new ChiTietDonDatNCCDto(
                c.ID,
                c.SachID,
                c.Sach?.MaSach ?? string.Empty,
                c.Sach?.TenSach ?? string.Empty,
                c.SoLuongDat,
                c.SoLuongDaNhan,
                Math.Max(0, c.SoLuongDat - c.SoLuongDaNhan),
                c.Sach?.TonKho?.SoLuongTon ?? 0)).ToList());
}
