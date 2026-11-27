using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using QuanLyCuaHangSach.BLL;
using QuanLyCuaHangSach.BLL.DichVu;
using QuanLyCuaHangSach.BLL.Dto;
using QuanLyCuaHangSach.BLL.XuLy;
using QuanLyCuaHangSach.DAL;
using QuanLyCuaHangSach.DAL.HangSo;
using QuanLyCuaHangSach.DAL.Seed;
using Xunit;

namespace QuanLyCuaHangSach.Tests;

public class LuongTonKhoVaChuyenTrangThaiTests
{
    private static async Task<(SqliteConnection Conn, AppDbContext Db)> TaoDbMauAsync()
    {
        var conn = new SqliteConnection("DataSource=:memory:");
        await conn.OpenAsync();
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseSqlite(conn)
            .Options;
        var db = new AppDbContext(options);
        await db.Database.EnsureCreatedAsync();
        await DuLieuMau.KhoiTaoAsync(db, (_, mk) => $"HASH:{mk}", "TestPass@123");
        return (conn, db);
    }

    // ==================== LUỒNG 1: UC11 DUYỆT PHIẾU NHẬP ====================

    [Fact]
    public async Task UC11_DuyetPhieuNhap_ThanhCong_VaChongDuyet2Lan()
    {
        var (conn, db) = await TaoDbMauAsync();
        await using var _ = conn;
        await using var __ = db;

        var sinhMa = new SinhMaChungTu(db);
        var tonKhoSvc = new DichVuTonKho(db, sinhMa);
        var xuLyDuyet = new XuLyDuyetPhieuNhap(db, tonKhoSvc);

        var quanLy = await db.TaiKhoans.FirstAsync(x => x.VaiTro == VaiTro.BanQuanLy);
        var phieu = await db.PhieuNhaps
            .Include(p => p.ChiTiets)
            .FirstAsync(p => p.TrangThai == TrangThai.PhieuNhap.ChoDuyet);

        var dong = phieu.ChiTiets.First();
        var tonTruoc = (await db.TonKhos.FirstAsync(t => t.SachID == dong.SachID)).SoLuongTon;
        var soLichSuTruoc = await db.LichSuBienDongKhos.CountAsync();

        // Duyệt lần 1: thành công
        var kq = await xuLyDuyet.PheDuyetAsync(phieu.ID, quanLy.ID);
        Assert.Equal(TrangThai.PhieuNhap.DaCapNhatTon, kq.TrangThai);

        var tonSau = (await db.TonKhos.FirstAsync(t => t.SachID == dong.SachID)).SoLuongTon;
        Assert.Equal(tonTruoc + dong.SoLuongThucNhan, tonSau);
        Assert.Equal(soLichSuTruoc + 1, await db.LichSuBienDongKhos.CountAsync());

        var ls = await db.LichSuBienDongKhos.OrderByDescending(l => l.ID).FirstAsync();
        Assert.Equal(LoaiBienDong.Nhap, ls.LoaiBienDong);
        Assert.Equal(dong.SoLuongThucNhan, ls.SoLuongThayDoi);
        Assert.Equal(phieu.MaPhieu, ls.MaChungTu);

        // Chống duyệt lần 2
        var ex = await Assert.ThrowsAsync<LoiNghiepVu>(() => xuLyDuyet.PheDuyetAsync(phieu.ID, quanLy.ID));
        Assert.Equal(MaLoiChuan.TRANG_THAI, ex.MaLoi);
        Assert.Equal(tonSau, (await db.TonKhos.FirstAsync(t => t.SachID == dong.SachID)).SoLuongTon);
    }

