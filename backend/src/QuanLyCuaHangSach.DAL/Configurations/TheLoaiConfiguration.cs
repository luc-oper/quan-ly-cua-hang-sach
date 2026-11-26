using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using QuanLyCuaHangSach.DAL.Entities;

namespace QuanLyCuaHangSach.DAL.Configurations;

public class TheLoaiConfiguration : IEntityTypeConfiguration<TheLoai>
{
    public void Configure(EntityTypeBuilder<TheLoai> builder)
    {
        builder.ToTable("THELOAI");
        builder.HasKey(x => x.ID);

        builder.Property(x => x.MaTheLoai).IsRequired().HasMaxLength(20);
        builder.HasIndex(x => x.MaTheLoai).IsUnique();

        builder.Property(x => x.TenTheLoai).IsRequired().HasMaxLength(100);
    }
}
