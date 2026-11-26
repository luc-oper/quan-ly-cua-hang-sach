# Tóm tắt hệ thống & các quyết định đã chốt

> Nguồn: `docs/Nhom_8-PTTKHT_11_26.pdf` (Nhóm 8, PTTKHT). File này là tài liệu tham chiếu chính cho việc cài đặt từ giai đoạn 2. Chỉ mở lại PDF khi cần chi tiết một ca sử dụng (biểu đồ tuần tự/hoạt động trang 35–85).
> Ngày chốt: 26/11/2026.

## 1. Phạm vi

- **Trong phạm vi:** (1) Danh mục sách & vị trí kệ, (2) Nhập hàng từ NXB, (3) Bán lẻ tại quầy POS, (4) Kho & kiểm kê.
- **Ngoài phạm vi:** khách hàng thân thiết/tích điểm, báo cáo thống kê chuyên sâu, bán sỉ, bán online, công nợ, kế toán, nhân sự, giao hàng.
- Tác nhân hệ thống: **Nhân viên kho** (gồm thủ kho), **Thu ngân**, **Ban Quản lý**. NXB và khách hàng không thao tác phần mềm.
- Mỗi đầu sách có **một** vị trí lưu trữ chính (khu vực – dãy kệ – ngăn kệ); tồn kho quản lý **tổng** theo mã sách.

## 2. Ca sử dụng

| Mã | Ca sử dụng | Tác nhân | Lớp biên | Lớp điều khiển | Thực thể |
|---|---|---|---|---|---|
| UC01 | Đăng nhập hệ thống | Cả 3 | GiaoDienDangNhap | XuLyDangNhap | TaiKhoan |
| UC02 | Quản lý tài khoản và phân quyền | BQL | GiaoDienQuanLyTaiKhoan | XuLyTaiKhoan | TaiKhoan |
| UC03 | Thêm sách mới | NV kho | GiaoDienThemSach | XuLyThemSach | Sach |
| UC04 | Cập nhật thông tin sách | NV kho | GiaoDienCapNhatSach | XuLyCapNhatSach | Sach |
| UC05 | Thiết lập / thay đổi vị trí lưu trữ | NV kho | GiaoDienViTriLuuTru | XuLyViTriLuuTru | ViTriLuuTru, Sach |
| UC06 | Ngừng kinh doanh sách | NV kho | GiaoDienNgungKinhDoanh | XuLyNgungKinhDoanh | Sach |
| UC07 | Tra cứu sách và tồn kho | NV kho, Thu ngân | GiaoDienTraCuuSach | XuLyTraCuu | Sach |
| UC08 | Lập và theo dõi đơn đặt NCC | NV kho | GiaoDienDonDatNCC | XuLyDonDatNCC | DonDatNCC, ChiTietDonDat |
| UC09 | Phê duyệt đơn đặt NCC | BQL | GiaoDienDuyetDonDat | XuLyDuyetDonDat | DonDatNCC, ChiTietDonDat |
| UC10 | Tiếp nhận và lập phiếu nhập | NV kho | GiaoDienTiepNhanHang | XuLyPhieuNhap | PhieuNhap, ChiTietPhieuNhap |
| UC11 | Phê duyệt phiếu nhập | BQL | GiaoDienDuyetPhieuNhap | XuLyDuyetPhieuNhap | PhieuNhap, ChiTietPhieuNhap, TonKho, LichSuBienDongKho |
| UC12 | Tiếp nhận và xử lý đơn đặt sách của khách | Thu ngân | GiaoDienDonDatSach | XuLyDonDatSach | DonDatSach, ChiTietDonDatSach, TonKho |
| UC13 | Bán sách và thanh toán tại quầy | Thu ngân | GiaoDienBanHang | XuLyBanHang | DonDatSach, HoaDon, ChiTietHoaDon, TonKho, LichSuBienDongKho |
| UC14 | Lập phiếu kiểm kê và đối chiếu tồn | NV kho | GiaoDienKiemKe | XuLyKiemKe | PhieuKiemKe, ChiTietKiemKe, TonKho |
| UC15 | Phê duyệt xử lý chênh lệch kiểm kê | BQL | GiaoDienDuyetKiemKe | XuLyDuyetKiemKe | PhieuKiemKe, ChiTietKiemKe, TonKho, LichSuBienDongKho |

