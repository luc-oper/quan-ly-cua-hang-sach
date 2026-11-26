namespace QuanLyCuaHangSach.DAL.Entities;

public class LichSuBienDongKho
{
    public int ID { get; set; }
    public string MaBienDong { get; set; } = string.Empty;
    public int SachID { get; set; }
    public string LoaiBienDong { get; set; } = string.Empty;
    public int SoLuongThayDoi { get; set; }
    public int TonTruoc { get; set; }
    public int TonSau { get; set; }
    public DateTime ThoiGian { get; set; }
    public string MaChungTu { get; set; } = string.Empty;

    public Sach Sach { get; set; } = null!;
}
