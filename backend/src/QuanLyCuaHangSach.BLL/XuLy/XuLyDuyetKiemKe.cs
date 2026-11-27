using System.Data;
using Microsoft.EntityFrameworkCore;
using QuanLyCuaHangSach.BLL.DichVu;
using QuanLyCuaHangSach.BLL.Dto;
using QuanLyCuaHangSach.DAL;
using QuanLyCuaHangSach.DAL.Entities;
using QuanLyCuaHangSach.DAL.HangSo;

namespace QuanLyCuaHangSach.BLL.XuLy;

public class XuLyDuyetKiemKe
{
    private const string LyDoBienDongMacDinh = "Có biến động kho sau thời điểm mốc, cần kiểm kê lại.";

    private readonly AppDbContext _db;
    private readonly DichVuTonKho _dichVuTonKho;

    public XuLyDuyetKiemKe(AppDbContext db, DichVuTonKho dichVuTonKho)
    {
        _db = db;
        _dichVuTonKho = dichVuTonKho;
    }

    public async Task<IReadOnlyList<PhieuKiemKeDto>> LayDanhSachChoDuyetAsync(CancellationToken ct = default)
    {
        var list = await XuLyKiemKe.TaoQueryChiTiet(_db)
            .Where(x => x.TrangThai == TrangThai.PhieuKiemKe.ChoDuyet)
            .OrderBy(x => x.NgayKiemKe)
            .ThenBy(x => x.ID)
            .ToListAsync(ct);

        return list.Select(XuLyKiemKe.MapDto).ToList();
    }

    public async Task<PhieuKiemKeDto> XemChiTietAsync(int id, CancellationToken ct = default)
    {
        var phieu = await XuLyKiemKe.TaoQueryChiTiet(_db).FirstOrDefaultAsync(x => x.ID == id, ct)
            ?? throw new LoiNghiepVu(MaLoiChuan.KHONG_TIM_THAY, "Không tìm thấy phiếu kiểm kê.", 404);
        return XuLyKiemKe.MapDto(phieu);
    }

    /// <summary>
    /// Q1: Có biến động nếu với bất kỳ dòng nào: TonKho.SoLuongTon != SoLuongMoc,
    /// hoặc tồn tại LichSuBienDongKho của sách đó có ngày thuộc sau NgayKiemKe.
    /// </summary>
    public async Task<RaSoatBienDongResponse> RaSoatBienDongAsync(int id, CancellationToken ct = default)
    {
        var phieu = await _db.PhieuKiemKes
            .Include(x => x.ChiTiets)
                .ThenInclude(c => c.Sach)
                    .ThenInclude(s => s.TonKho)
            .FirstOrDefaultAsync(x => x.ID == id, ct)
            ?? throw new LoiNghiepVu(MaLoiChuan.KHONG_TIM_THAY, "Không tìm thấy phiếu kiểm kê.", 404);

        var sachIds = phieu.ChiTiets.Select(c => c.SachID).ToList();
        var mocSauNgay = phieu.NgayKiemKe.AddDays(1).ToDateTime(TimeOnly.MinValue);

        var lichSuSauMoc = await _db.LichSuBienDongKhos
            .Where(l => sachIds.Contains(l.SachID) && l.ThoiGian >= mocSauNgay)
            .OrderByDescending(l => l.ThoiGian)
            .ToListAsync(ct);

        var mapLichSu = lichSuSauMoc
            .GroupBy(l => l.SachID)
            .ToDictionary(g => g.Key, g => g.First());

        var danhSachBienDong = new List<BienDongPhatHienDto>();
        foreach (var dong in phieu.ChiTiets)
        {
            int tonHienTai = dong.Sach.TonKho?.SoLuongTon ?? 0;
            bool lechTon = tonHienTai != dong.SoLuongMoc;
            bool coLichSuSau = mapLichSu.TryGetValue(dong.SachID, out var ls);

            if (lechTon || coLichSuSau)
            {
                string lyDo = coLichSuSau
                    ? $"Tồn hiện tại {tonHienTai} (mốc {dong.SoLuongMoc}), có chứng từ {ls!.MaChungTu} sau ngày kiểm kê."
                    : $"Tồn hiện tại {tonHienTai} khác số mốc {dong.SoLuongMoc}.";

                danhSachBienDong.Add(new BienDongPhatHienDto(
                    dong.SachID,
                    dong.Sach.MaSach,
                    dong.Sach.TenSach,
                    dong.SoLuongMoc,
                    tonHienTai,
                    lyDo));
            }
        }

        if (danhSachBienDong.Count > 0)
            return new RaSoatBienDongResponse(true, LyDoBienDongMacDinh, danhSachBienDong);

        return new RaSoatBienDongResponse(
            false,
            $"Không có biến động kho sau thời điểm mốc {phieu.NgayKiemKe:dd/MM/yyyy}.",
            danhSachBienDong);
    }

