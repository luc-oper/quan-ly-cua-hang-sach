# Giai đoạn 2 – Kế hoạch kiến trúc, cấu trúc thư mục, màn hình & wireframe

> Căn cứ: `docs/tom_tat_he_thong.md` (các quyết định đánh số Q1–Q21 tương ứng mục 8).

## 1. Công nghệ

| Tầng | Công nghệ | Ghi chú |
|---|---|---|
| Giao diện | Angular 21 (standalone components, signals) + Angular Material 21 | Stepper (wizard), Tabs, Table, Dialog, Snackbar; font **Be Vietnam Pro** đóng gói cục bộ (`@fontsource`) để chữ có dấu hiển thị đúng, không phụ thuộc mạng |
| API | ASP.NET Core 9 Web API | JWT Bearer, `[Authorize(Roles=…)]`, ProblemDetails cho lỗi |
| Nghiệp vụ | Thư viện lớp C# (`XuLy*`) | Không phụ thuộc HTTP; kiểm thử được độc lập |
| Truy cập dữ liệu | EF Core 9 | SQL Server LocalDB (mặc định, có migration) / SQLite (tùy chọn) |
| Kiểm thử | xUnit + EF Core SQLite in-memory | Dùng SQLite thật (không dùng InMemory provider) để giao dịch và ràng buộc UQ/CHECK có hiệu lực |

## 2. Kiến trúc ba tầng

```mermaid
flowchart LR
  subgraph T1["Tầng giao diện"]
    UI["Angular: GiaoDien* components<br/>(Boundary)"]
    API["ASP.NET Core Controllers<br/>(endpoint mỏng, kiểm tra quyền)"]
  end
  subgraph T2["Tầng logic nghiệp vụ"]
    BLL["XuLy* (Control)<br/>XuLyDangNhap, XuLyBanHang, ..."]
    KHO["DichVuTonKho<br/>(dùng chung cho UC11/13/15)"]
  end
  subgraph T3["Tầng truy cập dữ liệu"]
    DAL["AppDbContext + 18 Entity<br/>(Entity)"]
    DB[("SQL Server / SQLite")]
  end
  UI -- "HTTP/JSON + JWT" --> API --> BLL --> DAL --> DB
  BLL --> KHO --> DAL
```

- **Boundary** = component Angular đặt đúng tên lớp biên (`GiaoDienBanHangComponent` → selector `app-giao-dien-ban-hang`), phương thức component đặt theo báo cáo (`quetMaVach()`, `chonPhuongThucThanhToan()`, `hienThiHoaDon()`…).
- **Control** = lớp C# đặt đúng tên lớp điều khiển, phương thức công khai đặt theo báo cáo (PascalCase theo quy ước C#: `TinhTongTien()`, `XacNhanThanhToan()`, `LuuHoaDon()`, `GiamTon()`…).
- **Entity** = lớp C# đặt đúng tên lớp thực thể, thuộc tính đúng tên cột; tên bảng viết hoa theo mục 2.6 (`TAIKHOAN`, `SACH`…). SQL Server không phân biệt hoa thường nên truy vấn `TaiKhoan` vẫn chạy.
- `DichVuTonKho` là lớp hỗ trợ trong tầng nghiệp vụ, hiện thực các phương thức của thực thể `TonKho` (`tangTon`, `giamTon`, `giuSach`, `giaiPhongGiu`, `dieuChinhTon`) và `LichSuBienDongKho.ghiNhan`. Đây là **nơi duy nhất** được sửa `SoLuongTon`, được gọi từ 3 lớp `XuLyDuyetPhieuNhap`, `XuLyBanHang`, `XuLyDuyetKiemKe` bên trong giao dịch của lớp gọi.
- Lỗi nghiệp vụ ném `LoiNghiepVu(maLoi, thongBao)` → middleware chuyển thành HTTP 400/409 với thông báo tiếng Việt lấy từ biểu đồ tuần tự.
- Giao dịch: `using var tx = await db.Database.BeginTransactionAsync(IsolationLevel.Serializable)`; kiểm tra lại trạng thái chứng từ và tồn bên trong giao dịch (chống duyệt hai lần / bán vượt khả dụng khi hai quầy cùng thao tác). Không thêm cột concurrency vào `TONKHO` (giữ đúng lược đồ); tính nhất quán dựa vào mức cô lập Serializable của giao dịch.

## 3. Cấu trúc thư mục

