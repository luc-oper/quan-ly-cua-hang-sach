namespace QuanLyCuaHangSach.DAL.Entities;

public class ChiTietPhieuNhap
{
    public int ID { get; set; }
    public int PhieuNhapID { get; set; }
    public int SachID { get; set; }
    public int SoLuongThucNhan { get; set; }
    public decimal DonGiaNhap { get; set; }
    public decimal ChietKhau { get; set; }
    public decimal ThanhTien { get; set; }

    public PhieuNhap PhieuNhap { get; set; } = null!;
    public Sach Sach { get; set; } = null!;

    public decimal TinhThanhTien() => SoLuongThucNhan * DonGiaNhap - ChietKhau;
}
