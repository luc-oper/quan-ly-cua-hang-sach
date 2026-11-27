using QuanLyCuaHangSach.DAL.HangSo;

namespace QuanLyCuaHangSach.DAL.Entities;

public class PhieuNhap
{
    public int ID { get; set; }
    public string MaPhieu { get; set; } = string.Empty;
    public DateOnly NgayLap { get; set; }
    public decimal TongTienNhap { get; set; }
    public string TrangThai { get; set; } = HangSo.TrangThai.PhieuNhap.MoiLap;
    public string? GhiChuChenhLech { get; set; }
    public DateOnly? NgayDuyet { get; set; }
    public string? LyDoTuChoi { get; set; }

    public int DonDatNCCID { get; set; }
    public int NguoiLapID { get; set; }
    public int? NguoiDuyetID { get; set; }

    public DonDatNCC DonDatNCC { get; set; } = null!;
    public TaiKhoan NguoiLap { get; set; } = null!;
    public TaiKhoan? NguoiDuyet { get; set; }
    public ICollection<ChiTietPhieuNhap> ChiTiets { get; set; } = new List<ChiTietPhieuNhap>();

    public decimal TinhTongTien() => ChiTiets.Sum(c => c.ThanhTien);
}
