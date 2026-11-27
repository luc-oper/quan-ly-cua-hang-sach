using Microsoft.EntityFrameworkCore;
using QuanLyCuaHangSach.BLL.DichVu;
using QuanLyCuaHangSach.BLL.Dto;
using QuanLyCuaHangSach.DAL;
using QuanLyCuaHangSach.DAL.Entities;
using QuanLyCuaHangSach.DAL.HangSo;

namespace QuanLyCuaHangSach.BLL.XuLy;

public class XuLyKiemKe
{
    private readonly AppDbContext _db;
    private readonly SinhMaChungTu _sinhMa;

    public XuLyKiemKe(AppDbContext db, SinhMaChungTu sinhMa)
    {
        _db = db;
        _sinhMa = sinhMa;
    }

    public async Task<IReadOnlyList<PhieuKiemKeDto>> LayDanhSachAsync(string? trangThai = null, CancellationToken ct = default)
    {
        var query = TaoQueryChiTiet(_db);
        if (!string.IsNullOrWhiteSpace(trangThai))
            query = query.Where(x => x.TrangThai == trangThai.Trim());

        var list = await query.OrderByDescending(x => x.NgayKiemKe).ThenByDescending(x => x.ID).ToListAsync(ct);
        return list.Select(MapDto).ToList();
    }

    public async Task<PhieuKiemKeDto> XemChiTietAsync(int id, CancellationToken ct = default)
    {
        var phieu = await TaoQueryChiTiet(_db).FirstOrDefaultAsync(x => x.ID == id, ct)
            ?? throw new LoiNghiepVu(MaLoiChuan.KHONG_TIM_THAY, "Không tìm thấy phiếu kiểm kê.", 404);
        return MapDto(phieu);
    }

    public async Task<PhieuKiemKeDto> ChupSoLieuMocAsync(TaoPhieuKiemKeRequest req, int nguoiLapId, CancellationToken ct = default)
    {
        var query = _db.Sachs
            .Include(s => s.TonKho)
            .Include(s => s.ViTriLuuTru)
            .Where(s => s.TrangThaiKinhDoanh == TrangThai.Sach.DangKinhDoanh);

        if (!string.IsNullOrWhiteSpace(req.KhuVuc))
        {
            var kv = req.KhuVuc.Trim();
            query = query.Where(s => s.ViTriLuuTru != null && s.ViTriLuuTru.KhuVuc == kv);
        }

        var sachs = await query.OrderBy(s => s.MaSach).ToListAsync(ct);
        if (sachs.Count == 0)
            throw new LoiNghiepVu(MaLoiChuan.KHONG_KQ, "Không có sách đang kinh doanh trong phạm vi kiểm kê đã chọn.");

        var ngayKiemKe = DateOnly.FromDateTime(DateTime.Now);
        var phieu = new PhieuKiemKe
        {
            MaPhieu = await _sinhMa.SinhMaPhieuKiemKeAsync(ngayKiemKe, ct),
            NgayKiemKe = ngayKiemKe,
            TrangThai = TrangThai.PhieuKiemKe.MoiLap,
            NguoiLapID = nguoiLapId,
            ChiTiets = sachs.Select(s =>
            {
                int moc = s.TonKho?.SoLuongTon ?? 0;
                return new ChiTietKiemKe
                {
                    SachID = s.ID,
                    SoLuongMoc = moc,
                    SoLuongThucDem = moc,
                    ChenhLech = 0,
                    GiaiTrinh = null
                };
            }).ToList()
        };

        _db.PhieuKiemKes.Add(phieu);
        await _db.SaveChangesAsync(ct);
        return await XemChiTietAsync(phieu.ID, ct);
    }

    public int TinhChenhLech(int soLuongThucDem, int soLuongMoc) => soLuongThucDem - soLuongMoc;

