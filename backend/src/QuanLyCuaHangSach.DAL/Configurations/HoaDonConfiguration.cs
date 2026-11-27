using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using QuanLyCuaHangSach.DAL.Entities;

namespace QuanLyCuaHangSach.DAL.Configurations;

public class HoaDonConfiguration : IEntityTypeConfiguration<HoaDon>
{
    public void Configure(EntityTypeBuilder<HoaDon> builder)
    {
        builder.ToTable("HOADON", t =>
        {
            t.HasCheckConstraint(
                "CK_HOADON_HinhThucThanhToan",
                "HinhThucThanhToan IN ('TienMat', 'ChuyenKhoan')");
            t.HasCheckConstraint("CK_HOADON_TongTien", "TongTien >= 0");
            t.HasCheckConstraint("CK_HOADON_TienKhachDua", "TienKhachDua >= 0");
            t.HasCheckConstraint("CK_HOADON_TienThua", "TienThua >= 0");
        });

        builder.HasKey(x => x.ID);

        builder.Property(x => x.MaHoaDon).IsRequired().HasMaxLength(20);
        builder.HasIndex(x => x.MaHoaDon).IsUnique();

        builder.Property(x => x.NgayLap).IsRequired();
        builder.Property(x => x.TongTien).IsRequired().HasPrecision(15, 2);
        builder.Property(x => x.HinhThucThanhToan).IsRequired().HasMaxLength(20);
        builder.Property(x => x.TienKhachDua).IsRequired().HasPrecision(15, 2);
        builder.Property(x => x.TienThua).IsRequired().HasPrecision(15, 2);

        builder.Property(x => x.DonDatSachID).IsRequired(false);
        builder.HasIndex(x => x.DonDatSachID).IsUnique();

        builder.Property(x => x.NguoiLapID).IsRequired();

        builder.HasOne(x => x.DonDatSach)
            .WithOne(d => d.HoaDon)
            .HasForeignKey<HoaDon>(x => x.DonDatSachID)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.NguoiLap)
            .WithMany()
            .HasForeignKey(x => x.NguoiLapID)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
