# Hệ thống quản lý cửa hàng sách (Nhóm 8 – PTTKHT)

Ứng dụng quản lý nghiệp vụ cửa hàng sách bán lẻ được xây dựng theo báo cáo Phân tích thiết kế hệ thống thông tin (**Nhóm 8**): **15 ca sử dụng (UC01–UC15)**, **18 bảng dữ liệu**, **26 khóa ngoại**, kiến trúc **3 tầng** và phân quyền theo **3 vai trò** (`BanQuanLy`, `NhanVienKho`, `ThuNgan`).

---

## 1. Công nghệ & Kiến trúc 3 tầng

| Tầng | Công nghệ | Thành phần chính |
|---|---|---|
| **Tầng giao diện (UI + API)** | Angular 21 (standalone, signals) + Angular Material 21 + Be Vietnam Pro (`@fontsource`) | 17 màn hình (`MH01–MH17`), `roleGuard`, `jwtInterceptor`, mẫu in hóa đơn **K80** |
| **Tầng giao diện (Web API)** | ASP.NET Core 9 Web API | 13 Controllers gắn `[Authorize(Roles = ...)]`, JWT Bearer, kiểm tra tài khoản còn `HoatDong` trên mỗi request, `XuLyLoiMiddleware` |
| **Tầng logic nghiệp vụ (BLL)** | C# Class Library (.NET 9) | 15 lớp điều khiển `XuLy*`, `DichVuTonKho` (nơi duy nhất sửa `SoLuongTon` & ghi `LichSuBienDongKho`), `SinhMaChungTu`, `LoiNghiepVu` |
| **Tầng truy cập dữ liệu (DAL)** | EF Core 9 | `AppDbContext`, 18 Entity, 18 Fluent API Configuration (26 FK, 29 CHECK, 16 UNIQUE), migration SQL Server & dữ liệu mẫu (`DuLieuMau.cs`) |
| **Kiểm thử tự động** | xUnit + SQLite in-memory + `WebApplicationFactory` | 12 test phủ DAL, 3 luồng cập nhật tồn kho (UC11, UC13, UC15), chuyển trạng thái & phân quyền API |

---

## 2. Cấu trúc thư mục

```text
Quản lý cửa hàng sách/
├─ docs/
│  ├─ Nhom_8-PTTKHT_11_26.pdf       # Báo cáo PTTKHT gốc
│  ├─ tom_tat_he_thong.md           # Phân tích 15 UC, 18 bảng, 21 quyết định
│  ├─ ke_hoach_kien_truc.md         # Kiến trúc 3 tầng, API, thị giác, wireframe 17 màn hình
│  ├─ tien_do.md                    # Nhật ký tiến độ thực hiện
│  └─ screenshots/                  # Ảnh chụp màn hình thực tế theo từng UC
├─ backend/
│  ├─ QuanLyCuaHangSach.sln
│  ├─ src/
│  │  ├─ QuanLyCuaHangSach.DAL/     # Entities, Configurations, HangSo, Migrations, Seed
│  │  ├─ QuanLyCuaHangSach.BLL/     # XuLy (15 lớp), DichVu (DichVuTonKho, SinhMaChungTu), Dto
│  │  └─ QuanLyCuaHangSach.Api/     # Controllers (13), BaoMat (JWT), Middleware, Program.cs
│  └─ tests/
│     └─ QuanLyCuaHangSach.Tests/   # Kiểm thử tự động DAL, BLL và API
├─ frontend/                        # Ứng dụng Angular 21 (17 màn hình)
└─ README.md
```

---

## 3. Yêu cầu môi trường

- **.NET 9 SDK** (`9.0+`) và `dotnet-ef` (`9.0+`)
- **Node.js 22+** và **npm 10+** (Angular CLI 21)
- **SQL Server LocalDB** (mặc định) hoặc dùng **SQLite** không cần cài đặt thêm dịch vụ CSDL

---

## 4. Chạy thử

### Bước 1: Cấu hình bí mật cục bộ (không commit vào Git)
Dùng `dotnet user-secrets` (khuyến nghị) hoặc biến môi trường theo mẫu tại `backend/src/QuanLyCuaHangSach.Api/appsettings.Example.json`:

