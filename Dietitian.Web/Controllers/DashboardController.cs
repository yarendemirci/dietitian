using System.Net.Http.Json;
using Dietitian.Web.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;

namespace Dietitian.Web.Controllers
{
    [Authorize]
    public class DashboardController : Controller
    {
        private readonly IHttpClientFactory _httpFactory;
        private readonly IConfiguration _cfg;

        public DashboardController(IHttpClientFactory httpFactory, IConfiguration cfg)
        {
            _httpFactory = httpFactory;
            _cfg = cfg;
        }

        [AllowAnonymous]
        public IActionResult Index() => View();
        [AllowAnonymous]
        public IActionResult Hesaplayalim() => View();
        [AllowAnonymous]
        public IActionResult DiyetisyenimizdenOneriler() => View();
        [AllowAnonymous]
        public IActionResult Dietitian() => View();

        // /Dashboard/Paketlerimiz
        [AllowAnonymous]
        public async Task<IActionResult> Paketlerimiz()
        {
            var client = _httpFactory.CreateClient();
            var apiBase = (_cfg["ApiBaseUrl"] ?? "").TrimEnd('/');

            List<PackageViewModel>? list = null;
            try
            {
                var url = $"{apiBase}/api/Dietitian/Paketler";
                list = await client.GetFromJsonAsync<List<PackageViewModel>>(url);
            }
            catch
            {
                // isteğe bağlı log
            }

            return View(list ?? new List<PackageViewModel>());
        }



        public IActionResult Randevu(int paketId)
        {
            
            ViewBag.PaketId = paketId;
            return View();
        }


        [HttpGet]
        public IActionResult Odeme(int orderId)
        {
            ViewBag.OrderId = orderId;
            return View(); 
        }
    }
}
