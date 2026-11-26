namespace QuanLyCuaHangSach.DAL.Entities;

public class NhaCungCap
{
    public int ID { get; set; }
    public string MaNCC { get; set; } = string.Empty;
    public string TenNCC { get; set; } = string.Empty;
    public string DiaChi { get; set; } = string.Empty;
    public string SoDienThoai { get; set; } = string.Empty;

    public ICollection<DonDatNCC> DanhSachDonDat { get; set; } = new List<DonDatNCC>();
}