```
Quản lý cửa hàng sách/
├─ docs/
│  ├─ Nhom_8-PTTKHT_11_26.pdf
│  ├─ tom_tat_he_thong.md
│  ├─ ke_hoach_kien_truc.md          (file này)
│  └─ screenshots/                    (giai đoạn 6)
├─ backend/
│  ├─ QuanLyCuaHangSach.sln
│  ├─ src/
│  │  ├─ QuanLyCuaHangSach.DAL/       ← Tầng truy cập dữ liệu
│  │  │  ├─ Entities/                 TaiKhoan.cs, Sach.cs, TonKho.cs, ... (18 lớp)
│  │  │  ├─ Configurations/           Fluent API: tên bảng, độ dài, UQ, CHECK, FK
│  │  │  ├─ HangSo/                   TrangThai, VaiTro, LoaiBienDong (hằng chuỗi)
│  │  │  ├─ Migrations/               migration SQL Server
│  │  │  ├─ Seed/DuLieuMau.cs         dữ liệu mẫu
│  │  │  └─ AppDbContext.cs
│  │  ├─ QuanLyCuaHangSach.BLL/       ← Tầng logic nghiệp vụ
│  │  │  ├─ XuLy/                     XuLyDangNhap.cs ... XuLyDuyetKiemKe.cs (15 lớp)
│  │  │  ├─ DichVu/                   DichVuTonKho.cs, SinhMaChungTu.cs
│  │  │  ├─ Dto/                      đối tượng vào/ra theo UC
│  │  │  └─ LoiNghiepVu.cs
│  │  └─ QuanLyCuaHangSach.Api/       ← Tầng giao diện (API)
│  │     ├─ Controllers/              DangNhapController, TaiKhoanController, SachController, ...
│  │     ├─ BaoMat/                   JwtService, chính sách vai trò
│  │     ├─ Middleware/               XuLyLoiMiddleware
│  │     ├─ appsettings.json          (không chứa bí mật)
│  │     ├─ appsettings.Example.json  (mẫu chuỗi kết nối + JWT key)
│  │     └─ Program.cs
│  └─ tests/
│     └─ QuanLyCuaHangSach.Tests/     kiểm thử 3 luồng tồn kho + chuyển trạng thái
├─ frontend/                          ← Tầng giao diện (Angular)
│  └─ src/app/
│     ├─ core/                        auth.service, auth.guard, role.guard, jwt.interceptor, api models
│     ├─ shared/                      trang-thai-chip, xac-nhan-dialog, tu-choi-dialog, chon-sach, tien-te pipe
│     ├─ layout/                      khung chính: thanh bên theo vai trò + thanh trên
│     ├─ dang-nhap/                   GiaoDienDangNhap                      (UC01)
│     ├─ trang-chu/                   trang chủ theo vai trò
│     ├─ quan-ly/
│     │  ├─ tai-khoan/                GiaoDienQuanLyTaiKhoan                (UC02)
│     │  └─ phe-duyet/                tab: GiaoDienDuyetDonDat (UC09), GiaoDienDuyetPhieuNhap (UC11), GiaoDienDuyetKiemKe (UC15)
│     ├─ kho/
│     │  ├─ sach/                     tab: GiaoDienTraCuuSach, GiaoDienThemSach, GiaoDienCapNhatSach, GiaoDienViTriLuuTru, GiaoDienNgungKinhDoanh (UC03–07)
│     │  ├─ don-dat-ncc/              GiaoDienDonDatNCC                     (UC08)
│     │  ├─ phieu-nhap/               GiaoDienTiepNhanHang                  (UC10)
│     │  └─ kiem-ke/                  GiaoDienKiemKe                        (UC14)
│     └─ thu-ngan/
│        ├─ tra-cuu/                  dùng lại GiaoDienTraCuuSach           (UC07)
│        ├─ don-dat-sach/             GiaoDienDonDatSach                    (UC12)
│        └─ ban-hang/                 GiaoDienBanHang + mẫu in hóa đơn K80  (UC13)
└─ README.md
```

## 4. Phân quyền

| Vai trò (`VaiTro`) | Menu | Tiền tố API được phép |
|---|---|---|
| NhanVienKho | Trang chủ · Sách & tồn kho · Đơn đặt NCC · Tiếp nhận hàng · Kiểm kê | `/api/sach/*` (ghi), `/api/tra-cuu/*`, `/api/don-dat-ncc/*`, `/api/phieu-nhap/*`, `/api/kiem-ke/*` |
| ThuNgan | Trang chủ · Tra cứu sách · Đơn đặt sách · Bán hàng | `/api/tra-cuu/*`, `/api/don-dat-sach/*`, `/api/ban-hang/*` |
| BanQuanLy | Trang chủ · Tài khoản · Phê duyệt (3 tab) | `/api/tai-khoan/*`, `/api/duyet-don-dat/*`, `/api/duyet-phieu-nhap/*`, `/api/duyet-kiem-ke/*` |

- Máy chủ: mỗi controller gắn `[Authorize(Roles = VaiTro.X)]`; gọi sai vai trò → **403**. Token chứa `sub` (ID), `name`, `role`; mỗi request kiểm tra tài khoản còn `HoatDong` (bị khóa giữa phiên → 401).
- Giao diện: `roleGuard` chặn route, menu dựng theo vai trò, sai vai trò → chuyển về trang chủ của mình.
- Danh mục tra cứu phụ (`/api/danh-muc/the-loai|nxb|nha-cung-cap|vi-tri`): chỉ đọc, mọi vai trò đã đăng nhập.

## 5. API theo ca sử dụng

| UC | Endpoint | Lớp điều khiển → phương thức |
|---|---|---|
| UC01 | `POST /api/dang-nhap` | XuLyDangNhap: DoiChieuTaiKhoan → KiemTraTrangThai → XacDinhQuyen → TaoPhien |
| UC02 | `GET /api/tai-khoan`, `POST /api/tai-khoan`, `PUT /api/tai-khoan/{id}`, `POST /api/tai-khoan/{id}/khoa`, `POST /api/tai-khoan/{id}/mo-khoa` | XuLyTaiKhoan |
| UC03 | `POST /api/sach/kiem-tra-ton-tai`, `POST /api/sach` | XuLyThemSach: TraCuuDauSach, KiemTraDuLieu, PhatSinhMaSach, LuuSach |
| UC04 | `GET /api/sach/{maSach}`, `PUT /api/sach/{maSach}` | XuLyCapNhatSach |
| UC05 | `PUT /api/sach/{maSach}/vi-tri` | XuLyViTriLuuTru |
| UC06 | `POST /api/sach/{maSach}/ngung-kinh-doanh` | XuLyNgungKinhDoanh |
| UC07 | `GET /api/tra-cuu?tuKhoa=&theLoaiId=&nxbId=&khuVuc=&trangThai=&trang=`, `GET /api/tra-cuu/{maSach}` | XuLyTraCuu: TimKiem, XemChiTiet, TinhKhaDung |
| UC08 | `GET/POST /api/don-dat-ncc`, `GET/PUT /api/don-dat-ncc/{id}`, `POST /api/don-dat-ncc/{id}/gui-duyet`, `POST /api/don-dat-ncc/{id}/gui-ncc` | XuLyDonDatNCC |
| UC09 | `GET /api/duyet-don-dat` (ChoDuyet), `GET /{id}`, `POST /{id}/phe-duyet`, `POST /{id}/tu-choi` | XuLyDuyetDonDat |
| UC10 | `GET /api/phieu-nhap/don-co-the-nhan` (`DaGuiNCC`, `DaNhanMotPhan`), `GET/POST /api/phieu-nhap`, `GET/PUT /api/phieu-nhap/{id}`, `POST /{id}/gui-duyet` | XuLyPhieuNhap |
| UC11 | `GET /api/duyet-phieu-nhap`, `GET /{id}`, `POST /{id}/phe-duyet` (→ `DaDuyet` → `DaCapNhatTon`), `POST /{id}/tu-choi` | XuLyDuyetPhieuNhap |
| UC12 | `GET/POST /api/don-dat-sach` (lưu `MoiLap`), `GET /{id}`, `POST /{id}/xac-nhan` (→ `DaXacNhan` / `KhongXacNhan`), `POST /{id}/huy`, `POST /api/don-dat-sach/kiem-tra-kha-dung` | XuLyDonDatSach |
| UC13 | `GET /api/ban-hang/sach?maVach=`, `POST /api/ban-hang/tinh-tien`, `POST /api/ban-hang/thanh-toan` (đơn → `DaThanhToan`), `GET /api/ban-hang/hoa-don/{maHoaDon}` | XuLyBanHang |
| UC14 | `POST /api/kiem-ke` (chụp mốc → `MoiLap`), `GET /api/kiem-ke`, `GET/PUT /api/kiem-ke/{id}` (lưu đối chiếu → `DaDoiChieu`), `POST /{id}/gui-duyet` (→ `ChoDuyet`) | XuLyKiemKe |
| UC15 | `GET /api/duyet-kiem-ke`, `GET /{id}`, `GET /{id}/ra-soat-bien-dong`, `POST /{id}/phe-duyet` (→ `DaDuyet` → `DaXuLyChenhLech`), `POST /{id}/tu-choi` | XuLyDuyetKiemKe |

