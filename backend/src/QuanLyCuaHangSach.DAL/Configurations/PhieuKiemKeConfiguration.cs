using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using QuanLyCuaHangSach.DAL.Entities;

namespace QuanLyCuaHangSach.DAL.Configurations;

public class PhieuKiemKeConfiguration : IEntityTypeConfiguration<PhieuKiemKe>
{
    public void Configure(EntityTypeBuilder<PhieuKiemKe> builder)
    {
        builder.ToTable("PHIEUKIEMKE", t =>
        {
            t.HasCheckConstraint(
                "CK_PHIEUKIEMKE_TrangThai",
                "TrangThai IN ('MoiLap', 'DaDoiChieu', 'ChoDuyet', 'DaDuyet', 'BiTuChoi', 'DaXuLyChenhLech')");
        });

        builder.HasKey(x => x.ID);

        builder.Property(x => x.MaPhieu).IsRequired().HasMaxLength(20);
        builder.HasIndex(x => x.MaPhieu).IsUnique();

        builder.Property(x => x.NgayKiemKe).IsRequired();
        builder.Property(x => x.TrangThai).IsRequired().HasMaxLength(20);
        builder.Property(x => x.KetQuaXuLy).IsRequired(false).HasMaxLength(255);
        builder.Property(x => x.NgayDuyet).IsRequired(false);
        builder.Property(x => x.LyDoTuChoi).IsRequired(false).HasMaxLength(255);

        builder.Property(x => x.NguoiLapID).IsRequired();
        builder.Property(x => x.NguoiDuyetID).IsRequired(false);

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
