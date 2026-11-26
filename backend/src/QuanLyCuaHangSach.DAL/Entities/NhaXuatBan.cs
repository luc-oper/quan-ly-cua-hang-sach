namespace QuanLyCuaHangSach.DAL.Entities;

public class NhaXuatBan
{
    public int ID { get; set; }
    public string MaNXB { get; set; } = string.Empty;
    public string TenNXB { get; set; } = string.Empty;

    public ICollection<Sach> DanhSachSach { get; set; } = new List<Sach>();
}
