using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using QuanLyCuaHangSach.Api.BaoMat;
using QuanLyCuaHangSach.BLL.Dto;
using QuanLyCuaHangSach.BLL.XuLy;
using QuanLyCuaHangSach.DAL.HangSo;

namespace QuanLyCuaHangSach.Api.Controllers;

[ApiController]
[Authorize(Roles = VaiTro.ThuNgan)]
[Route("api/don-dat-sach")]
public class DonDatSachController : ControllerBase
{
    private readonly XuLyDonDatSach _xuLy;

    public DonDatSachController(XuLyDonDatSach xuLy) => _xuLy = xuLy;

    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<DonDatSachDto>>> LayDanhSach([FromQuery] string? trangThai, CancellationToken ct) =>
        Ok(await _xuLy.LayDanhSachAsync(trangThai, ct));

    [HttpGet("{id:int}")]
    public async Task<ActionResult<DonDatSachDto>> XemChiTiet(int id, CancellationToken ct) =>
        Ok(await _xuLy.XemChiTietAsync(id, ct));

    [HttpPost("kiem-tra-kha-dung")]
    public async Task<ActionResult<KiemTraKhaDungResponse>> KiemTraKhaDung([FromBody] KiemTraKhaDungRequest req, CancellationToken ct) =>
        Ok(await _xuLy.KiemTraKhaDungAsync(req.ChiTiets, ct));

    [HttpPost]
    public async Task<ActionResult<DonDatSachDto>> LapDon([FromBody] LapDonDatSachRequest req, CancellationToken ct) =>
        Ok(await _xuLy.LuuDonAsync(req, User.LayTaiKhoanId(), ct));

    [HttpPost("{id:int}/xac-nhan")]
    public async Task<ActionResult<DonDatSachDto>> XacNhan(int id, CancellationToken ct) =>
        Ok(await _xuLy.XacNhanVaGiuSachAsync(id, ct));

    [HttpPost("{id:int}/huy")]
    public async Task<ActionResult<DonDatSachDto>> Huy(int id, CancellationToken ct) =>
        Ok(await _xuLy.HuyDonAsync(id, ct));
}