### Phương thức lớp điều khiển (Bảng 2.16–2.30)

| Lớp | Phương thức |
|---|---|
| XuLyDangNhap | doiChieuTaiKhoan(ten, mk), kiemTraTrangThai(), xacDinhQuyen(), taoPhien() |
| XuLyTaiKhoan | kiemTraTrungTenDangNhap(), taoTaiKhoan(), capNhatVaiTro(vaiTro), khoaMoKhoa() |
| XuLyThemSach | traCuuDauSach(), kiemTraDuLieu(), phatSinhMaSach(), luuSach() |
| XuLyCapNhatSach | truyVanSach(maSach), kiemTraDuLieu(), luuThongTin() |
| XuLyViTriLuuTru | truyVanSach(maSach), kiemTraViTri(), capNhatViTriChinh() |
| XuLyNgungKinhDoanh | truyVanSach(maSach), kiemTraTrangThai(), doiTrangThaiNgung() |
| XuLyTraCuu | timKiem(tieuChi), xemChiTiet(maSach), tinhKhaDung(maSach) |
| XuLyDonDatNCC | kiemTraDuLieu(), luuDon(), guiDuyet(), traCuuTrangThai() |
| XuLyDuyetDonDat | kiemTraChoDuyet(), pheDuyet(), tuChoi(lyDo) |
| XuLyPhieuNhap | doiChieuDonDat(), ghiNhanChenhLech(), lapPhieu(), guiDuyet() |
| XuLyDuyetPhieuNhap | kiemTraChoDuyet(), pheDuyet(), tuChoi(lyDo), capNhatTonVaLichSu() |
| XuLyDonDatSach | kiemTraKhaDung(), luuDon(), xacNhanVaGiuSach(), huyDon() |
| XuLyBanHang | tinhTongTien(), xacNhanThanhToan(), luuHoaDon(), giamTon(), inHoaDon() |
| XuLyKiemKe | chupSoLieuMoc(), nhapSoThucDem(), tinhChenhLech(), guiDuyet() |
| XuLyDuyetKiemKe | raSoatBienDong(), pheDuyet(), tuChoi(lyDo), dieuChinhTon() |

Phương thức thực thể: TonKho: soLuongKhaDung(), tangTon(), giamTon(), giuSach(), giaiPhongGiu(), dieuChinhTon(); LichSuBienDongKho: ghiNhan(); HoaDon: tinhTongTien(), tinhTienThua(); ChiTietPhieuNhap/ChiTietHoaDon: tinhThanhTien(); ChiTietKiemKe: tinhChenhLech().

## 3. Luồng chính / thay thế của từng ca