    [Fact]
    public async Task UC11_DuyetPhieuNhap_HoanTacKhiLoi()
    {
        var (conn, db) = await TaoDbMauAsync();
        await using var _ = conn;
        await using var __ = db;

        var sinhMa = new SinhMaChungTu(db);
        var tonKhoSvc = new DichVuTonKho(db, sinhMa);
        var xuLyDuyet = new XuLyDuyetPhieuNhap(db, tonKhoSvc);

        var quanLy = await db.TaiKhoans.FirstAsync(x => x.VaiTro == VaiTro.BanQuanLy);
        var phieu = await db.PhieuNhaps
            .Include(p => p.ChiTiets)
            .FirstAsync(p => p.TrangThai == TrangThai.PhieuNhap.ChoDuyet);

        // Cố tình đẩy số lượng thực nhận vượt số đặt để kích hoạt lỗi giữa giao dịch
        var dong = phieu.ChiTiets.First();
        dong.SoLuongThucNhan = 9999;
        await db.SaveChangesAsync();

        var tonTruoc = (await db.TonKhos.FirstAsync(t => t.SachID == dong.SachID)).SoLuongTon;
        var soLichSuTruoc = await db.LichSuBienDongKhos.CountAsync();

        await Assert.ThrowsAsync<LoiNghiepVu>(() => xuLyDuyet.PheDuyetAsync(phieu.ID, quanLy.ID));

        db.ChangeTracker.Clear();
        var phieuSau = await db.PhieuNhaps.FirstAsync(p => p.ID == phieu.ID);
        Assert.Equal(TrangThai.PhieuNhap.ChoDuyet, phieuSau.TrangThai);
        Assert.Equal(tonTruoc, (await db.TonKhos.FirstAsync(t => t.SachID == dong.SachID)).SoLuongTon);
        Assert.Equal(soLichSuTruoc, await db.LichSuBienDongKhos.CountAsync());
    }

    // ==================== LUỒNG 2: UC12 ĐƠN ĐẶT SÁCH & UC13 BÁN HÀNG ====================

    [Fact]
    public async Task UC12_DonDatSach_ChiChoHuyTuDaXacNhan_VaGiaiPhongGiu()
    {
        var (conn, db) = await TaoDbMauAsync();
        await using var _ = conn;
        await using var __ = db;

        var sinhMa = new SinhMaChungTu(db);
        var tonKhoSvc = new DichVuTonKho(db, sinhMa);
        var xuLyDon = new XuLyDonDatSach(db, sinhMa, tonKhoSvc);

        var thuNgan = await db.TaiKhoans.FirstAsync(x => x.VaiTro == VaiTro.ThuNgan && x.TrangThai == TrangThai.TaiKhoan.HoatDong);
        var sach = await db.Sachs.Include(s => s.TonKho).FirstAsync(s => s.MaSach == "S00003");
        int giuBanDau = sach.TonKho!.SoLuongGiu;

        // Lập đơn vượt khả dụng → không lưu
        int soDonTruoc = await db.DonDatSachs.CountAsync();
        var exKhongDu = await Assert.ThrowsAsync<LoiNghiepVu>(() =>
            xuLyDon.LuuDonAsync(new LapDonDatSachRequest("Khách A", "0900000001", [new(sach.ID, 9999)]), thuNgan.ID));
        Assert.Equal(MaLoiChuan.KHONG_DU_KD, exKhongDu.MaLoi);
        Assert.Equal(soDonTruoc, await db.DonDatSachs.CountAsync());

        // Lập đơn hợp lệ → MoiLap
        var don = await xuLyDon.LuuDonAsync(new LapDonDatSachRequest("Khách B", "0900000002", [new(sach.ID, 3)]), thuNgan.ID);
        Assert.Equal(TrangThai.DonDatSach.MoiLap, don.TrangThai);

        // Hủy từ MoiLap → bị chặn (M3: chỉ cho hủy từ DaXacNhan)
        var exHuy = await Assert.ThrowsAsync<LoiNghiepVu>(() => xuLyDon.HuyDonAsync(don.Id));
        Assert.Equal(MaLoiChuan.KHONG_HUY, exHuy.MaLoi);

        // Xác nhận → DaXacNhan + tăng SoLuongGiu
        var donXn = await xuLyDon.XacNhanVaGiuSachAsync(don.Id);
        Assert.Equal(TrangThai.DonDatSach.DaXacNhan, donXn.TrangThai);
        Assert.Equal(giuBanDau + 3, (await db.TonKhos.FirstAsync(t => t.SachID == sach.ID)).SoLuongGiu);

        // Hủy từ DaXacNhan → DaHuy + giải phóng giữ
        var donHuy = await xuLyDon.HuyDonAsync(don.Id);
        Assert.Equal(TrangThai.DonDatSach.DaHuy, donHuy.TrangThai);
        Assert.Equal(giuBanDau, (await db.TonKhos.FirstAsync(t => t.SachID == sach.ID)).SoLuongGiu);
    }

