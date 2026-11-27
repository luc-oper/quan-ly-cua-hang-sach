namespace QuanLyCuaHangSach.DAL.Entities;

public class ChiTietDonDatSach
{
    public int ID { get; set; }
    public int DonDatSachID { get; set; }
    public int SachID { get; set; }
    public int SoLuong { get; set; }

    public DonDatSach DonDatSach { get; set; } = null!;
    public Sach Sach { get; set; } = null!;
}
