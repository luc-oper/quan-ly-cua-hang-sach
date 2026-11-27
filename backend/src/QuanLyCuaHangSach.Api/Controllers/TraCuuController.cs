using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using QuanLyCuaHangSach.BLL.Dto;
using QuanLyCuaHangSach.BLL.XuLy;
using QuanLyCuaHangSach.DAL.HangSo;

namespace QuanLyCuaHangSach.Api.Controllers;

[ApiController]
[Authorize(Roles = $"{VaiTro.NhanVienKho},{VaiTro.ThuNgan}")]
[Route("api/tra-cuu")]
public class TraCuuController : ControllerBase
{
    private readonly XuLyTraCuu _xuLy;

    public TraCuuController(XuLyTraCuu xuLy) => _xuLy = xuLy;

    [HttpGet]
    public async Task<ActionResult<KetQuaPhanTrangDto<SachTomTatDto>>> TimKiem(
        [FromQuery] string? tuKhoa,
        [FromQuery] int? theLoaiId,
        [FromQuery] int? nxbId,
        [FromQuery] string? khuVuc,
        [FromQuery] string? trangThai,
        [FromQuery] int trang = 1,
        [FromQuery] int kichThuocTrang = 20,
        CancellationToken ct = default)
    {
        var filter = new TraCuuSachFilter(tuKhoa, theLoaiId, nxbId, khuVuc, trangThai, trang, kichThuocTrang);
        return Ok(await _xuLy.TimKiemAsync(filter, ct));
    }

    [HttpGet("{maSach}")]
    public async Task<ActionResult<SachChiTietDto>> XemChiTiet(string maSach, CancellationToken ct) =>
        Ok(await _xuLy.XemChiTietAsync(maSach, ct));
}
