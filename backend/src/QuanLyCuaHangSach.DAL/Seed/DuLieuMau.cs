using Microsoft.EntityFrameworkCore;
using QuanLyCuaHangSach.DAL.Entities;
using QuanLyCuaHangSach.DAL.HangSo;

namespace QuanLyCuaHangSach.DAL.Seed;

public static class DuLieuMau
{
    public static async Task KhoiTaoAsync(
        AppDbContext db,
        Func<TaiKhoan, string, string> bamMatKhau,
        string matKhauDemo,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(matKhauDemo))
            throw new InvalidOperationException("Chưa cấu hình mật khẩu demo (Seed:DemoPassword hoặc biến môi trường SEED_DEMO_PASSWORD).");

        if (await db.TaiKhoans.AnyAsync(cancellationToken))
            return;

        var ngayMoc = new DateOnly(2026, 11, 20);
        var thoiGianMoc = new DateTime(2026, 11, 20, 9, 0, 0);

        // 1. Tài khoản (5 tài khoản: đủ 3 vai trò + 1 tài khoản bị khóa)
        var tkQuanLy = new TaiKhoan
        {
            MaTaiKhoan = "TK001",
            TenDangNhap = "quanly",
            HoTen = "Nguyễn Minh Quản",
            VaiTro = VaiTro.BanQuanLy,
            TrangThai = TrangThai.TaiKhoan.HoatDong,
            SoLanSaiMatKhau = 0
        };
        var tkKho1 = new TaiKhoan
        {
            MaTaiKhoan = "TK002",
            TenDangNhap = "kho1",
            HoTen = "Trần Văn Kho",
            VaiTro = VaiTro.NhanVienKho,
            TrangThai = TrangThai.TaiKhoan.HoatDong,
            SoLanSaiMatKhau = 0
        };
        var tkKho2 = new TaiKhoan
        {
            MaTaiKhoan = "TK003",
            TenDangNhap = "kho2",
            HoTen = "Lê Thị Lan",
            VaiTro = VaiTro.NhanVienKho,
            TrangThai = TrangThai.TaiKhoan.HoatDong,
            SoLanSaiMatKhau = 0
        };
        var tkThuNgan1 = new TaiKhoan
        {
            MaTaiKhoan = "TK004",
            TenDangNhap = "thungan1",
            HoTen = "Phạm Thu Ngân",
            VaiTro = VaiTro.ThuNgan,
            TrangThai = TrangThai.TaiKhoan.HoatDong,
            SoLanSaiMatKhau = 0
        };
        var tkThuNgan2 = new TaiKhoan
        {
            MaTaiKhoan = "TK005",
            TenDangNhap = "thungan2",
            HoTen = "Hoàng Văn Nam",
            VaiTro = VaiTro.ThuNgan,
            TrangThai = TrangThai.TaiKhoan.BiKhoa,
            SoLanSaiMatKhau = 5
        };

        var taiKhoans = new[] { tkQuanLy, tkKho1, tkKho2, tkThuNgan1, tkThuNgan2 };
        foreach (var tk in taiKhoans)
            tk.MatKhauMaHoa = bamMatKhau(tk, matKhauDemo);

        db.TaiKhoans.AddRange(taiKhoans);

        // 2. Thể loại (8)
        var theLoais = new[]
        {
            new TheLoai { MaTheLoai = "TL01", TenTheLoai = "Văn học Việt Nam" },
            new TheLoai { MaTheLoai = "TL02", TenTheLoai = "Văn học nước ngoài" },
            new TheLoai { MaTheLoai = "TL03", TenTheLoai = "Thiếu nhi" },
            new TheLoai { MaTheLoai = "TL04", TenTheLoai = "Kinh tế - Quản trị" },
            new TheLoai { MaTheLoai = "TL05", TenTheLoai = "Kỹ năng sống" },
            new TheLoai { MaTheLoai = "TL06", TenTheLoai = "Khoa học - Công nghệ" },
            new TheLoai { MaTheLoai = "TL07", TenTheLoai = "Lịch sử - Địa lý" },
            new TheLoai { MaTheLoai = "TL08", TenTheLoai = "Giáo trình - Tham khảo" }
        };
        db.TheLoais.AddRange(theLoais);

