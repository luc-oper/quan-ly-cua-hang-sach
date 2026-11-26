using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using QuanLyCuaHangSach.DAL.Entities;

namespace QuanLyCuaHangSach.DAL.Configurations;

public class SachConfiguration : IEntityTypeConfiguration<Sach>
{
    public void Configure(EntityTypeBuilder<Sach> builder)
    {
        builder.ToTable("SACH", t =>
        {
            t.HasCheckConstraint(
                "CK_SACH_TrangThaiKinhDoanh",
                "TrangThaiKinhDoanh IN ('DangKinhDoanh', 'NgungKinhDoanh')");
            t.HasCheckConstraint("CK_SACH_GiaBan", "GiaBan >= 0");
        });

        builder.HasKey(x => x.ID);

        builder.Property(x => x.MaSach).IsRequired().HasMaxLength(20);
        builder.HasIndex(x => x.MaSach).IsUnique();

        builder.Property(x => x.MaVach).IsRequired().HasMaxLength(30);
        builder.HasIndex(x => x.MaVach).IsUnique();

        builder.Property(x => x.TenSach).IsRequired().HasMaxLength(255);
        builder.Property(x => x.TacGia).IsRequired().HasMaxLength(150);
        builder.Property(x => x.NamXuatBan).IsRequired();
        builder.Property(x => x.GiaBan).IsRequired().HasPrecision(12, 2);
        builder.Property(x => x.TrangThaiKinhDoanh).IsRequired().HasMaxLength(20);

        builder.HasOne(x => x.TheLoai)
            .WithMany(t => t.DanhSachSach)
            .HasForeignKey(x => x.TheLoaiID)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.NhaXuatBan)
            .WithMany(n => n.DanhSachSach)
            .HasForeignKey(x => x.NhaXuatBanID)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.ViTriLuuTru)
            .WithMany(v => v.DanhSachSach)
            .HasForeignKey(x => x.ViTriLuuTruID)
            .IsRequired(false)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
