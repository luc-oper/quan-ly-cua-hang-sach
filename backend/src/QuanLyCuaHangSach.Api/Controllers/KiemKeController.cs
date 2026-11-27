using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using QuanLyCuaHangSach.Api.BaoMat;
using QuanLyCuaHangSach.BLL.Dto;
using QuanLyCuaHangSach.BLL.XuLy;
using QuanLyCuaHangSach.DAL.HangSo;

namespace QuanLyCuaHangSach.Api.Controllers;

[ApiController]
[Authorize(Roles = VaiTro.NhanVienKho)]
[Route("api/kiem-ke")]
public class KiemKeController : ControllerBase
{
    private readonly XuLyKiemKe _xuLy;

    public KiemKeController(XuLyKiemKe xuLy) => _xuLy = xuLy;

    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<PhieuKiemKeDto>>> LayDanhSach([FromQuery] string? trangThai, CancellationToken ct) =>
        Ok(await _xuLy.LayDanhSachAsync(trangThai, ct));

    [HttpGet("{id:int}")]
    public async Task<ActionResult<PhieuKiemKeDto>> XemChiTiet(int id, CancellationToken ct) =>
        Ok(await _xuLy.XemChiTietAsync(id, ct));

    [HttpPost]
    public async Task<ActionResult<PhieuKiemKeDto>> TaoPhieu([FromBody] TaoPhieuKiemKeRequest req, CancellationToken ct) =>
        Ok(await _xuLy.ChupSoLieuMocAsync(req, User.LayTaiKhoanId(), ct));

    [HttpPut("{id:int}")]
    public async Task<ActionResult<PhieuKiemKeDto>> NhapThucDem(int id, [FromBody] CapNhatKiemKeRequest req, CancellationToken ct) =>
        Ok(await _xuLy.NhapSoThucDemAsync(id, req, ct));

    [HttpPost("{id:int}/gui-duyet")]
    public async Task<ActionResult<PhieuKiemKeDto>> GuiDuyet(int id, CancellationToken ct) =>
        Ok(await _xuLy.GuiDuyetAsync(id, ct));
}
