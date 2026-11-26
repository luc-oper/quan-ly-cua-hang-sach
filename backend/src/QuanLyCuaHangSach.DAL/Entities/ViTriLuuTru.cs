namespace QuanLyCuaHangSach.DAL.Entities;

public class ViTriLuuTru
{
    public int ID { get; set; }
    public string MaViTri { get; set; } = string.Empty;
    public string KhuVuc { get; set; } = string.Empty;
    public string DayKe { get; set; } = string.Empty;
    public string NganKe { get; set; } = string.Empty;

    public ICollection<Sach> DanhSachSach { get; set; } = new List<Sach>();

    public string LayMaViTri() => MaViTri;
}
