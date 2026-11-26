namespace QuanLyCuaHangSach.DAL.Entities;

public class TonKho
{
    public int ID { get; set; }
    public int SachID { get; set; }
    public int SoLuongTon { get; set; }
    public int SoLuongGiu { get; set; }
    public DateTime NgayCapNhat { get; set; }

    public Sach Sach { get; set; } = null!;

    public int SoLuongKhaDung() => SoLuongTon - SoLuongGiu;
}
