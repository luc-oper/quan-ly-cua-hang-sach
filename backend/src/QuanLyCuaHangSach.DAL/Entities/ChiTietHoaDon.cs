namespace QuanLyCuaHangSach.DAL.Entities;

public class ChiTietHoaDon
{
    public int ID { get; set; }
    public int HoaDonID { get; set; }
    public int SachID { get; set; }
    public int SoLuong { get; set; }
    public decimal DonGia { get; set; }
    public decimal ThanhTien { get; set; }

    public HoaDon HoaDon { get; set; } = null!;
    public Sach Sach { get; set; } = null!;

    public decimal TinhThanhTien() => SoLuong * DonGia;
}
