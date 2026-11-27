using QuanLyCuaHangSach.DAL.HangSo;

namespace QuanLyCuaHangSach.DAL.Entities;

public class DonDatNCC
{
    public int ID { get; set; }
    public string MaDon { get; set; } = string.Empty;
    public DateOnly NgayLap { get; set; }
    public string TrangThai { get; set; } = HangSo.TrangThai.DonDatNCC.MoiTao;
    public DateOnly? NgayDuyet { get; set; }
    public string? LyDoTuChoi { get; set; }

    public int NhaCungCapID { get; set; }
    public int NguoiLapID { get; set; }
    public int? NguoiDuyetID { get; set; }

    public NhaCungCap NhaCungCap { get; set; } = null!;
    public TaiKhoan NguoiLap { get; set; } = null!;
    public TaiKhoan? NguoiDuyet { get; set; }
    public ICollection<ChiTietDonDat> ChiTiets { get; set; } = new List<ChiTietDonDat>();
    public ICollection<PhieuNhap> PhieuNhaps { get; set; } = new List<PhieuNhap>();
}
