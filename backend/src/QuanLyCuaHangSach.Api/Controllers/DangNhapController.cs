using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using QuanLyCuaHangSach.Api.BaoMat;
using QuanLyCuaHangSach.BLL.Dto;
using QuanLyCuaHangSach.BLL.XuLy;
using QuanLyCuaHangSach.DAL;

namespace QuanLyCuaHangSach.Api.Controllers;

[ApiController]
[Route("api/dang-nhap")]
public class DangNhapController : ControllerBase
{
    private readonly XuLyDangNhap _xuLy;
    private readonly JwtService _jwt;
    private readonly AppDbContext _db;

    public DangNhapController(XuLyDangNhap xuLy, JwtService jwt, AppDbContext db)
    {
        _xuLy = xuLy;
        _jwt = jwt;
        _db = db;
    }

    [AllowAnonymous]
    [HttpPost]
    public async Task<ActionResult<DangNhapResponse>> DangNhap([FromBody] DangNhapRequest req, CancellationToken ct)
    {
        var tk = await _xuLy.DoiChieuTaiKhoanAsync(req.TenDangNhap, req.MatKhau, ct);
        var phien = _xuLy.TaoPhien(tk);
        var token = _jwt.TaoToken(phien);
        return Ok(new DangNhapResponse(token, phien));
    }

    [Authorize]
    [HttpGet("phien")]
    public async Task<ActionResult<ThongTinPhienDto>> LayPhien(CancellationToken ct)
    {
        var id = User.LayTaiKhoanId();
        var tk = await _db.TaiKhoans.FirstAsync(x => x.ID == id, ct);
        return Ok(_xuLy.TaoPhien(tk));
    }
}
