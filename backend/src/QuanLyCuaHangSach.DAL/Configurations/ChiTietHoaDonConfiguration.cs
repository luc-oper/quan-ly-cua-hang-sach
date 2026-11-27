using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using QuanLyCuaHangSach.DAL.Entities;

namespace QuanLyCuaHangSach.DAL.Configurations;

public class ChiTietHoaDonConfiguration : IEntityTypeConfiguration<ChiTietHoaDon>
{
    public void Configure(EntityTypeBuilder<ChiTietHoaDon> builder)
    {
        builder.ToTable("CHITIETHOADON", t =>
        {
            t.HasCheckConstraint("CK_CHITIETHOADON_SoLuong", "SoLuong > 0");
            t.HasCheckConstraint("CK_CHITIETHOADON_DonGia", "DonGia >= 0");
            t.HasCheckConstraint("CK_CHITIETHOADON_ThanhTien", "ThanhTien >= 0");
        });

        builder.HasKey(x => x.ID);

        builder.Property(x => x.HoaDonID).IsRequired();
        builder.Property(x => x.SachID).IsRequired();
        builder.Property(x => x.SoLuong).IsRequired();
        builder.Property(x => x.DonGia).IsRequired().HasPrecision(12, 2);
        builder.Property(x => x.ThanhTien).IsRequired().HasPrecision(15, 2);

        builder.HasOne(x => x.HoaDon)
            .WithMany(h => h.ChiTiets)
            .HasForeignKey(x => x.HoaDonID)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(x => x.Sach)
            .WithMany(s => s.ChiTietHoaDons)
            .HasForeignKey(x => x.SachID)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
