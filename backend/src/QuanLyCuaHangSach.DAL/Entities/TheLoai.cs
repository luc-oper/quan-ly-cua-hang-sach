namespace QuanLyCuaHangSach.DAL.Entities;

public class TheLoai
{
    public int ID { get; set; }
    public string MaTheLoai { get; set; } = string.Empty;
    public string TenTheLoai { get; set; } = string.Empty;

    public ICollection<Sach> DanhSachSach { get; set; } = new List<Sach>();
}
