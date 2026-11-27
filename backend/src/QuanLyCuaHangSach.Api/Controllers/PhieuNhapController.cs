using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using QuanLyCuaHangSach.Api.BaoMat;
using QuanLyCuaHangSach.BLL.Dto;
using QuanLyCuaHangSach.BLL.XuLy;
using QuanLyCuaHangSach.DAL.HangSo;

namespace QuanLyCuaHangSach.Api.Controllers;

[ApiController]
[Authorize(Roles = VaiTro.NhanVienKho)]
[Route("api/phieu-nhap")]
public class PhieuNhapController : ControllerBase
{
    private readonly XuLyPhieuNhap _xuLy;

    public PhieuNhapController(XuLyPhieuNhap xuLy) => _xuLy = xuLy;

    [HttpGet("don-co-the-nhan")]
    public async Task<ActionResult<IReadOnlyList<DonDatNCCDto>>> LayDonCoTheNhan(CancellationToken ct) =>
        Ok(await _xuLy.LayDonCoTheNhanAsync(ct));

    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<PhieuNhapDto>>> LayDanhSach([FromQuery] string? trangThai, CancellationToken ct) =>
        Ok(await _xuLy.LayDanhSachAsync(trangThai, ct));

    [HttpGet("{id:int}")]
    public async Task<ActionResult<PhieuNhapDto>> XemChiTiet(int id, CancellationToken ct) =>
        Ok(await _xuLy.XemChiTietAsync(id, ct));

    [HttpPost]
    public async Task<ActionResult<PhieuNhapDto>> LapPhieu([FromBody] LapPhieuNhapRequest req, CancellationToken ct) =>
        Ok(await _xuLy.LapPhieuAsync(req, User.LayTaiKhoanId(), ct));

    [HttpPut("{id:int}")]
    public async Task<ActionResult<PhieuNhapDto>> SuaPhieu(int id, [FromBody] SuaPhieuNhapRequest req, CancellationToken ct) =>
        Ok(await _xuLy.SuaPhieuAsync(id, req, ct));

    [HttpPost("{id:int}/gui-duyet")]
    public async Task<ActionResult<PhieuNhapDto>> GuiDuyet(int id, CancellationToken ct) =>
        Ok(await _xuLy.GuiDuyetAsync(id, ct));
}
