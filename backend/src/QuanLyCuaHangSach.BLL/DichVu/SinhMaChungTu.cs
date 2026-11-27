using Microsoft.EntityFrameworkCore;
using QuanLyCuaHangSach.DAL;

namespace QuanLyCuaHangSach.BLL.DichVu;

public class SinhMaChungTu
{
    private readonly AppDbContext _db;

    public SinhMaChungTu(AppDbContext db)
    {
        _db = db;
    }

    public async Task<string> SinhMaTaiKhoanAsync(CancellationToken ct = default)
    {
        var max = await LaySoLonNhatAsync(
            _db.TaiKhoans.Select(x => x.MaTaiKhoan),
            _db.TaiKhoans.Local.Select(x => x.MaTaiKhoan),
            "TK",
            ct);
        return $"TK{max + 1:D3}";
    }

    public async Task<string> SinhMaSachAsync(CancellationToken ct = default)
    {
        var max = await LaySoLonNhatAsync(
            _db.Sachs.Select(x => x.MaSach),
            _db.Sachs.Local.Select(x => x.MaSach),
            "S",
            ct);
        return $"S{max + 1:D5}";
    }

    public async Task<string> SinhMaVachNoiBoAsync(CancellationToken ct = default)
    {
        var max = await LaySoLonNhatAsync(
            _db.Sachs.Select(x => x.MaSach),
            _db.Sachs.Local.Select(x => x.MaSach),
            "S",
            ct);

        for (int offset = 1; offset <= 1000; offset++)
        {
            var body12 = $"8935244{max + offset:D5}";
            var ean13 = TinhEan13(body12);
            var trung = await _db.Sachs.AnyAsync(s => s.MaVach == ean13, ct);
            if (!trung)
                return ean13;
        }

        throw new LoiNghiepVu(MaLoiChuan.GD_LOI, "Không thể phát sinh mã vạch nội bộ.");
    }

    public async Task<string> SinhMaDonDatNCCAsync(DateOnly ngay, CancellationToken ct = default)
    {
        var prefix = $"DDN-{ngay:yyMMdd}-";
        var max = await LaySoLonNhatAsync(
            _db.DonDatNCCs.Where(x => x.MaDon.StartsWith(prefix)).Select(x => x.MaDon),
            _db.DonDatNCCs.Local.Where(x => x.MaDon.StartsWith(prefix)).Select(x => x.MaDon),
            prefix,
            ct);
        return $"{prefix}{max + 1:D3}";
    }

    public async Task<string> SinhMaPhieuNhapAsync(DateOnly ngay, CancellationToken ct = default)
    {
        var prefix = $"PN-{ngay:yyMMdd}-";
        var max = await LaySoLonNhatAsync(
            _db.PhieuNhaps.Where(x => x.MaPhieu.StartsWith(prefix)).Select(x => x.MaPhieu),
            _db.PhieuNhaps.Local.Where(x => x.MaPhieu.StartsWith(prefix)).Select(x => x.MaPhieu),
            prefix,
            ct);
        return $"{prefix}{max + 1:D3}";
    }

    public async Task<string> SinhMaDonDatSachAsync(DateOnly ngay, CancellationToken ct = default)
    {
        var prefix = $"DDS-{ngay:yyMMdd}-";
        var max = await LaySoLonNhatAsync(
            _db.DonDatSachs.Where(x => x.MaDon.StartsWith(prefix)).Select(x => x.MaDon),
            _db.DonDatSachs.Local.Where(x => x.MaDon.StartsWith(prefix)).Select(x => x.MaDon),
            prefix,
            ct);
        return $"{prefix}{max + 1:D3}";
    }

    public async Task<string> SinhMaHoaDonAsync(DateTime thoiGian, CancellationToken ct = default)
    {
        var prefix = $"HD-{thoiGian:yyMMdd}-";
        var max = await LaySoLonNhatAsync(
            _db.HoaDons.Where(x => x.MaHoaDon.StartsWith(prefix)).Select(x => x.MaHoaDon),
            _db.HoaDons.Local.Where(x => x.MaHoaDon.StartsWith(prefix)).Select(x => x.MaHoaDon),
            prefix,
            ct);
        return $"{prefix}{max + 1:D4}";
    }

    public async Task<string> SinhMaPhieuKiemKeAsync(DateOnly ngay, CancellationToken ct = default)
    {
        var prefix = $"PKK-{ngay:yyMMdd}-";
        var max = await LaySoLonNhatAsync(
            _db.PhieuKiemKes.Where(x => x.MaPhieu.StartsWith(prefix)).Select(x => x.MaPhieu),
            _db.PhieuKiemKes.Local.Where(x => x.MaPhieu.StartsWith(prefix)).Select(x => x.MaPhieu),
            prefix,
            ct);
        return $"{prefix}{max + 1:D3}";
    }

    public async Task<string> SinhMaBienDongAsync(CancellationToken ct = default)
    {
        var max = await LaySoLonNhatAsync(
            _db.LichSuBienDongKhos.Select(x => x.MaBienDong),
            _db.LichSuBienDongKhos.Local.Select(x => x.MaBienDong),
            "BD",
            ct);
        return $"BD{max + 1:D6}";
    }

    private static async Task<int> LaySoLonNhatAsync(
        IQueryable<string> dbQuery,
        IEnumerable<string> localItems,
        string prefix,
        CancellationToken ct)
    {
        var dbList = await dbQuery.ToListAsync(ct);
        int max = 0;
        foreach (var code in dbList.Concat(localItems))
        {
            if (code.StartsWith(prefix, StringComparison.OrdinalIgnoreCase) &&
                int.TryParse(code[prefix.Length..], out var num) &&
                num > max)
            {
                max = num;
            }
        }
        return max;
    }

    private static string TinhEan13(string body12)
    {
        int sum = 0;
        for (int i = 0; i < 12; i++)
        {
            int digit = body12[i] - '0';
            sum += (i % 2 == 0) ? digit : digit * 3;
        }
        int checkDigit = (10 - (sum % 10)) % 10;
        return $"{body12}{checkDigit}";
    }
}