    [Fact]
    public async Task UC13_BanHang_TrucTiep_VaTheoDon_ThanhCong_VaHoanTacKhiLoi()
    {
        var (conn, db) = await TaoDbMauAsync();
        await using var _ = conn;
        await using var __ = db;

        var sinhMa = new SinhMaChungTu(db);
        var tonKhoSvc = new DichVuTonKho(db, sinhMa);
        var xuLyBan = new XuLyBanHang(db, sinhMa, tonKhoSvc);

        var thuNgan = await db.TaiKhoans.FirstAsync(x => x.VaiTro == VaiTro.ThuNgan && x.TrangThai == TrangThai.TaiKhoan.HoatDong);

        // 1. Bán trực tiếp tiền mặt
        var sach = await db.Sachs.Include(s => s.TonKho).FirstAsync(s => s.MaSach == "S00004");
        int tonTruoc = sach.TonKho!.SoLuongTon;

        var hd1 = await xuLyBan.LuuHoaDonAsync(
            new ThanhToanRequest(null, [new(sach.ID, 2)], HinhThucThanhToan.TienMat, sach.GiaBan * 2 + 10000, true),
            thuNgan.ID);

        Assert.Equal(10000, hd1.TienThua);
        Assert.Equal(tonTruoc - 2, (await db.TonKhos.FirstAsync(t => t.SachID == sach.ID)).SoLuongTon);

        // 2. Bán theo đơn DaXacNhan (chuyển khoản) → giải phóng giữ + trừ tồn + DaThanhToan
        var don = await db.DonDatSachs
            .Include(d => d.ChiTiets)
            .FirstAsync(d => d.TrangThai == TrangThai.DonDatSach.DaXacNhan);
        var dongDau = don.ChiTiets.First();
        var tkTruoc = await db.TonKhos.AsNoTracking().FirstAsync(t => t.SachID == dongDau.SachID);

        var hd2 = await xuLyBan.LuuHoaDonAsync(
            new ThanhToanRequest(don.ID, null, HinhThucThanhToan.ChuyenKhoan, 0, true),
            thuNgan.ID);

        Assert.Equal(0, hd2.TienThua);
        Assert.Equal(hd2.TongTien, hd2.TienKhachDua);
        var donSau = await db.DonDatSachs.FirstAsync(d => d.ID == don.ID);
        Assert.Equal(TrangThai.DonDatSach.DaThanhToan, donSau.TrangThai);

        var tkSau = await db.TonKhos.AsNoTracking().FirstAsync(t => t.SachID == dongDau.SachID);
        Assert.Equal(tkTruoc.SoLuongTon - dongDau.SoLuong, tkSau.SoLuongTon);
        Assert.Equal(tkTruoc.SoLuongGiu - dongDau.SoLuong, tkSau.SoLuongGiu);

        // Thanh toán lại cùng đơn → bị chặn
        var exLap = await Assert.ThrowsAsync<LoiNghiepVu>(() =>
            xuLyBan.LuuHoaDonAsync(new ThanhToanRequest(don.ID, null, HinhThucThanhToan.ChuyenKhoan, 0, true), thuNgan.ID));
        Assert.Equal(MaLoiChuan.TRANG_THAI, exLap.MaLoi);

        // 3. Hoàn tác khi lỗi (chưa nhận tiền)
        int soHdTruoc = await db.HoaDons.CountAsync();
        var exChuaTt = await Assert.ThrowsAsync<LoiNghiepVu>(() =>
            xuLyBan.LuuHoaDonAsync(new ThanhToanRequest(null, [new(sach.ID, 1)], HinhThucThanhToan.TienMat, sach.GiaBan, false), thuNgan.ID));
        Assert.Equal(MaLoiChuan.CHUA_TT, exChuaTt.MaLoi);
        Assert.Equal(soHdTruoc, await db.HoaDons.CountAsync());
    }

