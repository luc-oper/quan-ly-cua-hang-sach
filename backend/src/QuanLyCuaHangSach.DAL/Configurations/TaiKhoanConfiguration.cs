using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using QuanLyCuaHangSach.DAL.Entities;

namespace QuanLyCuaHangSach.DAL.Configurations;

public class TaiKhoanConfiguration : IEntityTypeConfiguration<TaiKhoan>
{
    public void Configure(EntityTypeBuilder<TaiKhoan> builder)
    {
        builder.ToTable("TAIKHOAN", t =>
        {
            t.HasCheckConstraint(
                "CK_TAIKHOAN_VaiTro",
                "VaiTro IN ('NhanVienKho', 'ThuNgan', 'BanQuanLy')");
            t.HasCheckConstraint(
                "CK_TAIKHOAN_TrangThai",
                "TrangThai IN ('HoatDong', 'BiKhoa')");
            t.HasCheckConstraint("CK_TAIKHOAN_SoLanSaiMatKhau", "SoLanSaiMatKhau >= 0");
        });

        builder.HasKey(x => x.ID);

        builder.Property(x => x.MaTaiKhoan).IsRequired().HasMaxLength(20);
        builder.HasIndex(x => x.MaTaiKhoan).IsUnique();

        builder.Property(x => x.TenDangNhap).IsRequired().HasMaxLength(50);
        builder.HasIndex(x => x.TenDangNhap).IsUnique();

        builder.Property(x => x.MatKhauMaHoa).IsRequired().HasMaxLength(255);
        builder.Property(x => x.HoTen).IsRequired().HasMaxLength(100);
        builder.Property(x => x.VaiTro).IsRequired().HasMaxLength(20);
        builder.Property(x => x.TrangThai).IsRequired().HasMaxLength(20);
        builder.Property(x => x.SoLanSaiMatKhau).IsRequired();
    }
}
