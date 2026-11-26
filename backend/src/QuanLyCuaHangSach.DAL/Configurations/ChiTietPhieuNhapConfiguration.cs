using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using QuanLyCuaHangSach.DAL.Entities;

namespace QuanLyCuaHangSach.DAL.Configurations;

public class ChiTietPhieuNhapConfiguration : IEntityTypeConfiguration<ChiTietPhieuNhap>
{
    public void Configure(EntityTypeBuilder<ChiTietPhieuNhap> builder)
    {
        builder.ToTable("CHITIETPHIEUNHAP", t =>
        {
            t.HasCheckConstraint("CK_CHITIETPHIEUNHAP_SoLuongThucNhan", "SoLuongThucNhan >= 0");
            t.HasCheckConstraint("CK_CHITIETPHIEUNHAP_DonGiaNhap", "DonGiaNhap >= 0");
            t.HasCheckConstraint("CK_CHITIETPHIEUNHAP_ChietKhau", "ChietKhau >= 0");
            t.HasCheckConstraint("CK_CHITIETPHIEUNHAP_ThanhTien", "ThanhTien >= 0");
        });

        builder.HasKey(x => x.ID);

        builder.Property(x => x.PhieuNhapID).IsRequired();
        builder.Property(x => x.SachID).IsRequired();
        builder.Property(x => x.SoLuongThucNhan).IsRequired();
        builder.Property(x => x.DonGiaNhap).IsRequired().HasPrecision(12, 2);
        builder.Property(x => x.ChietKhau).IsRequired().HasPrecision(12, 2);
        builder.Property(x => x.ThanhTien).IsRequired().HasPrecision(15, 2);

        builder.HasOne(x => x.PhieuNhap)
            .WithMany(p => p.ChiTiets)
            .HasForeignKey(x => x.PhieuNhapID)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(x => x.Sach)
            .WithMany(s => s.ChiTietPhieuNhaps)
            .HasForeignKey(x => x.SachID)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
