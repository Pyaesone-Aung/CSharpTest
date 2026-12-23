using Domain_Services.Features.SaleFeature;
using Domain_Services.Models.SaleModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MVC_Testing.Models;
using System.Diagnostics;

namespace MVC_Testing.Controllers
{
    [Authorize]
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly SaleService _saleService;

        public HomeController(ILogger<HomeController> logger, SaleService saleService)
        {
            _logger = logger;
            _saleService = saleService;
        }

        public async Task<IActionResult> Index(SaleListRequestModel request)
        {
            var model =await  _saleService.GetSalesAsync(request);
            List<String> label = model.Sales.Select(x => x.ProductName).ToList();
            List<int?>data=model.Sales.Select(x => x.Quantity).ToList();
            ViewData["label"] = label;
            ViewData["data"] =data;

            return View();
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
