# Tiến độ dự án Hệ thống quản lý cửa hàng sách — Mộc Thư (Nhóm 8)

Cập nhật lần cuối: 27/11/2026 — **HOÀN THÀNH TOÀN BỘ 17 MÀN HÌNH MỘC THƯ & 5 QUY TẮC BẢO MẬT**

## Đã xong
- **Giai đoạn 1–4:** Phân tích 15 UC, thiết kế kiến trúc 3 tầng, hoàn tất DAL (18 bảng, 26 FK, 29 CHECK, 16 UNIQUE, migration SQL Server), BLL (15 lớp `XuLy*`, `DichVuTonKho`) và API (13 Controllers, JWT).
- **5 yêu cầu bảo mật bắt buộc:**
  1. MH01 chỉ có ô tên đăng nhập, mật khẩu, nút đăng nhập và ghi chú khóa sau 5 lần sai (**không có** tài khoản mẫu, mật khẩu mẫu hay nút đăng nhập nhanh).
  2. Không có tên đăng nhập/mật khẩu nào trong mã frontend hay comment; mọi đăng nhập gọi `POST /api/dang-nhap`.
  3. Mật khẩu demo khi seed đọc từ cấu hình (`Seed:DemoPassword` / `SEED_DEMO_PASSWORD`), băm bằng `PasswordHasher`, không commit vào git; danh sách tài khoản demo chỉ ghi trong `README.md` mục `Chạy thử`.
  4. `AuthService` lưu JWT trong bộ nhớ + `sessionStorage`, **không dùng `localStorage`**.
  5. `appsettings.json` không chứa khóa ký JWT hay chuỗi kết nối; chỉ đặt giá trị giả trong `appsettings.Example.json`.
  - Xác minh `dotnet test`: **12/12 passed**.
- **Hệ thống thiết kế "Mộc Thư" & Bộ 6 component dùng chung:**
  - Biến CSS tập trung trong `frontend/src/styles.scss` (**0 mã màu hex cứng** trong `frontend/src/app/`), font `Be Vietnam Pro` cục bộ (`@fontsource/be-vietnam-pro`), icon `lucide-angular`.
  - 6 component dùng chung: `AppShell` (sidebar `248px`, topbar `72px`, content padding `28px 32px`), `MtButton` (`primary`, `secondary`, `ghost`, `danger`), `TrangThaiChip`, `SegmentedTabs`, `DataTable`, `StatCard`.
- **Hoàn thành trọn bộ 17 màn hình Mộc Thư (`MH01–MH17`):**
  - Đợt 1 (5 màn hình chính có ảnh đối chiếu `docs/screenshots/*_mocthu.png`): `MH01` Đăng nhập, `MH02` Trang chủ, `MH04` Sách & tồn kho, `MH14` Bán hàng POS & Hóa đơn K80, `MH17` Phê duyệt kiểm kê.
  - Đợt 2 (12 màn hình còn lại): `MH03` Quản lý tài khoản, `MH05` Thêm sách («include» UC05), `MH06` Cập nhật sách, `MH07` Vị trí kệ 3 cấp, `MH08` Ngừng kinh doanh, `MH09` Tra cứu sách Thu ngân, `MH10` Đơn đặt NCC, `MH11` Tiếp nhận hàng, `MH12` Kiểm kê kho, `MH13` Đơn đặt sách khách, `MH15` Phê duyệt đơn đặt NCC, `MH16` Phê duyệt phiếu nhập.
  - Tinh chỉnh `.bo-cuc-hai-cot` (`320px minmax(0, 1fr)`) tránh tràn ngang ở các màn hình phê duyệt.

## Đang làm
- Không còn hạng mục dở dang.

## Còn lại
- Không còn.
