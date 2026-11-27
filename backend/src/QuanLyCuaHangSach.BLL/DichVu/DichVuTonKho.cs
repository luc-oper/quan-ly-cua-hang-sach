using Microsoft.EntityFrameworkCore;
using QuanLyCuaHangSach.DAL;
using QuanLyCuaHangSach.DAL.Entities;
using QuanLyCuaHangSach.DAL.HangSo;

namespace QuanLyCuaHangSach.BLL.DichVu;

/// <summary>
/// Nơi duy nhất trong hệ thống được phép sửa TonKho.SoLuongTon và ghi LichSuBienDongKho.
/// Được gọi bên trong giao dịch Serializable của XuLyDuyetPhieuNhap (UC11), XuLyBanHang (UC13), XuLyDuyetKiemKe (UC15).
/// </summary>
public class DichVuTonKho
{
    private readonly AppDbContext _db;
    private readonly SinhMaChungTu _sinhMa;

    public DichVuTonKho(AppDbContext db, SinhMaChungTu sinhMa)
    {
        _db = db;
        _sinhMa = sinhMa;
    }

    public async Task<TonKho> LayTonKhoAsync(int sachId, CancellationToken ct = default)
    {
        var tonKho = await _db.TonKhos.FirstOrDefaultAsync(t => t.SachID == sachId, ct);
        if (tonKho is null)
            throw new LoiNghiepVu(MaLoiChuan.KHONG_TIM_THAY, $"Không tìm thấy bản ghi tồn kho cho sách ID {sachId}.", 404);
        return tonKho;
    }

    public async Task<int> TinhKhaDungAsync(int sachId, CancellationToken ct = default)
    {
        var tonKho = await LayTonKhoAsync(sachId, ct);
        return tonKho.SoLuongKhaDung();
    }

    /// <summary>
    /// UC11: Cộng tồn khi phê duyệt phiếu nhập và ghi lịch sử biến động loại Nhap.
    /// </summary>
    public async Task TangTonAsync(int sachId, int soLuong, string maChungTu, DateTime thoiGian, CancellationToken ct = default)
    {
        if (soLuong <= 0)
            return;

        var tonKho = await LayTonKhoAsync(sachId, ct);
        int tonTruoc = tonKho.SoLuongTon;
        int tonSau = tonTruoc + soLuong;

        tonKho.SoLuongTon = tonSau;
        tonKho.NgayCapNhat = thoiGian;

        await GhiNhanLichSuAsync(sachId, LoaiBienDong.Nhap, soLuong, tonTruoc, tonSau, thoiGian, maChungTu, ct);
    }

    /// <summary>
    /// UC13: Trừ tồn khi thanh toán hóa đơn thành công và ghi lịch sử biến động loại Ban.
    /// Nếu bán theo đơn đặt sách đã xác nhận (giaiPhongGiu = true), đồng thời giải phóng số lượng giữ.
    /// </summary>
    public async Task GiamTonAsync(
        int sachId,
        int soLuong,
        string maChungTu,
        DateTime thoiGian,
        bool giaiPhongGiu = false,
        CancellationToken ct = default)
    {
        if (soLuong <= 0)
            throw new LoiNghiepVu(MaLoiChuan.DU_LIEU, "Số lượng bán phải lớn hơn 0.");

        var tonKho = await LayTonKhoAsync(sachId, ct);

        if (giaiPhongGiu)
        {
            if (tonKho.SoLuongGiu < soLuong || tonKho.SoLuongTon < soLuong)
                throw new LoiNghiepVu(MaLoiChuan.KHONG_BAN, "Không thể hoàn tất bán hàng: số liệu đã thay đổi.", 409);

            tonKho.SoLuongGiu -= soLuong;
        }
        else
        {
            if (tonKho.SoLuongKhaDung() < soLuong)
                throw new LoiNghiepVu(MaLoiChuan.KHONG_BAN, "Không thể hoàn tất bán hàng: số liệu đã thay đổi.", 409);
        }

        int tonTruoc = tonKho.SoLuongTon;
        int tonSau = tonTruoc - soLuong;

        tonKho.SoLuongTon = tonSau;
        tonKho.NgayCapNhat = thoiGian;

        await GhiNhanLichSuAsync(sachId, LoaiBienDong.Ban, -soLuong, tonTruoc, tonSau, thoiGian, maChungTu, ct);
    }

