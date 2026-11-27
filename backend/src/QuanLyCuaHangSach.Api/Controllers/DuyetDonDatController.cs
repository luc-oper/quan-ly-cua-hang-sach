using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using QuanLyCuaHangSach.Api.BaoMat;
using QuanLyCuaHangSach.BLL.Dto;
using QuanLyCuaHangSach.BLL.XuLy;
using QuanLyCuaHangSach.DAL.HangSo;

namespace QuanLyCuaHangSach.Api.Controllers;

[ApiController]
[Authorize(Roles = VaiTro.BanQuanLy)]
[Route("api/duyet-don-dat")]
public class DuyetDonDatController : ControllerBase
{
    private readonly XuLyDuyetDonDat _xuLy;

    public DuyetDonDatController(XuLyDuyetDonDat xuLy) => _xuLy = xuLy;

    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<DonDatNCCDto>>> LayChoDuyet(CancellationToken ct) =>
        Ok(await _xuLy.LayDanhSachChoDuyetAsync(ct));

    [HttpGet("{id:int}")]
    public async Task<ActionResult<DonDatNCCDto>> XemChiTiet(int id, CancellationToken ct) =>
        Ok(await _xuLy.XemChiTietAsync(id, ct));

    [HttpPost("{id:int}/phe-duyet")]
    public async Task<ActionResult<DonDatNCCDto>> PheDuyet(int id, CancellationToken ct) =>
        Ok(await _xuLy.PheDuyetAsync(id, User.LayTaiKhoanId(), ct));

    [HttpPost("{id:int}/tu-choi")]
    public async Task<ActionResult<DonDatNCCDto>> TuChoi(int id, [FromBody] TuChoiRequest req, CancellationToken ct) =>
        Ok(await _xuLy.TuChoiAsync(id, req.LyDo, User.LayTaiKhoanId(), ct));
}
