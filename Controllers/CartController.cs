using LTWEB_QuaMonHai_CuoiKy.Services;
using LTWEB_QuaMonHai_CuoiKy.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LTWEB_QuaMonHai_CuoiKy.Controllers
{
    [Authorize]
    public class CartController : BaseApiController
    {
        public CartController(IConsumeApi api) : base(api)
        {
        }

        // GET: Cart
        public async Task<IActionResult> Index()
        {
            if (!HasJwtToken()) return await ForceReloginAsync();

            var res = await _api.GetAsync("Cart", null, GetJwtToken());
            if (IsUnauthorized(res)) return await ForceReloginAsync(res.Message);

            var cartItems = new List<CartItem>();
            if (res.Success && res.Data != null && res.Data.items != null)
            {
                cartItems = ConvertDynamic<List<CartItem>>(res.Data.items) ?? new List<CartItem>();
            }
            else if (!res.Success && !string.IsNullOrWhiteSpace(res.Message))
            {
                TempData["Error"] = res.Message;
            }

            return View(cartItems);
        }

        // POST: Cart/AddToCart/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddToCart(int id, int quantity = 1)
        {
            if (!HasJwtToken()) return await ForceReloginAsync();
            if (quantity < 1) quantity = 1;

            var res = await _api.PostAsync($"Cart/add/{id}?quantity={quantity}", null, GetJwtToken());
            if (IsUnauthorized(res)) return await ForceReloginAsync(res.Message);

            if (res.Success)
            {
                TempData["Success"] = "Đã thêm sản phẩm vào giỏ hàng!";
            }
            else
            {
                TempData["Error"] = res.Message;
            }

            return RedirectToAction(nameof(Index));
        }

        // POST: Cart/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            if (!HasJwtToken()) return await ForceReloginAsync();

            var res = await _api.DeleteAsync($"Cart/delete/{id}", null, GetJwtToken());
            if (IsUnauthorized(res)) return await ForceReloginAsync(res.Message);

            if (res.Success)
            {
                TempData["Success"] = "Đã xóa sản phẩm khỏi giỏ hàng.";
            }
            else
            {
                TempData["Error"] = res.Message;
            }

            return RedirectToAction(nameof(Index));
        }

        // POST: Cart/UpdateQuantity
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateQuantity(int id, int delta)
        {
            if (!HasJwtToken()) return await ForceReloginAsync();

            var res = await _api.PutAsync($"Cart/update-quantity/{id}?delta={delta}", null, GetJwtToken());
            if (IsUnauthorized(res)) return await ForceReloginAsync(res.Message);

            if (!res.Success)
            {
                TempData["Error"] = res.Message;
            }

            return RedirectToAction(nameof(Index));
        }

        // GET: Cart/Checkout
        [HttpGet]
        public async Task<IActionResult> Checkout()
        {
            if (!HasJwtToken()) return await ForceReloginAsync();

            var res = await _api.GetAsync("Cart/checkout", null, GetJwtToken());
            if (IsUnauthorized(res)) return await ForceReloginAsync(res.Message);

            if (!res.Success || res.Data == null)
            {
                TempData["Error"] = string.IsNullOrWhiteSpace(res.Message)
                    ? "Không thể lấy thông tin thanh toán."
                    : res.Message;
                return RedirectToAction(nameof(Index));
            }

            var model = new CheckoutVM();
            if (res.Data.customerInfo != null)
            {
                model.HoTen = (string)(res.Data.customerInfo.hoTen ?? string.Empty);
                model.DiaChi = (string)(res.Data.customerInfo.diaChi ?? string.Empty);
            }

            PopulateCheckoutViewBag(res.Data);
            return View(model);
        }

        // POST: Cart/Checkout
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Checkout(CheckoutVM model)
        {
            if (!HasJwtToken()) return await ForceReloginAsync();

            if (ModelState.IsValid)
            {
                var body = new
                {
                    HoTen = model.HoTen,
                    DiaChi = model.DiaChi,
                    GhiChu = model.GhiChu
                };

                var res = await _api.PostAsync("Cart/checkout", body, GetJwtToken());
                if (IsUnauthorized(res)) return await ForceReloginAsync(res.Message);

                if (res.Success && res.Data != null)
                {
                    int orderId = (int)(res.Data.orderId ?? 0);
                    return RedirectToAction(nameof(Success), new { id = orderId });
                }

                ModelState.AddModelError(string.Empty, string.IsNullOrWhiteSpace(res.Message) ? "Đặt hàng thất bại." : res.Message);
            }

            // Nếu thất bại thì nạp lại giỏ hàng để hiển thị
            var resCart = await _api.GetAsync("Cart/checkout", null, GetJwtToken());
            if (IsUnauthorized(resCart)) return await ForceReloginAsync(resCart.Message);

            if (resCart.Success && resCart.Data != null)
            {
                PopulateCheckoutViewBag(resCart.Data);
            }

            return View(model);
        }

        // GET: Cart/Success/5
        public IActionResult Success(int id)
        {
            ViewBag.OrderId = id;
            return View();
        }

        private void PopulateCheckoutViewBag(dynamic data)
        {
            if (data.cartItems != null)
            {
                ViewBag.Cart = ConvertDynamic<List<CartItem>>(data.cartItems) ?? new List<CartItem>();
            }
            else
            {
                ViewBag.Cart = new List<CartItem>();
            }

            ViewBag.TotalPrice = (double)(data.totalPrice ?? 0);
            ViewBag.ShippingFee = (double)(data.shippingFee ?? 0);
            ViewBag.FinalTotal = (double)(data.finalTotal ?? 0);
        }
    }
}
