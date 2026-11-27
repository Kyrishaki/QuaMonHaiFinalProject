using LTWEB_QuaMonHai_CuoiKy.Models;
using LTWEB_QuaMonHai_CuoiKy.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Net.Http.Headers;

namespace LTWEB_QuaMonHai_CuoiKy.Controllers
{
    public class HangHoasController : BaseApiController
    {
        public HangHoasController(IConsumeApi api) : base(api)
        {
        }

        // GET: HangHoas
        public async Task<IActionResult> Index(int? loaiId, string? searchQuery, string? priceRange, int page = 1)
        {
            var items = await LoadProductCatalogAsync(loaiId, searchQuery, priceRange, page);
            return View(items);
        }

        // GET: HangHoas/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var res = await _api.GetAsync($"HangHoas/{id}");
            if (!res.Success || res.Data == null) return NotFound();

            var hangHoa = res.GetData<HangHoa>();
            if (hangHoa == null) return NotFound();

            return View(hangHoa);
        }

        // ================= KHU VỰC BẢO MẬT: CHỈ ADMIN MỚI ĐƯỢC VÀO =================

        // GET: HangHoas/Create
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Create()
        {
            if (!HasJwtToken()) return await ForceReloginAsync();

            await LoadDropdownsAsync();
            return View(new HangHoa { NgaySx = DateTime.Today, MaNcc = "NK" });
        }

        // POST: HangHoas/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Create(HangHoa hangHoa, IFormFile? fHinh)
        {
            if (!HasJwtToken()) return await ForceReloginAsync();

            if (!ModelState.IsValid)
            {
                await LoadDropdownsAsync(hangHoa.MaLoai, hangHoa.MaNcc);
                return View(hangHoa);
            }

            using var form = BuildHangHoaFormContent(hangHoa, fHinh);
            var res = await _api.PostFormAsync("HangHoas", form, GetJwtToken());

            if (IsUnauthorized(res)) return await ForceReloginAsync(res.Message);

            if (res.Success)
            {
                TempData["Success"] = "Thêm mới sản phẩm thành công!";
                return RedirectToAction(nameof(Index));
            }

            ModelState.AddModelError(string.Empty, res.Message);
            await LoadDropdownsAsync(hangHoa.MaLoai, hangHoa.MaNcc);
            return View(hangHoa);
        }

        // GET: HangHoas/Edit/5
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();
            if (!HasJwtToken()) return await ForceReloginAsync();

            var res = await _api.GetAsync($"HangHoas/{id}");
            if (!res.Success || res.Data == null) return NotFound();

            var hangHoa = res.GetData<HangHoa>();
            if (hangHoa == null) return NotFound();

