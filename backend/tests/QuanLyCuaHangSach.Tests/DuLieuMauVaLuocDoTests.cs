using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using QuanLyCuaHangSach.DAL;
using QuanLyCuaHangSach.DAL.Entities;
using QuanLyCuaHangSach.DAL.HangSo;
using QuanLyCuaHangSach.DAL.Seed;
using Xunit;

namespace QuanLyCuaHangSach.Tests;

public class DuLieuMauVaLuocDoTests
{
    private static async Task<(SqliteConnection Conn, AppDbContext Db)> TaoDbSqliteAsync()
    {
        var conn = new SqliteConnection("DataSource=:memory:");
        await conn.OpenAsync();
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseSqlite(conn)
            .Options;
        var db = new AppDbContext(options);
        await db.Database.EnsureCreatedAsync();
        return (conn, db);
    }

    [Fact]
    public async Task KhoiTaoDuLieuMau_TaoDuBangVaDuLieuNhatQuan_VaIdempotent()
    {
        var (conn, db) = await TaoDbSqliteAsync();
        await using var _ = conn;
        await using var __ = db;

        await DuLieuMau.KhoiTaoAsync(db, (_, mk) => $"HASH:{mk}", "TestPass@123");
        // Gọi lại lần 2 phải bỏ qua (idempotent)
        await DuLieuMau.KhoiTaoAsync(db, (_, mk) => $"HASH:{mk}", "TestPass@123");

        Assert.Equal(5, await db.TaiKhoans.CountAsync());
        Assert.Equal(8, await db.TheLoais.CountAsync());
        Assert.Equal(6, await db.NhaXuatBans.CountAsync());
        Assert.Equal(4, await db.NhaCungCaps.CountAsync());
        Assert.Equal(16, await db.ViTriLuuTrus.CountAsync());
        Assert.Equal(40, await db.Sachs.CountAsync());
        Assert.Equal(40, await db.TonKhos.CountAsync());
        Assert.Equal(7, await db.DonDatNCCs.CountAsync());
        Assert.Equal(4, await db.PhieuNhaps.CountAsync());
        Assert.Equal(5, await db.DonDatSachs.CountAsync());
        Assert.Equal(2, await db.HoaDons.CountAsync());
        Assert.Equal(5, await db.PhieuKiemKes.CountAsync());
        Assert.Equal(4, await db.LichSuBienDongKhos.CountAsync());

        // Kiểm tra SoLuongGiu trong TONKHO khớp tổng số lượng đơn đặt sách DaXacNhan
        var giuTheoDon = await db.ChiTietDonDatSachs
            .Where(c => c.DonDatSach.TrangThai == TrangThai.DonDatSach.DaXacNhan)
            .GroupBy(c => c.SachID)
            .Select(g => new { SachID = g.Key, TongGiu = g.Sum(x => x.SoLuong) })
            .ToDictionaryAsync(x => x.SachID, x => x.TongGiu);

        var tonKhos = await db.TonKhos.ToListAsync();
        foreach (var tk in tonKhos)
        {
            var kyVong = giuTheoDon.GetValueOrDefault(tk.SachID, 0);
            Assert.Equal(kyVong, tk.SoLuongGiu);
            Assert.True(tk.SoLuongKhaDung() >= 0);
        }
    }

    [Fact]
    public async Task RangBuocCheck_ChanTrangThaiKhongHopLe()
    {
        var (conn, db) = await TaoDbSqliteAsync();
        await using var _ = conn;
        await using var __ = db;

        db.TaiKhoans.Add(new TaiKhoan
        {
            MaTaiKhoan = "TK999",
            TenDangNhap = "test_sai",
            MatKhauMaHoa = "HASH",
            HoTen = "Test",
            VaiTro = "SaiVaiTro",
            TrangThai = TrangThai.TaiKhoan.HoatDong,
            SoLanSaiMatKhau = 0
        });

        await Assert.ThrowsAsync<DbUpdateException>(() => db.SaveChangesAsync());
    }
}
