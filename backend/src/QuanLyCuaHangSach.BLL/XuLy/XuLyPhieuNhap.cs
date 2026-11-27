using Microsoft.EntityFrameworkCore;
using QuanLyCuaHangSach.BLL.DichVu;
using QuanLyCuaHangSach.BLL.Dto;
using QuanLyCuaHangSach.DAL;
using QuanLyCuaHangSach.DAL.Entities;
using QuanLyCuaHangSach.DAL.HangSo;

namespace QuanLyCuaHangSach.BLL.XuLy;

public class XuLyPhieuNhap
{
    private readonly AppDbContext _db;
    private readonly SinhMaChungTu _sinhMa;

    public XuLyPhieuNhap(AppDbContext db, SinhMaChungTu sinhMa)
    {
        _db = db;
        _sinhMa = sinhMa;
    }

    public async Task<IReadOnlyList<DonDatNCCDto>> LayDonCoTheNhanAsync(CancellationToken ct = default)
    {
        var list = await XuLyDonDatNCC.TaoQueryChiTiet(_db)
            .Where(x => x.TrangThai == TrangThai.DonDatNCC.DaGuiNCC
                || x.TrangThai == TrangThai.DonDatNCC.DaNhanMotPhan)
            .OrderByDescending(x => x.NgayLap)
            .ToListAsync(ct);

        return list.Select(XuLyDonDatNCC.MapDto).ToList();
    }

    public async Task<IReadOnlyList<PhieuNhapDto>> LayDanhSachAsync(string? trangThai = null, CancellationToken ct = default)
    {
        var query = TaoQueryChiTiet(_db);
        if (!string.IsNullOrWhiteSpace(trangThai))
            query = query.Where(x => x.TrangThai == trangThai.Trim());

        var list = await query.OrderByDescending(x => x.NgayLap).ThenByDescending(x => x.ID).ToListAsync(ct);
        return list.Select(MapDto).ToList();
    }

    public async Task<PhieuNhapDto> XemChiTietAsync(int id, CancellationToken ct = default)
    {
        var phieu = await TaoQueryChiTiet(_db).FirstOrDefaultAsync(x => x.ID == id, ct)
            ?? throw new LoiNghiepVu(MaLoiChuan.KHONG_TIM_THAY, "Không tìm thấy phiếu nhập.", 404);
        return MapDto(phieu);
    }

    public async Task<(DonDatNCC Don, bool CoChenhLech)> DoiChieuDonDatAsync(
        int donDatNccId,
        IReadOnlyList<DongPhieuNhapInput> chiTiets,
        int? boQuaPhieuNhapId = null,
        CancellationToken ct = default)
    {
        var don = await _db.DonDatNCCs
            .Include(x => x.ChiTiets)
                .ThenInclude(c => c.Sach)
            .FirstOrDefaultAsync(x => x.ID == donDatNccId, ct)
            ?? throw new LoiNghiepVu(MaLoiChuan.KHONG_TIM_THAY, "Không tìm thấy đơn đặt NCC.", 404);

        if (don.TrangThai != TrangThai.DonDatNCC.DaGuiNCC && don.TrangThai != TrangThai.DonDatNCC.DaNhanMotPhan)
            throw new LoiNghiepVu(MaLoiChuan.TRANG_THAI, "Chỉ được lập phiếu nhập cho đơn ở trạng thái DaGuiNCC hoặc DaNhanMotPhan.", 409);

        if (chiTiets is null || chiTiets.Count == 0)
            throw new LoiNghiepVu(MaLoiChuan.DU_LIEU, "Dữ liệu không hợp lệ: phiếu nhập phải có ít nhất 1 dòng sách.");

        if (chiTiets.Select(c => c.SachID).Distinct().Count() != chiTiets.Count)
            throw new LoiNghiepVu(MaLoiChuan.DU_LIEU, "Dữ liệu không hợp lệ: sách trong phiếu nhập bị trùng lặp.");

        if (!chiTiets.Any(c => c.SoLuongThucNhan > 0))
            throw new LoiNghiepVu(MaLoiChuan.DU_LIEU, "Dữ liệu không hợp lệ: phải có ít nhất 1 sách có số lượng thực nhận > 0.");

        // Q5: Tính tổng số lượng đã nằm trong các phiếu nhập MoiLap / ChoDuyet khác của cùng đơn
        var dangChoQuery = _db.ChiTietPhieuNhaps
            .Where(c => c.PhieuNhap.DonDatNCCID == don.ID
                && (c.PhieuNhap.TrangThai == TrangThai.PhieuNhap.MoiLap
                    || c.PhieuNhap.TrangThai == TrangThai.PhieuNhap.ChoDuyet));

        if (boQuaPhieuNhapId.HasValue)
            dangChoQuery = dangChoQuery.Where(c => c.PhieuNhapID != boQuaPhieuNhapId.Value);

        var dangChoTheoSach = await dangChoQuery
            .GroupBy(c => c.SachID)
            .Select(g => new { SachID = g.Key, Tong = g.Sum(x => x.SoLuongThucNhan) })
            .ToDictionaryAsync(x => x.SachID, x => x.Tong, ct);

        var mapDon = don.ChiTiets.ToDictionary(c => c.SachID);
        bool coChenhLech = false;

        foreach (var dong in chiTiets)
        {
            if (!mapDon.TryGetValue(dong.SachID, out var dongDon))
                throw new LoiNghiepVu(MaLoiChuan.DU_LIEU, $"Sách ID {dong.SachID} không thuộc đơn đặt {don.MaDon}.");

            if (dong.SoLuongThucNhan < 0 || dong.DonGiaNhap < 0 || dong.ChietKhau < 0)
                throw new LoiNghiepVu(MaLoiChuan.DU_LIEU, "Dữ liệu không hợp lệ: số lượng, đơn giá, chiết khấu không được âm.");

            var thanhTien = dong.SoLuongThucNhan * dong.DonGiaNhap - dong.ChietKhau;
            if (thanhTien < 0)
                throw new LoiNghiepVu(MaLoiChuan.DU_LIEU, "Dữ liệu không hợp lệ: chiết khấu không được vượt quá thành tiền dòng.");

            int dangCho = dangChoTheoSach.GetValueOrDefault(dong.SachID, 0);
            int conPhaiNhan = dongDon.SoLuongDat - dongDon.SoLuongDaNhan - dangCho;
            if (dong.SoLuongThucNhan > conPhaiNhan)
                throw new LoiNghiepVu(MaLoiChuan.DU_LIEU, $"Số lượng thực nhận của {dongDon.Sach.MaSach} ({dong.SoLuongThucNhan}) vượt quá số còn phải nhận ({conPhaiNhan}).");

            if (dong.SoLuongThucNhan != conPhaiNhan)
                coChenhLech = true;
        }

        // Nếu đơn còn sách khác chưa nhập trong phiếu này cũng tính là chênh lệch đợt giao
        foreach (var dongDon in don.ChiTiets)
        {
            if (chiTiets.All(c => c.SachID != dongDon.SachID))
            {
                int dangCho = dangChoTheoSach.GetValueOrDefault(dongDon.SachID, 0);
                if (dongDon.SoLuongDat - dongDon.SoLuongDaNhan - dangCho > 0)
                    coChenhLech = true;
            }
        }

        return (don, coChenhLech);
    }

