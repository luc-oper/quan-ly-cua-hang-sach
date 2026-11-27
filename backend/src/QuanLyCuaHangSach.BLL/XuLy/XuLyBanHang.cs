using System.Data;
using Microsoft.EntityFrameworkCore;
using QuanLyCuaHangSach.BLL.DichVu;
using QuanLyCuaHangSach.BLL.Dto;
using QuanLyCuaHangSach.DAL;
using QuanLyCuaHangSach.DAL.Entities;
using QuanLyCuaHangSach.DAL.HangSo;

namespace QuanLyCuaHangSach.BLL.XuLy;

public class XuLyBanHang
{
    private readonly AppDbContext _db;
    private readonly SinhMaChungTu _sinhMa;
    private readonly DichVuTonKho _dichVuTonKho;

    public XuLyBanHang(AppDbContext db, SinhMaChungTu sinhMa, DichVuTonKho dichVuTonKho)
    {
        _db = db;
        _sinhMa = sinhMa;
        _dichVuTonKho = dichVuTonKho;
    }

    public async Task<SachTomTatDto> TimSachTheoMaVachAsync(string maVach, CancellationToken ct = default)
    {
        var mv = maVach?.Trim() ?? string.Empty;
        if (string.IsNullOrEmpty(mv))
            throw new LoiNghiepVu(MaLoiChuan.DU_LIEU, "Vui lòng nhập hoặc quét mã vạch / mã sách.");

        var sach = await _db.Sachs
            .Include(x => x.TheLoai)
            .Include(x => x.NhaXuatBan)
            .Include(x => x.ViTriLuuTru)
            .Include(x => x.TonKho)
            .FirstOrDefaultAsync(s => s.MaVach == mv || s.MaSach == mv, ct);

        if (sach is null)
            throw new LoiNghiepVu(MaLoiChuan.KHONG_KQ, "Không tìm thấy sách theo mã vạch hoặc mã sách.", 404);

        return XuLyTraCuu.MapTomTat(sach);
    }

    public async Task<TinhTienResponse> TinhTongTienAsync(TinhTienRequest req, CancellationToken ct = default)
    {
        if (req.DonDatSachID.HasValue)
        {
            if (req.ChiTiets is { Count: > 0 })
                throw new LoiNghiepVu(MaLoiChuan.DU_LIEU, "Bán theo đơn đặt sách không được trộn thêm sách mua lẻ.");

            var don = await _db.DonDatSachs
                .Include(x => x.ChiTiets)
                    .ThenInclude(c => c.Sach)
                .FirstOrDefaultAsync(x => x.ID == req.DonDatSachID.Value, ct)
                ?? throw new LoiNghiepVu(MaLoiChuan.KHONG_TIM_THAY, "Không tìm thấy đơn đặt sách.", 404);

            if (don.TrangThai != TrangThai.DonDatSach.DaXacNhan)
                throw new LoiNghiepVu(MaLoiChuan.TRANG_THAI, "Chứng từ không còn ở trạng thái DaXacNhan, không thể thực hiện thao tác.", 409);

            var dongs = don.ChiTiets.Select(c => new DongTinhTienDto(
                c.SachID,
                c.Sach.MaSach,
                c.Sach.TenSach,
                c.SoLuong,
                c.Sach.GiaBan,
                c.SoLuong * c.Sach.GiaBan)).ToList();

            return new TinhTienResponse(dongs.Sum(d => d.ThanhTien), dongs);
        }

        if (req.ChiTiets is null || req.ChiTiets.Count == 0)
            throw new LoiNghiepVu(MaLoiChuan.DU_LIEU, "Giỏ hàng trống, không thể tính tiền.");

        if (req.ChiTiets.Select(c => c.SachID).Distinct().Count() != req.ChiTiets.Count)
            throw new LoiNghiepVu(MaLoiChuan.DU_LIEU, "Dữ liệu không hợp lệ: danh sách sách bị trùng lặp.");

        if (req.ChiTiets.Any(c => c.SoLuong <= 0))
            throw new LoiNghiepVu(MaLoiChuan.DU_LIEU, "Dữ liệu không hợp lệ: số lượng bán phải lớn hơn 0.");

        var sachIds = req.ChiTiets.Select(c => c.SachID).ToList();
        var sachs = await _db.Sachs
            .Include(s => s.TonKho)
            .Where(s => sachIds.Contains(s.ID))
            .ToDictionaryAsync(s => s.ID, ct);

        var ketQua = new List<DongTinhTienDto>();
        foreach (var item in req.ChiTiets)
        {
            if (!sachs.TryGetValue(item.SachID, out var sach))
                throw new LoiNghiepVu(MaLoiChuan.DU_LIEU, $"Sách ID {item.SachID} không tồn tại.");

            if (sach.TrangThaiKinhDoanh != TrangThai.Sach.DangKinhDoanh)
                throw new LoiNghiepVu(MaLoiChuan.SACH_DA_NGUNG, $"Không thể bán: sách {sach.MaSach} đã ngừng kinh doanh.", 409);

            int khaDung = sach.TonKho?.SoLuongKhaDung() ?? 0;
            if (khaDung < item.SoLuong)
                throw new LoiNghiepVu(MaLoiChuan.KHONG_BAN, $"Không thể bán: sách {sach.TenSach} chỉ còn {khaDung} cuốn khả dụng.", 409);

            ketQua.Add(new DongTinhTienDto(
                sach.ID,
                sach.MaSach,
                sach.TenSach,
                item.SoLuong,
                sach.GiaBan,
                item.SoLuong * sach.GiaBan));
        }

        return new TinhTienResponse(ketQua.Sum(d => d.ThanhTien), ketQua);
    }