Từ chối (UC09/11/15): body `{ "lyDo": "..." }`, bắt buộc, 5–255 ký tự.

## 6. Hệ thống thị giác

| Thành phần | Giá trị |
|---|---|
| Màu chính | Xanh lục lam `#0F766E` (teal 700) – thanh bên, nút chính |
| Màu nhấn | Hổ phách `#D97706` – số tiền, cảnh báo |
| Nền / bề mặt | `#F6F8FA` / `#FFFFFF`, bo góc 12px, bóng nhẹ |
| Chữ | `#1E293B`, phụ `#64748B`; font Be Vietnam Pro 14px |
| Chip trạng thái | Xám `#64748B`: `MoiTao`, `MoiLap` · Chàm `#4F46E5`: `DaDoiChieu`, `DaGuiNCC` · Hổ phách `#D97706`: `ChoDuyet` · Xanh dương `#0284C7`: `DaDuyet`, `DaXacNhan`, `DaNhanMotPhan` · Xanh lá `#16A34A`: `HoatDong`, `DangKinhDoanh`, `DaThanhToan` · Lục lam đậm `#0F766E`: `DaNhanDu`, `DaCapNhatTon`, `DaXuLyChenhLech` · Cam đỏ `#EA580C`: `KhongXacNhan` · Đỏ `#DC2626`: `BiTuChoi`, `BiKhoa`, `DaHuy` · Xám đậm `#475569`: `NgungKinhDoanh` |
| Nhãn hiển thị | Mã trạng thái được dịch sang tiếng Việt có dấu (VD: `MoiLap` → "Mới lập", `DaGuiNCC` → "Đã gửi NCC", `DaCapNhatTon` → "Đã cập nhật tồn", `KhongXacNhan` → "Không xác nhận", `DaThanhToan` → "Đã thanh toán", `DaDoiChieu` → "Đã đối chiếu", `DaXuLyChenhLech` → "Đã xử lý chênh lệch") |
| Định dạng | Tiền `125.000 ₫`, ngày `26/11/2026`, giờ `21:45` |

Nguyên tắc (mục 6.4 theo tóm tắt của bạn): mỗi màn hình bám một UC và ghi mã UC ở tiêu đề phụ; menu chỉ hiện chức năng của vai trò; tác vụ nhiều bước (lập đơn NCC, tiếp nhận hàng, bán hàng, kiểm kê) dùng **stepper**; chức năng cùng nhóm gom bằng **tab** thay vì mở cửa sổ mới; hộp thoại chỉ dùng cho xác nhận/nhập lý do; lỗi hiện ngay dưới ô nhập và thông báo nghiệp vụ hiện ở banner/snackbar.

## 7. Danh sách màn hình

| # | Màn hình | Route | Vai trò | UC | Lớp biên |
|---|---|---|---|---|---|
| MH01 | Đăng nhập | `/dang-nhap` | Tất cả | UC01 | GiaoDienDangNhap |
| MH02 | Trang chủ theo vai trò | `/trang-chu` | Tất cả | (sau UC01) | – |
| MH03 | Quản lý tài khoản | `/quan-ly/tai-khoan` | BQL | UC02 | GiaoDienQuanLyTaiKhoan |
| MH04 | Sách & tồn kho – tab Tra cứu | `/kho/sach?tab=tra-cuu` | NV kho | UC07 | GiaoDienTraCuuSach |
| MH05 | – tab Thêm sách mới | `/kho/sach?tab=them` | NV kho | UC03 (`«include»` UC05) | GiaoDienThemSach |
| MH06 | – tab Cập nhật thông tin | `/kho/sach?tab=cap-nhat` | NV kho | UC04 | GiaoDienCapNhatSach |
| MH07 | – tab Vị trí lưu trữ | `/kho/sach?tab=vi-tri` | NV kho | UC05 | GiaoDienViTriLuuTru |
| MH08 | – tab Ngừng kinh doanh | `/kho/sach?tab=ngung` | NV kho | UC06 | GiaoDienNgungKinhDoanh |
| MH09 | Tra cứu sách (Thu ngân) | `/thu-ngan/tra-cuu` | Thu ngân | UC07 | GiaoDienTraCuuSach |
| MH10 | Đơn đặt NCC: danh sách + wizard lập/sửa + chi tiết | `/kho/don-dat-ncc` | NV kho | UC08 | GiaoDienDonDatNCC |
| MH11 | Tiếp nhận hàng: danh sách phiếu + wizard | `/kho/phieu-nhap` | NV kho | UC10 | GiaoDienTiepNhanHang |
| MH12 | Kiểm kê: danh sách phiếu + wizard | `/kho/kiem-ke` | NV kho | UC14 | GiaoDienKiemKe |
| MH13 | Đơn đặt sách của khách | `/thu-ngan/don-dat-sach` | Thu ngân | UC12 | GiaoDienDonDatSach |
| MH14 | Bán hàng tại quầy (wizard) + hóa đơn in | `/thu-ngan/ban-hang` | Thu ngân | UC13 | GiaoDienBanHang |
| MH15 | Phê duyệt – tab Đơn đặt NCC | `/quan-ly/phe-duyet?tab=don-dat` | BQL | UC09 | GiaoDienDuyetDonDat |
| MH16 | – tab Phiếu nhập | `/quan-ly/phe-duyet?tab=phieu-nhap` | BQL | UC11 | GiaoDienDuyetPhieuNhap |
| MH17 | – tab Kiểm kê | `/quan-ly/phe-duyet?tab=kiem-ke` | BQL | UC15 | GiaoDienDuyetKiemKe |

