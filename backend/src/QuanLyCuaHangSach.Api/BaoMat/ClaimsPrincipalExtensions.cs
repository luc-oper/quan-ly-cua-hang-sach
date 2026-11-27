using System.Security.Claims;
using QuanLyCuaHangSach.BLL;

namespace QuanLyCuaHangSach.Api.BaoMat;

public static class ClaimsPrincipalExtensions
{
    public static int LayTaiKhoanId(this ClaimsPrincipal user)
    {
        var raw = user.FindFirstValue(ClaimTypes.NameIdentifier)
            ?? user.FindFirstValue("sub");

        if (int.TryParse(raw, out var id))
            return id;

        throw new LoiNghiepVu(MaLoiChuan.DN_SAI, "Phiên đăng nhập không hợp lệ.", 401);
    }
}