    public (decimal TienKhachDua, decimal TienThua) XacNhanThanhToan(ThanhToanRequest req, decimal tongTien)
    {
        if (!req.DaNhanTien)
            throw new LoiNghiepVu(MaLoiChuan.CHUA_TT, "Chưa hoàn tất thanh toán.");

        if (req.HinhThucThanhToan == HinhThucThanhToan.ChuyenKhoan)
            return (tongTien, 0m);

        if (req.HinhThucThanhToan == HinhThucThanhToan.TienMat)
        {
            if (req.TienKhachDua < tongTien)
                throw new LoiNghiepVu(MaLoiChuan.CHUA_TT, "Chưa hoàn tất thanh toán: tiền khách đưa nhỏ hơn tổng tiền.");
            return (req.TienKhachDua, req.TienKhachDua - tongTien);
        }

        throw new LoiNghiepVu(MaLoiChuan.DU_LIEU, "Hình thức thanh toán không hợp lệ.");
    }

    public async Task<HoaDonDto> LuuHoaDonAsync(ThanhToanRequest req, int nguoiLapId, CancellationToken ct = default)
    {
        await using var tx = await _db.Database.BeginTransactionAsync(IsolationLevel.Serializable, ct);
        string maHoaDon;
        try
        {
            var tinhTien = await TinhTongTienAsync(new TinhTienRequest(req.DonDatSachID, req.ChiTiets), ct);
            var (tienKhachDua, tienThua) = XacNhanThanhToan(req, tinhTien.TongTien);

            var thoiGian = DateTime.Now;
            maHoaDon = await _sinhMa.SinhMaHoaDonAsync(thoiGian, ct);

            DonDatSach? don = null;
            if (req.DonDatSachID.HasValue)
            {
                don = await _db.DonDatSachs.FirstOrDefaultAsync(x => x.ID == req.DonDatSachID.Value, ct)
                    ?? throw new LoiNghiepVu(MaLoiChuan.KHONG_TIM_THAY, "Không tìm thấy đơn đặt sách.", 404);

                if (don.TrangThai != TrangThai.DonDatSach.DaXacNhan)
                    throw new LoiNghiepVu(MaLoiChuan.KHONG_BAN, "Không thể hoàn tất bán hàng: số liệu đã thay đổi.", 409);
            }

            var hoaDon = new HoaDon
            {
                MaHoaDon = maHoaDon,
                NgayLap = thoiGian,
                TongTien = tinhTien.TongTien,
                HinhThucThanhToan = req.HinhThucThanhToan,
                TienKhachDua = tienKhachDua,
                TienThua = tienThua,
                DonDatSachID = don?.ID,
                NguoiLapID = nguoiLapId,
                ChiTiets = tinhTien.ChiTiets.Select(c => new ChiTietHoaDon
                {
                    SachID = c.SachID,
                    SoLuong = c.SoLuong,
                    DonGia = c.DonGia,
                    ThanhTien = c.ThanhTien
                }).ToList()
            };

            _db.HoaDons.Add(hoaDon);

            await GiamTonAsync(hoaDon, don is not null, thoiGian, ct);

            if (don is not null)
                don.TrangThai = TrangThai.DonDatSach.DaThanhToan;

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

        return await InHoaDonAsync(maHoaDon, ct);
    }

    public async Task GiamTonAsync(HoaDon hoaDon, bool theoDonDatSach, DateTime thoiGian, CancellationToken ct = default)
    {
        foreach (var dong in hoaDon.ChiTiets)
        {
            await _dichVuTonKho.GiamTonAsync(
                dong.SachID,
                dong.SoLuong,
                hoaDon.MaHoaDon,
                thoiGian,
                giaiPhongGiu: theoDonDatSach,
                ct);
        }
    }

    public async Task<HoaDonDto> InHoaDonAsync(string maHoaDon, CancellationToken ct = default)
    {
        var hd = await _db.HoaDons
            .Include(x => x.DonDatSach)
            .Include(x => x.NguoiLap)
            .Include(x => x.ChiTiets)
                .ThenInclude(c => c.Sach)
            .FirstOrDefaultAsync(x => x.MaHoaDon == maHoaDon.Trim(), ct)
            ?? throw new LoiNghiepVu(MaLoiChuan.KHONG_TIM_THAY, $"Không tìm thấy hóa đơn {maHoaDon}.", 404);

        return new HoaDonDto(
            hd.ID,
            hd.MaHoaDon,
            hd.NgayLap,
            hd.TongTien,
            hd.HinhThucThanhToan,
            hd.TienKhachDua,
            hd.TienThua,
            hd.DonDatSachID,
            hd.DonDatSach?.MaDon,
            hd.NguoiLapID,
            hd.NguoiLap?.HoTen ?? string.Empty,
            hd.ChiTiets.Select(c => new ChiTietHoaDonDto(
                c.ID,
                c.SachID,
                c.Sach?.MaSach ?? string.Empty,
                c.Sach?.TenSach ?? string.Empty,
                c.SoLuong,
                c.DonGia,
                c.ThanhTien)).ToList());
    }
}
