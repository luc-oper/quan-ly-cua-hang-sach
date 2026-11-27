using QuanLyCuaHangSach.DAL.HangSo;

namespace QuanLyCuaHangSach.DAL.Entities;

public class Sach
{
    public int ID { get; set; }
    public string MaSach { get; set; } = string.Empty;
    public string MaVach { get; set; } = string.Empty;
    public string TenSach { get; set; } = string.Empty;
    public string TacGia { get; set; } = string.Empty;
    public int NamXuatBan { get; set; }
    public decimal GiaBan { get; set; }
    public string TrangThaiKinhDoanh { get; set; } = TrangThai.Sach.DangKinhDoanh;

    public int TheLoaiID { get; set; }
    public int NhaXuatBanID { get; set; }
    public int? ViTriLuuTruID { get; set; }

    public TheLoai TheLoai { get; set; } = null!;
    public NhaXuatBan NhaXuatBan { get; set; } = null!;
    public ViTriLuuTru? ViTriLuuTru { get; set; }
    public TonKho? TonKho { get; set; }

    public ICollection<LichSuBienDongKho> LichSuBienDong { get; set; } = new List<LichSuBienDongKho>();
    public ICollection<ChiTietDonDat> ChiTietDonDats { get; set; } = new List<ChiTietDonDat>();
    public ICollection<ChiTietPhieuNhap> ChiTietPhieuNhaps { get; set; } = new List<ChiTietPhieuNhap>();
    public ICollection<ChiTietDonDatSach> ChiTietDonDatSachs { get; set; } = new List<ChiTietDonDatSach>();
    public ICollection<ChiTietHoaDon> ChiTietHoaDons { get; set; } = new List<ChiTietHoaDon>();
    public ICollection<ChiTietKiemKe> ChiTietKiemKes { get; set; } = new List<ChiTietKiemKe>();
}