    /// <summary>
    /// UC15: Điều chỉnh tồn theo chênh lệch kiểm kê (ChenhLech = ThucDem - Moc) và ghi lịch sử loại DieuChinh.
    /// Bỏ qua dòng có chênh lệch = 0.
    /// </summary>
    public async Task DieuChinhTonAsync(int sachId, int chenhLech, string maChungTu, DateTime thoiGian, CancellationToken ct = default)
    {
        if (chenhLech == 0)
            return;

        var tonKho = await LayTonKhoAsync(sachId, ct);
        int tonTruoc = tonKho.SoLuongTon;
        int tonSau = tonTruoc + chenhLech;

        if (tonSau < 0 || tonSau < tonKho.SoLuongGiu)
            throw new LoiNghiepVu(MaLoiChuan.GD_LOI, "Chưa hoàn tất giao dịch. Tồn sau điều chỉnh nhỏ hơn số lượng đang giữ.", 409);

        tonKho.SoLuongTon = tonSau;
        tonKho.NgayCapNhat = thoiGian;

        await GhiNhanLichSuAsync(sachId, LoaiBienDong.DieuChinh, chenhLech, tonTruoc, tonSau, thoiGian, maChungTu, ct);
    }

    /// <summary>
    /// UC12: Giữ sách khi xác nhận đơn đặt sách của khách (không ghi lịch sử biến động).
    /// </summary>
    public async Task GiuSachAsync(int sachId, int soLuong, DateTime thoiGian, CancellationToken ct = default)
    {
        if (soLuong <= 0)
            throw new LoiNghiepVu(MaLoiChuan.DU_LIEU, "Số lượng giữ phải lớn hơn 0.");

        var tonKho = await LayTonKhoAsync(sachId, ct);
        if (tonKho.SoLuongKhaDung() < soLuong)
            throw new LoiNghiepVu(MaLoiChuan.KHONG_XAC_NHAN, "Không thể xác nhận đơn: số lượng khả dụng đã thay đổi.", 409);

        tonKho.SoLuongGiu += soLuong;
        tonKho.NgayCapNhat = thoiGian;
    }

    /// <summary>
    /// UC12: Giải phóng sách đang giữ khi hủy đơn đã xác nhận (không ghi lịch sử biến động).
    /// </summary>
    public async Task GiaiPhongGiuAsync(int sachId, int soLuong, DateTime thoiGian, CancellationToken ct = default)
    {
        if (soLuong <= 0)
            return;

        var tonKho = await LayTonKhoAsync(sachId, ct);
        if (tonKho.SoLuongGiu < soLuong)
            throw new LoiNghiepVu(MaLoiChuan.GD_LOI, "Chưa hoàn tất giao dịch. Số lượng giữ không khớp.", 409);

        tonKho.SoLuongGiu -= soLuong;
        tonKho.NgayCapNhat = thoiGian;
    }

    private async Task GhiNhanLichSuAsync(
        int sachId,
        string loaiBienDong,
        int soLuongThayDoi,
        int tonTruoc,
        int tonSau,
        DateTime thoiGian,
        string maChungTu,
        CancellationToken ct)
    {
        var maBienDong = await _sinhMa.SinhMaBienDongAsync(ct);
        _db.LichSuBienDongKhos.Add(new LichSuBienDongKho
        {
            MaBienDong = maBienDong,
            SachID = sachId,
            LoaiBienDong = loaiBienDong,
            SoLuongThayDoi = soLuongThayDoi,
            TonTruoc = tonTruoc,
            TonSau = tonSau,
            ThoiGian = thoiGian,
            MaChungTu = maChungTu
        });
    }
}
