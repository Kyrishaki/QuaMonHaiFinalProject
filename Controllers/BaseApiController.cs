using LTWEB_QuaMonHai_CuoiKy.Models;
using LTWEB_QuaMonHai_CuoiKy.Services;
using LTWEB_QuaMonHai_CuoiKy.ViewModels;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace LTWEB_QuaMonHai_CuoiKy.Controllers
{
    public abstract class BaseApiController : Controller
    {
        protected const string JwtSessionKey = "JWT_TOKEN";
        protected readonly IConsumeApi _api;

        protected BaseApiController(IConsumeApi api)
        {
            _api = api;
        }

        protected string GetJwtToken()
        {
            return HttpContext.Session.GetString(JwtSessionKey) ?? string.Empty;
        }

        protected bool HasJwtToken()
        {
            return !string.IsNullOrWhiteSpace(GetJwtToken());
        }

        protected async Task<IActionResult> ForceReloginAsync(string? message = null)
        {
            HttpContext.Session.Remove(JwtSessionKey);
            await HttpContext.SignOutAsync();
            TempData["Error"] = message ?? "Phiên đăng nhập đã hết hạn. Vui lòng đăng nhập lại.";
            return RedirectToAction("DangNhap", "KhachHang");
        }

        protected static bool IsUnauthorized(ResponseData res)
        {
            return res.StatusCode == StatusCodes.Status401Unauthorized;
        }

        protected static T? ConvertDynamic<T>(dynamic? data)
        {
            if (data == null) return default;
            if (data is T typed) return typed;
            if (data is JToken token) return token.ToObject<T>();
            return JsonConvert.DeserializeObject<T>(JsonConvert.SerializeObject(data));
        }

        protected async Task<List<HangHoa>> LoadProductCatalogAsync(
            int? loaiId,
            string? searchQuery,
            string? priceRange,
            int page = 1,
            int pageSize = 9)
        {
            if (page < 1) page = 1;

            var resDanhMuc = await _api.GetAsync("HangHoas/danh-muc");
            ViewBag.DanhMucs = resDanhMuc.Success
                ? (resDanhMuc.GetData<List<Loai>>() ?? new List<Loai>())
                : new List<Loai>();

            ViewBag.CurrentLoai = loaiId;

            var pars = new Dictionary<string, dynamic>
            {
                { "page", page },
                { "pageSize", pageSize }
            };

            if (loaiId.HasValue) pars.Add("loaiId", loaiId.Value);
            if (!string.IsNullOrWhiteSpace(searchQuery)) pars.Add("searchQuery", searchQuery.Trim());
            if (!string.IsNullOrWhiteSpace(priceRange)) pars.Add("priceRange", priceRange.Trim());

            var resHangHoa = await _api.GetAsync("HangHoas", pars);
            var items = new List<HangHoa>();

            if (resHangHoa.Success && resHangHoa.Data != null)
            {
                var pagedData = resHangHoa.Data;
                ViewBag.CurrentPage = (int)(pagedData.currentPage ?? page);
                ViewBag.TotalPages = (int)(pagedData.totalPages ?? 1);

                if (pagedData.items != null)
                {
                    items = ConvertDynamic<List<HangHoa>>(pagedData.items) ?? new List<HangHoa>();
                }
            }
            else
            {
                ViewBag.CurrentPage = 1;
                ViewBag.TotalPages = 1;
                if (!resHangHoa.Success && !string.IsNullOrWhiteSpace(resHangHoa.Message))
                {
                    ViewBag.ApiError = resHangHoa.Message;
                }
            }

            return items;
        }
    }
}