- **UC01:** nhập tên đăng nhập + mật khẩu → tra cứu tài khoản. Alt: sai tên/mật khẩu → "Đăng nhập thất bại"; tài khoản bị khóa → "Từ chối truy cập / Tài khoản bị khóa"; hợp lệ → xác định vai trò, tạo phiên, hiển thị giao diện theo quyền.
- **UC02:** 4 nhánh: tạo mới (kiểm tra trùng tên đăng nhập), cập nhật thông tin/phân quyền, khóa, mở khóa; mỗi nhánh kiểm tra dữ liệu/trạng thái trước khi lưu. Lỗi: trùng tên, dữ liệu không hợp lệ, trạng thái không phù hợp.
- **UC03:** nhập tên, tác giả, thể loại, NXB, năm XB, giá bán → đầu sách đã tồn tại? → dữ liệu hợp lệ? → phát sinh mã sách, lưu → thiết lập vị trí lưu trữ (UC05): trong biểu đồ Use Case (Hình 2.4) là `«include»` (không phải `«extend»`), còn trong biểu đồ tuần tự (Hình 2.23) đặt trong khối `opt` và CSDL cho phép `ViTriLuuTruID` NULL nên giao diện dẫn thẳng sang bước thiết lập vị trí nhưng vẫn cho phép bỏ qua để thiết lập sau ở UC05. Không đổi tồn.
- **UC04:** tra cứu, chọn sách → hiển thị thông tin hiện tại → sửa (không sửa mã sách) → hợp lệ thì lưu, không thì báo lỗi và giữ thông tin cũ.
- **UC05:** chọn sách → hiển thị vị trí hiện tại → nhập vị trí mới → hợp lệ thì cập nhật, không thì báo lỗi, giữ vị trí cũ. Tồn không đổi.
- **UC06:** tìm, chọn sách → hiển thị trạng thái → xác nhận → nếu đang kinh doanh thì đổi sang NgungKinhDoanh; nếu không hợp lệ/đã ngừng thì báo lỗi.
- **UC07:** nhập tiêu chí → danh sách; rỗng thì "Không có kết quả phù hợp"; opt: xem chi tiết, tồn thực tế/khả dụng, vị trí. Chỉ đọc.
- **UC08:** 3 nhánh: lập đơn (NCC + sách + số lượng, kiểm tra, lưu `MoiTao`, opt gửi `ChoDuyet` ngay); sửa đơn (chỉ khi `MoiTao`); theo dõi trạng thái và gửi đơn đã duyệt tới nhà cung cấp (`DaDuyet` → `DaGuiNCC`).
- **UC09:** danh sách đơn `ChoDuyet` → chi tiết → duyệt (`DaDuyet`) / từ chối (`BiTuChoi`, có lý do); luôn kiểm tra còn `ChoDuyet`. Tồn không đổi.
- **UC10:** chọn đơn ở trạng thái `DaGuiNCC` hoặc `DaNhanMotPhan` → loop kiểm nhận từng sách (đối chiếu, nhập số thực nhận, đơn giá, chiết khấu, ghi chênh lệch) → lập phiếu `MoiLap` → opt gửi `ChoDuyet` (thiếu thông tin thì không gửi được). Tồn chưa tăng.
- **UC11:** chi tiết phiếu `ChoDuyet` → duyệt: kiểm tra còn `ChoDuyet`, trong một giao dịch: chuyển `DaDuyet` → cộng tồn + ghi lịch sử (+ cập nhật số đã nhận của đơn NCC) → kết thúc ở `DaCapNhatTon`; lỗi thì hoàn tác, "Không thể phê duyệt". Từ chối: lưu lý do, `BiTuChoi`, tồn không đổi.
- **UC12:** 3 nhánh: lập đơn (kiểm tra khả dụng; không đủ → "Không đáp ứng yêu cầu đặt sách", **không** lưu bản ghi; đủ → lưu `MoiLap`; opt xác nhận → kiểm tra lại khả dụng → `DaXacNhan` + giữ sách, nếu lúc xác nhận không còn đủ khả dụng → chuyển `KhongXacNhan` và báo "Không thể xác nhận đơn"); hủy đơn (**chỉ từ `DaXacNhan`** → `DaHuy`, giải phóng giữ cùng giao dịch; đơn ở trạng thái khác → "Không thể hủy"); theo dõi.
- **UC13:** mua trực tiếp (nhập/quét sách + số lượng, kiểm tra khả dụng) hoặc theo đơn `DaXacNhan` → tính tổng → chọn tiền mặt/chuyển khoản → xác nhận đã nhận tiền → kiểm tra lại trạng thái & số lượng → một giao dịch: lập hóa đơn, trừ tồn, chuyển đơn sang `DaThanhToan`, giải phóng giữ, ghi lịch sử → hiển thị/in hóa đơn. Lỗi: "Không thể bán", "Chưa hoàn tất thanh toán", "Không thể hoàn tất bán hàng" (số liệu đã đổi), "Chưa hoàn tất giao dịch" (lưu lỗi).
- **UC14:** tạo phiếu `MoiLap` và chụp số liệu mốc → loop nhập số thực đếm → tính chênh lệch → kiểm tra đầy đủ và lưu thành `DaDoiChieu` → opt gửi `ChoDuyet`.
- **UC15:** danh sách phiếu `ChoDuyet` → chi tiết chênh lệch → kiểm tra biến động sau mốc → duyệt: kiểm tra lại trạng thái và biến động; không có biến động → một giao dịch: chuyển `DaDuyet` → điều chỉnh tồn + ghi lịch sử → kết thúc ở `DaXuLyChenhLech` ("Phiếu đã duyệt, tồn kho đã điều chỉnh"); có biến động → `BiTuChoi`, "Yêu cầu kiểm tra lại số liệu kiểm kê". Từ chối: lưu lý do, `BiTuChoi`.

## 4. Trạng thái (đồng bộ biểu đồ trạng thái mục 2.2 và CSDL mục 2.6)

