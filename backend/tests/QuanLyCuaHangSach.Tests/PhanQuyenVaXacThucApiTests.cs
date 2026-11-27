using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using QuanLyCuaHangSach.BLL.Dto;
using QuanLyCuaHangSach.DAL;
using QuanLyCuaHangSach.DAL.Seed;
using Xunit;

namespace QuanLyCuaHangSach.Tests;

public class PhanQuyenVaXacThucApiTests : IAsyncLifetime
{
    private SqliteConnection _conn = null!;
    private WebApplicationFactory<Program> _factory = null!;
    private HttpClient _client = null!;

    private const string MatKhauTest = "TestPass@123";
    private const string JwtKeyTest = "TestOnly_JwtSigningKey_Min32Characters_2026!";

    public async Task InitializeAsync()
    {
        _conn = new SqliteConnection("DataSource=:memory:");
        await _conn.OpenAsync();

        _factory = new WebApplicationFactory<Program>()
            .WithWebHostBuilder(builder =>
            {
                builder.UseSetting("DatabaseProvider", "Sqlite");
                builder.UseSetting("Jwt:Key", JwtKeyTest);
                builder.UseSetting("Seed:DemoPassword", MatKhauTest);
                builder.ConfigureServices(services =>
                {
                    services.RemoveAll<DbContextOptions<AppDbContext>>();
                    services.RemoveAll<AppDbContext>();
                    services.AddDbContext<AppDbContext>(opt => opt.UseSqlite(_conn));
                });
            });

        _client = _factory.CreateClient();
    }

    public async Task DisposeAsync()
    {
        _client.Dispose();
        await _factory.DisposeAsync();
        await _conn.DisposeAsync();
    }

    private async Task<string> LayTokenAsync(string tenDangNhap, string matKhau = MatKhauTest)
    {
        var resp = await _client.PostAsJsonAsync("/api/dang-nhap", new DangNhapRequest(tenDangNhap, matKhau));
        Assert.Equal(HttpStatusCode.OK, resp.StatusCode);
        var data = await resp.Content.ReadFromJsonAsync<DangNhapResponse>();
        Assert.NotNull(data);
        return data!.Token;
    }

    [Fact]
    public async Task KhongCoToken_Tra401()
    {
        var resp = await _client.GetAsync("/api/tai-khoan");
        Assert.Equal(HttpStatusCode.Unauthorized, resp.StatusCode);
    }

    [Fact]
    public async Task ChanSaiVaiTro_Tra403_VaDungVaiTro_Tra200()
    {
        var tokenThuNgan = await LayTokenAsync("thungan1");
        var tokenKho = await LayTokenAsync("kho1");
        var tokenQuanLy = await LayTokenAsync("quanly");

        // Thu ngân gọi API của Ban Quản lý → 403
        using (var req = new HttpRequestMessage(HttpMethod.Get, "/api/tai-khoan"))
        {
            req.Headers.Authorization = new AuthenticationHeaderValue("Bearer", tokenThuNgan);
            var resp = await _client.SendAsync(req);
            Assert.Equal(HttpStatusCode.Forbidden, resp.StatusCode);
        }

        // Thu ngân gọi API của Nhân viên kho → 403
        using (var req = new HttpRequestMessage(HttpMethod.Get, "/api/don-dat-ncc"))
        {
            req.Headers.Authorization = new AuthenticationHeaderValue("Bearer", tokenThuNgan);
            var resp = await _client.SendAsync(req);
            Assert.Equal(HttpStatusCode.Forbidden, resp.StatusCode);
        }

        // Nhân viên kho gọi API của Thu ngân → 403
        using (var req = new HttpRequestMessage(HttpMethod.Get, "/api/don-dat-sach"))
        {
            req.Headers.Authorization = new AuthenticationHeaderValue("Bearer", tokenKho);
            var resp = await _client.SendAsync(req);
            Assert.Equal(HttpStatusCode.Forbidden, resp.StatusCode);
        }

        // Ban Quản lý gọi đúng API của mình → 200
        using (var req = new HttpRequestMessage(HttpMethod.Get, "/api/tai-khoan"))
        {
            req.Headers.Authorization = new AuthenticationHeaderValue("Bearer", tokenQuanLy);
            var resp = await _client.SendAsync(req);
            Assert.Equal(HttpStatusCode.OK, resp.StatusCode);
        }
    }

    [Fact]
    public async Task TaiKhoanBiKhoaGiuaPhien_TokenCuBiChan401()
    {
        var tokenKho2 = await LayTokenAsync("kho2");
        var tokenQuanLy = await LayTokenAsync("quanly");

        // Trước khi khóa: kho2 gọi được /api/don-dat-ncc
        using (var req = new HttpRequestMessage(HttpMethod.Get, "/api/don-dat-ncc"))
        {
            req.Headers.Authorization = new AuthenticationHeaderValue("Bearer", tokenKho2);
            var resp = await _client.SendAsync(req);
            Assert.Equal(HttpStatusCode.OK, resp.StatusCode);
        }

        // Ban Quản lý khóa kho2
        int kho2Id;
        using (var scope = _factory.Services.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
            kho2Id = (await db.TaiKhoans.FirstAsync(x => x.TenDangNhap == "kho2")).ID;
        }

        using (var req = new HttpRequestMessage(HttpMethod.Post, $"/api/tai-khoan/{kho2Id}/khoa"))
        {
            req.Headers.Authorization = new AuthenticationHeaderValue("Bearer", tokenQuanLy);
            var resp = await _client.SendAsync(req);
            Assert.Equal(HttpStatusCode.OK, resp.StatusCode);
        }

        // Sau khi khóa: token cũ của kho2 lập tức nhận 401
        using (var req = new HttpRequestMessage(HttpMethod.Get, "/api/don-dat-ncc"))
        {
            req.Headers.Authorization = new AuthenticationHeaderValue("Bearer", tokenKho2);
            var resp = await _client.SendAsync(req);
            Assert.Equal(HttpStatusCode.Unauthorized, resp.StatusCode);
        }
    }

    [Fact]
    public async Task SaiMatKhau5Lan_TuDongKhoaTaiKhoan()
    {
        for (int i = 1; i <= 4; i++)
        {
            var resp = await _client.PostAsJsonAsync("/api/dang-nhap", new DangNhapRequest("kho1", "sai_mk"));
            Assert.Equal(HttpStatusCode.Unauthorized, resp.StatusCode);
        }

        // Lần thứ 5 tự động khóa → 403 DN_KHOA
        var resp5 = await _client.PostAsJsonAsync("/api/dang-nhap", new DangNhapRequest("kho1", "sai_mk"));
        Assert.Equal(HttpStatusCode.Forbidden, resp5.StatusCode);

        // Đăng nhập lại bằng mật khẩu đúng vẫn bị chặn 403
        var respDung = await _client.PostAsJsonAsync("/api/dang-nhap", new DangNhapRequest("kho1", MatKhauTest));
        Assert.Equal(HttpStatusCode.Forbidden, respDung.StatusCode);
    }
}