        // 3. Nhà xuất bản (6)
        var nxbs = new[]
        {
            new NhaXuatBan { MaNXB = "NXB01", TenNXB = "NXB Kim Đồng" },
            new NhaXuatBan { MaNXB = "NXB02", TenNXB = "NXB Trẻ" },
            new NhaXuatBan { MaNXB = "NXB03", TenNXB = "NXB Hội Nhà Văn" },
            new NhaXuatBan { MaNXB = "NXB04", TenNXB = "NXB Tổng hợp TP.HCM" },
            new NhaXuatBan { MaNXB = "NXB05", TenNXB = "NXB Lao Động" },
            new NhaXuatBan { MaNXB = "NXB06", TenNXB = "NXB Giáo Dục Việt Nam" }
        };
        db.NhaXuatBans.AddRange(nxbs);

        // 4. Nhà cung cấp (4)
        var nccs = new[]
        {
            new NhaCungCap { MaNCC = "NCC01", TenNCC = "Công ty CP Phát hành Sách Fahasa", DiaChi = "60-62 Lê Lợi, Quận 1, TP.HCM", SoDienThoai = "02838225798" },
            new NhaCungCap { MaNCC = "NCC02", TenNCC = "Công ty CP Văn hóa Phương Nam", DiaChi = "940 Đường 3/2, Quận 11, TP.HCM", SoDienThoai = "02838663447" },
            new NhaCungCap { MaNCC = "NCC03", TenNCC = "NXB Trẻ - Trung tâm Phân phối", DiaChi = "161B Lý Chính Thắng, Quận 3, TP.HCM", SoDienThoai = "02839316289" },
            new NhaCungCap { MaNCC = "NCC04", TenNCC = "NXB Kim Đồng - Tổng kho", DiaChi = "55 Quang Trung, Hai Bà Trưng, Hà Nội", SoDienThoai = "02439434730" }
        };
        db.NhaCungCaps.AddRange(nccs);

        // 5. Vị trí lưu trữ (16 vị trí: 4 khu vực × 2 dãy × 2 ngăn)
        var viTris = new List<ViTriLuuTru>();
        var khuVucs = new[] { "Khu A", "Khu B", "Khu C", "Khu D" };
        var dayKes = new[] { "Dãy 1", "Dãy 2" };
        var nganKes = new[] { "Ngăn 1", "Ngăn 2" };
        int vtIdx = 1;
        foreach (var kv in khuVucs)
            foreach (var dk in dayKes)
                foreach (var nk in nganKes)
                {
                    viTris.Add(new ViTriLuuTru
                    {
                        MaViTri = $"VT{vtIdx:D2}",
                        KhuVuc = kv,
                        DayKe = dk,
                        NganKe = nk
                    });
                    vtIdx++;
                }
        db.ViTriLuuTrus.AddRange(viTris);

        await db.SaveChangesAsync(cancellationToken);