## 8. Wireframe

### Khung chung (sau đăng nhập)

```
┌────────────────┬──────────────────────────────────────────────────────────────┐
│ 📚 NHÀ SÁCH    │  Sách & tồn kho                         🔔  Nguyễn Văn Kho ▾ │
│    NHÓM 8      │  UC03–UC07 · Nhân viên kho                    [Đăng xuất]    │
│────────────────├──────────────────────────────────────────────────────────────┤
│ 🏠 Trang chủ   │                                                              │
│ 📖 Sách & tồn  │                 (nội dung màn hình theo UC)                  │
│ 🧾 Đơn đặt NCC │                                                              │
│ 📦 Tiếp nhận   │                                                              │
│ 📋 Kiểm kê     │                                                              │
│                │                                                              │
│ (menu chỉ gồm  │                                                              │
│ chức năng của  │                                                              │
│ vai trò)       │                                                              │
└────────────────┴──────────────────────────────────────────────────────────────┘
```

### MH01 – Đăng nhập (UC01)

```
┌──────────────────────────────────────────────────────────────────────┐
│   [ảnh minh họa kệ sách]    │        📚 Hệ thống quản lý cửa hàng sách │
│                             │                                          │
│                             │  Tên đăng nhập  [________________]       │
│                             │  Mật khẩu       [____________] 👁        │
│                             │                                          │
│                             │  ┌ ⚠ Sai tên đăng nhập hoặc mật khẩu.  ┐│
│                             │  └   Còn 3 lần thử trước khi bị khóa.  ┘│
│                             │                                          │
│                             │  [        ĐĂNG NHẬP        ]             │
└──────────────────────────────────────────────────────────────────────┘
```
- `nhapThongTin()` kiểm tra rỗng; `guiDangNhap()`; `hienThiThongBao()` cho 2 nhánh lỗi ("Đăng nhập thất bại" / "Tài khoản đã bị khóa. Vui lòng liên hệ Ban Quản lý."); `chuyenGiaoDien(vaiTro)` → `/trang-chu`.

### MH02 – Trang chủ theo vai trò

```
 Xin chào, Trần Thu Ngân 👋   Thứ Năm, 26/11/2026
┌────────────────┐┌────────────────┐┌────────────────┐
│ 🛒 Bán hàng    ││ 📝 Đơn đặt sách ││ 🔎 Tra cứu     │   ← lối tắt tới các UC của vai trò
│ tại quầy       ││ 3 đơn đã xác nhận││ sách & tồn     │
└────────────────┘└────────────────┘└────────────────┘
 Việc cần làm
 • 3 đơn khách Đã xác nhận chờ khách đến nhận   [Xem]
 • 1 đơn khách Mới lập chưa xác nhận            [Xem]
```
- BQL: thẻ đếm số đơn NCC (`ChoDuyet`), phiếu nhập (`ChoDuyet`), phiếu kiểm kê (`ChoDuyet`) → mở tab tương ứng.
- NV kho: đơn NCC đã duyệt cần gửi NCC (`DaDuyet`), đơn đã gửi chờ nhận hàng (`DaGuiNCC`, `DaNhanMotPhan`), phiếu kiểm kê đã đối chiếu chưa gửi duyệt (`DaDoiChieu`), phiếu bị từ chối gần đây (`BiTuChoi`), sách chưa có vị trí.
- Thu ngân: đơn khách `DaXacNhan` chờ thanh toán, đơn khách `MoiLap` chưa xác nhận.
- Chỉ đọc số liệu đã có, không phải chức năng mới.

### MH03 – Quản lý tài khoản (UC02)

```
 Tài khoản & phân quyền                                        [+ Tạo tài khoản]
 🔍 [Tìm theo tên, tên đăng nhập]  Vai trò [Tất cả ▾]  Trạng thái [Tất cả ▾]
┌──────┬─────────────┬─────────────────┬──────────────┬────────────┬──────────┐
│ Mã   │ Tên đăng nhập│ Họ tên          │ Vai trò      │ Trạng thái │          │
├──────┼─────────────┼─────────────────┼──────────────┼────────────┼──────────┤
│ TK001│ quanly      │ Lê Quản Lý      │ Ban Quản lý  │ ●Hoạt động │ ✏️       │
│ TK002│ kho         │ Nguyễn Văn Kho  │ Nhân viên kho│ ●Hoạt động │ ✏️ 🔒    │
│ TK004│ thungan2    │ Phạm Thị B      │ Thu ngân     │ ●Bị khóa   │ ✏️ 🔓    │
└──────┴─────────────┴─────────────────┴──────────────┴────────────┴──────────┘

 Panel bên phải khi Tạo / Sửa:
 ┌ Tạo tài khoản ─────────────────────┐
 │ Tên đăng nhập* [________]  ⚠ đã tồn tại │
 │ Họ tên*        [________]          │
 │ Vai trò*       (•) NV kho ( ) Thu ngân ( ) BQL │
 │ Mật khẩu*      [________] (≥ 6 ký tự) │
 │ (Sửa: "Đặt lại mật khẩu" – tùy chọn)│
 │             [Hủy] [Lưu]             │
 └────────────────────────────────────┘
```
- Khóa/mở khóa qua hộp thoại xác nhận. Nút khóa/đổi vai trò bị ẩn với dòng của chính mình (Q13).

