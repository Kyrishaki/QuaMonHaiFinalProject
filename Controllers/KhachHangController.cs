using LTWEB_QuaMonHai_CuoiKy.Models;
using LTWEB_QuaMonHai_CuoiKy.Services;
using LTWEB_QuaMonHai_CuoiKy.ViewModels;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Net.Http.Headers;
using System.Security.Claims;

namespace LTWEB_QuaMonHai_CuoiKy.Controllers
{
    public class KhachHangController : BaseApiController
    {
        public KhachHangController(IConsumeApi api) : base(api)
        {
        }

        #region Register
        [HttpGet]
        public IActionResult DangKy()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DangKy(RegisterVM model, IFormFile? Hinh)
        {
            if (ModelState.IsValid)
            {
                using var form = new MultipartFormDataContent();
                form.Add(new StringContent(model.MaKh ?? string.Empty), "MaKh");
                form.Add(new StringContent(model.MatKhau ?? string.Empty), "MatKhau");
                form.Add(new StringContent(model.HoTen ?? string.Empty), "HoTen");
                form.Add(new StringContent(model.GioiTinh.ToString()), "GioiTinh");
                form.Add(new StringContent(model.NgaySinh?.ToString("o") ?? DateTime.Now.ToString("o")), "NgaySinh");
                if (!string.IsNullOrWhiteSpace(model.DiaChi)) form.Add(new StringContent(model.DiaChi), "DiaChi");
                if (!string.IsNullOrWhiteSpace(model.DienThoai)) form.Add(new StringContent(model.DienThoai), "DienThoai");
                form.Add(new StringContent(model.Email ?? string.Empty), "Email");

                if (Hinh != null && Hinh.Length > 0)
                {
                    var fileContent = new StreamContent(Hinh.OpenReadStream());
                    fileContent.Headers.ContentType = new MediaTypeHeaderValue(Hinh.ContentType);
                    form.Add(fileContent, "Hinh", Hinh.FileName);
                }

                var res = await _api.PostFormAsync("KhachHang/dang-ky", form);
                if (res.Success)
                {
                    TempData["Success"] = "Đăng ký thành công! Vui lòng đăng nhập.";
                    return RedirectToAction(nameof(DangNhap));
                }

                ModelState.AddModelError(string.Empty, res.Message);
            }

            return View(model);
        }
        #endregion

        #region Login
        [HttpGet]
        public IActionResult DangNhap(string? ReturnUrl)
        {
            ViewBag.ReturnUrl = ReturnUrl;
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DangNhap(LoginVM model, string? ReturnUrl)
        {
            ViewBag.ReturnUrl = ReturnUrl;
            if (ModelState.IsValid)
            {
                var loginData = new { UserName = model.UserName, Password = model.Password };
                var res = await _api.PostAsync("KhachHang/dang-nhap", loginData);

                if (res.Success && res.Data != null)
                {
                    string token = (string)(res.Data.token ?? string.Empty);
                    string role = (string)(res.Data.role ?? "Customer");
                    string hoTen = (string)(res.Data.hoTen ?? model.UserName);
                    string email = (string)(res.Data.email ?? string.Empty);
                    string maKh = (string)(res.Data.maKh ?? model.UserName);

                    // Lưu JWT Token vào Session để gọi các API bảo mật tiếp theo
                    HttpContext.Session.SetString(JwtSessionKey, token);

                    var claims = new List<Claim>
                    {
                        new Claim(ClaimTypes.Email, email),
                        new Claim(ClaimTypes.Name, hoTen),
                        new Claim("CustomerID", maKh),
                        new Claim(ClaimTypes.Role, role)
                    };

                    var claimsIdentity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
                    var claimsPrincipal = new ClaimsPrincipal(claimsIdentity);

                    await HttpContext.SignInAsync(
                        CookieAuthenticationDefaults.AuthenticationScheme,
                        claimsPrincipal,
                        new AuthenticationProperties
                        {
                            IsPersistent = false,
                            ExpiresUtc = DateTimeOffset.UtcNow.AddMinutes(30)
                        });

                    if (!string.IsNullOrEmpty(ReturnUrl) && Url.IsLocalUrl(ReturnUrl))
                    {
                        return Redirect(ReturnUrl);
                    }

                    return RedirectToAction("Index", "Home");
                }

                ModelState.AddModelError(string.Empty, string.IsNullOrWhiteSpace(res.Message) ? "Sai tên đăng nhập hoặc mật khẩu." : res.Message);
            }

            return View(model);
        }
        #endregion

        #region Profile
        [Authorize]
        [HttpGet]
        public async Task<IActionResult> Profile()
        {
            if (!HasJwtToken()) return await ForceReloginAsync();

            var res = await _api.GetAsync("KhachHang/profile", null, GetJwtToken());
            if (IsUnauthorized(res) || !res.Success || res.Data == null)
            {
                return await ForceReloginAsync(res.Message);
            }

            var khachHang = res.GetData<KhachHang>();
            if (khachHang == null)
            {
                return await ForceReloginAsync();
            }

            var vm = new ProfileVM
            {
                MaKh = khachHang.MaKh,
                HoTen = khachHang.HoTen,
                GioiTinh = khachHang.GioiTinh,
                NgaySinh = khachHang.NgaySinh,
                DiaChi = khachHang.DiaChi,
                DienThoai = khachHang.DienThoai,
                Email = khachHang.Email,
                Hinh = khachHang.Hinh,
                VaiTro = khachHang.VaiTro
            };

            return View(vm);
        }

        [Authorize]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Profile(ProfileVM model, IFormFile? fHinh)
        {
            if (!HasJwtToken()) return await ForceReloginAsync();

            if (!ModelState.IsValid)
            {
                return View(model);
            }

            using var form = new MultipartFormDataContent();
            form.Add(new StringContent(model.HoTen ?? string.Empty), "HoTen");
            form.Add(new StringContent(model.Email ?? string.Empty), "Email");
            if (!string.IsNullOrWhiteSpace(model.DienThoai)) form.Add(new StringContent(model.DienThoai), "DienThoai");
            if (!string.IsNullOrWhiteSpace(model.DiaChi)) form.Add(new StringContent(model.DiaChi), "DiaChi");
            form.Add(new StringContent(model.NgaySinh.ToString("o")), "NgaySinh");
            form.Add(new StringContent(model.GioiTinh.ToString()), "GioiTinh");

            if (fHinh != null && fHinh.Length > 0)
            {
                var fileContent = new StreamContent(fHinh.OpenReadStream());
                fileContent.Headers.ContentType = new MediaTypeHeaderValue(fHinh.ContentType);
                form.Add(fileContent, "FHinh", fHinh.FileName);
            }

            var res = await _api.PutFormAsync("KhachHang/profile", form, GetJwtToken());
            if (IsUnauthorized(res)) return await ForceReloginAsync(res.Message);

            if (res.Success)
            {
                TempData["Success"] = "Cập nhật hồ sơ cá nhân thành công!";
                return RedirectToAction(nameof(Profile));
            }

            ModelState.AddModelError(string.Empty, res.Message);
            return View(model);
        }
        #endregion

        [Authorize]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DangXuat()
        {
            var token = GetJwtToken();
            if (!string.IsNullOrWhiteSpace(token))
            {
                await _api.PostAsync("KhachHang/dang-xuat", null, token);
            }

            HttpContext.Session.Remove(JwtSessionKey);
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            return RedirectToAction("Index", "Home");
        }

        [HttpGet]
        public IActionResult AccessDenied()
        {
            return View();
        }
    }
}
