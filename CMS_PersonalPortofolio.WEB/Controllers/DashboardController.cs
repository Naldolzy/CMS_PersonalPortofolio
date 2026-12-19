using CMS_PersonalPortofolio.Service.Interfaces;
using CMS_PersonalPortofolio.WEB.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CMS_PersonalPortofolio.WEB.Controllers
{
    [Authorize]
    public class DashboardController : Controller
    {
        private readonly IArticleService _articleService;
        private readonly ICategoryService _categoryService;

        public DashboardController(IArticleService articleService, ICategoryService categoryService)
        {
            _articleService = articleService;
            _categoryService = categoryService;
        }

        public async Task<IActionResult> Index()
        {
            var articles = await _articleService.GetAllAsync();
            var categories = await _categoryService.GetAllAsync();

            var vm = new DashboardViewModel
            {
                FullName = User.FindFirst("FullName")?.Value ?? User.Identity?.Name ?? "Admin",
                TotalArticles = articles.Count,
                TotalCategories = categories.Count,
                RecentArticles = articles.Take(5).ToList()
            };

            return View(vm);

        }
    }
}