### MH04/MH09 – Tra cứu sách và tồn kho (UC07)

```
 Sách & tồn kho   [ Tra cứu ][ Thêm sách mới ][ Cập nhật ][ Vị trí lưu trữ ][ Ngừng KD ]
 🔍 [Tên sách, tác giả, mã sách, mã vạch____]  Thể loại[▾] NXB[▾] Khu vực[▾] Trạng thái[▾] [Tìm]
┌───────┬──────────────────────────┬──────────────┬─────────┬──────┬────┬──────────┬───────────┐
│Mã sách│ Tên sách                 │ Tác giả      │ Giá bán │ Tồn  │Giữ │ Khả dụng │ Vị trí    │
├───────┼──────────────────────────┼──────────────┼─────────┼──────┼────┼──────────┼───────────┤
│S00001 │ Dế Mèn phiêu lưu ký      │ Tô Hoài      │ 45.000 ₫│  32  │ 2  │   30     │ A-01-03   │ ▸
│S00007 │ Nhà giả kim              │ Paulo Coelho │ 79.000 ₫│   0  │ 0  │   0 ⚠    │ B-02-01   │ ▸
└───────┴──────────────────────────┴──────────────┴─────────┴──────┴────┴──────────┴───────────┘
                                                                  ‹ 1 2 3 › 20 dòng/trang
 Panel chi tiết (khi chọn dòng):
 ┌ S00001 · Dế Mèn phiêu lưu ký ─────── ●Đang kinh doanh ┐
 │ Tác giả: Tô Hoài   Thể loại: Thiếu nhi  NXB: Kim Đồng  │
 │ Năm XB: 2020   Mã vạch: 8935244812345  Giá: 45.000 ₫   │
 │ 📍 Khu A – Dãy 01 – Ngăn 03                            │
 │ Tồn thực tế 32 │ Đang giữ 2 │ Khả dụng 30              │
 └────────────────────────────────────────────────────────┘
 Không có kết quả: "Không có sách phù hợp với tiêu chí tìm kiếm."
```
- Thu ngân dùng cùng component (MH09) nhưng không có các tab còn lại.

### MH05 – Thêm sách mới (UC03 `«include»` UC05)

```
 [ Tra cứu ][▶Thêm sách mới ][ Cập nhật ][ Vị trí ][ Ngừng KD ]
 ① Thông tin sách ─────── ② Thiết lập vị trí lưu trữ (UC05) ─────── ③ Hoàn tất
 ┌──────────────────────────────────────────────────────────────┐
 │ Tên sách*   [_____________________________]                  │
 │ Tác giả*    [______________]   Năm xuất bản* [____]          │
 │ Thể loại*   [▾ chọn]           Nhà xuất bản* [▾ chọn]        │
 │ Giá bán*    [________] ₫       Mã vạch [__________] 📷        │
 │                                (để trống: hệ thống tự sinh)  │
 │ ⚠ Đầu sách đã tồn tại: S00012 – "Tắt đèn" (Ngô Tất Tố, 2019) │
 │                                         [Kiểm tra & lưu ▶]   │
 └──────────────────────────────────────────────────────────────┘
 Bước ②:  Đã tạo mã sách S00051.  Khu vực [A ▾] Dãy kệ [02 ▾] Ngăn kệ [04 ▾]
          [Bỏ qua, thiết lập sau]  [Lưu vị trí ▶]
 Bước ③:  ✅ Đã thêm "..." (S00051) – Vị trí A-02-04.   [Thêm sách khác] [Xem trong tra cứu]
```
- Ghi chú: trong biểu đồ Use Case (Hình 2.4), UC05 là `«include»` của UC03 (không phải `«extend»`), nên giao diện chuyển thẳng sang bước ② sau khi lưu sách; vì biểu đồ tuần tự (Hình 2.23) đặt trong khối `opt` và CSDL cho phép `ViTriLuuTruID` NULL nên vẫn có nút "Bỏ qua, thiết lập sau".

### MH06 – Cập nhật thông tin sách (UC04)

```
 [ Tra cứu ][ Thêm ][▶Cập nhật ][ Vị trí ][ Ngừng KD ]
 Chọn sách: [🔍 gõ mã/tên/mã vạch ...           ▾]   (autocomplete)
 ┌──────────────────────────────────────────────────────────────┐
 │ Mã sách  S00001 (không sửa)    Mã vạch [8935244812345]       │
 │ Tên sách* [Dế Mèn phiêu lưu ký__________]                    │
 │ Tác giả*  [Tô Hoài____]  Năm XB* [2020]                      │
 │ Thể loại* [Thiếu nhi ▾]  NXB* [Kim Đồng ▾]   Giá bán* [45000]│
 │ ⓘ Tồn kho không thay đổi khi cập nhật thông tin.             │
 │                               [Hoàn tác] [Lưu thay đổi]      │
 └──────────────────────────────────────────────────────────────┘
```

### MH07 – Vị trí lưu trữ (UC05)

```
 [ Tra cứu ][ Thêm ][ Cập nhật ][▶Vị trí lưu trữ ][ Ngừng KD ]
 Chọn sách: [🔍 ...▾]          ☐ Chỉ hiện sách chưa có vị trí
 ┌ Vị trí hiện tại ─────────┐    ┌ Vị trí mới ──────────────────────┐
 │ 📍 Khu A – Dãy 01 – Ngăn 03│ ➜ │ Khu vực [▾] Dãy kệ [▾] Ngăn kệ [▾]│
 │ (hoặc "Chưa thiết lập")  │    │ Mã vị trí: B-03-02               │
 └──────────────────────────┘    └──────────────────────────────────┘
 ⓘ Đổi vị trí không làm thay đổi số lượng tồn (Tồn hiện tại: 32).   [Cập nhật vị trí]
```