        // 6. 40 đầu sách + Tồn kho tương ứng
        // (index Thể loại 0..7, NXB 0..5, Vị trí 0..15 hoặc null, Tồn, Giữ, Trạng thái)
        var danhMucSach = new (string Ten, string TacGia, int Nam, decimal Gia, int Tl, int Nxb, int? Vt, int Ton, int Giu, string TrangThai)[]
        {
            ("Dế Mèn Phiêu Lưu Ký", "Tô Hoài", 2022, 65000, 2, 0, 4, 40, 2, TrangThai.Sach.DangKinhDoanh),
            ("Tôi Thấy Hoa Vàng Trên Cỏ Xanh", "Nguyễn Nhật Ánh", 2021, 125000, 0, 1, 0, 35, 1, TrangThai.Sach.DangKinhDoanh),
            ("Mắt Biếc", "Nguyễn Nhật Ánh", 2020, 110000, 0, 1, 0, 28, 0, TrangThai.Sach.DangKinhDoanh),
            ("Cho Tôi Xin Một Vé Đi Tuổi Thơ", "Nguyễn Nhật Ánh", 2021, 95000, 0, 1, 1, 22, 0, TrangThai.Sach.DangKinhDoanh),
            ("Số Đỏ", "Vũ Trọng Phụng", 2019, 78000, 0, 2, 1, 18, 0, TrangThai.Sach.DangKinhDoanh),
            ("Tắt Đèn", "Ngô Tất Tố", 2018, 62000, 0, 2, 1, 15, 0, TrangThai.Sach.DangKinhDoanh),
            ("Chí Phèo", "Nam Cao", 2020, 68000, 0, 2, 2, 20, 0, TrangThai.Sach.DangKinhDoanh),
            ("Đất Rừng Phương Nam", "Đoàn Giỏi", 2022, 92000, 0, 0, 2, 25, 0, TrangThai.Sach.DangKinhDoanh),
            ("Cánh Đồng Bất Tận", "Nguyễn Ngọc Tư", 2021, 88000, 0, 1, 2, 19, 0, TrangThai.Sach.DangKinhDoanh),
            ("Nỗi Buồn Chiến Tranh", "Bảo Ninh", 2020, 115000, 0, 1, 3, 14, 0, TrangThai.Sach.DangKinhDoanh),

            ("Nhà Giả Kim", "Paulo Coelho", 2022, 79000, 1, 2, 3, 50, 3, TrangThai.Sach.DangKinhDoanh),
            ("Hoàng Tử Bé", "Antoine de Saint-Exupéry", 2021, 75000, 2, 0, 4, 38, 0, TrangThai.Sach.DangKinhDoanh),
            ("Rừng Na Uy", "Haruki Murakami", 2020, 138000, 1, 2, 3, 21, 0, TrangThai.Sach.DangKinhDoanh),
            ("Giết Con Chim Nhại", "Harper Lee", 2021, 135000, 1, 2, 3, 16, 0, TrangThai.Sach.DangKinhDoanh),
            ("Ông Già Và Biển Cả", "Ernest Hemingway", 2019, 69000, 1, 2, 0, 24, 0, TrangThai.Sach.DangKinhDoanh),
            ("Không Gia Đình", "Hector Malot", 2022, 145000, 2, 0, 5, 17, 0, TrangThai.Sach.DangKinhDoanh),
            ("Những Tấm Lòng Cao Cả", "Edmondo De Amicis", 2020, 98000, 2, 0, 5, 20, 0, TrangThai.Sach.DangKinhDoanh),
            ("Totto-chan Bên Cửa Sổ", "Tetsuko Kuroyanagi", 2021, 98000, 2, 2, 5, 32, 0, TrangThai.Sach.DangKinhDoanh),
            ("Kính Vạn Hoa - Tập 1", "Nguyễn Nhật Ánh", 2022, 85000, 2, 0, 4, 26, 0, TrangThai.Sach.DangKinhDoanh),
            ("Đắc Nhân Tâm", "Dale Carnegie", 2023, 86000, 4, 3, 6, 45, 0, TrangThai.Sach.DangKinhDoanh),

            ("Quẳng Gánh Lo Đi Và Vui Sống", "Dale Carnegie", 2022, 88000, 4, 3, 6, 30, 0, TrangThai.Sach.DangKinhDoanh),
            ("Thói Quen Nguyên Tử", "James Clear", 2023, 189000, 4, 4, 6, 36, 0, TrangThai.Sach.DangKinhDoanh),
            ("Đời Thay Đổi Khi Chúng Ta Thay Đổi", "Andrew Matthews", 2021, 72000, 4, 1, 7, 22, 0, TrangThai.Sach.DangKinhDoanh),
            ("Tuổi Trẻ Đáng Giá Bao Nhiêu", "Rosie Nguyễn", 2022, 90000, 4, 2, 7, 34, 0, TrangThai.Sach.DangKinhDoanh),
            ("Cà Phê Cùng Tony", "Tony Buổi Sáng", 2021, 95000, 4, 1, 7, 29, 0, TrangThai.Sach.DangKinhDoanh),
            ("Cha Giàu Cha Nghèo - Tập 1", "Robert T. Kiyosaki", 2022, 135000, 3, 1, 8, 31, 0, TrangThai.Sach.DangKinhDoanh),
            ("Tư Duy Nhanh Và Chậm", "Daniel Kahneman", 2021, 219000, 3, 4, 8, 18, 0, TrangThai.Sach.DangKinhDoanh),
            ("Từ Tốt Đến Vĩ Đại", "Jim Collins", 2020, 165000, 3, 1, 8, 14, 0, TrangThai.Sach.DangKinhDoanh),
            ("Khởi Nghiệp Tinh Gọn", "Eric Ries", 2021, 155000, 3, 3, 9, 15, 0, TrangThai.Sach.DangKinhDoanh),
            ("Tâm Lý Học Về Tiền", "Morgan Housel", 2023, 189000, 3, 4, 9, 27, 0, TrangThai.Sach.DangKinhDoanh),

            ("Lược Sử Thời Gian", "Stephen Hawking", 2021, 120000, 5, 1, 10, 20, 0, TrangThai.Sach.DangKinhDoanh),
            ("Sapiens: Lược Sử Loài Người", "Yuval Noah Harari", 2022, 209000, 6, 3, 12, 25, 0, TrangThai.Sach.DangKinhDoanh),
            ("Homo Deus: Lược Sử Tương Lai", "Yuval Noah Harari", 2022, 215000, 5, 3, 10, 16, 0, TrangThai.Sach.DangKinhDoanh),
            ("Clean Code - Mã Sạch", "Robert C. Martin", 2021, 320000, 5, 4, 11, 12, 0, TrangThai.Sach.DangKinhDoanh),
            ("Thiết Kế Hệ Thống Dữ Liệu Lớn", "Martin Kleppmann", 2022, 360000, 5, 4, 11, 10, 0, TrangThai.Sach.DangKinhDoanh),
            ("Việt Nam Sử Lược", "Trần Trọng Kim", 2020, 175000, 6, 2, 12, 18, 0, TrangThai.Sach.DangKinhDoanh),
            ("Phân Tích Thiết Kế Hệ Thống Thông Tin", "Nguyễn Văn Vỵ", 2021, 115000, 7, 5, 14, 24, 0, TrangThai.Sach.DangKinhDoanh),
            ("Cấu Trúc Dữ Liệu Và Giải Thuật", "Đỗ Xuân Lôi", 2020, 105000, 7, 5, null, 15, 0, TrangThai.Sach.DangKinhDoanh),
            ("Nhập Môn Cơ Sở Dữ Liệu", "Lê Tiến Vương", 2021, 98000, 7, 5, null, 11, 0, TrangThai.Sach.DangKinhDoanh),
            ("Tin Học Đại Cương (Ấn bản cũ)", "Nhiều tác giả", 2016, 55000, 7, 5, 15, 5, 0, TrangThai.Sach.NgungKinhDoanh)
        };

