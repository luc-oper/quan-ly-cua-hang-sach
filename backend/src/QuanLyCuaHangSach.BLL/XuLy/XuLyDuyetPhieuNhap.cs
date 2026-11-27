using System.Data;
using Microsoft.EntityFrameworkCore;
using QuanLyCuaHangSach.BLL.DichVu;
using QuanLyCuaHangSach.BLL.Dto;
using QuanLyCuaHangSach.DAL;
using QuanLyCuaHangSach.DAL.Entities;
using QuanLyCuaHangSach.DAL.HangSo;

namespace QuanLyCuaHangSach.BLL.XuLy;

public class XuLyDuyetPhieuNhap
{
    private readonly AppDbContext _db;
    private readonly DichVuTonKho _dichVuTonKho;

    public XuLyDuyetPhieuNhap(AppDbContext db, DichVuTonKho dichVuTonKho)
    {
        _db = db;
        _dichVuTonKho = dichVuTonKho;
    }

    public async Task<IReadOnlyList<PhieuNhapDto>> LayDanhSachChoDuyetAsync(CancellationToken ct = default)
    {
        var list = await XuLyPhieuNhap.TaoQueryChiTiet(_db)
            .Where(x => x.TrangThai == TrangThai.PhieuNhap.ChoDuyet)
            .OrderBy(x => x.NgayLap)
            .ThenBy(x => x.ID)
            .ToListAsync(ct);

        return list.Select(XuLyPhieuNhap.MapDto).ToList();
    }

    public async Task<PhieuNhapDto> XemChiTietAsync(int id, CancellationToken ct = default)
    {
        var phieu = await XuLyPhieuNhap.TaoQueryChiTiet(_db).FirstOrDefaultAsync(x => x.ID == id, ct)
            ?? throw new LoiNghiepVu(MaLoiChuan.KHONG_TIM_THAY, "Không tìm thấy phiếu nhập.", 404);
        return XuLyPhieuNhap.MapDto(phieu);
    }

    public void KiemTraChoDuyet(PhieuNhap phieu)
    {
        if (phieu.TrangThai != TrangThai.PhieuNhap.ChoDuyet)
            throw new LoiNghiepVu(MaLoiChuan.TRANG_THAI, "Chứng từ không còn ở trạng thái ChoDuyet, không thể thực hiện thao tác.", 409);
    }

    public async Task<PhieuNhapDto> PheDuyetAsync(int id, int nguoiDuyetId, CancellationToken ct = default)
    {
        await using var tx = await _db.Database.BeginTransactionAsync(IsolationLevel.Serializable, ct);
        try
        {
            var phieu = await _db.PhieuNhaps
                .Include(x => x.ChiTiets)
                .Include(x => x.DonDatNCC)
                    .ThenInclude(d => d.ChiTiets)
                .FirstOrDefaultAsync(x => x.ID == id, ct)
                ?? throw new LoiNghiepVu(MaLoiChuan.KHONG_TIM_THAY, "Không tìm thấy phiếu nhập.", 404);

            KiemTraChoDuyet(phieu);

            var thoiGian = DateTime.Now;
            phieu.TrangThai = TrangThai.PhieuNhap.DaDuyet;
            phieu.NgayDuyet = DateOnly.FromDateTime(thoiGian);
            phieu.NguoiDuyetID = nguoiDuyetId;
            phieu.LyDoTuChoi = null;

            await CapNhatTonVaLichSuAsync(phieu, thoiGian, ct);

            // Kết thúc ở DaCapNhatTon trong cùng giao dịch (M2)
            phieu.TrangThai = TrangThai.PhieuNhap.DaCapNhatTon;

            await _db.SaveChangesAsync(ct);
            await tx.CommitAsync(ct);
        }
        catch (LoiNghiepVu)
        {
            await tx.RollbackAsync(ct);
            throw;
        }
        catch (Exception)
        {
            await tx.RollbackAsync(ct);
            throw new LoiNghiepVu(MaLoiChuan.GD_LOI, "Chưa hoàn tất giao dịch. Dữ liệu đã được hoàn tác, vui lòng thử lại.", 500);
        }

        return await XemChiTietAsync(id, ct);
    }

    public async Task CapNhatTonVaLichSuAsync(PhieuNhap phieu, DateTime thoiGian, CancellationToken ct = default)
    {
        var mapDon = phieu.DonDatNCC.ChiTiets.ToDictionary(c => c.SachID);

        foreach (var dong in phieu.ChiTiets)
        {
            if (dong.SoLuongThucNhan <= 0)
                continue;

            if (!mapDon.TryGetValue(dong.SachID, out var dongDon))
                throw new LoiNghiepVu(MaLoiChuan.DU_LIEU, "Không thể phê duyệt: sách không thuộc đơn đặt NCC.");

            if (dongDon.SoLuongDaNhan + dong.SoLuongThucNhan > dongDon.SoLuongDat)
                throw new LoiNghiepVu(MaLoiChuan.DU_LIEU, "Không thể phê duyệt: tổng số đã nhận vượt quá số lượng đặt.", 409);

            await _dichVuTonKho.TangTonAsync(dong.SachID, dong.SoLuongThucNhan, phieu.MaPhieu, thoiGian, ct);
            dongDon.SoLuongDaNhan += dong.SoLuongThucNhan;
        }

        // Q4: Cập nhật trạng thái đơn đặt NCC cùng giao dịch
        bool daNhanDu = phieu.DonDatNCC.ChiTiets.All(c => c.SoLuongDaNhan >= c.SoLuongDat);
        phieu.DonDatNCC.TrangThai = daNhanDu
            ? TrangThai.DonDatNCC.DaNhanDu
            : TrangThai.DonDatNCC.DaNhanMotPhan;
    }

    public async Task<PhieuNhapDto> TuChoiAsync(int id, string lyDo, int nguoiDuyetId, CancellationToken ct = default)
    {
        var lyDoChuan = lyDo?.Trim() ?? string.Empty;
        if (lyDoChuan.Length < 5 || lyDoChuan.Length > 255)
            throw new LoiNghiepVu(MaLoiChuan.LY_DO, "Vui lòng nhập lý do từ chối (5–255 ký tự).");

        var phieu = await _db.PhieuNhaps.FirstOrDefaultAsync(x => x.ID == id, ct)
            ?? throw new LoiNghiepVu(MaLoiChuan.KHONG_TIM_THAY, "Không tìm thấy phiếu nhập.", 404);

        KiemTraChoDuyet(phieu);

        phieu.TrangThai = TrangThai.PhieuNhap.BiTuChoi;
        phieu.NgayDuyet = DateOnly.FromDateTime(DateTime.Now);
        phieu.NguoiDuyetID = nguoiDuyetId;
        phieu.LyDoTuChoi = lyDoChuan;

        await _db.SaveChangesAsync(ct);
        return await XemChiTietAsync(id, ct);
    }
}
