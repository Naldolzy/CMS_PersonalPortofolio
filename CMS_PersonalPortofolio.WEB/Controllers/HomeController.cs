using System.Diagnostics;
using CMS_PersonalPortofolio.Service.Interfaces;
using CMS_PersonalPortofolio.WEB.Models;
using Microsoft.AspNetCore.Mvc;

namespace CMS_PersonalPortofolio.WEB.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly IArticleService _articleService;
        private readonly ICategoryService _categoryService;

        public HomeController(
            ILogger<HomeController> logger,
            IArticleService articleService,
            ICategoryService categoryService)
        {
            _logger = logger;
            _articleService = articleService;
            _categoryService = categoryService;
        }

        public async Task<IActionResult> Index()
        {
            var vm = new HomeViewModel
            {
                LatestArticles = await _articleService.GetLatestAsync(6),
                Categories = await _categoryService.GetAllAsync()
            };
            return View(vm);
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