            await LoadDropdownsAsync(hangHoa.MaLoai, hangHoa.MaNcc);
            return View(hangHoa);
        }

        // POST: HangHoas/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Edit(int id, HangHoa hangHoa, IFormFile? fHinh)
        {
            if (!HasJwtToken()) return await ForceReloginAsync();

            if (!ModelState.IsValid)
            {
                await LoadDropdownsAsync(hangHoa.MaLoai, hangHoa.MaNcc);
                return View(hangHoa);
            }

            using var form = BuildHangHoaFormContent(hangHoa, fHinh);
            var res = await _api.PutFormAsync($"HangHoas/{id}", form, GetJwtToken());

            if (IsUnauthorized(res)) return await ForceReloginAsync(res.Message);

            if (res.Success)
            {
                TempData["Success"] = "Cập nhật sản phẩm thành công!";
                return RedirectToAction(nameof(Index));
            }

            ModelState.AddModelError(string.Empty, res.Message);
            await LoadDropdownsAsync(hangHoa.MaLoai, hangHoa.MaNcc);
            return View(hangHoa);
        }

        // GET: HangHoas/Delete/5
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();
            if (!HasJwtToken()) return await ForceReloginAsync();

            var res = await _api.GetAsync($"HangHoas/{id}");
            if (!res.Success || res.Data == null) return NotFound();

            var hangHoa = res.GetData<HangHoa>();
            if (hangHoa == null) return NotFound();

            return View(hangHoa);
        }

        // POST: HangHoas/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            if (!HasJwtToken()) return await ForceReloginAsync();

            var res = await _api.DeleteAsync($"HangHoas/{id}", null, GetJwtToken());

            if (IsUnauthorized(res)) return await ForceReloginAsync(res.Message);

            if (res.Success)
            {
                TempData["Success"] = "Đã xóa sản phẩm!";
            }
            else
            {
                TempData["Error"] = res.Message;
            }

            return RedirectToAction(nameof(Index));
        }

        private async Task LoadDropdownsAsync(int? selectedLoai = null, string? selectedNcc = null)
        {
            var resDanhMuc = await _api.GetAsync("HangHoas/danh-muc");
            var listLoai = resDanhMuc.Success
                ? (resDanhMuc.GetData<List<Loai>>() ?? new List<Loai>())
                : new List<Loai>();

            ViewData["MaLoai"] = new SelectList(listLoai, "MaLoai", "TenLoai", selectedLoai);

            // Lấy danh sách Nhà cung cấp từ API (fallback danh sách mặc định Hshop2023 nếu API chưa mở endpoint)
            var resNcc = await _api.GetAsync("HangHoas/nha-cung-cap");
            var listNcc = resNcc.Success
                ? (resNcc.GetData<List<NhaCungCap>>() ?? new List<NhaCungCap>())
                : new List<NhaCungCap>();

            if (!listNcc.Any())
            {
                listNcc = new List<NhaCungCap>
                {
                    new() { MaNcc = "NK", TenCongTy = "Nhà cung cấp mặc định (NK)" },
                    new() { MaNcc = "AP", TenCongTy = "Apple (AP)" },
                    new() { MaNcc = "SS", TenCongTy = "Samsung (SS)" },
                    new() { MaNcc = "SM", TenCongTy = "Siemens (SM)" }
                };

                if (!string.IsNullOrWhiteSpace(selectedNcc) && !listNcc.Any(n => n.MaNcc == selectedNcc))
                {
                    listNcc.Insert(0, new NhaCungCap { MaNcc = selectedNcc, TenCongTy = selectedNcc });
                }
            }

            ViewData["MaNcc"] = new SelectList(listNcc, "MaNcc", "TenCongTy", selectedNcc ?? "NK");
        }

        private static MultipartFormDataContent BuildHangHoaFormContent(HangHoa hangHoa, IFormFile? fHinh)
        {
            var form = new MultipartFormDataContent();
            form.Add(new StringContent(hangHoa.TenHh ?? string.Empty), "TenHh");
            if (!string.IsNullOrWhiteSpace(hangHoa.TenAlias)) form.Add(new StringContent(hangHoa.TenAlias), "TenAlias");
            form.Add(new StringContent(hangHoa.MaLoai.ToString()), "MaLoai");
            if (!string.IsNullOrWhiteSpace(hangHoa.MoTaDonVi)) form.Add(new StringContent(hangHoa.MoTaDonVi), "MoTaDonVi");
            form.Add(new StringContent((hangHoa.DonGia ?? 0).ToString()), "DonGia");
            form.Add(new StringContent(hangHoa.NgaySx.ToString("o")), "NgaySx");
            form.Add(new StringContent(hangHoa.GiamGia.ToString()), "GiamGia");
            if (!string.IsNullOrWhiteSpace(hangHoa.MoTa)) form.Add(new StringContent(hangHoa.MoTa), "MoTa");
            form.Add(new StringContent(string.IsNullOrWhiteSpace(hangHoa.MaNcc) ? "NK" : hangHoa.MaNcc), "MaNcc");

            if (fHinh != null && fHinh.Length > 0)
            {
                var fileContent = new StreamContent(fHinh.OpenReadStream());
                fileContent.Headers.ContentType = new MediaTypeHeaderValue(fHinh.ContentType);
                form.Add(fileContent, "FHinh", fHinh.FileName);
            }

            return form;
        }
    }
}
