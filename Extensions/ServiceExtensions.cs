using LTWEB_QuaMonHai_CuoiKy.Services;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.CookiePolicy;
using Microsoft.AspNetCore.Mvc;

namespace LTWEB_QuaMonHai_CuoiKy.Extensions
{
    /// <summary>
    /// Gom cấu hình DI & Security theo mô hình Extension Method (Chương 3 & Chương 4 - Advanced DI, Chương 5 - CSRF/Security).
    /// </summary>
    public static class ServiceExtensions
    {
        public static IServiceCollection ConfigureCustomServices(
            this IServiceCollection services,
            IConfiguration configuration,
            IWebHostEnvironment environment)
        {
            // MVC Controllers + Tự động kiểm tra CSRF token cho mọi POST/PUT/DELETE (Chương 5 - Prevent CSRF)
            services.AddControllersWithViews(options =>
            {
                options.Filters.Add(new AutoValidateAntiforgeryTokenAttribute());
            });

            // Cấu hình Antiforgery Header cho AJAX (Chương 5)
            services.AddAntiforgery(options =>
            {
                options.HeaderName = "X-CSRF-TOKEN";
                options.Cookie.HttpOnly = true;
                options.Cookie.SameSite = SameSiteMode.Strict;
            });

            // Cấu hình CookiePolicy (Chương 5 - Prevent CSRF)
            services.Configure<CookiePolicyOptions>(options =>
            {
                options.MinimumSameSitePolicy = SameSiteMode.Strict;
                options.HttpOnly = HttpOnlyPolicy.Always;
                options.Secure = CookieSecurePolicy.SameAsRequest;
            });

            // Singleton AppSettings (Chương 4 - Advanced DI)
            services.AddSingleton<IAppSettings, AppSettings>();

            // HttpClientFactory + ConsumeApi Service (Chương 6 - Consume APIs)
            var timeoutSeconds = configuration.GetValue<int?>("ApiSettings:TimeoutSeconds") ?? 30;
            var httpClientBuilder = services.AddHttpClient("ApiClient", client =>
            {
                client.Timeout = TimeSpan.FromSeconds(timeoutSeconds > 0 ? timeoutSeconds : 30);
            });

            // Chỉ bỏ qua chứng chỉ SSL tự ký trong môi trường Development
            if (environment.IsDevelopment())
            {
                httpClientBuilder.ConfigurePrimaryHttpMessageHandler(() => new HttpClientHandler
                {
                    ServerCertificateCustomValidationCallback =
                        HttpClientHandler.DangerousAcceptAnyServerCertificateValidator
                });
            }

            services.AddScoped<IConsumeApi, ConsumeApi>();

            // Cookie Authentication đồng bộ thời hạn với Session (30 phút)
            services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
                .AddCookie(options =>
                {
                    options.LoginPath = "/KhachHang/DangNhap";
                    options.AccessDeniedPath = "/KhachHang/AccessDenied";
                    options.ExpireTimeSpan = TimeSpan.FromMinutes(30);
                    options.SlidingExpiration = true;
                    options.Cookie.HttpOnly = true;
                    options.Cookie.SameSite = SameSiteMode.Strict;
                });

            // Session lưu JWT Token
            services.AddDistributedMemoryCache();
            services.AddSession(options =>
            {
                options.IdleTimeout = TimeSpan.FromMinutes(30);
                options.Cookie.HttpOnly = true;
                options.Cookie.IsEssential = true;
                options.Cookie.SameSite = SameSiteMode.Strict;
            });

            return services;
        }
    }
}