        var sachs = new List<Sach>();
        var tonKhos = new List<TonKho>();

        for (int i = 0; i < danhMucSach.Length; i++)
        {
            var item = danhMucSach[i];
            int so = i + 1;
            var sach = new Sach
            {
                MaSach = $"S{so:D5}",
                MaVach = $"89352448{so:D5}",
                TenSach = item.Ten,
                TacGia = item.TacGia,
                NamXuatBan = item.Nam,
                GiaBan = item.Gia,
                TrangThaiKinhDoanh = item.TrangThai,
                TheLoaiID = theLoais[item.Tl].ID,
                NhaXuatBanID = nxbs[item.Nxb].ID,
                ViTriLuuTruID = item.Vt.HasValue ? viTris[item.Vt.Value].ID : null
            };
            sachs.Add(sach);
        }

        db.Sachs.AddRange(sachs);
        await db.SaveChangesAsync(cancellationToken);

        for (int i = 0; i < sachs.Count; i++)
        {
            var item = danhMucSach[i];
            tonKhos.Add(new TonKho
            {
                SachID = sachs[i].ID,
                SoLuongTon = item.Ton,
                SoLuongGiu = item.Giu,
                NgayCapNhat = thoiGianMoc
            });
        }
        db.TonKhos.AddRange(tonKhos);
        await db.SaveChangesAsync(cancellationToken);

        // 7. Đơn đặt NCC (đủ 7 trạng thái: MoiTao, ChoDuyet, DaDuyet, BiTuChoi, DaGuiNCC, DaNhanMotPhan, DaNhanDu)
        var ddnMoiTao = new DonDatNCC
        {
            MaDon = "DDN-261126-001",
            NgayLap = new DateOnly(2026, 11, 26),
            TrangThai = TrangThai.DonDatNCC.MoiTao,
            NhaCungCapID = nccs[0].ID,
            NguoiLapID = tkKho1.ID,
            ChiTiets = new List<ChiTietDonDat>
            {
                new() { SachID = sachs[2].ID, SoLuongDat = 20, SoLuongDaNhan = 0 },
                new() { SachID = sachs[3].ID, SoLuongDat = 15, SoLuongDaNhan = 0 }
            }
        };

        var ddnChoDuyet = new DonDatNCC
        {
            MaDon = "DDN-261125-001",
            NgayLap = new DateOnly(2026, 11, 25),
            TrangThai = TrangThai.DonDatNCC.ChoDuyet,
            NhaCungCapID = nccs[2].ID,
            NguoiLapID = tkKho1.ID,
            ChiTiets = new List<ChiTietDonDat>
            {
                new() { SachID = sachs[0].ID, SoLuongDat = 30, SoLuongDaNhan = 0 },
                new() { SachID = sachs[1].ID, SoLuongDat = 25, SoLuongDaNhan = 0 }
            }
        };

