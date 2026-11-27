using LTWEB_QuaMonHai_CuoiKy.Models;
using LTWEB_QuaMonHai_CuoiKy.Services;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;

namespace LTWEB_QuaMonHai_CuoiKy.Controllers
{
    public class HomeController : BaseApiController
    {
        private readonly ILogger<HomeController> _logger;

        public HomeController(ILogger<HomeController> logger, IConsumeApi api) : base(api)
        {
            _logger = logger;
        }

        public IActionResult Home()
        {
            return View();
        }

        // GET: Home/Index
        public async Task<IActionResult> Index(int? loaiId, string? searchQuery, string? priceRange, int page = 1)
        {
            var items = await LoadProductCatalogAsync(loaiId, searchQuery, priceRange, page);
            return View(items);
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
