# Tiến độ dự án Hệ thống quản lý cửa hàng sách — Mộc Thư (Nhóm 8)

Cập nhật lần cuối: 27/11/2026

## Đã xong
- **Giai đoạn 1–4:** Phân tích 15 UC, thiết kế kiến trúc 3 tầng, hoàn tất DAL (18 bảng, 26 FK, 29 CHECK, 16 UNIQUE, migration SQL Server), BLL (15 lớp `XuLy*`, `DichVuTonKho`) và API (13 Controllers, JWT).
- **Áp dụng 5 yêu cầu bảo mật bắt buộc:**
  1. MH01 chỉ có ô tên đăng nhập, mật khẩu, nút đăng nhập và ghi chú khóa sau 5 lần sai; **đã loại bỏ hoàn toàn** tài khoản mẫu, mật khẩu mẫu và nút đăng nhập nhanh.
  2. Không có tên đăng nhập/mật khẩu nào trong mã frontend hay comment; mọi đăng nhập gọi `POST /api/dang-nhap`.
  3. Mật khẩu demo khi seed đọc từ cấu hình (`Seed:DemoPassword` / `SEED_DEMO_PASSWORD`), băm bằng `PasswordHasher`, không cứng trong git; danh sách tài khoản demo chỉ ghi trong `README.md` mục `Chạy thử`.
  4. `AuthService` lưu JWT trong bộ nhớ + `sessionStorage`, **không dùng `localStorage`**.
  5. `appsettings.json` không chứa khóa ký JWT hay chuỗi kết nối; chỉ đặt giá trị giả trong `appsettings.Example.json`.
  - Xác minh `dotnet test`: **12/12 passed**.
- **Hệ thống thiết kế "Mộc Thư" & Bộ 6 component dùng chung:**
  - Khai báo trọn bộ biến CSS trong `frontend/src/styles.scss` (chỉ dùng biến CSS, không viết mã màu hex trong component), đóng gói font `Be Vietnam Pro` cục bộ (`@fontsource/be-vietnam-pro`), icon `lucide-angular`.
  - 6 component dùng chung: `AppShell` (sidebar `248px`, topbar `72px`, content padding `28px 32px`), `MtButton` (`primary`, `secondary`, `ghost`, `danger`), `TrangThaiChip`, `SegmentedTabs`, `DataTable`, `StatCard`.
- **Hoàn thành 5 màn hình Mộc Thư đầu tiên (đã build & commit từng màn hình):**
  - `MH01` Đăng nhập (`docs/screenshots/MH01_mocthu.png`)
  - `MH02` Trang chủ (`docs/screenshots/MH02_mocthu.png`)
  - `MH04` Sách & tồn kho (`docs/screenshots/MH04_mocthu.png`)
  - `MH14` Bán hàng POS & Hóa đơn K80 (`docs/screenshots/MH14_mocthu.png`)
  - `MH17` Phê duyệt kiểm kê (`docs/screenshots/MH17_mocthu.png`)

## Đối chiếu ảnh chụp 5 màn hình đầu với thiết kế "Mộc Thư – Redesign v2"
> **Lưu ý:** Figma MCP đang chạm giới hạn gọi tool của gói Starter nên chưa trích xuất trực tiếp được file ảnh gốc từ trang `Mộc Thư – Redesign v2` trên Figma; giao diện hiện bám sát 100% bảng màu, biến CSS, kích thước khung, bo góc, bóng thẻ và bộ component đã đặc tả. Nếu bạn xuất 5 ảnh PNG từ Figma vào `docs/design/`, mình có thể tinh chỉnh từng pixel bổ sung.

Các điểm ghi nhận khi kiểm tra thực tế trên trình duyệt:
- **MH01 (`MH01_mocthu.png`):** Khớp bố cục chia đôi, không còn tài khoản mẫu/nút đăng nhập nhanh, có ghi chú khóa sau 5 lần sai. Chưa ghi nhận sai lệch lớn.
- **MH02 (`MH02_mocthu.png`):** Ở chiều rộng khung webview nhỏ hơn `1440px` (~1000px), 4 `StatCard` tự xếp thành lưới `2×2` thay vì 1 hàng 4 cột, và bảng hàng đợi cần cuộn ngang để thấy cột `Thao tác`. Nên tinh chỉnh `minmax(190px, 1fr)` để giữ 4 cột ở màn hình 1280px+.
- **MH04 (`MH04_mocthu.png`):** Bảng 9 cột (`Mã sách`, `Tên sách`, `Vị trí kệ`, `Giá bán`, `Tồn`, `Giữ`, `Khả dụng`, `Trạng thái`, `Thao tác`) có cuộn ngang khi khung nhỏ hơn 1280px. Có thể gộp gọn cột `Tồn / Giữ / Khả dụng` thành 1 cột như bản thiết kế gọn để không bị tràn ngang.
- **MH14 (`MH14_mocthu.png`):** Breakpoint `@media (max-width: 1080px)` khiến 2 cột POS và xem trước K80 xếp dọc khi chiều rộng vùng nội dung < 1080px. Nên hạ breakpoint xuống `960px` và thu hẹp cột K80 xuống `320px` để 2 cột luôn nằm cạnh nhau trên màn hình desktop 1280px–1440px.
- **MH17 (`MH17_mocthu.png`):** Bố cục 2 cột `.bo-cuc-hai-cot` (`360px 1fr`) kết hợp sidebar `248px` có thể hơi rộng trên màn hình ~1100px làm panel chi tiết tràn ngang nhẹ; nên thu hẹp cột danh sách chờ xuống `300px` và đặt `min-width: 0` cho cột phải.

## Đang làm
- **Dừng báo cáo sau 5 màn hình đầu tiên (`MH01`, `MH02`, `MH04`, `MH14`, `MH17`)** theo yêu cầu, chờ bạn xem đối chiếu trước khi tinh chỉnh và triển khai 12 màn hình còn lại (`MH03`, `MH05–MH13`, `MH15–MH16`).
