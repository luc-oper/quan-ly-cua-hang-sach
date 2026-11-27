using System.Data;
using Microsoft.EntityFrameworkCore;
using QuanLyCuaHangSach.BLL.DichVu;
using QuanLyCuaHangSach.BLL.Dto;
using QuanLyCuaHangSach.DAL;
using QuanLyCuaHangSach.DAL.Entities;
using QuanLyCuaHangSach.DAL.HangSo;

namespace QuanLyCuaHangSach.BLL.XuLy;

public class XuLyDonDatSach
{
    private readonly AppDbContext _db;
    private readonly SinhMaChungTu _sinhMa;
    private readonly DichVuTonKho _dichVuTonKho;

    public XuLyDonDatSach(AppDbContext db, SinhMaChungTu sinhMa, DichVuTonKho dichVuTonKho)
    {
        _db = db;
        _sinhMa = sinhMa;
        _dichVuTonKho = dichVuTonKho;
    }

    public async Task<IReadOnlyList<DonDatSachDto>> LayDanhSachAsync(string? trangThai = null, CancellationToken ct = default)
    {
        var query = TaoQueryChiTiet(_db);
        if (!string.IsNullOrWhiteSpace(trangThai))
            query = query.Where(x => x.TrangThai == trangThai.Trim());

        var list = await query.OrderByDescending(x => x.NgayLap).ThenByDescending(x => x.ID).ToListAsync(ct);
        return list.Select(MapDto).ToList();
    }

    public async Task<DonDatSachDto> XemChiTietAsync(int id, CancellationToken ct = default)
    {
        var don = await TaoQueryChiTiet(_db).FirstOrDefaultAsync(x => x.ID == id, ct)
            ?? throw new LoiNghiepVu(MaLoiChuan.KHONG_TIM_THAY, "Không tìm thấy đơn đặt sách.", 404);
        return MapDto(don);
    }

    public async Task<KiemTraKhaDungResponse> KiemTraKhaDungAsync(IReadOnlyList<DongDonDatSachInput> chiTiets, CancellationToken ct = default)
    {
        if (chiTiets is null || chiTiets.Count == 0)
            throw new LoiNghiepVu(MaLoiChuan.DU_LIEU, "Dữ liệu không hợp lệ: đơn đặt sách phải có ít nhất 1 đầu sách.");

        if (chiTiets.Select(c => c.SachID).Distinct().Count() != chiTiets.Count)
            throw new LoiNghiepVu(MaLoiChuan.DU_LIEU, "Dữ liệu không hợp lệ: danh sách sách bị trùng lặp.");

        if (chiTiets.Any(c => c.SoLuong <= 0))
            throw new LoiNghiepVu(MaLoiChuan.DU_LIEU, "Dữ liệu không hợp lệ: số lượng đặt phải lớn hơn 0.");

        var sachIds = chiTiets.Select(c => c.SachID).ToList();
        var sachs = await _db.Sachs
            .Include(s => s.TonKho)
            .Where(s => sachIds.Contains(s.ID))
            .ToDictionaryAsync(s => s.ID, ct);

        var ketQua = new List<KetQuaKhaDungDongDto>();
        foreach (var dong in chiTiets)
        {
            if (!sachs.TryGetValue(dong.SachID, out var sach))
                throw new LoiNghiepVu(MaLoiChuan.DU_LIEU, $"Sách ID {dong.SachID} không tồn tại.");

            if (sach.TrangThaiKinhDoanh != TrangThai.Sach.DangKinhDoanh)
                throw new LoiNghiepVu(MaLoiChuan.SACH_DA_NGUNG, $"Sách {sach.MaSach} đã ngừng kinh doanh.", 409);

            int khaDung = sach.TonKho?.SoLuongKhaDung() ?? 0;
            ketQua.Add(new KetQuaKhaDungDongDto(
                sach.ID,
                sach.MaSach,
                sach.TenSach,
                dong.SoLuong,
                khaDung,
                khaDung >= dong.SoLuong));
        }

        return new KiemTraKhaDungResponse(ketQua.All(k => k.DuKhaDung), ketQua);
    }

    public async Task<DonDatSachDto> LuuDonAsync(LapDonDatSachRequest req, int nguoiLapId, CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(req.TenKhach))
            throw new LoiNghiepVu(MaLoiChuan.DU_LIEU, "Dữ liệu không hợp lệ: tên khách hàng không được để trống.");

        if (string.IsNullOrWhiteSpace(req.SoDienThoai))
            throw new LoiNghiepVu(MaLoiChuan.DU_LIEU, "Dữ liệu không hợp lệ: số điện thoại không được để trống.");

        var kt = await KiemTraKhaDungAsync(req.ChiTiets, ct);
        if (!kt.TatCaDu)
        {
            var thieu = kt.ChiTiets.First(c => !c.DuKhaDung);
            // Theo biểu đồ tuần tự UC12: không đủ khả dụng thì KHÔNG lưu bản ghi
            throw new LoiNghiepVu(
                MaLoiChuan.KHONG_DU_KD,
                $"Không đáp ứng yêu cầu đặt sách: {thieu.TenSach} chỉ còn {thieu.SoLuongKhaDung} cuốn khả dụng.",
                409);
        }

