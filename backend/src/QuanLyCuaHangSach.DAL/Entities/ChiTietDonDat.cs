namespace QuanLyCuaHangSach.DAL.Entities;

public class ChiTietDonDat
{
    public int ID { get; set; }
    public int DonDatNCCID { get; set; }
    public int SachID { get; set; }
    public int SoLuongDat { get; set; }
    public int SoLuongDaNhan { get; set; }

    public DonDatNCC DonDatNCC { get; set; } = null!;
    public Sach Sach { get; set; } = null!;
}
