using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using QuanLyCuaHangSach.DAL.Entities;

namespace QuanLyCuaHangSach.DAL.Configurations;

public class ChiTietDonDatConfiguration : IEntityTypeConfiguration<ChiTietDonDat>
{
    public void Configure(EntityTypeBuilder<ChiTietDonDat> builder)
    {
        builder.ToTable("CHITIETDONDAT", t =>
        {
            t.HasCheckConstraint("CK_CHITIETDONDAT_SoLuongDat", "SoLuongDat > 0");
            t.HasCheckConstraint("CK_CHITIETDONDAT_SoLuongDaNhan", "SoLuongDaNhan >= 0");
        });

        builder.HasKey(x => x.ID);

        builder.Property(x => x.DonDatNCCID).IsRequired();
        builder.Property(x => x.SachID).IsRequired();
        builder.Property(x => x.SoLuongDat).IsRequired();
        builder.Property(x => x.SoLuongDaNhan).IsRequired();

        builder.HasOne(x => x.DonDatNCC)
            .WithMany(d => d.ChiTiets)
            .HasForeignKey(x => x.DonDatNCCID)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(x => x.Sach)
            .WithMany(s => s.ChiTietDonDats)
            .HasForeignKey(x => x.SachID)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