| Chứng từ | Cột | Giá trị | Chuyển tiếp hợp lệ |
|---|---|---|---|
| TaiKhoan | TrangThai | HoatDong, BiKhoa | HoatDong ↔ BiKhoa |
| Sach | TrangThaiKinhDoanh | DangKinhDoanh, NgungKinhDoanh | DangKinhDoanh → NgungKinhDoanh (một chiều) |
| DonDatNCC | TrangThai | MoiTao, ChoDuyet, DaDuyet, BiTuChoi, DaGuiNCC, DaNhanMotPhan, DaNhanDu | MoiTao→ChoDuyet; ChoDuyet→DaDuyet/BiTuChoi; DaDuyet→DaGuiNCC; DaGuiNCC→DaNhanMotPhan/DaNhanDu; DaNhanMotPhan→DaNhanDu |
| PhieuNhap | TrangThai | MoiLap, ChoDuyet, DaDuyet, BiTuChoi, DaCapNhatTon | MoiLap→ChoDuyet; ChoDuyet→DaDuyet→DaCapNhatTon (cùng giao dịch); ChoDuyet→BiTuChoi |
| DonDatSach | TrangThai | MoiLap, DaXacNhan, KhongXacNhan, DaThanhToan, DaHuy | MoiLap→DaXacNhan/KhongXacNhan; DaXacNhan→DaThanhToan/DaHuy |
| PhieuKiemKe | TrangThai | MoiLap, DaDoiChieu, ChoDuyet, DaDuyet, BiTuChoi, DaXuLyChenhLech | MoiLap→DaDoiChieu→ChoDuyet; ChoDuyet→DaDuyet→DaXuLyChenhLech (cùng giao dịch); ChoDuyet→BiTuChoi |

Trạng thái kết thúc: `BiTuChoi`, `DaNhanDu`, `DaCapNhatTon`, `KhongXacNhan`, `DaThanhToan`, `DaHuy`, `DaXuLyChenhLech`.

## 5. Quy tắc tồn kho

- `TonKho`: `SoLuongTon` (thực tế), `SoLuongGiu` (giữ cho đơn khách đã xác nhận). **Khả dụng = Tồn − Giữ.**
- `SoLuongTon` chỉ thay đổi tại 3 điểm, mỗi điểm trong **một giao dịch**, mỗi dòng sách thay đổi ghi một dòng `LichSuBienDongKho`:
  1. UC11 duyệt phiếu nhập → `LoaiBienDong = Nhap`, cộng tồn.
  2. UC13 thanh toán thành công → `Ban`, trừ tồn.
  3. UC15 duyệt chênh lệch → `DieuChinh`, cộng/trừ theo `ChenhLech` (bỏ qua dòng chênh lệch 0).
- `SoLuongGiu` thay đổi khi xác nhận/hủy đơn khách (UC12) và khi thanh toán đơn (UC13); không ghi lịch sử.
- Khi thêm sách mới (UC03) tạo một dòng `TonKho` (0, 0) – không phải biến động tồn.

## 6. Lược đồ CSDL (mục 2.6 – giữ nguyên tên)

Mỗi bảng có `ID INTEGER PK`. Cột không ghi "NULL" là NOT NULL.

