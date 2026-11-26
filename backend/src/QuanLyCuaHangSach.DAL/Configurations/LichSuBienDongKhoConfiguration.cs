using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using QuanLyCuaHangSach.DAL.Entities;

namespace QuanLyCuaHangSach.DAL.Configurations;

public class LichSuBienDongKhoConfiguration : IEntityTypeConfiguration<LichSuBienDongKho>
{
    public void Configure(EntityTypeBuilder<LichSuBienDongKho> builder)
    {
        builder.ToTable("LICHSUBIENDONGKHO", t =>
        {
            t.HasCheckConstraint(
                "CK_LICHSUBIENDONGKHO_LoaiBienDong",
                "LoaiBienDong IN ('Nhap', 'Ban', 'DieuChinh')");
        });

        builder.HasKey(x => x.ID);

        builder.Property(x => x.MaBienDong).IsRequired().HasMaxLength(20);
        builder.HasIndex(x => x.MaBienDong).IsUnique();

        builder.Property(x => x.SachID).IsRequired();
        builder.Property(x => x.LoaiBienDong).IsRequired().HasMaxLength(20);
        builder.Property(x => x.SoLuongThayDoi).IsRequired();
        builder.Property(x => x.TonTruoc).IsRequired();
        builder.Property(x => x.TonSau).IsRequired();
        builder.Property(x => x.ThoiGian).IsRequired();
        builder.Property(x => x.MaChungTu).IsRequired().HasMaxLength(30);

        builder.HasOne(x => x.Sach)
            .WithMany(s => s.LichSuBienDong)
            .HasForeignKey(x => x.SachID)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
