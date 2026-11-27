using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using QuanLyCuaHangSach.DAL;
using QuanLyCuaHangSach.DAL.HangSo;

namespace QuanLyCuaHangSach.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/danh-muc")]
public class DanhMucController : ControllerBase
{
    private readonly AppDbContext _db;

    public DanhMucController(AppDbContext db)
    {
        _db = db;
    }

    [HttpGet("the-loai")]
    public async Task<IActionResult> LayTheLoai(CancellationToken ct) =>
        Ok(await _db.TheLoais
            .OrderBy(x => x.MaTheLoai)
            .Select(x => new { x.ID, x.MaTheLoai, x.TenTheLoai })
            .ToListAsync(ct));

    [HttpGet("nxb")]
    public async Task<IActionResult> LayNxb(CancellationToken ct) =>
        Ok(await _db.NhaXuatBans
            .OrderBy(x => x.MaNXB)
            .Select(x => new { x.ID, x.MaNXB, x.TenNXB })
            .ToListAsync(ct));

    [HttpGet("nha-cung-cap")]
    public async Task<IActionResult> LayNhaCungCap(CancellationToken ct) =>
        Ok(await _db.NhaCungCaps
            .OrderBy(x => x.MaNCC)
            .Select(x => new { x.ID, x.MaNCC, x.TenNCC, x.DiaChi, x.SoDienThoai })
            .ToListAsync(ct));

    [HttpGet("vi-tri")]
    public async Task<IActionResult> LayViTri(CancellationToken ct) =>
        Ok(await _db.ViTriLuuTrus
            .OrderBy(x => x.MaViTri)
            .Select(x => new { x.ID, x.MaViTri, x.KhuVuc, x.DayKe, x.NganKe })
            .ToListAsync(ct));

    [HttpGet("tong-quan")]
    public async Task<IActionResult> LayTongQuan(CancellationToken ct)
    {
        return Ok(new
        {
            tongDauSach = await _db.Sachs.CountAsync(x => x.TrangThaiKinhDoanh == TrangThai.Sach.DangKinhDoanh, ct),
            sachChuaCoViTri = await _db.Sachs.CountAsync(x => x.TrangThaiKinhDoanh == TrangThai.Sach.DangKinhDoanh && x.ViTriLuuTruID == null, ct),
            donDatNCCChoDuyet = await _db.DonDatNCCs.CountAsync(x => x.TrangThai == TrangThai.DonDatNCC.ChoDuyet, ct),
            donDatNCCCoTheNhan = await _db.DonDatNCCs.CountAsync(x => x.TrangThai == TrangThai.DonDatNCC.DaGuiNCC || x.TrangThai == TrangThai.DonDatNCC.DaNhanMotPhan, ct),
            phieuNhapChoDuyet = await _db.PhieuNhaps.CountAsync(x => x.TrangThai == TrangThai.PhieuNhap.ChoDuyet, ct),
            phieuKiemKeChoDuyet = await _db.PhieuKiemKes.CountAsync(x => x.TrangThai == TrangThai.PhieuKiemKe.ChoDuyet, ct),
            donDatSachDaXacNhan = await _db.DonDatSachs.CountAsync(x => x.TrangThai == TrangThai.DonDatSach.DaXacNhan, ct),
            taiKhoanHoatDong = await _db.TaiKhoans.CountAsync(x => x.TrangThai == TrangThai.TaiKhoan.HoatDong, ct)
        });
    }
}