        var ngayLap = DateOnly.FromDateTime(DateTime.Now);
        var don = new DonDatSach
        {
            MaDon = await _sinhMa.SinhMaDonDatSachAsync(ngayLap, ct),
            TenKhach = req.TenKhach.Trim(),
            SoDienThoai = req.SoDienThoai.Trim(),
            NgayLap = ngayLap,
            TrangThai = TrangThai.DonDatSach.MoiLap,
            NguoiLapID = nguoiLapId,
            ChiTiets = req.ChiTiets.Select(c => new ChiTietDonDatSach
            {
                SachID = c.SachID,
                SoLuong = c.SoLuong
            }).ToList()
        };

        _db.DonDatSachs.Add(don);
        await _db.SaveChangesAsync(ct);

        if (req.XacNhanNgay)
            return await XacNhanVaGiuSachAsync(don.ID, ct);

        return await XemChiTietAsync(don.ID, ct);
    }

    public async Task<DonDatSachDto> XacNhanVaGiuSachAsync(int id, CancellationToken ct = default)
    {
        await using var tx = await _db.Database.BeginTransactionAsync(IsolationLevel.Serializable, ct);
        try
        {
            var don = await _db.DonDatSachs
                .Include(x => x.ChiTiets)
                    .ThenInclude(c => c.Sach)
                        .ThenInclude(s => s.TonKho)
                .FirstOrDefaultAsync(x => x.ID == id, ct)
                ?? throw new LoiNghiepVu(MaLoiChuan.KHONG_TIM_THAY, "Không tìm thấy đơn đặt sách.", 404);

            if (don.TrangThai != TrangThai.DonDatSach.MoiLap)
                throw new LoiNghiepVu(MaLoiChuan.TRANG_THAI, "Chứng từ không còn ở trạng thái MoiLap, không thể thực hiện thao tác.", 409);

            // Kiểm tra lại khả dụng bên trong giao dịch (M3)
            bool duTatCa = don.ChiTiets.All(c =>
                c.Sach.TrangThaiKinhDoanh == TrangThai.Sach.DangKinhDoanh
                && c.Sach.TonKho is not null
                && c.Sach.TonKho.SoLuongKhaDung() >= c.SoLuong);

            if (!duTatCa)
            {
                don.TrangThai = TrangThai.DonDatSach.KhongXacNhan;
                await _db.SaveChangesAsync(ct);
                await tx.CommitAsync(ct);

                throw new LoiNghiepVu(MaLoiChuan.KHONG_XAC_NHAN, "Không thể xác nhận đơn: số lượng khả dụng đã thay đổi.", 409);
            }

            var thoiGian = DateTime.Now;
            foreach (var dong in don.ChiTiets)
                await _dichVuTonKho.GiuSachAsync(dong.SachID, dong.SoLuong, thoiGian, ct);

            don.TrangThai = TrangThai.DonDatSach.DaXacNhan;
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

    public async Task<DonDatSachDto> HuyDonAsync(int id, CancellationToken ct = default)
    {
        await using var tx = await _db.Database.BeginTransactionAsync(IsolationLevel.Serializable, ct);
        try
        {
            var don = await _db.DonDatSachs
                .Include(x => x.ChiTiets)
                .FirstOrDefaultAsync(x => x.ID == id, ct)
                ?? throw new LoiNghiepVu(MaLoiChuan.KHONG_TIM_THAY, "Không tìm thấy đơn đặt sách.", 404);

            // M3: Chỉ cho hủy từ trạng thái DaXacNhan
            if (don.TrangThai != TrangThai.DonDatSach.DaXacNhan)
                throw new LoiNghiepVu(MaLoiChuan.KHONG_HUY, "Chỉ được hủy đơn đang ở trạng thái Đã xác nhận.", 409);

            var thoiGian = DateTime.Now;
            foreach (var dong in don.ChiTiets)
                await _dichVuTonKho.GiaiPhongGiuAsync(dong.SachID, dong.SoLuong, thoiGian, ct);

            don.TrangThai = TrangThai.DonDatSach.DaHuy;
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

    internal static IQueryable<DonDatSach> TaoQueryChiTiet(AppDbContext db) =>
        db.DonDatSachs
            .Include(x => x.NguoiLap)
            .Include(x => x.ChiTiets)
                .ThenInclude(c => c.Sach)
                    .ThenInclude(s => s.TonKho);

    internal static DonDatSachDto MapDto(DonDatSach x)
    {
        var chiTiets = x.ChiTiets.Select(c => new ChiTietDonDatSachDto(
            c.ID,
            c.SachID,
            c.Sach?.MaSach ?? string.Empty,
            c.Sach?.TenSach ?? string.Empty,
            c.Sach?.GiaBan ?? 0,
            c.SoLuong,
            (c.Sach?.GiaBan ?? 0) * c.SoLuong,
            c.Sach?.TonKho?.SoLuongKhaDung() ?? 0)).ToList();

        return new DonDatSachDto(
            x.ID,
            x.MaDon,
            x.TenKhach,
            x.SoDienThoai,
            x.NgayLap,
            x.TrangThai,
            x.NguoiLapID,
            x.NguoiLap?.HoTen ?? string.Empty,
            chiTiets.Sum(c => c.ThanhTien),
            chiTiets);
    }
}