| Bảng | Cột |
|---|---|
| TAIKHOAN | MaTaiKhoan VARCHAR(20) UQ; TenDangNhap VARCHAR(50) UQ; MatKhauMaHoa VARCHAR(255); HoTen VARCHAR(100); VaiTro VARCHAR(20) {NhanVienKho, ThuNgan, BanQuanLy}; TrangThai VARCHAR(20) {HoatDong, BiKhoa}; SoLanSaiMatKhau INTEGER |
| THELOAI | MaTheLoai VARCHAR(20) UQ; TenTheLoai VARCHAR(100) |
| NHAXUATBAN | MaNXB VARCHAR(20) UQ; TenNXB VARCHAR(150) |
| VITRILUUTRU | MaViTri VARCHAR(20) UQ; KhuVuc VARCHAR(30); DayKe VARCHAR(30); NganKe VARCHAR(30) |
| SACH | MaSach VARCHAR(20) UQ; MaVach VARCHAR(30) UQ; TenSach VARCHAR(255); TacGia VARCHAR(150); NamXuatBan INTEGER; GiaBan DECIMAL(12,2); TrangThaiKinhDoanh VARCHAR(20); TheLoaiID FK; NhaXuatBanID FK; ViTriLuuTruID FK NULL |
| TONKHO | SachID FK UQ; SoLuongTon INTEGER; SoLuongGiu INTEGER; NgayCapNhat TIMESTAMP |
| LICHSUBIENDONGKHO | MaBienDong VARCHAR(20) UQ; SachID FK; LoaiBienDong VARCHAR(20) {Nhap, Ban, DieuChinh}; SoLuongThayDoi INTEGER; TonTruoc INTEGER; TonSau INTEGER; ThoiGian TIMESTAMP; MaChungTu VARCHAR(30) (không FK) |
| NHACUNGCAP | MaNCC VARCHAR(20) UQ; TenNCC VARCHAR(150); DiaChi VARCHAR(255); SoDienThoai VARCHAR(20) |
| DONDATNCC | MaDon VARCHAR(20) UQ; NgayLap DATE; TrangThai VARCHAR(20) {MoiTao, ChoDuyet, DaDuyet, BiTuChoi, DaGuiNCC, DaNhanMotPhan, DaNhanDu}; NgayDuyet DATE NULL; LyDoTuChoi VARCHAR(255) NULL; NhaCungCapID FK; NguoiLapID FK; NguoiDuyetID FK NULL |
| CHITIETDONDAT | DonDatNCCID FK; SachID FK; SoLuongDat INTEGER; SoLuongDaNhan INTEGER |
| PHIEUNHAP | MaPhieu VARCHAR(20) UQ; NgayLap DATE; TongTienNhap DECIMAL(15,2); TrangThai VARCHAR(20) {MoiLap, ChoDuyet, DaDuyet, BiTuChoi, DaCapNhatTon}; GhiChuChenhLech VARCHAR(255) NULL; NgayDuyet DATE NULL; LyDoTuChoi VARCHAR(255) NULL; DonDatNCCID FK; NguoiLapID FK; NguoiDuyetID FK NULL |
| CHITIETPHIEUNHAP | PhieuNhapID FK; SachID FK; SoLuongThucNhan INTEGER; DonGiaNhap DECIMAL(12,2); ChietKhau DECIMAL(12,2); ThanhTien DECIMAL(15,2) |
| DONDATSACH | MaDon VARCHAR(20) UQ; TenKhach VARCHAR(100); SoDienThoai VARCHAR(20); NgayLap DATE; TrangThai VARCHAR(20) {MoiLap, DaXacNhan, KhongXacNhan, DaThanhToan, DaHuy}; NguoiLapID FK |
| CHITIETDONDATSACH | DonDatSachID FK; SachID FK; SoLuong INTEGER |
| HOADON | MaHoaDon VARCHAR(20) UQ; NgayLap TIMESTAMP; TongTien DECIMAL(15,2); HinhThucThanhToan VARCHAR(20) {TienMat, ChuyenKhoan}; TienKhachDua DECIMAL(15,2); TienThua DECIMAL(15,2); DonDatSachID FK UQ NULL; NguoiLapID FK |
| CHITIETHOADON | HoaDonID FK; SachID FK; SoLuong INTEGER; DonGia DECIMAL(12,2); ThanhTien DECIMAL(15,2) |
| PHIEUKIEMKE | MaPhieu VARCHAR(20) UQ; NgayKiemKe DATE; TrangThai VARCHAR(20) {MoiLap, DaDoiChieu, ChoDuyet, DaDuyet, BiTuChoi, DaXuLyChenhLech}; KetQuaXuLy VARCHAR(255) NULL; NgayDuyet DATE NULL; LyDoTuChoi VARCHAR(255) NULL; NguoiLapID FK; NguoiDuyetID FK NULL |
| CHITIETKIEMKE | PhieuKiemKeID FK; SachID FK; SoLuongMoc INTEGER; SoLuongThucDem INTEGER; ChenhLech INTEGER (= thực đếm − mốc); GiaiTrinh VARCHAR(255) NULL |

