using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace QuanLyCuaHangSach.DAL.Migrations
{
    /// <inheritdoc />
    public partial class KhoiTaoCSDL : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "NHACUNGCAP",
                columns: table => new
                {
                    ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    MaNCC = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    TenNCC = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    DiaChi = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    SoDienThoai = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_NHACUNGCAP", x => x.ID);
                });

            migrationBuilder.CreateTable(
                name: "NHAXUATBAN",
                columns: table => new
                {
                    ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    MaNXB = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    TenNXB = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_NHAXUATBAN", x => x.ID);
                });

            migrationBuilder.CreateTable(
                name: "TAIKHOAN",
                columns: table => new
                {
                    ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    MaTaiKhoan = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    TenDangNhap = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    MatKhauMaHoa = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    HoTen = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    VaiTro = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    TrangThai = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    SoLanSaiMatKhau = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TAIKHOAN", x => x.ID);
                    table.CheckConstraint("CK_TAIKHOAN_SoLanSaiMatKhau", "SoLanSaiMatKhau >= 0");
                    table.CheckConstraint("CK_TAIKHOAN_TrangThai", "TrangThai IN ('HoatDong', 'BiKhoa')");
                    table.CheckConstraint("CK_TAIKHOAN_VaiTro", "VaiTro IN ('NhanVienKho', 'ThuNgan', 'BanQuanLy')");
                });

            migrationBuilder.CreateTable(
                name: "THELOAI",
                columns: table => new
                {
                    ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    MaTheLoai = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    TenTheLoai = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_THELOAI", x => x.ID);
                });

            migrationBuilder.CreateTable(
                name: "VITRILUUTRU",
                columns: table => new
                {
                    ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    MaViTri = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    KhuVuc = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    DayKe = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    NganKe = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_VITRILUUTRU", x => x.ID);
                });

            migrationBuilder.CreateTable(
                name: "DONDATNCC",
                columns: table => new
                {
                    ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    MaDon = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    NgayLap = table.Column<DateOnly>(type: "date", nullable: false),
                    TrangThai = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    NgayDuyet = table.Column<DateOnly>(type: "date", nullable: true),
                    LyDoTuChoi = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true),
                    NhaCungCapID = table.Column<int>(type: "int", nullable: false),
                    NguoiLapID = table.Column<int>(type: "int", nullable: false),
                    NguoiDuyetID = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DONDATNCC", x => x.ID);
                    table.CheckConstraint("CK_DONDATNCC_TrangThai", "TrangThai IN ('MoiTao', 'ChoDuyet', 'DaDuyet', 'BiTuChoi', 'DaGuiNCC', 'DaNhanMotPhan', 'DaNhanDu')");
                    table.ForeignKey(
                        name: "FK_DONDATNCC_NHACUNGCAP_NhaCungCapID",
                        column: x => x.NhaCungCapID,
                        principalTable: "NHACUNGCAP",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_DONDATNCC_TAIKHOAN_NguoiDuyetID",
                        column: x => x.NguoiDuyetID,
                        principalTable: "TAIKHOAN",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_DONDATNCC_TAIKHOAN_NguoiLapID",
                        column: x => x.NguoiLapID,
                        principalTable: "TAIKHOAN",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "DONDATSACH",
                columns: table => new
                {
                    ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    MaDon = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    TenKhach = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    SoDienThoai = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    NgayLap = table.Column<DateOnly>(type: "date", nullable: false),
                    TrangThai = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    NguoiLapID = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DONDATSACH", x => x.ID);
                    table.CheckConstraint("CK_DONDATSACH_TrangThai", "TrangThai IN ('MoiLap', 'DaXacNhan', 'KhongXacNhan', 'DaThanhToan', 'DaHuy')");
                    table.ForeignKey(
                        name: "FK_DONDATSACH_TAIKHOAN_NguoiLapID",
                        column: x => x.NguoiLapID,
                        principalTable: "TAIKHOAN",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "PHIEUKIEMKE",
                columns: table => new
                {
                    ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    MaPhieu = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    NgayKiemKe = table.Column<DateOnly>(type: "date", nullable: false),
                    TrangThai = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    KetQuaXuLy = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true),
                    NgayDuyet = table.Column<DateOnly>(type: "date", nullable: true),
                    LyDoTuChoi = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true),
                    NguoiLapID = table.Column<int>(type: "int", nullable: false),
                    NguoiDuyetID = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PHIEUKIEMKE", x => x.ID);
                    table.CheckConstraint("CK_PHIEUKIEMKE_TrangThai", "TrangThai IN ('MoiLap', 'DaDoiChieu', 'ChoDuyet', 'DaDuyet', 'BiTuChoi', 'DaXuLyChenhLech')");
                    table.ForeignKey(
                        name: "FK_PHIEUKIEMKE_TAIKHOAN_NguoiDuyetID",
                        column: x => x.NguoiDuyetID,
                        principalTable: "TAIKHOAN",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PHIEUKIEMKE_TAIKHOAN_NguoiLapID",
                        column: x => x.NguoiLapID,
                        principalTable: "TAIKHOAN",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "SACH",
                columns: table => new
                {
                    ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    MaSach = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    MaVach = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    TenSach = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    TacGia = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    NamXuatBan = table.Column<int>(type: "int", nullable: false),
                    GiaBan = table.Column<decimal>(type: "decimal(12,2)", precision: 12, scale: 2, nullable: false),
                    TrangThaiKinhDoanh = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    TheLoaiID = table.Column<int>(type: "int", nullable: false),
                    NhaXuatBanID = table.Column<int>(type: "int", nullable: false),
                    ViTriLuuTruID = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SACH", x => x.ID);
                    table.CheckConstraint("CK_SACH_GiaBan", "GiaBan >= 0");
                    table.CheckConstraint("CK_SACH_TrangThaiKinhDoanh", "TrangThaiKinhDoanh IN ('DangKinhDoanh', 'NgungKinhDoanh')");
                    table.ForeignKey(
                        name: "FK_SACH_NHAXUATBAN_NhaXuatBanID",
                        column: x => x.NhaXuatBanID,
                        principalTable: "NHAXUATBAN",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_SACH_THELOAI_TheLoaiID",
                        column: x => x.TheLoaiID,
                        principalTable: "THELOAI",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_SACH_VITRILUUTRU_ViTriLuuTruID",
                        column: x => x.ViTriLuuTruID,
                        principalTable: "VITRILUUTRU",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "PHIEUNHAP",
                columns: table => new
                {
                    ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    MaPhieu = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    NgayLap = table.Column<DateOnly>(type: "date", nullable: false),
                    TongTienNhap = table.Column<decimal>(type: "decimal(15,2)", precision: 15, scale: 2, nullable: false),
                    TrangThai = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    GhiChuChenhLech = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true),
                    NgayDuyet = table.Column<DateOnly>(type: "date", nullable: true),
                    LyDoTuChoi = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true),
                    DonDatNCCID = table.Column<int>(type: "int", nullable: false),
                    NguoiLapID = table.Column<int>(type: "int", nullable: false),
                    NguoiDuyetID = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PHIEUNHAP", x => x.ID);
                    table.CheckConstraint("CK_PHIEUNHAP_TongTienNhap", "TongTienNhap >= 0");
                    table.CheckConstraint("CK_PHIEUNHAP_TrangThai", "TrangThai IN ('MoiLap', 'ChoDuyet', 'DaDuyet', 'BiTuChoi', 'DaCapNhatTon')");
                    table.ForeignKey(
                        name: "FK_PHIEUNHAP_DONDATNCC_DonDatNCCID",
                        column: x => x.DonDatNCCID,
                        principalTable: "DONDATNCC",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PHIEUNHAP_TAIKHOAN_NguoiDuyetID",
                        column: x => x.NguoiDuyetID,
                        principalTable: "TAIKHOAN",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PHIEUNHAP_TAIKHOAN_NguoiLapID",
                        column: x => x.NguoiLapID,
                        principalTable: "TAIKHOAN",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "HOADON",
                columns: table => new
                {
                    ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    MaHoaDon = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    NgayLap = table.Column<DateTime>(type: "datetime2", nullable: false),
                    TongTien = table.Column<decimal>(type: "decimal(15,2)", precision: 15, scale: 2, nullable: false),
                    HinhThucThanhToan = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    TienKhachDua = table.Column<decimal>(type: "decimal(15,2)", precision: 15, scale: 2, nullable: false),
                    TienThua = table.Column<decimal>(type: "decimal(15,2)", precision: 15, scale: 2, nullable: false),
                    DonDatSachID = table.Column<int>(type: "int", nullable: true),
                    NguoiLapID = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_HOADON", x => x.ID);
                    table.CheckConstraint("CK_HOADON_HinhThucThanhToan", "HinhThucThanhToan IN ('TienMat', 'ChuyenKhoan')");
                    table.CheckConstraint("CK_HOADON_TienKhachDua", "TienKhachDua >= 0");
                    table.CheckConstraint("CK_HOADON_TienThua", "TienThua >= 0");
                    table.CheckConstraint("CK_HOADON_TongTien", "TongTien >= 0");
                    table.ForeignKey(
                        name: "FK_HOADON_DONDATSACH_DonDatSachID",
                        column: x => x.DonDatSachID,
                        principalTable: "DONDATSACH",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_HOADON_TAIKHOAN_NguoiLapID",
                        column: x => x.NguoiLapID,
                        principalTable: "TAIKHOAN",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "CHITIETDONDAT",
                columns: table => new
                {
                    ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    DonDatNCCID = table.Column<int>(type: "int", nullable: false),
                    SachID = table.Column<int>(type: "int", nullable: false),
                    SoLuongDat = table.Column<int>(type: "int", nullable: false),
                    SoLuongDaNhan = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CHITIETDONDAT", x => x.ID);
                    table.CheckConstraint("CK_CHITIETDONDAT_SoLuongDaNhan", "SoLuongDaNhan >= 0");
                    table.CheckConstraint("CK_CHITIETDONDAT_SoLuongDat", "SoLuongDat > 0");
                    table.ForeignKey(
                        name: "FK_CHITIETDONDAT_DONDATNCC_DonDatNCCID",
                        column: x => x.DonDatNCCID,
                        principalTable: "DONDATNCC",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_CHITIETDONDAT_SACH_SachID",
                        column: x => x.SachID,
                        principalTable: "SACH",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "CHITIETDONDATSACH",
                columns: table => new
                {
                    ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    DonDatSachID = table.Column<int>(type: "int", nullable: false),
                    SachID = table.Column<int>(type: "int", nullable: false),
                    SoLuong = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CHITIETDONDATSACH", x => x.ID);
                    table.CheckConstraint("CK_CHITIETDONDATSACH_SoLuong", "SoLuong > 0");
                    table.ForeignKey(
                        name: "FK_CHITIETDONDATSACH_DONDATSACH_DonDatSachID",
                        column: x => x.DonDatSachID,
                        principalTable: "DONDATSACH",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_CHITIETDONDATSACH_SACH_SachID",
                        column: x => x.SachID,
                        principalTable: "SACH",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "CHITIETKIEMKE",
                columns: table => new
                {
                    ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PhieuKiemKeID = table.Column<int>(type: "int", nullable: false),
                    SachID = table.Column<int>(type: "int", nullable: false),
                    SoLuongMoc = table.Column<int>(type: "int", nullable: false),
                    SoLuongThucDem = table.Column<int>(type: "int", nullable: false),
                    ChenhLech = table.Column<int>(type: "int", nullable: false),
                    GiaiTrinh = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CHITIETKIEMKE", x => x.ID);
                    table.CheckConstraint("CK_CHITIETKIEMKE_SoLuongMoc", "SoLuongMoc >= 0");
                    table.CheckConstraint("CK_CHITIETKIEMKE_SoLuongThucDem", "SoLuongThucDem >= 0");
                    table.ForeignKey(
                        name: "FK_CHITIETKIEMKE_PHIEUKIEMKE_PhieuKiemKeID",
                        column: x => x.PhieuKiemKeID,
                        principalTable: "PHIEUKIEMKE",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_CHITIETKIEMKE_SACH_SachID",
                        column: x => x.SachID,
                        principalTable: "SACH",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "LICHSUBIENDONGKHO",
                columns: table => new
                {
                    ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    MaBienDong = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    SachID = table.Column<int>(type: "int", nullable: false),
                    LoaiBienDong = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    SoLuongThayDoi = table.Column<int>(type: "int", nullable: false),
                    TonTruoc = table.Column<int>(type: "int", nullable: false),
                    TonSau = table.Column<int>(type: "int", nullable: false),
                    ThoiGian = table.Column<DateTime>(type: "datetime2", nullable: false),
                    MaChungTu = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LICHSUBIENDONGKHO", x => x.ID);
                    table.CheckConstraint("CK_LICHSUBIENDONGKHO_LoaiBienDong", "LoaiBienDong IN ('Nhap', 'Ban', 'DieuChinh')");
                    table.ForeignKey(
                        name: "FK_LICHSUBIENDONGKHO_SACH_SachID",
                        column: x => x.SachID,
                        principalTable: "SACH",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "TONKHO",
                columns: table => new
                {
                    ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    SachID = table.Column<int>(type: "int", nullable: false),
                    SoLuongTon = table.Column<int>(type: "int", nullable: false),
                    SoLuongGiu = table.Column<int>(type: "int", nullable: false),
                    NgayCapNhat = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TONKHO", x => x.ID);
                    table.CheckConstraint("CK_TONKHO_SoLuongGiu", "SoLuongGiu >= 0");
                    table.CheckConstraint("CK_TONKHO_SoLuongTon", "SoLuongTon >= 0");
                    table.ForeignKey(
                        name: "FK_TONKHO_SACH_SachID",
                        column: x => x.SachID,
                        principalTable: "SACH",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "CHITIETPHIEUNHAP",
                columns: table => new
                {
                    ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PhieuNhapID = table.Column<int>(type: "int", nullable: false),
                    SachID = table.Column<int>(type: "int", nullable: false),
                    SoLuongThucNhan = table.Column<int>(type: "int", nullable: false),
                    DonGiaNhap = table.Column<decimal>(type: "decimal(12,2)", precision: 12, scale: 2, nullable: false),
                    ChietKhau = table.Column<decimal>(type: "decimal(12,2)", precision: 12, scale: 2, nullable: false),
                    ThanhTien = table.Column<decimal>(type: "decimal(15,2)", precision: 15, scale: 2, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CHITIETPHIEUNHAP", x => x.ID);
                    table.CheckConstraint("CK_CHITIETPHIEUNHAP_ChietKhau", "ChietKhau >= 0");
                    table.CheckConstraint("CK_CHITIETPHIEUNHAP_DonGiaNhap", "DonGiaNhap >= 0");
                    table.CheckConstraint("CK_CHITIETPHIEUNHAP_SoLuongThucNhan", "SoLuongThucNhan >= 0");
                    table.CheckConstraint("CK_CHITIETPHIEUNHAP_ThanhTien", "ThanhTien >= 0");
                    table.ForeignKey(
                        name: "FK_CHITIETPHIEUNHAP_PHIEUNHAP_PhieuNhapID",
                        column: x => x.PhieuNhapID,
                        principalTable: "PHIEUNHAP",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_CHITIETPHIEUNHAP_SACH_SachID",
                        column: x => x.SachID,
                        principalTable: "SACH",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "CHITIETHOADON",
                columns: table => new
                {
                    ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    HoaDonID = table.Column<int>(type: "int", nullable: false),
                    SachID = table.Column<int>(type: "int", nullable: false),
                    SoLuong = table.Column<int>(type: "int", nullable: false),
                    DonGia = table.Column<decimal>(type: "decimal(12,2)", precision: 12, scale: 2, nullable: false),
                    ThanhTien = table.Column<decimal>(type: "decimal(15,2)", precision: 15, scale: 2, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CHITIETHOADON", x => x.ID);
                    table.CheckConstraint("CK_CHITIETHOADON_DonGia", "DonGia >= 0");
                    table.CheckConstraint("CK_CHITIETHOADON_SoLuong", "SoLuong > 0");
                    table.CheckConstraint("CK_CHITIETHOADON_ThanhTien", "ThanhTien >= 0");
                    table.ForeignKey(
                        name: "FK_CHITIETHOADON_HOADON_HoaDonID",
                        column: x => x.HoaDonID,
                        principalTable: "HOADON",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_CHITIETHOADON_SACH_SachID",
                        column: x => x.SachID,
                        principalTable: "SACH",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_CHITIETDONDAT_DonDatNCCID",
                table: "CHITIETDONDAT",
                column: "DonDatNCCID");

            migrationBuilder.CreateIndex(
                name: "IX_CHITIETDONDAT_SachID",
                table: "CHITIETDONDAT",
                column: "SachID");

            migrationBuilder.CreateIndex(
                name: "IX_CHITIETDONDATSACH_DonDatSachID",
                table: "CHITIETDONDATSACH",
                column: "DonDatSachID");

            migrationBuilder.CreateIndex(
                name: "IX_CHITIETDONDATSACH_SachID",
                table: "CHITIETDONDATSACH",
                column: "SachID");

            migrationBuilder.CreateIndex(
                name: "IX_CHITIETHOADON_HoaDonID",
                table: "CHITIETHOADON",
                column: "HoaDonID");

            migrationBuilder.CreateIndex(
                name: "IX_CHITIETHOADON_SachID",
                table: "CHITIETHOADON",
                column: "SachID");

            migrationBuilder.CreateIndex(
                name: "IX_CHITIETKIEMKE_PhieuKiemKeID",
                table: "CHITIETKIEMKE",
                column: "PhieuKiemKeID");

            migrationBuilder.CreateIndex(
                name: "IX_CHITIETKIEMKE_SachID",
                table: "CHITIETKIEMKE",
                column: "SachID");

            migrationBuilder.CreateIndex(
                name: "IX_CHITIETPHIEUNHAP_PhieuNhapID",
                table: "CHITIETPHIEUNHAP",
                column: "PhieuNhapID");

            migrationBuilder.CreateIndex(
                name: "IX_CHITIETPHIEUNHAP_SachID",
                table: "CHITIETPHIEUNHAP",
                column: "SachID");

            migrationBuilder.CreateIndex(
                name: "IX_DONDATNCC_MaDon",
                table: "DONDATNCC",
                column: "MaDon",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_DONDATNCC_NguoiDuyetID",
                table: "DONDATNCC",
                column: "NguoiDuyetID");

            migrationBuilder.CreateIndex(
                name: "IX_DONDATNCC_NguoiLapID",
                table: "DONDATNCC",
                column: "NguoiLapID");

            migrationBuilder.CreateIndex(
                name: "IX_DONDATNCC_NhaCungCapID",
                table: "DONDATNCC",
                column: "NhaCungCapID");

            migrationBuilder.CreateIndex(
                name: "IX_DONDATSACH_MaDon",
                table: "DONDATSACH",
                column: "MaDon",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_DONDATSACH_NguoiLapID",
                table: "DONDATSACH",
                column: "NguoiLapID");

            migrationBuilder.CreateIndex(
                name: "IX_HOADON_DonDatSachID",
                table: "HOADON",
                column: "DonDatSachID",
                unique: true,
                filter: "[DonDatSachID] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_HOADON_MaHoaDon",
                table: "HOADON",
                column: "MaHoaDon",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_HOADON_NguoiLapID",
                table: "HOADON",
                column: "NguoiLapID");

            migrationBuilder.CreateIndex(
                name: "IX_LICHSUBIENDONGKHO_MaBienDong",
                table: "LICHSUBIENDONGKHO",
                column: "MaBienDong",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_LICHSUBIENDONGKHO_SachID",
                table: "LICHSUBIENDONGKHO",
                column: "SachID");

            migrationBuilder.CreateIndex(
                name: "IX_NHACUNGCAP_MaNCC",
                table: "NHACUNGCAP",
                column: "MaNCC",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_NHAXUATBAN_MaNXB",
                table: "NHAXUATBAN",
                column: "MaNXB",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_PHIEUKIEMKE_MaPhieu",
                table: "PHIEUKIEMKE",
                column: "MaPhieu",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_PHIEUKIEMKE_NguoiDuyetID",
                table: "PHIEUKIEMKE",
                column: "NguoiDuyetID");

            migrationBuilder.CreateIndex(
                name: "IX_PHIEUKIEMKE_NguoiLapID",
                table: "PHIEUKIEMKE",
                column: "NguoiLapID");

            migrationBuilder.CreateIndex(
                name: "IX_PHIEUNHAP_DonDatNCCID",
                table: "PHIEUNHAP",
                column: "DonDatNCCID");

            migrationBuilder.CreateIndex(
                name: "IX_PHIEUNHAP_MaPhieu",
                table: "PHIEUNHAP",
                column: "MaPhieu",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_PHIEUNHAP_NguoiDuyetID",
                table: "PHIEUNHAP",
                column: "NguoiDuyetID");

            migrationBuilder.CreateIndex(
                name: "IX_PHIEUNHAP_NguoiLapID",
                table: "PHIEUNHAP",
                column: "NguoiLapID");

            migrationBuilder.CreateIndex(
                name: "IX_SACH_MaSach",
                table: "SACH",
                column: "MaSach",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_SACH_MaVach",
                table: "SACH",
                column: "MaVach",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_SACH_NhaXuatBanID",
                table: "SACH",
                column: "NhaXuatBanID");

            migrationBuilder.CreateIndex(
                name: "IX_SACH_TheLoaiID",
                table: "SACH",
                column: "TheLoaiID");

            migrationBuilder.CreateIndex(
                name: "IX_SACH_ViTriLuuTruID",
                table: "SACH",
                column: "ViTriLuuTruID");

            migrationBuilder.CreateIndex(
                name: "IX_TAIKHOAN_MaTaiKhoan",
                table: "TAIKHOAN",
                column: "MaTaiKhoan",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_TAIKHOAN_TenDangNhap",
                table: "TAIKHOAN",
                column: "TenDangNhap",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_THELOAI_MaTheLoai",
                table: "THELOAI",
                column: "MaTheLoai",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_TONKHO_SachID",
                table: "TONKHO",
                column: "SachID",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_VITRILUUTRU_MaViTri",
                table: "VITRILUUTRU",
                column: "MaViTri",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "CHITIETDONDAT");

            migrationBuilder.DropTable(
                name: "CHITIETDONDATSACH");

            migrationBuilder.DropTable(
                name: "CHITIETHOADON");

            migrationBuilder.DropTable(
                name: "CHITIETKIEMKE");

            migrationBuilder.DropTable(
                name: "CHITIETPHIEUNHAP");

            migrationBuilder.DropTable(
                name: "LICHSUBIENDONGKHO");

            migrationBuilder.DropTable(
                name: "TONKHO");

            migrationBuilder.DropTable(
                name: "HOADON");

            migrationBuilder.DropTable(
                name: "PHIEUKIEMKE");

            migrationBuilder.DropTable(
                name: "PHIEUNHAP");

            migrationBuilder.DropTable(
                name: "SACH");

            migrationBuilder.DropTable(
                name: "DONDATSACH");

            migrationBuilder.DropTable(
                name: "DONDATNCC");

            migrationBuilder.DropTable(
                name: "NHAXUATBAN");

            migrationBuilder.DropTable(
                name: "THELOAI");

            migrationBuilder.DropTable(
                name: "VITRILUUTRU");

            migrationBuilder.DropTable(
                name: "NHACUNGCAP");

            migrationBuilder.DropTable(
                name: "TAIKHOAN");
        }
    }
}