        var ddnDaDuyet = new DonDatNCC
        {
            MaDon = "DDN-261124-001",
            NgayLap = new DateOnly(2026, 11, 24),
            TrangThai = TrangThai.DonDatNCC.DaDuyet,
            NgayDuyet = new DateOnly(2026, 11, 24),
            NhaCungCapID = nccs[1].ID,
            NguoiLapID = tkKho2.ID,
            NguoiDuyetID = tkQuanLy.ID,
            ChiTiets = new List<ChiTietDonDat>
            {
                new() { SachID = sachs[10].ID, SoLuongDat = 20, SoLuongDaNhan = 0 }
            }
        };

        var ddnBiTuChoi = new DonDatNCC
        {
            MaDon = "DDN-261123-001",
            NgayLap = new DateOnly(2026, 11, 23),
            TrangThai = TrangThai.DonDatNCC.BiTuChoi,
            NgayDuyet = new DateOnly(2026, 11, 23),
            LyDoTuChoi = "Tồn kho hiện tại vẫn đủ bán trong tháng, chưa cần nhập thêm.",
            NhaCungCapID = nccs[3].ID,
            NguoiLapID = tkKho2.ID,
            NguoiDuyetID = tkQuanLy.ID,
            ChiTiets = new List<ChiTietDonDat>
            {
                new() { SachID = sachs[11].ID, SoLuongDat = 40, SoLuongDaNhan = 0 }
            }
        };

        var ddnDaGuiNCC = new DonDatNCC
        {
            MaDon = "DDN-261122-001",
            NgayLap = new DateOnly(2026, 11, 22),
            TrangThai = TrangThai.DonDatNCC.DaGuiNCC,
            NgayDuyet = new DateOnly(2026, 11, 22),
            NhaCungCapID = nccs[0].ID,
            NguoiLapID = tkKho1.ID,
            NguoiDuyetID = tkQuanLy.ID,
            ChiTiets = new List<ChiTietDonDat>
            {
                new() { SachID = sachs[19].ID, SoLuongDat = 25, SoLuongDaNhan = 0 },
                new() { SachID = sachs[21].ID, SoLuongDat = 20, SoLuongDaNhan = 0 }
            }
        };

        var ddnDaNhanMotPhan = new DonDatNCC
        {
            MaDon = "DDN-261118-001",
            NgayLap = new DateOnly(2026, 11, 18),
            TrangThai = TrangThai.DonDatNCC.DaNhanMotPhan,
            NgayDuyet = new DateOnly(2026, 11, 18),
            NhaCungCapID = nccs[2].ID,
            NguoiLapID = tkKho1.ID,
            NguoiDuyetID = tkQuanLy.ID,
            ChiTiets = new List<ChiTietDonDat>
            {
                new() { SachID = sachs[25].ID, SoLuongDat = 20, SoLuongDaNhan = 10 },
                new() { SachID = sachs[26].ID, SoLuongDat = 15, SoLuongDaNhan = 15 }
            }
        };

        var ddnDaNhanDu = new DonDatNCC
        {
            MaDon = "DDN-261115-001",
            NgayLap = new DateOnly(2026, 11, 15),
            TrangThai = TrangThai.DonDatNCC.DaNhanDu,
            NgayDuyet = new DateOnly(2026, 11, 15),
            NhaCungCapID = nccs[3].ID,
            NguoiLapID = tkKho1.ID,
            NguoiDuyetID = tkQuanLy.ID,
            ChiTiets = new List<ChiTietDonDat>
            {
                new() { SachID = sachs[0].ID, SoLuongDat = 20, SoLuongDaNhan = 20 }
            }
        };

        db.DonDatNCCs.AddRange(ddnMoiTao, ddnChoDuyet, ddnDaDuyet, ddnBiTuChoi, ddnDaGuiNCC, ddnDaNhanMotPhan, ddnDaNhanDu);
        await db.SaveChangesAsync(cancellationToken);

        // 8. Phiếu nhập (MoiLap, ChoDuyet, BiTuChoi, DaCapNhatTon)
        var pnDaCapNhatTon = new PhieuNhap
        {
            MaPhieu = "PN-261117-001",
            NgayLap = new DateOnly(2026, 11, 17),
            TongTienNhap = 900000,
            TrangThai = TrangThai.PhieuNhap.DaCapNhatTon,
            NgayDuyet = new DateOnly(2026, 11, 17),
            DonDatNCCID = ddnDaNhanDu.ID,
            NguoiLapID = tkKho1.ID,
            NguoiDuyetID = tkQuanLy.ID,
            ChiTiets = new List<ChiTietPhieuNhap>
            {
                new() { SachID = sachs[0].ID, SoLuongThucNhan = 20, DonGiaNhap = 45000, ChietKhau = 0, ThanhTien = 900000 }
            }
        };

