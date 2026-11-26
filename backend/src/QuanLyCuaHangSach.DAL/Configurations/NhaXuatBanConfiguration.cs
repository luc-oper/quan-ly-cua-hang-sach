using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using QuanLyCuaHangSach.DAL.Entities;

namespace QuanLyCuaHangSach.DAL.Configurations;

public class NhaXuatBanConfiguration : IEntityTypeConfiguration<NhaXuatBan>
{
    public void Configure(EntityTypeBuilder<NhaXuatBan> builder)
    {
        builder.ToTable("NHAXUATBAN");
        builder.HasKey(x => x.ID);

        builder.Property(x => x.MaNXB).IsRequired().HasMaxLength(20);
        builder.HasIndex(x => x.MaNXB).IsUnique();

        builder.Property(x => x.TenNXB).IsRequired().HasMaxLength(150);
    }
}
