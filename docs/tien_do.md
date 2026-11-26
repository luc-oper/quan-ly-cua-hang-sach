# Tiến độ dự án Hệ thống quản lý cửa hàng sách (Nhóm 8)

Cập nhật lần cuối: 26/11/2026

## Đã xong
- **Giai đoạn 1:** Đọc toàn bộ báo cáo `docs/Nhom_8-PTTKHT_11_26.pdf`, phân tích 15 ca sử dụng, 18 bảng, 26 khóa ngoại; chốt 21 quyết định và lưu vào `docs/tom_tat_he_thong.md`.
- **Giai đoạn 2:** Thiết kế kiến trúc 3 tầng, cấu trúc thư mục, phân quyền, API, hệ thống thị giác và wireframe 17 màn hình trong `docs/ke_hoach_kien_truc.md`; đồng bộ đầy đủ trạng thái theo mục 2.2 và quy tắc hủy đơn đặt sách chỉ từ `DaXacNhan`.
- **Hạ tầng:** Khởi tạo Git repository và `.gitignore` cho .NET và Angular; khởi tạo solution `backend/QuanLyCuaHangSach.sln` gồm 4 project (`DAL`, `BLL`, `Api`, `Tests`).
- **Giai đoạn 3 (phần 1):** Cài đặt hằng số (`VaiTro`, `TrangThai`, `LoaiBienDong`, `HinhThucThanhToan`), 11 Entity và 11 Fluent API Configuration cho **Nhóm A** (`THELOAI`, `NHAXUATBAN`, `VITRILUUTRU`, `SACH`, `TONKHO`, `LICHSUBIENDONGKHO`) và **Nhóm B** (`NHACUNGCAP`, `DONDATNCC`, `CHITIETDONDAT`, `PHIEUNHAP`, `CHITIETPHIEUNHAP`).

## Đang làm
- Dừng chờ xác nhận trước khi tiếp tục **Giai đoạn 3 (phần 2)**.

## Còn lại
- **Giai đoạn 3 (phần 2):** Entity và Fluent API Configuration cho Nhóm C (`DONDATSACH`, `CHITIETDONDATSACH`, `HOADON`, `CHITIETHOADON`), Nhóm D (`PHIEUKIEMKE`, `CHITIETKIEMKE`), Nhóm E (`TAIKHOAN`); nối 4 khóa ngoại `NguoiLapID`/`NguoiDuyetID` ở Nhóm B tới `TAIKHOAN` (đủ 26 khóa ngoại); hoàn thiện `AppDbContext`, sinh migration SQL Server và dữ liệu mẫu (`DuLieuMau.cs`).
- **Giai đoạn 4:** 15 lớp điều khiển `XuLy*`, `DichVuTonKho`, controllers, JWT, phân quyền và bộ kiểm thử 3 luồng cập nhật tồn kho.
- **Giai đoạn 5:** Giao diện Angular cho 3 vai trò (17 màn hình).
- **Giai đoạn 6:** Chạy thử toàn bộ, chụp ảnh màn hình từng UC vào `docs/screenshots/` và viết `README.md`.
