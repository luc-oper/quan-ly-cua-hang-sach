using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using QuanLyCuaHangSach.DAL.Entities;

namespace QuanLyCuaHangSach.DAL.Configurations;

public class ViTriLuuTruConfiguration : IEntityTypeConfiguration<ViTriLuuTru>
{
    public void Configure(EntityTypeBuilder<ViTriLuuTru> builder)
    {
        builder.ToTable("VITRILUUTRU");
        builder.HasKey(x => x.ID);

        builder.Property(x => x.MaViTri).IsRequired().HasMaxLength(20);
        builder.HasIndex(x => x.MaViTri).IsUnique();

        builder.Property(x => x.KhuVuc).IsRequired().HasMaxLength(30);
        builder.Property(x => x.DayKe).IsRequired().HasMaxLength(30);
        builder.Property(x => x.NganKe).IsRequired().HasMaxLength(30);
    }
}
