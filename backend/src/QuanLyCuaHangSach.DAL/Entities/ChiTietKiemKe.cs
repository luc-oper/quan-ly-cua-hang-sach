namespace QuanLyCuaHangSach.DAL.Entities;

public class ChiTietKiemKe
{
    public int ID { get; set; }
    public int PhieuKiemKeID { get; set; }
    public int SachID { get; set; }
    public int SoLuongMoc { get; set; }
    public int SoLuongThucDem { get; set; }
    public int ChenhLech { get; set; }
    public string? GiaiTrinh { get; set; }

    public PhieuKiemKe PhieuKiemKe { get; set; } = null!;
    public Sach Sach { get; set; } = null!;

    public int TinhChenhLech() => SoLuongThucDem - SoLuongMoc;
}
