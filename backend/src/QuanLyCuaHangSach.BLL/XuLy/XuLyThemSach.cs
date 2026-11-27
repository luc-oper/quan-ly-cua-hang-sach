using Microsoft.EntityFrameworkCore;
using QuanLyCuaHangSach.BLL.DichVu;
using QuanLyCuaHangSach.BLL.Dto;
using QuanLyCuaHangSach.DAL;
using QuanLyCuaHangSach.DAL.Entities;
using QuanLyCuaHangSach.DAL.HangSo;

namespace QuanLyCuaHangSach.BLL.XuLy;

public class XuLyThemSach
{
    private readonly AppDbContext _db;
    private readonly SinhMaChungTu _sinhMa;

    public XuLyThemSach(AppDbContext db, SinhMaChungTu sinhMa)
    {
        _db = db;
        _sinhMa = sinhMa;
    }

    public async Task<KiemTraSachTonTaiResponse> TraCuuDauSachAsync(KiemTraSachTonTaiRequest req, CancellationToken ct = default)
    {
        if (!string.IsNullOrWhiteSpace(req.MaVach))
        {
            var mv = req.MaVach.Trim();
            var trungMv = await _db.Sachs.FirstOrDefaultAsync(s => s.MaVach == mv, ct);
            if (trungMv is not null)
                return new KiemTraSachTonTaiResponse(true, trungMv.MaSach, $"Đầu sách đã tồn tại trong danh mục ({trungMv.MaSach}).");
        }

        var ten = req.TenSach.Trim().ToLower();
        var tacGia = req.TacGia.Trim().ToLower();
        var trungThongTin = await _db.Sachs.FirstOrDefaultAsync(
            s => s.TenSach.ToLower() == ten
                && s.TacGia.ToLower() == tacGia
                && s.NhaXuatBanID == req.NhaXuatBanID
                && s.NamXuatBan == req.NamXuatBan,
            ct);

        if (trungThongTin is not null)
            return new KiemTraSachTonTaiResponse(true, trungThongTin.MaSach, $"Đầu sách đã tồn tại trong danh mục ({trungThongTin.MaSach}).");

        return new KiemTraSachTonTaiResponse(false, null, null);
    }

    public async Task KiemTraDuLieuAsync(ThemSachRequest req, CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(req.TenSach))
            throw new LoiNghiepVu(MaLoiChuan.DU_LIEU, "Dữ liệu không hợp lệ: tên sách không được để trống.");

        if (string.IsNullOrWhiteSpace(req.TacGia))
            throw new LoiNghiepVu(MaLoiChuan.DU_LIEU, "Dữ liệu không hợp lệ: tác giả không được để trống.");

        if (req.NamXuatBan < 1900 || req.NamXuatBan > DateTime.Now.Year + 1)
            throw new LoiNghiepVu(MaLoiChuan.DU_LIEU, "Dữ liệu không hợp lệ: năm xuất bản không hợp lệ.");

        if (req.GiaBan <= 0)
            throw new LoiNghiepVu(MaLoiChuan.DU_LIEU, "Dữ liệu không hợp lệ: giá bán phải lớn hơn 0.");

        if (!await _db.TheLoais.AnyAsync(x => x.ID == req.TheLoaiID, ct))
            throw new LoiNghiepVu(MaLoiChuan.DU_LIEU, "Dữ liệu không hợp lệ: thể loại không tồn tại.");

        if (!await _db.NhaXuatBans.AnyAsync(x => x.ID == req.NhaXuatBanID, ct))
            throw new LoiNghiepVu(MaLoiChuan.DU_LIEU, "Dữ liệu không hợp lệ: nhà xuất bản không tồn tại.");

        if (req.ViTriLuuTruID.HasValue && !await _db.ViTriLuuTrus.AnyAsync(x => x.ID == req.ViTriLuuTruID.Value, ct))
            throw new LoiNghiepVu(MaLoiChuan.VI_TRI, "Vị trí lưu trữ không hợp lệ. Vị trí cũ được giữ nguyên.");
    }

    public Task<string> PhatSinhMaSachAsync(CancellationToken ct = default)
        => _sinhMa.SinhMaSachAsync(ct);

    public async Task<SachTomTatDto> LuuSachAsync(ThemSachRequest req, CancellationToken ct = default)
    {
        await KiemTraDuLieuAsync(req, ct);

        var kt = await TraCuuDauSachAsync(
            new KiemTraSachTonTaiRequest(req.MaVach, req.TenSach, req.TacGia, req.NhaXuatBanID, req.NamXuatBan),
            ct);
        if (kt.TonTai)
            throw new LoiNghiepVu(MaLoiChuan.SACH_TON_TAI, kt.ThongBao!, 409);

        var maSach = await PhatSinhMaSachAsync(ct);
        var maVach = string.IsNullOrWhiteSpace(req.MaVach)
            ? await _sinhMa.SinhMaVachNoiBoAsync(ct)
            : req.MaVach.Trim();

        var sach = new Sach
        {
            MaSach = maSach,
            MaVach = maVach,
            TenSach = req.TenSach.Trim(),
            TacGia = req.TacGia.Trim(),
            NamXuatBan = req.NamXuatBan,
            GiaBan = req.GiaBan,
            TrangThaiKinhDoanh = TrangThai.Sach.DangKinhDoanh,
            TheLoaiID = req.TheLoaiID,
            NhaXuatBanID = req.NhaXuatBanID,
            ViTriLuuTruID = req.ViTriLuuTruID
        };

        _db.Sachs.Add(sach);
        await _db.SaveChangesAsync(ct);

        // Tạo bản ghi tồn kho (0, 0) — không phải biến động tồn
        _db.TonKhos.Add(new TonKho
        {
            SachID = sach.ID,
            SoLuongTon = 0,
            SoLuongGiu = 0,
            NgayCapNhat = DateTime.Now
        });
        await _db.SaveChangesAsync(ct);

        return await LaySachTomTatAsync(sach.ID, ct);
    }

    private async Task<SachTomTatDto> LaySachTomTatAsync(int sachId, CancellationToken ct)
    {
        var s = await _db.Sachs
            .Include(x => x.TheLoai)
            .Include(x => x.NhaXuatBan)
            .Include(x => x.ViTriLuuTru)
            .Include(x => x.TonKho)
            .FirstAsync(x => x.ID == sachId, ct);

        return XuLyTraCuu.MapTomTat(s);
    }
}
