using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using QuanLyCuaHangSach.Api.BaoMat;
using QuanLyCuaHangSach.BLL.Dto;
using QuanLyCuaHangSach.BLL.XuLy;
using QuanLyCuaHangSach.DAL.HangSo;

namespace QuanLyCuaHangSach.Api.Controllers;

[ApiController]
[Authorize(Roles = VaiTro.BanQuanLy)]
[Route("api/duyet-phieu-nhap")]
public class DuyetPhieuNhapController : ControllerBase
{
    private readonly XuLyDuyetPhieuNhap _xuLy;

    public DuyetPhieuNhapController(XuLyDuyetPhieuNhap xuLy) => _xuLy = xuLy;

    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<PhieuNhapDto>>> LayChoDuyet(CancellationToken ct) =>
        Ok(await _xuLy.LayDanhSachChoDuyetAsync(ct));

    [HttpGet("{id:int}")]
    public async Task<ActionResult<PhieuNhapDto>> XemChiTiet(int id, CancellationToken ct) =>
        Ok(await _xuLy.XemChiTietAsync(id, ct));

    [HttpPost("{id:int}/phe-duyet")]
    public async Task<ActionResult<PhieuNhapDto>> PheDuyet(int id, CancellationToken ct) =>
        Ok(await _xuLy.PheDuyetAsync(id, User.LayTaiKhoanId(), ct));

    [HttpPost("{id:int}/tu-choi")]
    public async Task<ActionResult<PhieuNhapDto>> TuChoi(int id, [FromBody] TuChoiRequest req, CancellationToken ct) =>
        Ok(await _xuLy.TuChoiAsync(id, req.LyDo, User.LayTaiKhoanId(), ct));
}