```powershell
cd backend\src\QuanLyCuaHangSach.Api
dotnet user-secrets init
dotnet user-secrets set "Jwt:Key" "CHUOI_BI_MAT_TOI_THIEU_32_KY_TU_CUA_BAN"
dotnet user-secrets set "Seed:DemoPassword" "MAT_KHAU_DEMO_CUA_BAN"
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Server=(localdb)\mssqllocaldb;Database=QuanLyCuaHangSach;Trusted_Connection=True;TrustServerCertificate=True;"
```

### Bước 2: Chạy Backend API (`http://localhost:5000`)

#### Cách A – Dùng SQL Server LocalDB (mặc định, có migration EF Core)
```powershell
dotnet ef database update --project backend\src\QuanLyCuaHangSach.DAL
dotnet run --project backend\src\QuanLyCuaHangSach.Api --urls http://localhost:5000
```

#### Cách B – Dùng SQLite (chạy nhanh không cần SQL Server)
```powershell
$env:DatabaseProvider="Sqlite"
$env:JWT_KEY="CHUOI_BI_MAT_TOI_THIEU_32_KY_TU_CUA_BAN"
$env:SEED_DEMO_PASSWORD="MAT_KHAU_DEMO_CUA_BAN"
$env:ASPNETCORE_URLS="http://localhost:5000"
dotnet run --project backend\src\QuanLyCuaHangSach.Api
```

> Khi khởi động lần đầu (nếu đã đặt `Seed:DemoPassword` hoặc `SEED_DEMO_PASSWORD`), hệ thống tự tạo lược đồ và nạp **dữ liệu mẫu** (`DuLieuMau.cs`) với mật khẩu được băm bằng `PasswordHasher` (PBKDF2).

### Bước 3: Chạy Frontend Angular (`http://localhost:4200`)

```powershell
cd frontend
npm install
npm start
```

Mở trình duyệt tại **http://localhost:4200** (dev server tự động proxy mọi yêu cầu `/api/*` sang `http://localhost:5000`).

### Tài khoản demo (chỉ dùng khi chạy thử với mật khẩu đã đặt trong `Seed:DemoPassword`)

| Tên đăng nhập | Vai trò | Trạng thái | Chức năng chính |
|---|---|---|---|
| `quanly` | Ban Quản lý (`BanQuanLy`) | Hoạt động | UC02 Quản lý tài khoản · UC09/UC11/UC15 Phê duyệt (3 tab) |
| `kho1` | Nhân viên kho (`NhanVienKho`) | Hoạt động | UC03–UC07 Sách & tồn kho · UC08 Đơn đặt NCC · UC10 Tiếp nhận · UC14 Kiểm kê |
| `kho2` | Nhân viên kho (`NhanVienKho`) | Hoạt động | Dùng để thử nghiệm phân quyền / khóa tài khoản giữa phiên |
| `thungan1` | Thu ngân (`ThuNgan`) | Hoạt động | UC07 Tra cứu · UC12 Đơn đặt sách · UC13 Bán hàng POS & in K80 |
| `thungan2` | Thu ngân (`ThuNgan`) | **Bị khóa** | Dùng để kiểm thử đăng nhập tài khoản bị khóa (UC01) và mở khóa (UC02) |

---

## 6. Kiểm thử tự động & biên dịch

```powershell
# Chạy toàn bộ 12 unit test & API integration test (DAL, 3 luồng tồn kho, phân quyền 401/403)
dotnet test backend\QuanLyCuaHangSach.sln

# Biên dịch bản production cho Frontend Angular
cd frontend
npm run build
```

---

## 7. Ảnh chụp màn hình kiểm chứng (`docs/screenshots/`)

Thư mục `docs/screenshots/` lưu ảnh chụp thực tế các màn hình chính của 3 vai trò khi chạy thử toàn bộ hệ thống (`UC01` Đăng nhập, `MH02` Trang chủ, `UC02` Tài khoản, `UC03–UC07` Sách & tồn kho, `UC08` Đơn đặt NCC, `UC10` Tiếp nhận hàng, `UC12` Đơn đặt sách, `UC13` Bán hàng & Hóa đơn K80, `UC14` Kiểm kê, `UC09/UC11/UC15` Phê duyệt).
