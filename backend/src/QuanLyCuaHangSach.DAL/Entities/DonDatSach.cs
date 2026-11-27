using QuanLyCuaHangSach.DAL.HangSo;

namespace QuanLyCuaHangSach.DAL.Entities;

public class DonDatSach
{
    public int ID { get; set; }
    public string MaDon { get; set; } = string.Empty;
    public string TenKhach { get; set; } = string.Empty;
    public string SoDienThoai { get; set; } = string.Empty;
    public DateOnly NgayLap { get; set; }
    public string TrangThai { get; set; } = HangSo.TrangThai.DonDatSach.MoiLap;

    public int NguoiLapID { get; set; }

    public TaiKhoan NguoiLap { get; set; } = null!;
    public HoaDon? HoaDon { get; set; }
    public ICollection<ChiTietDonDatSach> ChiTiets { get; set; } = new List<ChiTietDonDatSach>();
}