    // ==================== LUỒNG 3: UC14 & UC15 KIỂM KÊ ====================

    [Fact]
    public async Task UC15_DuyetKiemKe_KhongBienDong_DieuChinhTon_VaChongDuyet2Lan()
    {
        var (conn, db) = await TaoDbMauAsync();
        await using var _ = conn;
        await using var __ = db;

        var sinhMa = new SinhMaChungTu(db);
        var tonKhoSvc = new DichVuTonKho(db, sinhMa);
        var xuLyDuyet = new XuLyDuyetKiemKe(db, tonKhoSvc);

        var quanLy = await db.TaiKhoans.FirstAsync(x => x.VaiTro == VaiTro.BanQuanLy);
        var phieu = await db.PhieuKiemKes
            .Include(p => p.ChiTiets)
            .FirstAsync(p => p.TrangThai == TrangThai.PhieuKiemKe.ChoDuyet);

        var dongLech = phieu.ChiTiets.First(c => c.ChenhLech != 0);
        int tonTruoc = (await db.TonKhos.FirstAsync(t => t.SachID == dongLech.SachID)).SoLuongTon;
        int soLsTruoc = await db.LichSuBienDongKhos.CountAsync();

        var kq = await xuLyDuyet.PheDuyetAsync(phieu.ID, quanLy.ID);
        Assert.Equal(TrangThai.PhieuKiemKe.DaXuLyChenhLech, kq.TrangThai);

        int tonSau = (await db.TonKhos.FirstAsync(t => t.SachID == dongLech.SachID)).SoLuongTon;
        Assert.Equal(tonTruoc + dongLech.ChenhLech, tonSau);
        // Chỉ ghi lịch sử cho dòng có chênh lệch != 0
        Assert.Equal(soLsTruoc + 1, await db.LichSuBienDongKhos.CountAsync());

        // Chống duyệt 2 lần
        var ex = await Assert.ThrowsAsync<LoiNghiepVu>(() => xuLyDuyet.PheDuyetAsync(phieu.ID, quanLy.ID));
        Assert.Equal(MaLoiChuan.TRANG_THAI, ex.MaLoi);
    }

    [Fact]
    public async Task UC15_DuyetKiemKe_CoBienDongSauMoc_ChuyenBiTuChoi_KhongDoiTon()
    {
        var (conn, db) = await TaoDbMauAsync();
        await using var _ = conn;
        await using var __ = db;

        var sinhMa = new SinhMaChungTu(db);
        var tonKhoSvc = new DichVuTonKho(db, sinhMa);
        var xuLyDuyet = new XuLyDuyetKiemKe(db, tonKhoSvc);

        var quanLy = await db.TaiKhoans.FirstAsync(x => x.VaiTro == VaiTro.BanQuanLy);
        var phieu = await db.PhieuKiemKes
            .Include(p => p.ChiTiets)
            .FirstAsync(p => p.TrangThai == TrangThai.PhieuKiemKe.ChoDuyet);

        // Giả lập có biến động tồn kho sau khi lập mốc
        var dongLech = phieu.ChiTiets.First(c => c.ChenhLech != 0);
        var tk = await db.TonKhos.FirstAsync(t => t.SachID == dongLech.SachID);
        tk.SoLuongTon -= 2;
        await db.SaveChangesAsync();

        int tonSauBienDong = tk.SoLuongTon;

        var ex = await Assert.ThrowsAsync<LoiNghiepVu>(() => xuLyDuyet.PheDuyetAsync(phieu.ID, quanLy.ID));
        Assert.Equal(MaLoiChuan.BIEN_DONG, ex.MaLoi);

        db.ChangeTracker.Clear();
        var phieuSau = await db.PhieuKiemKes.FirstAsync(p => p.ID == phieu.ID);
        Assert.Equal(TrangThai.PhieuKiemKe.BiTuChoi, phieuSau.TrangThai);
        Assert.Equal(tonSauBienDong, (await db.TonKhos.FirstAsync(t => t.SachID == dongLech.SachID)).SoLuongTon);
    }
}