        var pnChoDuyet = new PhieuNhap
        {
            MaPhieu = "PN-261125-001",
            NgayLap = new DateOnly(2026, 11, 25),
            TongTienNhap = 850000,
            TrangThai = TrangThai.PhieuNhap.ChoDuyet,
            GhiChuChenhLech = "NCC giao thiếu 2 cuốn do hết hàng đợt 1.",
            DonDatNCCID = ddnDaNhanMotPhan.ID,
            NguoiLapID = tkKho1.ID,
            ChiTiets = new List<ChiTietPhieuNhap>
            {
                new() { SachID = sachs[25].ID, SoLuongThucNhan = 8, DonGiaNhap = 110000, ChietKhau = 30000, ThanhTien = 850000 }
            }
        };

        var pnMoiLap = new PhieuNhap
        {
            MaPhieu = "PN-261126-001",
            NgayLap = new DateOnly(2026, 11, 26),
            TongTienNhap = 1200000,
            TrangThai = TrangThai.PhieuNhap.MoiLap,
            DonDatNCCID = ddnDaGuiNCC.ID,
            NguoiLapID = tkKho2.ID,
            ChiTiets = new List<ChiTietPhieuNhap>
            {
                new() { SachID = sachs[19].ID, SoLuongThucNhan = 20, DonGiaNhap = 60000, ChietKhau = 0, ThanhTien = 1200000 }
            }
        };

        var pnBiTuChoi = new PhieuNhap
        {
            MaPhieu = "PN-261121-001",
            NgayLap = new DateOnly(2026, 11, 21),
            TongTienNhap = 550000,
            TrangThai = TrangThai.PhieuNhap.BiTuChoi,
            NgayDuyet = new DateOnly(2026, 11, 21),
            LyDoTuChoi = "Đơn giá nhập sai so với báo giá đã duyệt.",
            DonDatNCCID = ddnDaNhanMotPhan.ID,
            NguoiLapID = tkKho2.ID,
            NguoiDuyetID = tkQuanLy.ID,
            ChiTiets = new List<ChiTietPhieuNhap>
            {
                new() { SachID = sachs[25].ID, SoLuongThucNhan = 5, DonGiaNhap = 110000, ChietKhau = 0, ThanhTien = 550000 }
            }
        };

        db.PhieuNhaps.AddRange(pnDaCapNhatTon, pnChoDuyet, pnMoiLap, pnBiTuChoi);

        // 9. Đơn đặt sách của khách (đủ 5 trạng thái: MoiLap, DaXacNhan, KhongXacNhan, DaThanhToan, DaHuy)
        // Lưu ý: SoLuongGiu trong TONKHO của sachs[0]=2, sachs[1]=1, sachs[10]=3 khớp chính xác với đơn DaXacNhan!
        var ddsMoiLap = new DonDatSach
        {
            MaDon = "DDS-261126-001",
            TenKhach = "Nguyễn Thị Mai",
            SoDienThoai = "0901234567",
            NgayLap = new DateOnly(2026, 11, 26),
            TrangThai = TrangThai.DonDatSach.MoiLap,
            NguoiLapID = tkThuNgan1.ID,
            ChiTiets = new List<ChiTietDonDatSach>
            {
                new() { SachID = sachs[4].ID, SoLuong = 1 }
            }
        };

        var ddsDaXacNhan = new DonDatSach
        {
            MaDon = "DDS-261125-001",
            TenKhach = "Trần Quốc Bảo",
            SoDienThoai = "0912345678",
            NgayLap = new DateOnly(2026, 11, 25),
            TrangThai = TrangThai.DonDatSach.DaXacNhan,
            NguoiLapID = tkThuNgan1.ID,
            ChiTiets = new List<ChiTietDonDatSach>
            {
                new() { SachID = sachs[0].ID, SoLuong = 2 },
                new() { SachID = sachs[1].ID, SoLuong = 1 },
                new() { SachID = sachs[10].ID, SoLuong = 3 }
            }
        };

