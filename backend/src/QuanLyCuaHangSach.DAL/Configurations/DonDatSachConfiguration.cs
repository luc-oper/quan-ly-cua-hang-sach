using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using QuanLyCuaHangSach.DAL.Entities;

namespace QuanLyCuaHangSach.DAL.Configurations;

public class DonDatSachConfiguration : IEntityTypeConfiguration<DonDatSach>
{
    public void Configure(EntityTypeBuilder<DonDatSach> builder)
    {
        builder.ToTable("DONDATSACH", t =>
        {
            t.HasCheckConstraint(
                "CK_DONDATSACH_TrangThai",
                "TrangThai IN ('MoiLap', 'DaXacNhan', 'KhongXacNhan', 'DaThanhToan', 'DaHuy')");
        });

        builder.HasKey(x => x.ID);

        builder.Property(x => x.MaDon).IsRequired().HasMaxLength(20);
        builder.HasIndex(x => x.MaDon).IsUnique();

        builder.Property(x => x.TenKhach).IsRequired().HasMaxLength(100);
        builder.Property(x => x.SoDienThoai).IsRequired().HasMaxLength(20);
        builder.Property(x => x.NgayLap).IsRequired();
        builder.Property(x => x.TrangThai).IsRequired().HasMaxLength(20);
        builder.Property(x => x.NguoiLapID).IsRequired();

        builder.HasOne(x => x.NguoiLap)
            .WithMany()
            .HasForeignKey(x => x.NguoiLapID)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
