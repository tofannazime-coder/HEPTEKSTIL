using HEPTEKSTIL.Models;
using HEPTEKSTIL.Services;
using HEPTEKSTIL.Services.Interfaces;
using HEPTEKSTIL.ViewModels;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;

namespace HEPTEKSTIL.Controllers
{
    public class HomeController : Controller
    {
        private readonly IProductService _productService;
        private readonly ICategoryService _categoryService;

        public HomeController(IProductService productService, ICategoryService categoryService)
        {
            _productService = productService;
            _categoryService = categoryService;
        }

        public async Task<IActionResult> Index()
        {
            var products = await _productService.GetAllProductsAsync();
            var categories = await _categoryService.GetAllCategoriesAsync();

            var model = new HomeViewModel
            {
                Products = products,
                Categories = categories,
                PageTitle = "HEP TEKSTİL"
            };



            return View(model);
        }
        public IActionResult About()
        {
            return View();
        }

        public IActionResult Contact()
        {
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