        var ddsKhongXacNhan = new DonDatSach
        {
            MaDon = "DDS-261124-001",
            TenKhach = "Lê Hoàng Phúc",
            SoDienThoai = "0923456789",
            NgayLap = new DateOnly(2026, 11, 24),
            TrangThai = TrangThai.DonDatSach.KhongXacNhan,
            NguoiLapID = tkThuNgan1.ID,
            ChiTiets = new List<ChiTietDonDatSach>
            {
                new() { SachID = sachs[34].ID, SoLuong = 12 }
            }
        };

        var ddsDaThanhToan = new DonDatSach
        {
            MaDon = "DDS-261120-001",
            TenKhach = "Võ Minh Thư",
            SoDienThoai = "0934567890",
            NgayLap = ngayMoc,
            TrangThai = TrangThai.DonDatSach.DaThanhToan,
            NguoiLapID = tkThuNgan1.ID,
            ChiTiets = new List<ChiTietDonDatSach>
            {
                new() { SachID = sachs[11].ID, SoLuong = 2 }
            }
        };

        var ddsDaHuy = new DonDatSach
        {
            MaDon = "DDS-261123-001",
            TenKhach = "Đặng Gia Huy",
            SoDienThoai = "0945678901",
            NgayLap = new DateOnly(2026, 11, 23),
            TrangThai = TrangThai.DonDatSach.DaHuy,
            NguoiLapID = tkThuNgan1.ID,
            ChiTiets = new List<ChiTietDonDatSach>
            {
                new() { SachID = sachs[2].ID, SoLuong = 1 }
            }
        };

        db.DonDatSachs.AddRange(ddsMoiLap, ddsDaXacNhan, ddsKhongXacNhan, ddsDaThanhToan, ddsDaHuy);
        await db.SaveChangesAsync(cancellationToken);

        // 10. Hóa đơn (1 bán trực tiếp tiền mặt + 1 bán theo đơn chuyển khoản)
        var hdTrucTiep = new HoaDon
        {
            MaHoaDon = "HD-261120-0001",
            NgayLap = new DateTime(2026, 11, 20, 10, 15, 0),
            TongTien = 172000,
            HinhThucThanhToan = HinhThucThanhToan.TienMat,
            TienKhachDua = 200000,
            TienThua = 28000,
            DonDatSachID = null,
            NguoiLapID = tkThuNgan1.ID,
            ChiTiets = new List<ChiTietHoaDon>
            {
                new() { SachID = sachs[19].ID, SoLuong = 2, DonGia = 86000, ThanhTien = 172000 }
            }
        };

        var hdTheoDon = new HoaDon
        {
            MaHoaDon = "HD-261120-0002",
            NgayLap = new DateTime(2026, 11, 20, 14, 30, 0),
            TongTien = 150000,
            HinhThucThanhToan = HinhThucThanhToan.ChuyenKhoan,
            TienKhachDua = 150000,
            TienThua = 0,
            DonDatSachID = ddsDaThanhToan.ID,
            NguoiLapID = tkThuNgan1.ID,
            ChiTiets = new List<ChiTietHoaDon>
            {
                new() { SachID = sachs[11].ID, SoLuong = 2, DonGia = 75000, ThanhTien = 150000 }
            }
        };

        db.HoaDons.AddRange(hdTrucTiep, hdTheoDon);

        // 11. Phiếu kiểm kê (MoiLap, DaDoiChieu, ChoDuyet, BiTuChoi, DaXuLyChenhLech)
        var pkkMoiLap = new PhieuKiemKe
        {
            MaPhieu = "PKK-261126-001",
            NgayKiemKe = new DateOnly(2026, 11, 26),
            TrangThai = TrangThai.PhieuKiemKe.MoiLap,
            NguoiLapID = tkKho1.ID,
            ChiTiets = new List<ChiTietKiemKe>
            {
                new() { SachID = sachs[25].ID, SoLuongMoc = 31, SoLuongThucDem = 31, ChenhLech = 0 },
                new() { SachID = sachs[26].ID, SoLuongMoc = 18, SoLuongThucDem = 18, ChenhLech = 0 }
            }
        };

        var pkkDaDoiChieu = new PhieuKiemKe
        {
            MaPhieu = "PKK-261125-001",
            NgayKiemKe = new DateOnly(2026, 11, 25),
            TrangThai = TrangThai.PhieuKiemKe.DaDoiChieu,
            NguoiLapID = tkKho1.ID,
            ChiTiets = new List<ChiTietKiemKe>
            {
                new() { SachID = sachs[30].ID, SoLuongMoc = 20, SoLuongThucDem = 19, ChenhLech = -1, GiaiTrinh = "1 cuốn bị rách bìa chuyển sang khu chờ thanh lý." }
            }
        };