    public void GhiNhanChenhLech(bool coChenhLech, string? ghiChuChenhLech)
    {
        if (coChenhLech && string.IsNullOrWhiteSpace(ghiChuChenhLech))
            throw new LoiNghiepVu(MaLoiChuan.PHIEU_THIEU, "Phiếu thiếu thông tin, không thể gửi duyệt: có chênh lệch so với đơn đặt, bắt buộc nhập ghi chú chênh lệch.");
    }

    public async Task<PhieuNhapDto> LapPhieuAsync(LapPhieuNhapRequest req, int nguoiLapId, CancellationToken ct = default)
    {
        var (_, coChenhLech) = await DoiChieuDonDatAsync(req.DonDatNCCID, req.ChiTiets, null, ct);

        if (req.GuiDuyetNgay)
            GhiNhanChenhLech(coChenhLech, req.GhiChuChenhLech);

        var ngayLap = DateOnly.FromDateTime(DateTime.Now);
        var chiTiets = req.ChiTiets.Select(c =>
        {
            var ctEntity = new ChiTietPhieuNhap
            {
                SachID = c.SachID,
                SoLuongThucNhan = c.SoLuongThucNhan,
                DonGiaNhap = c.DonGiaNhap,
                ChietKhau = c.ChietKhau
            };
            ctEntity.ThanhTien = ctEntity.TinhThanhTien();
            return ctEntity;
        }).ToList();

        var phieu = new PhieuNhap
        {
            MaPhieu = await _sinhMa.SinhMaPhieuNhapAsync(ngayLap, ct),
            NgayLap = ngayLap,
            TongTienNhap = chiTiets.Sum(c => c.ThanhTien),
            TrangThai = req.GuiDuyetNgay ? TrangThai.PhieuNhap.ChoDuyet : TrangThai.PhieuNhap.MoiLap,
            GhiChuChenhLech = string.IsNullOrWhiteSpace(req.GhiChuChenhLech) ? null : req.GhiChuChenhLech.Trim(),
            DonDatNCCID = req.DonDatNCCID,
            NguoiLapID = nguoiLapId,
            ChiTiets = chiTiets
        };

        _db.PhieuNhaps.Add(phieu);
        await _db.SaveChangesAsync(ct);

        return await XemChiTietAsync(phieu.ID, ct);
    }

