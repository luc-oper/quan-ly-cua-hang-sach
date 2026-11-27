using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using QuanLyCuaHangSach.Api.BaoMat;
using QuanLyCuaHangSach.BLL.Dto;
using QuanLyCuaHangSach.BLL.XuLy;
using QuanLyCuaHangSach.DAL.HangSo;

namespace QuanLyCuaHangSach.Api.Controllers;

[ApiController]
[Authorize(Roles = VaiTro.ThuNgan)]
[Route("api/ban-hang")]
public class BanHangController : ControllerBase
{
    private readonly XuLyBanHang _xuLy;

    public BanHangController(XuLyBanHang xuLy) => _xuLy = xuLy;

    [HttpGet("sach")]
    public async Task<ActionResult<SachTomTatDto>> TimSach([FromQuery] string maVach, CancellationToken ct) =>
        Ok(await _xuLy.TimSachTheoMaVachAsync(maVach, ct));

    [HttpPost("tinh-tien")]
    public async Task<ActionResult<TinhTienResponse>> TinhTien([FromBody] TinhTienRequest req, CancellationToken ct) =>
        Ok(await _xuLy.TinhTongTienAsync(req, ct));

    [HttpPost("thanh-toan")]
    public async Task<ActionResult<HoaDonDto>> ThanhToan([FromBody] ThanhToanRequest req, CancellationToken ct) =>
        Ok(await _xuLy.LuuHoaDonAsync(req, User.LayTaiKhoanId(), ct));

    [HttpGet("hoa-don/{maHoaDon}")]
    public async Task<ActionResult<HoaDonDto>> XemHoaDon(string maHoaDon, CancellationToken ct) =>
        Ok(await _xuLy.InHoaDonAsync(maHoaDon, ct));
}