    public async Task<PhieuKiemKeDto> PheDuyetAsync(int id, int nguoiDuyetId, CancellationToken ct = default)
    {
        await using var tx = await _db.Database.BeginTransactionAsync(IsolationLevel.Serializable, ct);
        try
        {
            var phieu = await _db.PhieuKiemKes
                .Include(x => x.ChiTiets)
                .FirstOrDefaultAsync(x => x.ID == id, ct)
                ?? throw new LoiNghiepVu(MaLoiChuan.KHONG_TIM_THAY, "Không tìm thấy phiếu kiểm kê.", 404);

            if (phieu.TrangThai != TrangThai.PhieuKiemKe.ChoDuyet)
                throw new LoiNghiepVu(MaLoiChuan.TRANG_THAI, "Chứng từ không còn ở trạng thái ChoDuyet, không thể thực hiện thao tác.", 409);

            var raSoat = await RaSoatBienDongAsync(id, ct);
            var thoiGian = DateTime.Now;

            // Q15: Phát hiện biến động sau mốc → chuyển BiTuChoi, không điều chỉnh tồn
            if (raSoat.CoBienDong)
            {
                phieu.TrangThai = TrangThai.PhieuKiemKe.BiTuChoi;
                phieu.NgayDuyet = DateOnly.FromDateTime(thoiGian);
                phieu.NguoiDuyetID = nguoiDuyetId;
                phieu.LyDoTuChoi = LyDoBienDongMacDinh;

                await _db.SaveChangesAsync(ct);
                await tx.CommitAsync(ct);

                throw new LoiNghiepVu(MaLoiChuan.BIEN_DONG, LyDoBienDongMacDinh, 409);
            }

            phieu.TrangThai = TrangThai.PhieuKiemKe.DaDuyet;
            phieu.NgayDuyet = DateOnly.FromDateTime(thoiGian);
            phieu.NguoiDuyetID = nguoiDuyetId;
            phieu.LyDoTuChoi = null;

            await DieuChinhTonAsync(phieu, thoiGian, ct);

            // M4: Kết thúc ở DaXuLyChenhLech trong cùng giao dịch
            phieu.TrangThai = TrangThai.PhieuKiemKe.DaXuLyChenhLech;
            phieu.KetQuaXuLy = "Phiếu đã duyệt, tồn kho đã điều chỉnh.";

            await _db.SaveChangesAsync(ct);
            await tx.CommitAsync(ct);
        }
        catch (LoiNghiepVu)
        {
            if (_db.Database.CurrentTransaction is not null)
                await tx.RollbackAsync(ct);
            throw;
        }
        catch (Exception)
        {
            if (_db.Database.CurrentTransaction is not null)
                await tx.RollbackAsync(ct);
            throw new LoiNghiepVu(MaLoiChuan.GD_LOI, "Chưa hoàn tất giao dịch. Dữ liệu đã được hoàn tác, vui lòng thử lại.", 500);
        }

        return await XemChiTietAsync(id, ct);
    }

    public async Task DieuChinhTonAsync(PhieuKiemKe phieu, DateTime thoiGian, CancellationToken ct = default)
    {
        foreach (var dong in phieu.ChiTiets)
        {
            if (dong.ChenhLech == 0)
                continue;

            await _dichVuTonKho.DieuChinhTonAsync(dong.SachID, dong.ChenhLech, phieu.MaPhieu, thoiGian, ct);
        }
    }

    public async Task<PhieuKiemKeDto> TuChoiAsync(int id, string lyDo, int nguoiDuyetId, CancellationToken ct = default)
    {
        var lyDoChuan = lyDo?.Trim() ?? string.Empty;
        if (lyDoChuan.Length < 5 || lyDoChuan.Length > 255)
            throw new LoiNghiepVu(MaLoiChuan.LY_DO, "Vui lòng nhập lý do từ chối (5–255 ký tự).");

        var phieu = await _db.PhieuKiemKes.FirstOrDefaultAsync(x => x.ID == id, ct)
            ?? throw new LoiNghiepVu(MaLoiChuan.KHONG_TIM_THAY, "Không tìm thấy phiếu kiểm kê.", 404);

        if (phieu.TrangThai != TrangThai.PhieuKiemKe.ChoDuyet)
            throw new LoiNghiepVu(MaLoiChuan.TRANG_THAI, "Chứng từ không còn ở trạng thái ChoDuyet, không thể thực hiện thao tác.", 409);

        phieu.TrangThai = TrangThai.PhieuKiemKe.BiTuChoi;
        phieu.NgayDuyet = DateOnly.FromDateTime(DateTime.Now);
        phieu.NguoiDuyetID = nguoiDuyetId;
        phieu.LyDoTuChoi = lyDoChuan;

        await _db.SaveChangesAsync(ct);
        return await XemChiTietAsync(id, ct);
    }
}