### MH08 – Ngừng kinh doanh (UC06)

```
 [ Tra cứu ][ Thêm ][ Cập nhật ][ Vị trí ][▶Ngừng KD ]
 Chọn sách: [🔍 ...▾]
 ┌ S00020 · Giáo trình Pascal ───────────── ●Đang kinh doanh ┐
 │ Tồn 5 · Đang giữ 0 · Vị trí C-01-02                         │
 │ ⚠ Sau khi ngừng, sách không thể đặt NCC, đặt trước hay bán │
 │   trực tiếp. Dữ liệu và tồn kho được giữ nguyên.            │
 │                                   [Ngừng kinh doanh]        │
 └─────────────────────────────────────────────────────────────┘
 → Hộp thoại: "Xác nhận ngừng kinh doanh sách S00020?" [Hủy] [Xác nhận]
 Lỗi: "Sách đã ở trạng thái ngừng kinh doanh."
```

### MH10 – Đơn đặt nhà cung cấp (UC08)

```
 Đơn đặt nhà cung cấp                                         [+ Lập đơn mới]
 [ Tất cả ][ Mới tạo ][ Chờ duyệt ][ Đã duyệt ][ Đã gửi NCC ][ Nhận một phần ][ Đã nhận đủ ][ Bị từ chối ]
 🔍 [Mã đơn / NCC]   Từ ngày [__] đến [__]
┌──────────────┬──────────────┬──────────┬─────────┬──────────────┬────────────┐
│ Mã đơn       │ Nhà cung cấp │ Ngày lập │ Số đầu  │ Trạng thái   │            │
│ DDN-261120-01│ NXB Kim Đồng │ 20/11    │ 4 sách  │ ●Chờ duyệt   │ 👁         │
│ DDN-261119-01│ NXB Kim Đồng │ 19/11    │ 3 sách  │ ●Đã duyệt    │ 👁 [Gửi NCC]│
│ DDN-261118-02│ NXB Trẻ      │ 18/11    │ 2 sách  │ ●Mới tạo     │ 👁 ✏️      │
│ DDN-261110-01│ NXB Giáo dục │ 10/11    │ 3 sách  │ ●Bị từ chối  │ 👁         │ → hiện lý do
└──────────────┴──────────────┴──────────┴─────────┴──────────────┴────────────┘

 Wizard Lập/Sửa đơn:
 ① Nhà cung cấp ──── ② Sách & số lượng ──── ③ Xem lại & lưu
 ① [NXB Kim Đồng ▾]  Địa chỉ… SĐT…
 ② [🔍 thêm sách (chỉ sách đang KD) ▾] [+]
    │ S00001 Dế Mèn phiêu lưu ký │ Tồn 32 │ SL đặt [ 50 ] │ 🗑 │
    │ S00003 Kính vạn hoa tập 1  │ Tồn  4 │ SL đặt [ 30 ] │ 🗑 │
 ③ Tóm tắt…   ☑ Gửi Ban Quản lý duyệt ngay
              [Lưu nháp (Mới tạo)]  [Lưu & gửi duyệt]
 Chi tiết đơn: thông tin + bảng SL đặt / SL đã nhận + dòng thời gian trạng thái
               (Mới tạo → Chờ duyệt → Đã duyệt / Bị từ chối → Đã gửi NCC → Nhận hàng)
               + [Gửi duyệt] nếu Mới tạo, + [Gửi đơn tới NCC] nếu Đã duyệt.
```

### MH11 – Tiếp nhận hàng & lập phiếu nhập (UC10)

```
 Tiếp nhận hàng & phiếu nhập                                  [+ Tiếp nhận hàng]
 [ Tất cả ][ Mới lập ][ Chờ duyệt ][ Đã duyệt ][ Đã cập nhật tồn ][ Bị từ chối ]   (bảng danh sách phiếu)

 Wizard:
 ① Chọn đơn đã gửi NCC ─── ② Kiểm nhận từng sách ─── ③ Chênh lệch & xác nhận
 ① ┌──────────────┬──────────────┬──────────────┬──────────────┐
   │ DDN-261115-01│ NXB Kim Đồng │ Đã gửi NCC   │ còn 80 cuốn  │ (•)
   │ DDN-261105-02│ NXB Trẻ      │ Nhận 1 phần  │ còn 20 cuốn  │ ( )
   └──────────────┴──────────────┴──────────────┴──────────────┘
 ② ┌───────┬─────────────────┬─────┬───────┬──────────┬──────────┬──────────┬────────────┐
   │Mã sách│ Tên sách        │ Đặt │Còn nhận│ Thực nhận│ Đơn giá  │ Chiết khấu│ Thành tiền │
   │S00001 │ Dế Mèn...       │ 50  │  50   │ [ 48 ] ⚠ │[32000]   │ [ 50000] │ 1.486.000 ₫│
   │S00003 │ Kính vạn hoa 1  │ 30  │  30   │ [ 30 ]   │[18000]   │ [     0] │   540.000 ₫│
   └───────┴─────────────────┴─────┴───────┴──────────┴──────────┴──────────┴────────────┘
                                                      Tổng tiền nhập: 2.026.000 ₫
 ③ ⚠ Có chênh lệch giao hàng: S00001 thiếu 2 cuốn.
   Ghi chú chênh lệch* [Thiếu 2 cuốn S00001 so với đơn; 1 cuốn rách bìa___]  (gợi ý tự điền)
   ⓘ Phiếu nhập chưa làm thay đổi tồn kho cho đến khi Ban Quản lý phê duyệt.
   [Lưu phiếu (Mới lập)]   [Lưu & gửi duyệt]
```

### MH12 – Kiểm kê (UC14)