26 khóa ngoại (Bảng 2.32): SACH×3, TONKHO×1, LICHSUBIENDONGKHO×1, DONDATNCC×3 (NCC, NguoiLap, NguoiDuyet), CHITIETDONDAT×2, PHIEUNHAP×3, CHITIETPHIEUNHAP×2, DONDATSACH×1, CHITIETDONDATSACH×2, HOADON×2, CHITIETHOADON×2, PHIEUKIEMKE×2, CHITIETKIEMKE×2. Các cột trạng thái có ràng buộc CHECK.

## 7. Mâu thuẫn trong báo cáo và cách xử lý (đã cập nhật)

| # | Mâu thuẫn | Xử lý |
|---|---|---|
| M1 | Hình 2.17 có "Đã gửi nhà cung cấp" | **Bổ sung `DaGuiNCC`** vào ràng buộc `DONDATNCC.TrangThai`; NV kho chuyển `DaDuyet` → `DaGuiNCC` trong UC08 trước khi tiếp nhận hàng (UC10) |
| M2 | Hình 2.18 có "Đã cập nhật tồn kho" sau "Đã duyệt" | **Bổ sung `DaCapNhatTon`** vào `PHIEUNHAP.TrangThai`; giao dịch phê duyệt UC11 chuyển qua `DaDuyet`, cộng tồn + ghi lịch sử rồi kết thúc ở `DaCapNhatTon` |
| M3 | Hình 2.19 dùng "Mới lập", "Không xác nhận", "Đã thanh toán và bàn giao" và chỉ cho hủy từ Đã xác nhận | **Cập nhật `DONDATSACH.TrangThai`** thành `MoiLap`, `DaXacNhan`, `KhongXacNhan`, `DaThanhToan`, `DaHuy`. Khi lập đơn mới không đủ khả dụng thì không lưu (theo biểu đồ tuần tự UC12); khi xác nhận đơn `MoiLap` mà không còn đủ khả dụng thì chuyển sang `KhongXacNhan`. **Chỉ cho hủy từ `DaXacNhan`** (đúng Hình 2.19, bỏ chuyển tiếp `MoiLap` → `DaHuy`) |
| M4 | Hình 2.20 có "Đã đối chiếu" và "Đã xử lý chênh lệch" | **Bổ sung `DaDoiChieu` và `DaXuLyChenhLech`** vào `PHIEUKIEMKE.TrangThai`; UC14 chuyển `MoiLap` → `DaDoiChieu` → `ChoDuyet`; UC15 duyệt thành công kết thúc ở `DaXuLyChenhLech` |
| M5 | Mục 2.2 nói 2 đối tượng nhưng có 4 biểu đồ | Lỗi văn bản |
| M6 | 1.3.4 "BQL phát lệnh kiểm kê" không có UC | Không cài |
| M7 | Hóa đơn K80, "chiết khấu khuyến mãi" nhưng HOADON không có cột giảm giá | In khổ 80 mm qua trình duyệt; không có chiết khấu bán lẻ |
| M8 | Prompt nói trạng thái ở cột TrangThai; SACH dùng TrangThaiKinhDoanh, HOADON không có | Theo báo cáo |
| M9 | Hình 2.4 (Use Case UC03) vẽ UC05 là `«include»`, nhưng Hình 2.23 (Tuần tự UC03) vẽ `opt` và CSDL cho `ViTriLuuTruID` NULL | Ghi nhận UC05 là `«include»` trong Use Case (không phải `«extend»`); giao diện MH05 dẫn thẳng sang bước thiết lập vị trí sau khi tạo sách và vẫn cho phép bỏ qua để thiết lập sau ở UC05 |

## 8. Quyết định cho các điểm chưa rõ (đã chốt "OK theo đề xuất")

