using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.IdentityModel.Tokens;
using QuanLyCuaHangSach.BLL.Dto;

namespace QuanLyCuaHangSach.Api.BaoMat;

public class JwtService
{
    private readonly IConfiguration _config;

    public JwtService(IConfiguration config)
    {
        _config = config;
    }

    public string TaoToken(ThongTinPhienDto phien)
    {
        var key = _config["Jwt:Key"] ?? Environment.GetEnvironmentVariable("JWT_KEY");
        if (string.IsNullOrWhiteSpace(key) || key.Length < 32)
            throw new InvalidOperationException("Chưa cấu hình Jwt:Key (tối thiểu 32 ký tự) qua dotnet user-secrets hoặc biến môi trường JWT_KEY.");

        var issuer = _config["Jwt:Issuer"] ?? "MocThu.QuanLyCuaHangSach";
        var audience = _config["Jwt:Audience"] ?? "MocThu.Client";
        var expireMinutes = int.TryParse(_config["Jwt:ExpireMinutes"], out var m) ? m : 480;

        var claims = new[]
        {
            new Claim(JwtRegisteredClaimNames.Sub, phien.Id.ToString()),
            new Claim(ClaimTypes.NameIdentifier, phien.Id.ToString()),
            new Claim(ClaimTypes.Name, phien.HoTen),
            new Claim("username", phien.TenDangNhap),
            new Claim(ClaimTypes.Role, phien.VaiTro)
        };

        var credentials = new SigningCredentials(
            new SymmetricSecurityKey(Encoding.UTF8.GetBytes(key)),
            SecurityAlgorithms.HmacSha256);

        var token = new JwtSecurityToken(
            issuer: issuer,
            audience: audience,
            claims: claims,
            expires: DateTime.UtcNow.AddMinutes(expireMinutes),
            signingCredentials: credentials);

        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}
