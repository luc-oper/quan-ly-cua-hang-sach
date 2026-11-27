using QuanLyCuaHangSach.DAL.HangSo;

namespace QuanLyCuaHangSach.DAL.Entities;

public class HoaDon
{
    public int ID { get; set; }
    public string MaHoaDon { get; set; } = string.Empty;
    public DateTime NgayLap { get; set; }
    public decimal TongTien { get; set; }
    public string HinhThucThanhToan { get; set; } = HangSo.HinhThucThanhToan.TienMat;
    public decimal TienKhachDua { get; set; }
    public decimal TienThua { get; set; }

    public int? DonDatSachID { get; set; }
    public int NguoiLapID { get; set; }

    public DonDatSach? DonDatSach { get; set; }
    public TaiKhoan NguoiLap { get; set; } = null!;
    public ICollection<ChiTietHoaDon> ChiTiets { get; set; } = new List<ChiTietHoaDon>();

    public decimal TinhTongTien() => ChiTiets.Sum(c => c.ThanhTien);

    public decimal TinhTienThua() => TienKhachDua - TongTien;
}