        var pkkChoDuyet = new PhieuKiemKe
        {
            MaPhieu = "PKK-261124-001",
            NgayKiemKe = new DateOnly(2026, 11, 24),
            TrangThai = TrangThai.PhieuKiemKe.ChoDuyet,
            NguoiLapID = tkKho2.ID,
            ChiTiets = new List<ChiTietKiemKe>
            {
                new() { SachID = sachs[31].ID, SoLuongMoc = 25, SoLuongThucDem = 24, ChenhLech = -1, GiaiTrinh = "Thất lạc 1 cuốn trên quầy trưng bày." },
                new() { SachID = sachs[32].ID, SoLuongMoc = 16, SoLuongThucDem = 16, ChenhLech = 0 }
            }
        };

        var pkkBiTuChoi = new PhieuKiemKe
        {
            MaPhieu = "PKK-261119-001",
            NgayKiemKe = new DateOnly(2026, 11, 19),
            TrangThai = TrangThai.PhieuKiemKe.BiTuChoi,
            NgayDuyet = new DateOnly(2026, 11, 20),
            LyDoTuChoi = "Có biến động kho sau thời điểm mốc, cần kiểm kê lại.",
            NguoiLapID = tkKho2.ID,
            NguoiDuyetID = tkQuanLy.ID,
            ChiTiets = new List<ChiTietKiemKe>
            {
                new() { SachID = sachs[19].ID, SoLuongMoc = 47, SoLuongThucDem = 46, ChenhLech = -1, GiaiTrinh = "Lệch 1 cuốn." }
            }
        };

        var pkkDaXuLy = new PhieuKiemKe
        {
            MaPhieu = "PKK-261118-001",
            NgayKiemKe = new DateOnly(2026, 11, 18),
            TrangThai = TrangThai.PhieuKiemKe.DaXuLyChenhLech,
            KetQuaXuLy = "Đã điều chỉnh tồn kho theo thực tế kiểm kê.",
            NgayDuyet = new DateOnly(2026, 11, 18),
            NguoiLapID = tkKho1.ID,
            NguoiDuyetID = tkQuanLy.ID,
            ChiTiets = new List<ChiTietKiemKe>
            {
                new() { SachID = sachs[5].ID, SoLuongMoc = 16, SoLuongThucDem = 15, ChenhLech = -1, GiaiTrinh = "Hư hỏng do ẩm mốc." }
            }
        };

        db.PhieuKiemKes.AddRange(pkkMoiLap, pkkDaDoiChieu, pkkChoDuyet, pkkBiTuChoi, pkkDaXuLy);

        // 12. Lịch sử biến động kho (tương ứng Nhap, Ban, DieuChinh)
        db.LichSuBienDongKhos.AddRange(
            new LichSuBienDongKho
            {
                MaBienDong = "BD000001",
                SachID = sachs[0].ID,
                LoaiBienDong = LoaiBienDong.Nhap,
                SoLuongThayDoi = 20,
                TonTruoc = 20,
                TonSau = 40,
                ThoiGian = new DateTime(2026, 11, 17, 15, 0, 0),
                MaChungTu = pnDaCapNhatTon.MaPhieu
            },
            new LichSuBienDongKho
            {
                MaBienDong = "BD000002",
                SachID = sachs[5].ID,
                LoaiBienDong = LoaiBienDong.DieuChinh,
                SoLuongThayDoi = -1,
                TonTruoc = 16,
                TonSau = 15,
                ThoiGian = new DateTime(2026, 11, 18, 17, 30, 0),
                MaChungTu = pkkDaXuLy.MaPhieu
            },
            new LichSuBienDongKho
            {
                MaBienDong = "BD000003",
                SachID = sachs[19].ID,
                LoaiBienDong = LoaiBienDong.Ban,
                SoLuongThayDoi = -2,
                TonTruoc = 47,
                TonSau = 45,
                ThoiGian = new DateTime(2026, 11, 20, 10, 15, 0),
                MaChungTu = hdTrucTiep.MaHoaDon
            },
            new LichSuBienDongKho
            {
                MaBienDong = "BD000004",
                SachID = sachs[11].ID,
                LoaiBienDong = LoaiBienDong.Ban,
                SoLuongThayDoi = -2,
                TonTruoc = 40,
                TonSau = 38,
                ThoiGian = new DateTime(2026, 11, 20, 14, 30, 0),
                MaChungTu = hdTheoDon.MaHoaDon
            }
        );

        await db.SaveChangesAsync(cancellationToken);
    }
}
