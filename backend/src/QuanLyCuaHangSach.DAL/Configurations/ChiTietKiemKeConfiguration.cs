using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using QuanLyCuaHangSach.DAL.Entities;

namespace QuanLyCuaHangSach.DAL.Configurations;

public class ChiTietKiemKeConfiguration : IEntityTypeConfiguration<ChiTietKiemKe>
{
    public void Configure(EntityTypeBuilder<ChiTietKiemKe> builder)
    {
        builder.ToTable("CHITIETKIEMKE", t =>
        {
            t.HasCheckConstraint("CK_CHITIETKIEMKE_SoLuongMoc", "SoLuongMoc >= 0");
            t.HasCheckConstraint("CK_CHITIETKIEMKE_SoLuongThucDem", "SoLuongThucDem >= 0");
        });

        builder.HasKey(x => x.ID);

        builder.Property(x => x.PhieuKiemKeID).IsRequired();
        builder.Property(x => x.SachID).IsRequired();
        builder.Property(x => x.SoLuongMoc).IsRequired();
        builder.Property(x => x.SoLuongThucDem).IsRequired();
        builder.Property(x => x.ChenhLech).IsRequired();
        builder.Property(x => x.GiaiTrinh).IsRequired(false).HasMaxLength(255);

        builder.HasOne(x => x.PhieuKiemKe)
            .WithMany(p => p.ChiTiets)
            .HasForeignKey(x => x.PhieuKiemKeID)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(x => x.Sach)
            .WithMany(s => s.ChiTietKiemKes)
            .HasForeignKey(x => x.SachID)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
