using QuanLyCuaHangSach.DAL.HangSo;

namespace QuanLyCuaHangSach.DAL.Entities;

public class PhieuKiemKe
{
    public int ID { get; set; }
    public string MaPhieu { get; set; } = string.Empty;
    public DateOnly NgayKiemKe { get; set; }
    public string TrangThai { get; set; } = HangSo.TrangThai.PhieuKiemKe.MoiLap;
    public string? KetQuaXuLy { get; set; }
    public DateOnly? NgayDuyet { get; set; }
    public string? LyDoTuChoi { get; set; }

    public int NguoiLapID { get; set; }
    public int? NguoiDuyetID { get; set; }

    public TaiKhoan NguoiLap { get; set; } = null!;
    public TaiKhoan? NguoiDuyet { get; set; }
    public ICollection<ChiTietKiemKe> ChiTiets { get; set; } = new List<ChiTietKiemKe>();
}