```
 Phiếu kiểm kê                                               [+ Lập phiếu kiểm kê]
 [ Tất cả ][ Mới lập ][ Đã đối chiếu ][ Chờ duyệt ][ Đã duyệt ][ Đã xử lý chênh lệch ][ Bị từ chối ]

 Wizard:
 ① Phạm vi & chụp mốc ───── ② Nhập số thực đếm & đối chiếu ───── ③ Chênh lệch & gửi duyệt
 ① Phạm vi: (•) Theo khu vực [A ▾]  ( ) Toàn bộ cửa hàng
    [Chụp số liệu mốc]  → "Đã chụp tồn của 18 đầu sách lúc 26/11/2026 09:12" (trạng thái Mới lập)
 ② 🔍 [lọc]   Đã đếm 12/18 ▓▓▓▓▓▓▓░░░
   ┌───────┬─────────────────┬─────────┬──────────┬──────────┬─────────────────────┐
   │Vị trí │ Sách            │ Số mốc  │ Thực đếm │ Chênh lệch│ Giải trình          │
   │A-01-03│ S00001 Dế Mèn   │   32    │ [ 31 ]   │   −1 🔴   │ [Hỏng 1 cuốn______] │
   │A-01-04│ S00002 Đất rừng │   12    │ [ 12 ]   │    0      │                     │
   │A-02-01│ S00010 Kính vạn │    8    │ [ 9  ]   │   +1 🟢   │ [ ⚠ bắt buộc ]      │
   └───────┴─────────────────┴─────────┴──────────┴──────────┴─────────────────────┘
 ③ Tổng: 18 đầu sách · 2 dòng lệch (thừa 1, thiếu 1)
   ⓘ Phiếu chưa điều chỉnh tồn thực tế. Lỗi: "Còn 6 dòng chưa nhập số thực đếm."
   [Lưu nháp (Mới lập)]  [Lưu đối chiếu (Đã đối chiếu)]  [Gửi duyệt]
```

### MH13 – Đơn đặt sách của khách (UC12)

```
 Đơn đặt sách của khách                                       [+ Tiếp nhận đơn]
 [ Tất cả ][ Mới lập ][ Đã xác nhận ][ Không xác nhận ][ Đã thanh toán ][ Đã hủy ]   🔍 [Mã đơn / tên / SĐT]
┌──────────────┬──────────────┬────────────┬──────────┬──────────────┬─────────────────┐
│ Mã đơn       │ Khách        │ SĐT        │ Ngày lập │ Trạng thái   │                 │
│ DDS-261126-01│ Nguyễn An    │ 0912…      │ 26/11    │ ●Mới lập     │ 👁 [Xác nhận]   │
│ DDS-261125-02│ Trần Bình    │ 0987…      │ 25/11    │ ●Đã xác nhận │ 👁 [Hủy]        │
│ DDS-261124-03│ Lê C         │ 0903…      │ 24/11    │ ●Không xác nhận│ 👁            │
└──────────────┴──────────────┴────────────┴──────────┴──────────────┴─────────────────┘

 Panel Tiếp nhận đơn:
 Tên khách* [________]  SĐT* [__________]   Kênh: (•) Tại quầy ( ) Điện thoại (chỉ để hướng dẫn, không lưu)
 [🔍 thêm sách ▾]
   │ S00001 Dế Mèn │ Khả dụng 30 │ SL [2] ✅ │
   │ S00007 Nhà giả kim │ Khả dụng 0 │ SL [1] ❌ Không đủ │
 ⚠ "Không đáp ứng yêu cầu đặt sách: S00007 chỉ còn 0 cuốn khả dụng." (không lưu bản ghi)
 [Lưu đơn (Mới lập)]  [Lưu & xác nhận giữ sách]
```
- Quy tắc `KhongXacNhan` & hủy đơn: khi lập đơn mới mà không đủ khả dụng thì chỉ thông báo cho khách, **không lưu** bản ghi (theo biểu đồ tuần tự UC12). Khi đơn đã lưu ở `MoiLap` và Thu ngân bấm Xác nhận nhưng lúc đó không còn đủ khả dụng thì đơn chuyển sang `KhongXacNhan` (trạng thái kết thúc, không giữ sách). Đơn **chỉ được hủy từ trạng thái `DaXacNhan`** (đúng Hình 2.19, giải phóng số giữ trong cùng giao dịch).

### MH14 – Bán hàng tại quầy (UC13)

```
 Bán hàng tại quầy
 ① Chọn hàng ─────────── ② Thanh toán ─────────── ③ Hóa đơn
 ① [ Mua trực tiếp ][ Theo đơn đặt trước ]
   Mua trực tiếp:  📷 Quét/nhập mã vạch [______________] ⏎   hoặc [🔍 tìm theo tên ▾]
   ┌────┬──────────────────┬─────────┬─────────┬────────┬────────────┐
   │ #  │ Sách             │ Đơn giá │ SL      │Khả dụng│ Thành tiền │
   │ 1  │ Dế Mèn...        │ 45.000  │ [-] 2 [+]│  30   │  90.000 ₫  │ 🗑
   │ 2  │ Tắt đèn          │ 38.000  │ [-] 1 [+]│  12   │  38.000 ₫  │ 🗑
   └────┴──────────────────┴─────────┴─────────┴────────┴────────────┘
   Theo đơn: [Mã đơn hoặc SĐT ▾] → hiện đơn Đã xác nhận + dòng sách (chỉ đọc)
                                          TỔNG CỘNG: 128.000 ₫   [Thanh toán ▶]
 ② Hình thức: [ 💵 Tiền mặt ][ 🏦 Chuyển khoản ]
   Tiền mặt: Khách đưa [ 200.000 ] [100k][200k][500k][Đủ tiền]  → Tiền thừa: 72.000 ₫
   Chuyển khoản: ☐ Đã nhận được tiền chuyển khoản 128.000 ₫
   [◀ Quay lại]                              [Xác nhận thanh toán]
   Lỗi: "Chưa hoàn tất thanh toán." / "Không thể hoàn tất bán hàng: số lượng khả dụng đã thay đổi."
 ③ ✅ Thanh toán thành công – HD-261126-0001     [🖨 In hóa đơn] [Bán đơn mới]

 Mẫu in K80 (80 mm):
 ┌──────────────────────────┐
 │    NHÀ SÁCH NHÓM 8       │
 │  HÓA ĐƠN BÁN LẺ          │
 │ Số: HD-261126-0001       │
 │ 26/11/2026 21:45 TN: Trần│
 │--------------------------│
 │ Dế Mèn phiêu lưu ký      │
 │  2 x 45.000      90.000  │
 │ Tắt đèn                  │
 │  1 x 38.000      38.000  │
 │--------------------------│
 │ TỔNG CỘNG       128.000  │
 │ Tiền mặt        200.000  │
 │ Tiền thừa        72.000  │
 │   Cảm ơn quý khách!      │
 └──────────────────────────┘
```

