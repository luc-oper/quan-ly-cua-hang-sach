using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using QuanLyCuaHangSach.Api.BaoMat;
using QuanLyCuaHangSach.BLL.Dto;
using QuanLyCuaHangSach.BLL.XuLy;
using QuanLyCuaHangSach.DAL.HangSo;

namespace QuanLyCuaHangSach.Api.Controllers;

[ApiController]
[Authorize(Roles = VaiTro.NhanVienKho)]
[Route("api/don-dat-ncc")]
public class DonDatNCCController : ControllerBase
{
    private readonly XuLyDonDatNCC _xuLy;

    public DonDatNCCController(XuLyDonDatNCC xuLy) => _xuLy = xuLy;

    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<DonDatNCCDto>>> LayDanhSach([FromQuery] string? trangThai, CancellationToken ct) =>
        Ok(await _xuLy.TraCuuTrangThaiAsync(trangThai, ct));

    [HttpGet("{id:int}")]
    public async Task<ActionResult<DonDatNCCDto>> XemChiTiet(int id, CancellationToken ct) =>
        Ok(await _xuLy.XemChiTietAsync(id, ct));

    [HttpPost]
    public async Task<ActionResult<DonDatNCCDto>> LapDon([FromBody] LapDonDatNCCRequest req, CancellationToken ct) =>
        Ok(await _xuLy.LuuDonAsync(req, User.LayTaiKhoanId(), ct));

    [HttpPut("{id:int}")]
    public async Task<ActionResult<DonDatNCCDto>> SuaDon(int id, [FromBody] SuaDonDatNCCRequest req, CancellationToken ct) =>
        Ok(await _xuLy.SuaDonAsync(id, req, ct));

    [HttpPost("{id:int}/gui-duyet")]
    public async Task<ActionResult<DonDatNCCDto>> GuiDuyet(int id, CancellationToken ct) =>
        Ok(await _xuLy.GuiDuyetAsync(id, ct));

    [HttpPost("{id:int}/gui-ncc")]
    public async Task<ActionResult<DonDatNCCDto>> GuiNCC(int id, CancellationToken ct) =>
        Ok(await _xuLy.GuiNCCAsync(id, ct));
}
