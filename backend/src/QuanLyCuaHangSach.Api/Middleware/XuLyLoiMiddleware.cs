using System.Text.Json;
using QuanLyCuaHangSach.BLL;

namespace QuanLyCuaHangSach.Api.Middleware;

public class XuLyLoiMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<XuLyLoiMiddleware> _logger;

    public XuLyLoiMiddleware(RequestDelegate next, ILogger<XuLyLoiMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (LoiNghiepVu ex)
        {
            context.Response.StatusCode = ex.MaHttp;
            context.Response.ContentType = "application/problem+json; charset=utf-8";

            var body = new
            {
                title = ex.ThongBao,
                status = ex.MaHttp,
                maLoi = ex.MaLoi,
                thongBao = ex.ThongBao
            };
            await context.Response.WriteAsync(JsonSerializer.Serialize(body));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Lỗi không mong muốn khi xử lý {Path}", context.Request.Path);
            context.Response.StatusCode = 500;
            context.Response.ContentType = "application/problem+json; charset=utf-8";

            var body = new
            {
                title = "Chưa hoàn tất giao dịch. Dữ liệu đã được hoàn tác, vui lòng thử lại.",
                status = 500,
                maLoi = MaLoiChuan.GD_LOI,
                thongBao = "Chưa hoàn tất giao dịch. Dữ liệu đã được hoàn tác, vui lòng thử lại."
            };
            await context.Response.WriteAsync(JsonSerializer.Serialize(body));
        }
    }
}
