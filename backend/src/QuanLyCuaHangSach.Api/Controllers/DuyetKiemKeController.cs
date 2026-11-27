using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using QuanLyCuaHangSach.Api.BaoMat;
using QuanLyCuaHangSach.BLL.Dto;
using QuanLyCuaHangSach.BLL.XuLy;
using QuanLyCuaHangSach.DAL.HangSo;

namespace QuanLyCuaHangSach.Api.Controllers;

[ApiController]
[Authorize(Roles = VaiTro.BanQuanLy)]
[Route("api/duyet-kiem-ke")]
public class DuyetKiemKeController : ControllerBase
{
    private readonly XuLyDuyetKiemKe _xuLy;

    public DuyetKiemKeController(XuLyDuyetKiemKe xuLy) => _xuLy = xuLy;

    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<PhieuKiemKeDto>>> LayChoDuyet(CancellationToken ct) =>
        Ok(await _xuLy.LayDanhSachChoDuyetAsync(ct));

    [HttpGet("{id:int}")]
    public async Task<ActionResult<PhieuKiemKeDto>> XemChiTiet(int id, CancellationToken ct) =>
        Ok(await _xuLy.XemChiTietAsync(id, ct));

    [HttpGet("{id:int}/ra-soat-bien-dong")]
    public async Task<ActionResult<RaSoatBienDongResponse>> RaSoatBienDong(int id, CancellationToken ct) =>
        Ok(await _xuLy.RaSoatBienDongAsync(id, ct));

    [HttpPost("{id:int}/phe-duyet")]
    public async Task<ActionResult<PhieuKiemKeDto>> PheDuyet(int id, CancellationToken ct) =>
        Ok(await _xuLy.PheDuyetAsync(id, User.LayTaiKhoanId(), ct));

    [HttpPost("{id:int}/tu-choi")]
    public async Task<ActionResult<PhieuKiemKeDto>> TuChoi(int id, [FromBody] TuChoiRequest req, CancellationToken ct) =>
        Ok(await _xuLy.TuChoiAsync(id, req.LyDo, User.LayTaiKhoanId(), ct));
}