1. **Biến động sau mốc (UC15) – giữ nguyên lược đồ (`NgayKiemKe` DATE).** Có biến động nếu với bất kỳ dòng nào: `TonKho.SoLuongTon` hiện tại ≠ `SoLuongMoc`, **hoặc** tồn tại `LichSuBienDongKho` của sách đó có `ThoiGian` thuộc ngày sau `NgayKiemKe`. (Hạn chế đã biết: biến động bù trừ nhau trong cùng ngày kiểm kê không phát hiện được.)
2. Hủy đơn khách **không bắt buộc lý do** (không có cột).
3. Chênh lệch giao hàng (UC10): hệ thống so số thực nhận với số còn phải nhận, gợi ý nội dung, ghi vào `PHIEUNHAP.GhiChuChenhLech`; **bắt buộc** ghi chú khi có dòng lệch.
4. `ChiTietDonDat.SoLuongDaNhan` và trạng thái DaNhanMotPhan/DaNhanDu cập nhật **khi duyệt phiếu nhập (UC11)**, cùng giao dịch cộng tồn.
5. Không cho tổng thực nhận (phiếu `DaCapNhatTon` + phiếu `MoiLap`/`ChoDuyet`) vượt số đặt; chỉ lập phiếu cho đơn `DaGuiNCC`/`DaNhanMotPhan`.
6. `ChietKhau` là **số tiền** của cả dòng: `ThanhTien = SoLuongThucNhan × DonGiaNhap − ChietKhau` (≥ 0); `TongTienNhap = Σ ThanhTien`.
7. Sai mật khẩu **5 lần liên tiếp** → BiKhoa; đăng nhập đúng reset 0; mở khóa ở UC02 reset 0.
8. "Đầu sách đã tồn tại": trùng `MaVach`, hoặc trùng (Tên + Tác giả + NXB + Năm XB) không phân biệt hoa thường.
9. Có ô nhập `MaVach` (quét được); để trống thì sinh EAN-13 nội bộ (tiền tố 893…). `MaSach` sinh tự động `S00001`.
10. Vị trí hợp lệ = tổ hợp Khu vực/Dãy kệ/Ngăn kệ có trong `VITRILUUTRU` (nạp sẵn); chọn theo 3 cấp.
11. Thể loại, NXB, Nhà cung cấp, Vị trí: **chỉ nạp qua dữ liệu mẫu**, không có màn hình CRUD.
12. Sách NgungKinhDoanh: vẫn tra cứu được; không thêm vào đơn NCC mới, đơn khách mới, bán trực tiếp; đơn khách đã xác nhận trước đó vẫn thanh toán được. Không có "kinh doanh lại".
13. UC02 cho phép đặt lại mật khẩu; BQL không được tự khóa/tự đổi vai trò mình; luôn còn ≥ 1 BQL hoạt động.
14. Phiếu kiểm kê chọn phạm vi theo **khu vực** hoặc toàn bộ; gồm sách đang kinh doanh có vị trí trong phạm vi (phạm vi toàn bộ gồm cả sách chưa có vị trí); vừa chụp mốc ở `MoiLap`, nhập đủ số thực đếm và tính chênh lệch thì chuyển `DaDoiChieu`, dòng lệch phải có giải trình rồi mới gửi duyệt (`ChoDuyet`).
15. UC15 phát hiện biến động sau mốc → không điều chỉnh, phiếu chuyển BiTuChoi với lý do "Có biến động kho sau thời điểm mốc, cần kiểm kê lại".
16. Bán theo đơn: bán đúng các dòng của đơn, không trộn mua lẻ; chuyển khoản: `TienKhachDua = TongTien`, `TienThua = 0`; tiền mặt: `TienKhachDua ≥ TongTien`.
17. Chứng từ bị từ chối là trạng thái kết thúc; không có chức năng xóa chứng từ.
18. Stack: **ASP.NET Core 9 Web API + EF Core 9 + Angular** (giữ nguyên đề xuất).
19. CSDL mặc định **SQL Server LocalDB** với migration EF; SQLite là tùy chọn cấu hình (dùng `EnsureCreated`).
20. Xác thực JWT + `[Authorize(Roles=...)]`; Angular route guard + menu theo vai trò; băm mật khẩu bằng `PasswordHasher` (PBKDF2).
21. Không có file giáo trình: áp dụng các gợi ý mục 6.4 đã nêu trong yêu cầu (theo UC, tách vai trò, wizard, tab, đơn giản).

## 9. Mã chứng từ tự sinh

| Đối tượng | Mẫu |
|---|---|
| TaiKhoan.MaTaiKhoan | TK001 |
| Sach.MaSach | S00001 |
| DonDatNCC.MaDon | DDN-yyMMdd-001 |
| PhieuNhap.MaPhieu | PN-yyMMdd-001 |
| DonDatSach.MaDon | DDS-yyMMdd-001 |
| HoaDon.MaHoaDon | HD-yyMMdd-0001 |
| PhieuKiemKe.MaPhieu | PKK-yyMMdd-001 |
| LichSuBienDongKho.MaBienDong | BD000001 |
