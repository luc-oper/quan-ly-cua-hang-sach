using Microsoft.EntityFrameworkCore;
using QuanLyCuaHangSach.DAL.Entities;

namespace QuanLyCuaHangSach.DAL;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<TaiKhoan> TaiKhoans => Set<TaiKhoan>();
    public DbSet<TheLoai> TheLoais => Set<TheLoai>();
    public DbSet<NhaXuatBan> NhaXuatBans => Set<NhaXuatBan>();
    public DbSet<ViTriLuuTru> ViTriLuuTrus => Set<ViTriLuuTru>();
    public DbSet<Sach> Sachs => Set<Sach>();
    public DbSet<TonKho> TonKhos => Set<TonKho>();
    public DbSet<LichSuBienDongKho> LichSuBienDongKhos => Set<LichSuBienDongKho>();

    public DbSet<NhaCungCap> NhaCungCaps => Set<NhaCungCap>();
    public DbSet<DonDatNCC> DonDatNCCs => Set<DonDatNCC>();
    public DbSet<ChiTietDonDat> ChiTietDonDats => Set<ChiTietDonDat>();
    public DbSet<PhieuNhap> PhieuNhaps => Set<PhieuNhap>();
    public DbSet<ChiTietPhieuNhap> ChiTietPhieuNhaps => Set<ChiTietPhieuNhap>();

    public DbSet<DonDatSach> DonDatSachs => Set<DonDatSach>();
    public DbSet<ChiTietDonDatSach> ChiTietDonDatSachs => Set<ChiTietDonDatSach>();
    public DbSet<HoaDon> HoaDons => Set<HoaDon>();
    public DbSet<ChiTietHoaDon> ChiTietHoaDons => Set<ChiTietHoaDon>();

    public DbSet<PhieuKiemKe> PhieuKiemKes => Set<PhieuKiemKe>();
    public DbSet<ChiTietKiemKe> ChiTietKiemKes => Set<ChiTietKiemKe>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);
    }
}
