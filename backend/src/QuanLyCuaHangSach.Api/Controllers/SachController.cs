using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using QuanLyCuaHangSach.BLL.Dto;
using QuanLyCuaHangSach.BLL.XuLy;
using QuanLyCuaHangSach.DAL.HangSo;

namespace QuanLyCuaHangSach.Api.Controllers;

[ApiController]
[Authorize(Roles = VaiTro.NhanVienKho)]
[Route("api/sach")]
public class SachController : ControllerBase
{
    private readonly XuLyThemSach _themSach;
    private readonly XuLyCapNhatSach _capNhatSach;
    private readonly XuLyViTriLuuTru _viTri;
    private readonly XuLyNgungKinhDoanh _ngungKd;

    public SachController(
        XuLyThemSach themSach,
        XuLyCapNhatSach capNhatSach,
        XuLyViTriLuuTru viTri,
        XuLyNgungKinhDoanh ngungKd)
    {
        _themSach = themSach;
        _capNhatSach = capNhatSach;
        _viTri = viTri;
        _ngungKd = ngungKd;
    }

    [HttpPost("kiem-tra-ton-tai")]
    public async Task<ActionResult<KiemTraSachTonTaiResponse>> KiemTraTonTai([FromBody] KiemTraSachTonTaiRequest req, CancellationToken ct) =>
        Ok(await _themSach.TraCuuDauSachAsync(req, ct));

    [HttpPost]
    public async Task<ActionResult<SachTomTatDto>> Them([FromBody] ThemSachRequest req, CancellationToken ct) =>
        Ok(await _themSach.LuuSachAsync(req, ct));

    [HttpGet("{maSach}")]
    public async Task<ActionResult<SachTomTatDto>> LayTheoMa(string maSach, CancellationToken ct)
    {
        var s = await _capNhatSach.TruyVanSachAsync(maSach, ct);
        return Ok(XuLyTraCuu.MapTomTat(s));
    }

    [HttpPut("{maSach}")]
    public async Task<ActionResult<SachTomTatDto>> CapNhat(string maSach, [FromBody] CapNhatSachRequest req, CancellationToken ct) =>
        Ok(await _capNhatSach.LuuThongTinAsync(maSach, req, ct));

    [HttpPut("{maSach}/vi-tri")]
    public async Task<ActionResult<SachTomTatDto>> CapNhatViTri(string maSach, [FromBody] CapNhatViTriRequest req, CancellationToken ct) =>
        Ok(await _viTri.CapNhatViTriChinhAsync(maSach, req.ViTriLuuTruID, ct));

    [HttpPost("{maSach}/ngung-kinh-doanh")]
    public async Task<ActionResult<SachTomTatDto>> NgungKinhDoanh(string maSach, CancellationToken ct) =>
        Ok(await _ngungKd.DoiTrangThaiNgungAsync(maSach, ct));
}
