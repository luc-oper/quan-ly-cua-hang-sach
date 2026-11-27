using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using QuanLyCuaHangSach.DAL.Entities;

namespace QuanLyCuaHangSach.DAL.Configurations;

public class DonDatNCCConfiguration : IEntityTypeConfiguration<DonDatNCC>
{
    public void Configure(EntityTypeBuilder<DonDatNCC> builder)
    {
        builder.ToTable("DONDATNCC", t =>
        {
            t.HasCheckConstraint(
                "CK_DONDATNCC_TrangThai",
                "TrangThai IN ('MoiTao', 'ChoDuyet', 'DaDuyet', 'BiTuChoi', 'DaGuiNCC', 'DaNhanMotPhan', 'DaNhanDu')");
        });

        builder.HasKey(x => x.ID);

        builder.Property(x => x.MaDon).IsRequired().HasMaxLength(20);
        builder.HasIndex(x => x.MaDon).IsUnique();

        builder.Property(x => x.NgayLap).IsRequired();
        builder.Property(x => x.TrangThai).IsRequired().HasMaxLength(20);
        builder.Property(x => x.NgayDuyet).IsRequired(false);
        builder.Property(x => x.LyDoTuChoi).IsRequired(false).HasMaxLength(255);

        builder.Property(x => x.NhaCungCapID).IsRequired();
        builder.Property(x => x.NguoiLapID).IsRequired();
        builder.Property(x => x.NguoiDuyetID).IsRequired(false);

        builder.HasOne(x => x.NhaCungCap)
            .WithMany(n => n.DanhSachDonDat)
            .HasForeignKey(x => x.NhaCungCapID)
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