    public async Task<PhieuKiemKeDto> NhapSoThucDemAsync(int id, CapNhatKiemKeRequest req, CancellationToken ct = default)
    {
        var phieu = await _db.PhieuKiemKes
            .Include(x => x.ChiTiets)
            .FirstOrDefaultAsync(x => x.ID == id, ct)
            ?? throw new LoiNghiepVu(MaLoiChuan.KHONG_TIM_THAY, "Không tìm thấy phiếu kiểm kê.", 404);

        if (phieu.TrangThai != TrangThai.PhieuKiemKe.MoiLap && phieu.TrangThai != TrangThai.PhieuKiemKe.DaDoiChieu)
            throw new LoiNghiepVu(MaLoiChuan.TRANG_THAI, "Chứng từ không còn ở trạng thái MoiLap hoặc DaDoiChieu, không thể chỉnh sửa.", 409);

        if (req.ChiTiets is null || req.ChiTiets.Count == 0)
            throw new LoiNghiepVu(MaLoiChuan.DU_LIEU, "Dữ liệu không hợp lệ: thiếu số liệu thực đếm.");

        var mapInput = req.ChiTiets.ToDictionary(c => c.SachID);
        foreach (var dong in phieu.ChiTiets)
        {
            if (!mapInput.TryGetValue(dong.SachID, out var input))
                throw new LoiNghiepVu(MaLoiChuan.PHIEU_THIEU, "Phiếu thiếu thông tin: phải nhập đủ số thực đếm cho tất cả sách trong phiếu.");

            if (input.SoLuongThucDem < 0)
                throw new LoiNghiepVu(MaLoiChuan.DU_LIEU, "Dữ liệu không hợp lệ: số lượng thực đếm không được âm.");

            dong.SoLuongThucDem = input.SoLuongThucDem;
            dong.ChenhLech = TinhChenhLech(dong.SoLuongThucDem, dong.SoLuongMoc);
            dong.GiaiTrinh = string.IsNullOrWhiteSpace(input.GiaiTrinh) ? null : input.GiaiTrinh.Trim();
        }

        phieu.TrangThai = TrangThai.PhieuKiemKe.DaDoiChieu;
        await _db.SaveChangesAsync(ct);
        return await XemChiTietAsync(phieu.ID, ct);
    }

    public async Task<PhieuKiemKeDto> GuiDuyetAsync(int id, CancellationToken ct = default)
    {
        var phieu = await _db.PhieuKiemKes
            .Include(x => x.ChiTiets)
                .ThenInclude(c => c.Sach)
            .FirstOrDefaultAsync(x => x.ID == id, ct)
            ?? throw new LoiNghiepVu(MaLoiChuan.KHONG_TIM_THAY, "Không tìm thấy phiếu kiểm kê.", 404);

        if (phieu.TrangThai != TrangThai.PhieuKiemKe.DaDoiChieu)
            throw new LoiNghiepVu(MaLoiChuan.TRANG_THAI, "Chứng từ không còn ở trạng thái DaDoiChieu, không thể gửi duyệt.", 409);

        var dongThieuGiaiTrinh = phieu.ChiTiets.FirstOrDefault(c => c.ChenhLech != 0 && string.IsNullOrWhiteSpace(c.GiaiTrinh));
        if (dongThieuGiaiTrinh is not null)
            throw new LoiNghiepVu(
                MaLoiChuan.PHIEU_THIEU,
                $"Phiếu thiếu thông tin, không thể gửi duyệt: sách {dongThieuGiaiTrinh.Sach.MaSach} có chênh lệch ({dongThieuGiaiTrinh.ChenhLech}) nhưng chưa có giải trình.");

        phieu.TrangThai = TrangThai.PhieuKiemKe.ChoDuyet;
        await _db.SaveChangesAsync(ct);
        return await XemChiTietAsync(phieu.ID, ct);
    }

    internal static IQueryable<PhieuKiemKe> TaoQueryChiTiet(AppDbContext db) =>
        db.PhieuKiemKes
            .Include(x => x.NguoiLap)
            .Include(x => x.NguoiDuyet)
            .Include(x => x.ChiTiets)
                .ThenInclude(c => c.Sach)
                    .ThenInclude(s => s.TonKho)
            .Include(x => x.ChiTiets)
                .ThenInclude(c => c.Sach)
                    .ThenInclude(s => s.ViTriLuuTru);

    internal static PhieuKiemKeDto MapDto(PhieuKiemKe x) =>
        new(
            x.ID,
            x.MaPhieu,
            x.NgayKiemKe,
            x.TrangThai,
            x.KetQuaXuLy,
            x.NgayDuyet,
            x.LyDoTuChoi,
            x.NguoiLapID,
            x.NguoiLap?.HoTen ?? string.Empty,
            x.NguoiDuyetID,
            x.NguoiDuyet?.HoTen,
            x.ChiTiets.Select(c => new ChiTietKiemKeDto(
                c.ID,
                c.SachID,
                c.Sach?.MaSach ?? string.Empty,
                c.Sach?.TenSach ?? string.Empty,
                c.Sach?.ViTriLuuTru?.MaViTri,
                c.SoLuongMoc,
                c.SoLuongThucDem,
                c.ChenhLech,
                c.GiaiTrinh,
                c.Sach?.TonKho?.SoLuongTon ?? 0)).ToList());
}
