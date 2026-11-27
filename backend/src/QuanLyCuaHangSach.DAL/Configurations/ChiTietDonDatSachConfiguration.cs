using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using QuanLyCuaHangSach.DAL.Entities;

namespace QuanLyCuaHangSach.DAL.Configurations;

public class ChiTietDonDatSachConfiguration : IEntityTypeConfiguration<ChiTietDonDatSach>
{
    public void Configure(EntityTypeBuilder<ChiTietDonDatSach> builder)
    {
        builder.ToTable("CHITIETDONDATSACH", t =>
        {
            t.HasCheckConstraint("CK_CHITIETDONDATSACH_SoLuong", "SoLuong > 0");
        });

        builder.HasKey(x => x.ID);

        builder.Property(x => x.DonDatSachID).IsRequired();
        builder.Property(x => x.SachID).IsRequired();
        builder.Property(x => x.SoLuong).IsRequired();

        builder.HasOne(x => x.DonDatSach)
            .WithMany(d => d.ChiTiets)
            .HasForeignKey(x => x.DonDatSachID)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(x => x.Sach)
            .WithMany(s => s.ChiTietDonDatSachs)
            .HasForeignKey(x => x.SachID)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
