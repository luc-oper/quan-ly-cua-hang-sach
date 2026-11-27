using System.Security.Claims;
using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using QuanLyCuaHangSach.Api.BaoMat;
using QuanLyCuaHangSach.Api.Middleware;
using QuanLyCuaHangSach.BLL.DichVu;
using QuanLyCuaHangSach.BLL.XuLy;
using QuanLyCuaHangSach.DAL;
using QuanLyCuaHangSach.DAL.Entities;
using QuanLyCuaHangSach.DAL.HangSo;
using QuanLyCuaHangSach.DAL.Seed;

var builder = WebApplication.CreateBuilder(args);

var provider = builder.Configuration["DatabaseProvider"] ?? "SqlServer";
if (provider.Equals("Sqlite", StringComparison.OrdinalIgnoreCase))
{
    var cs = builder.Configuration.GetConnectionString("SqliteConnection")
        ?? Environment.GetEnvironmentVariable("QLCHS_SQLITE_CONNECTION")
        ?? "Data Source=quanlycuahangsach.db";
    builder.Services.AddDbContext<AppDbContext>(opt => opt.UseSqlite(cs));
}
else
{
    var cs = builder.Configuration.GetConnectionString("DefaultConnection")
        ?? Environment.GetEnvironmentVariable("QLCHS_SQLSERVER_CONNECTION")
        ?? throw new InvalidOperationException("Chưa cấu hình ConnectionStrings:DefaultConnection qua user-secrets hoặc biến môi trường.");
    builder.Services.AddDbContext<AppDbContext>(opt => opt.UseSqlServer(cs));
}

// Dịch vụ dùng chung & mật khẩu
builder.Services.AddSingleton<IPasswordHasher<TaiKhoan>, PasswordHasher<TaiKhoan>>();
builder.Services.AddSingleton<JwtService>();
builder.Services.AddScoped<SinhMaChungTu>();
builder.Services.AddScoped<DichVuTonKho>();

// 15 lớp điều khiển XuLy*
builder.Services.AddScoped<XuLyDangNhap>();
builder.Services.AddScoped<XuLyTaiKhoan>();
builder.Services.AddScoped<XuLyThemSach>();
builder.Services.AddScoped<XuLyCapNhatSach>();
builder.Services.AddScoped<XuLyViTriLuuTru>();
builder.Services.AddScoped<XuLyNgungKinhDoanh>();
builder.Services.AddScoped<XuLyTraCuu>();
builder.Services.AddScoped<XuLyDonDatNCC>();
builder.Services.AddScoped<XuLyDuyetDonDat>();
builder.Services.AddScoped<XuLyPhieuNhap>();
builder.Services.AddScoped<XuLyDuyetPhieuNhap>();
builder.Services.AddScoped<XuLyDonDatSach>();
builder.Services.AddScoped<XuLyBanHang>();
builder.Services.AddScoped<XuLyKiemKe>();
builder.Services.AddScoped<XuLyDuyetKiemKe>();

// Xác thực JWT + kiểm tra tài khoản còn hoạt động trên mỗi request
var jwtKey = builder.Configuration["Jwt:Key"] ?? Environment.GetEnvironmentVariable("JWT_KEY");
if (string.IsNullOrWhiteSpace(jwtKey) || jwtKey.Length < 32)
    throw new InvalidOperationException("Chưa cấu hình Jwt:Key (tối thiểu 32 ký tự) qua user-secrets hoặc biến môi trường JWT_KEY.");

var jwtIssuer = builder.Configuration["Jwt:Issuer"] ?? "MocThu.QuanLyCuaHangSach";
var jwtAudience = builder.Configuration["Jwt:Audience"] ?? "MocThu.Client";

builder.Services
    .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = jwtIssuer,
            ValidAudience = jwtAudience,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey)),
            RoleClaimType = ClaimTypes.Role,
            NameClaimType = ClaimTypes.Name
        };

        options.Events = new JwtBearerEvents
        {
            OnTokenValidated = async context =>
            {
                var sub = context.Principal?.FindFirstValue(ClaimTypes.NameIdentifier)
                    ?? context.Principal?.FindFirstValue("sub");

                if (!int.TryParse(sub, out var taiKhoanId))
                {
                    context.Fail("Token không hợp lệ.");
                    return;
                }

                var db = context.HttpContext.RequestServices.GetRequiredService<AppDbContext>();
                var trangThai = await db.TaiKhoans
                    .Where(x => x.ID == taiKhoanId)
                    .Select(x => x.TrangThai)
                    .FirstOrDefaultAsync();

                if (trangThai != TrangThai.TaiKhoan.HoatDong)
                    context.Fail("Tài khoản không còn hoạt động.");
            }
        };
    });

builder.Services.AddAuthorization();

builder.Services.AddCors(options =>
{
    options.AddPolicy("AngularDev", policy =>
    {
        policy.WithOrigins("http://localhost:4200", "http://127.0.0.1:4200")
            .AllowAnyHeader()
            .AllowAnyMethod();
    });
});

builder.Services.AddControllers();

var app = builder.Build();

// Khởi tạo CSDL & dữ liệu mẫu
if (!builder.Configuration.GetValue<bool>("SkipStartupInit"))
{
    using var scope = app.Services.CreateScope();
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    var hasher = scope.ServiceProvider.GetRequiredService<IPasswordHasher<TaiKhoan>>();

    if (db.Database.IsSqlite())
        await db.Database.EnsureCreatedAsync();
    else
        await db.Database.MigrateAsync();

    var matKhauDemo = builder.Configuration["Seed:DemoPassword"]
        ?? Environment.GetEnvironmentVariable("SEED_DEMO_PASSWORD");
    if (!string.IsNullOrWhiteSpace(matKhauDemo))
        await DuLieuMau.KhoiTaoAsync(db, hasher.HashPassword, matKhauDemo);
}

app.UseMiddleware<XuLyLoiMiddleware>();
app.UseCors("AngularDev");
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();

app.Run();

public partial class Program { }
