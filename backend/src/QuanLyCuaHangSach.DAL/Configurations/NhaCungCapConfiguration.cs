using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using QuanLyCuaHangSach.DAL.Entities;

namespace QuanLyCuaHangSach.DAL.Configurations;

public class NhaCungCapConfiguration : IEntityTypeConfiguration<NhaCungCap>
{
    public void Configure(EntityTypeBuilder<NhaCungCap> builder)
    {
        builder.ToTable("NHACUNGCAP");
        builder.HasKey(x => x.ID);

        builder.Property(x => x.MaNCC).IsRequired().HasMaxLength(20);
        builder.HasIndex(x => x.MaNCC).IsUnique();

        builder.Property(x => x.TenNCC).IsRequired().HasMaxLength(150);
        builder.Property(x => x.DiaChi).IsRequired().HasMaxLength(255);
        builder.Property(x => x.SoDienThoai).IsRequired().HasMaxLength(20);
    }
}
