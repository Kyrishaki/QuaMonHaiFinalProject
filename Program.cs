using LTWEB_QuaMonHai_CuoiKy.Extensions;
using LTWEB_QuaMonHai_CuoiKy.Middlewares;

var builder = WebApplication.CreateBuilder(args);

// Đăng ký toàn bộ Services, DI, HttpClientFactory, Auth, Session, CSRF (Chương 4, 5, 6)
builder.Services.ConfigureCustomServices(builder.Configuration, builder.Environment);

var app = builder.Build();

// Cấu hình Middleware Pipeline đúng thứ tự chuẩn ASP.NET Core (Chương 5)
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseCookiePolicy();

app.UseRouting();

app.UseSession();
app.UseAuthentication();
app.UseAuthorization();

// Custom Middleware phòng chống XSS (Chương 5)
app.UseMiddleware<AntiXssMiddleware>();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
