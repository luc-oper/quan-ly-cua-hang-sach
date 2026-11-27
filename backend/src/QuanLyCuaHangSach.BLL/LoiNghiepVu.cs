namespace QuanLyCuaHangSach.BLL;

public static class MaLoiChuan
{
    public const string DN_SAI = "DN_SAI";
    public const string DN_KHOA = "DN_KHOA";
    public const string TK_TRUNG = "TK_TRUNG";
    public const string SACH_TON_TAI = "SACH_TON_TAI";
    public const string DU_LIEU = "DU_LIEU";
    public const string VI_TRI = "VI_TRI";
    public const string SACH_DA_NGUNG = "SACH_DA_NGUNG";
    public const string KHONG_KQ = "KHONG_KQ";
    public const string TRANG_THAI = "TRANG_THAI";
    public const string KHONG_DU_KD = "KHONG_DU_KD";
    public const string KHONG_XAC_NHAN = "KHONG_XAC_NHAN";
    public const string KHONG_HUY = "KHONG_HUY";
    public const string CHUA_TT = "CHUA_TT";
    public const string KHONG_BAN = "KHONG_BAN";
    public const string GD_LOI = "GD_LOI";
    public const string PHIEU_THIEU = "PHIEU_THIEU";
    public const string BIEN_DONG = "BIEN_DONG";
    public const string LY_DO = "LY_DO";
    public const string KHONG_TIM_THAY = "KHONG_TIM_THAY";
}

public class LoiNghiepVu : Exception
{
    public string MaLoi { get; }
    public string ThongBao { get; }
    public int MaHttp { get; }

    public LoiNghiepVu(string maLoi, string thongBao, int maHttp = 400)
        : base(thongBao)
    {
        MaLoi = maLoi;
        ThongBao = thongBao;
        MaHttp = maHttp;
    }
}