### MH15/16/17 – Phê duyệt (UC09, UC11, UC15)

```
 Phê duyệt        [ Đơn đặt NCC (2) ][ Phiếu nhập (1) ][ Kiểm kê (1) ]
┌─────────────────────────────┬───────────────────────────────────────────────────┐
│ Danh sách chờ duyệt         │ DDN-261120-01 · NXB Kim Đồng        ●Chờ duyệt     │
│ ▸ DDN-261120-01  Kim Đồng   │ Người lập: Nguyễn Văn Kho · 20/11/2026            │
│   20/11 · 4 sách            │ ┌───────┬───────────────┬────────┬───────────┐    │
│   DDN-261121-02  NXB Trẻ    │ │S00001 │ Dế Mèn...     │ SL 50  │ Tồn 32    │    │
│   21/11 · 2 sách            │ │S00003 │ Kính vạn hoa 1│ SL 30  │ Tồn 4     │    │
│                             │ └───────┴───────────────┴────────┴───────────┘    │
│                             │ ⓘ Phê duyệt không làm thay đổi tồn kho.           │
│                             │               [✖ Từ chối]   [✔ Phê duyệt]         │
└─────────────────────────────┴───────────────────────────────────────────────────┘
 Hộp thoại Từ chối:  Lý do từ chối* [_____________________] (5–255 ký tự)  [Hủy][Xác nhận từ chối]

 Tab Phiếu nhập (UC11): chi tiết dòng (thực nhận, đơn giá, chiết khấu, thành tiền, tổng),
   so sánh với đơn đặt, ghi chú chênh lệch; cột "Tồn hiện tại → Tồn sau duyệt".
   ⓘ Phê duyệt sẽ chuyển qua Đã duyệt, cộng tồn kho một lần, ghi lịch sử biến động và kết thúc ở Đã cập nhật tồn (trong cùng giao dịch).

 Tab Kiểm kê (UC15):
   Bảng: Sách │ Số mốc │ Thực đếm │ Chênh lệch │ Tồn hiện tại │ Giải trình
   [🔎 Rà soát biến động sau mốc]
     ✅ "Không có biến động kho sau thời điểm mốc 26/11/2026."   → cho phép Phê duyệt (chuyển Đã duyệt → điều chỉnh tồn → kết thúc ở Đã xử lý chênh lệch)
     ⚠ "Có biến động: S00001 tồn hiện tại 30 ≠ số mốc 32 (HD-261127-0003)."
        → nút Phê duyệt chuyển thành [Yêu cầu kiểm kê lại] (phiếu → Bị từ chối, lý do tự điền)
```

## 9. Thông báo lỗi chuẩn (từ biểu đồ tuần tự)

| Mã | Thông báo hiển thị |
|---|---|
| DN_SAI | Sai tên đăng nhập hoặc mật khẩu. |
| DN_KHOA | Tài khoản đã bị khóa. Vui lòng liên hệ Ban Quản lý. |
| TK_TRUNG | Tên đăng nhập đã tồn tại. |
| SACH_TON_TAI | Đầu sách đã tồn tại trong danh mục ({MaSach}). |
| DU_LIEU | Dữ liệu không hợp lệ: {chi tiết theo trường}. |
| VI_TRI | Vị trí lưu trữ không hợp lệ. Vị trí cũ được giữ nguyên. |
| SACH_DA_NGUNG | Sách không hợp lệ hoặc đã ngừng kinh doanh. |
| KHONG_KQ | Không có sách phù hợp với tiêu chí tìm kiếm. |
| TRANG_THAI | Chứng từ không còn ở trạng thái {X}, không thể thực hiện thao tác. |
| KHONG_DU_KD | Không đáp ứng yêu cầu đặt sách: {sách} chỉ còn {n} cuốn khả dụng. |
| KHONG_XAC_NHAN | Không thể xác nhận đơn: số lượng khả dụng đã thay đổi. |
| KHONG_HUY | Chỉ được hủy đơn đang ở trạng thái Đã xác nhận. |
| CHUA_TT | Chưa hoàn tất thanh toán. |
| KHONG_BAN | Không thể hoàn tất bán hàng: số liệu đã thay đổi. |
| GD_LOI | Chưa hoàn tất giao dịch. Dữ liệu đã được hoàn tác, vui lòng thử lại. |
| PHIEU_THIEU | Phiếu thiếu thông tin, không thể gửi duyệt: {chi tiết}. |
| BIEN_DONG | Có biến động kho sau thời điểm mốc, cần kiểm kê lại. |
| LY_DO | Vui lòng nhập lý do từ chối. |

## 10. Kế hoạch các giai đoạn tiếp theo

| GĐ | Nội dung | Sản phẩm kiểm tra được |
|---|---|---|
| 3 | Solution .NET 3 project + test, 18 entity, Fluent config (UQ, CHECK, 26 FK), migration SQL Server, dữ liệu mẫu (≈40 đầu sách, 3+ tài khoản, chứng từ ở mọi trạng thái) | `dotnet ef database update` + truy vấn đếm bảng/khóa ngoại |
| 4 | 15 lớp `XuLy*`, `DichVuTonKho`, controllers, JWT, phân quyền; kiểm thử 3 luồng tồn kho (thành công, hoàn tác khi lỗi, chống duyệt 2 lần, chặn sai vai trò) | `dotnet test` |
| 5 | Angular: khung, đăng nhập, 17 màn hình | `ng build` + chạy thử |
| 6 | Chạy toàn bộ, chụp ảnh `docs/screenshots/UCxx_*.png`, README | ảnh + README |
