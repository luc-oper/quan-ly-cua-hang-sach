using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using QuanLyCuaHangSach.Api.BaoMat;
using QuanLyCuaHangSach.BLL.Dto;
using QuanLyCuaHangSach.BLL.XuLy;
using QuanLyCuaHangSach.DAL.HangSo;

namespace QuanLyCuaHangSach.Api.Controllers;

[ApiController]
[Authorize(Roles = VaiTro.BanQuanLy)]
[Route("api/tai-khoan")]
public class TaiKhoanController : ControllerBase
{
    private readonly XuLyTaiKhoan _xuLy;

    public TaiKhoanController(XuLyTaiKhoan xuLy) => _xuLy = xuLy;

    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<TaiKhoanDto>>> LayDanhSach(CancellationToken ct) =>
        Ok(await _xuLy.LayDanhSachAsync(ct));

    [HttpPost]
    public async Task<ActionResult<TaiKhoanDto>> Tao([FromBody] TaoTaiKhoanRequest req, CancellationToken ct) =>
        Ok(await _xuLy.TaoTaiKhoanAsync(req, ct));

    [HttpPut("{id:int}")]
    public async Task<ActionResult<TaiKhoanDto>> CapNhat(int id, [FromBody] CapNhatTaiKhoanRequest req, CancellationToken ct) =>
        Ok(await _xuLy.CapNhatVaiTroAsync(id, req, User.LayTaiKhoanId(), ct));

    [HttpPost("{id:int}/khoa")]
    public async Task<ActionResult<TaiKhoanDto>> Khoa(int id, CancellationToken ct) =>
        Ok(await _xuLy.KhoaMoKhoaAsync(id, true, User.LayTaiKhoanId(), ct));

    [HttpPost("{id:int}/mo-khoa")]
    public async Task<ActionResult<TaiKhoanDto>> MoKhoa(int id, CancellationToken ct) =>
        Ok(await _xuLy.KhoaMoKhoaAsync(id, false, User.LayTaiKhoanId(), ct));
}
