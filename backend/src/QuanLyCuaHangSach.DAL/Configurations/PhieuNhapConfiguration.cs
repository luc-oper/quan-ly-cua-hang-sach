using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using QuanLyCuaHangSach.DAL.Entities;

namespace QuanLyCuaHangSach.DAL.Configurations;

public class PhieuNhapConfiguration : IEntityTypeConfiguration<PhieuNhap>
{
    public void Configure(EntityTypeBuilder<PhieuNhap> builder)
    {
        builder.ToTable("PHIEUNHAP", t =>
        {
            t.HasCheckConstraint(
                "CK_PHIEUNHAP_TrangThai",
                "TrangThai IN ('MoiLap', 'ChoDuyet', 'DaDuyet', 'BiTuChoi', 'DaCapNhatTon')");
            t.HasCheckConstraint("CK_PHIEUNHAP_TongTienNhap", "TongTienNhap >= 0");
        });

        builder.HasKey(x => x.ID);

        builder.Property(x => x.MaPhieu).IsRequired().HasMaxLength(20);
        builder.HasIndex(x => x.MaPhieu).IsUnique();

        builder.Property(x => x.NgayLap).IsRequired();
        builder.Property(x => x.TongTienNhap).IsRequired().HasPrecision(15, 2);
        builder.Property(x => x.TrangThai).IsRequired().HasMaxLength(20);
        builder.Property(x => x.GhiChuChenhLech).IsRequired(false).HasMaxLength(255);
        builder.Property(x => x.NgayDuyet).IsRequired(false);
        builder.Property(x => x.LyDoTuChoi).IsRequired(false).HasMaxLength(255);

        builder.Property(x => x.DonDatNCCID).IsRequired();
        builder.Property(x => x.NguoiLapID).IsRequired();
        builder.Property(x => x.NguoiDuyetID).IsRequired(false);

        builder.HasOne(x => x.DonDatNCC)
            .WithMany(d => d.PhieuNhaps)
            .HasForeignKey(x => x.DonDatNCCID)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.NguoiLap)
            .WithMany()
            .HasForeignKey(x => x.NguoiLapID)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.NguoiDuyet)
            .WithMany()
            .HasForeignKey(x => x.NguoiDuyetID)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
