using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using QuanLyCuaHangSach.DAL.Entities;

namespace QuanLyCuaHangSach.DAL.Configurations;

public class TonKhoConfiguration : IEntityTypeConfiguration<TonKho>
{
    public void Configure(EntityTypeBuilder<TonKho> builder)
    {
        builder.ToTable("TONKHO", t =>
        {
            t.HasCheckConstraint("CK_TONKHO_SoLuongTon", "SoLuongTon >= 0");
            t.HasCheckConstraint("CK_TONKHO_SoLuongGiu", "SoLuongGiu >= 0");
        });

        builder.HasKey(x => x.ID);

        builder.Property(x => x.SachID).IsRequired();
        builder.HasIndex(x => x.SachID).IsUnique();

        builder.Property(x => x.SoLuongTon).IsRequired();
        builder.Property(x => x.SoLuongGiu).IsRequired();
        builder.Property(x => x.NgayCapNhat).IsRequired();

        builder.HasOne(x => x.Sach)
            .WithOne(s => s.TonKho)
            .HasForeignKey<TonKho>(x => x.SachID)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