    public async Task<PhieuNhapDto> SuaPhieuAsync(int id, SuaPhieuNhapRequest req, CancellationToken ct = default)
    {
        var phieu = await _db.PhieuNhaps
            .Include(x => x.ChiTiets)
            .FirstOrDefaultAsync(x => x.ID == id, ct)
            ?? throw new LoiNghiepVu(MaLoiChuan.KHONG_TIM_THAY, "Không tìm thấy phiếu nhập.", 404);

        if (phieu.TrangThai != TrangThai.PhieuNhap.MoiLap)
            throw new LoiNghiepVu(MaLoiChuan.TRANG_THAI, "Chứng từ không còn ở trạng thái MoiLap, không thể thực hiện thao tác.", 409);

        await DoiChieuDonDatAsync(phieu.DonDatNCCID, req.ChiTiets, phieu.ID, ct);

        _db.ChiTietPhieuNhaps.RemoveRange(phieu.ChiTiets);
        var chiTiets = req.ChiTiets.Select(c =>
        {
            var ctEntity = new ChiTietPhieuNhap
            {
                PhieuNhapID = phieu.ID,
                SachID = c.SachID,
                SoLuongThucNhan = c.SoLuongThucNhan,
                DonGiaNhap = c.DonGiaNhap,
                ChietKhau = c.ChietKhau
            };
            ctEntity.ThanhTien = ctEntity.TinhThanhTien();
            return ctEntity;
        }).ToList();

        phieu.ChiTiets = chiTiets;
        phieu.TongTienNhap = chiTiets.Sum(c => c.ThanhTien);
        phieu.GhiChuChenhLech = string.IsNullOrWhiteSpace(req.GhiChuChenhLech) ? null : req.GhiChuChenhLech.Trim();

        await _db.SaveChangesAsync(ct);
        return await XemChiTietAsync(phieu.ID, ct);
    }

    public async Task<PhieuNhapDto> GuiDuyetAsync(int id, CancellationToken ct = default)
    {
        var phieu = await _db.PhieuNhaps
            .Include(x => x.ChiTiets)
            .FirstOrDefaultAsync(x => x.ID == id, ct)
            ?? throw new LoiNghiepVu(MaLoiChuan.KHONG_TIM_THAY, "Không tìm thấy phiếu nhập.", 404);

        if (phieu.TrangThai != TrangThai.PhieuNhap.MoiLap)
            throw new LoiNghiepVu(MaLoiChuan.TRANG_THAI, "Chứng từ không còn ở trạng thái MoiLap, không thể thực hiện thao tác.", 409);

        var inputs = phieu.ChiTiets
            .Select(c => new DongPhieuNhapInput(c.SachID, c.SoLuongThucNhan, c.DonGiaNhap, c.ChietKhau))
            .ToList();

        var (_, coChenhLech) = await DoiChieuDonDatAsync(phieu.DonDatNCCID, inputs, phieu.ID, ct);
        GhiNhanChenhLech(coChenhLech, phieu.GhiChuChenhLech);

        phieu.TrangThai = TrangThai.PhieuNhap.ChoDuyet;
        await _db.SaveChangesAsync(ct);

        return await XemChiTietAsync(phieu.ID, ct);
    }

    internal static IQueryable<PhieuNhap> TaoQueryChiTiet(AppDbContext db) =>
        db.PhieuNhaps
            .Include(x => x.DonDatNCC)
                .ThenInclude(d => d.NhaCungCap)
            .Include(x => x.DonDatNCC)
                .ThenInclude(d => d.ChiTiets)
            .Include(x => x.NguoiLap)
            .Include(x => x.NguoiDuyet)
            .Include(x => x.ChiTiets)
                .ThenInclude(c => c.Sach)
                    .ThenInclude(s => s.TonKho);

    internal static PhieuNhapDto MapDto(PhieuNhap x)
    {
        var mapDon = x.DonDatNCC?.ChiTiets.ToDictionary(c => c.SachID) ?? new Dictionary<int, ChiTietDonDat>();
        return new PhieuNhapDto(
            x.ID,
            x.MaPhieu,
            x.NgayLap,
            x.TongTienNhap,
            x.TrangThai,
            x.GhiChuChenhLech,
            x.NgayDuyet,
            x.LyDoTuChoi,
            x.DonDatNCCID,
            x.DonDatNCC?.MaDon ?? string.Empty,
            x.DonDatNCC?.NhaCungCap?.TenNCC ?? string.Empty,
            x.NguoiLapID,
            x.NguoiLap?.HoTen ?? string.Empty,
            x.NguoiDuyetID,
            x.NguoiDuyet?.HoTen,
            x.ChiTiets.Select(c =>
            {
                mapDon.TryGetValue(c.SachID, out var dongDon);
                return new ChiTietPhieuNhapDto(
                    c.ID,
                    c.SachID,
                    c.Sach?.MaSach ?? string.Empty,
                    c.Sach?.TenSach ?? string.Empty,
                    dongDon?.SoLuongDat ?? 0,
                    dongDon?.SoLuongDaNhan ?? 0,
                    c.SoLuongThucNhan,
                    c.DonGiaNhap,
                    c.ChietKhau,
                    c.ThanhTien,
                    c.Sach?.TonKho?.SoLuongTon ?? 0);
            }).ToList());
    }
}
