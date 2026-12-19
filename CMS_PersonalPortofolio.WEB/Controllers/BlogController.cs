using CMS_PersonalPortofolio.Service.Interfaces;
using CMS_PersonalPortofolio.WEB.Models;
using Microsoft.AspNetCore.Mvc;

namespace CMS_PersonalPortofolio.WEB.Controllers
{
    public class BlogController : Controller
    {
        private readonly IArticleService _articleService;
        private readonly ICategoryService _categoryService;

        public BlogController(IArticleService articleService, ICategoryService categoryService)
        {
            _articleService = articleService;
            _categoryService = categoryService;
        }

        public async Task<IActionResult> Index(long? categoryId, string? search, int page = 1)
        {
            const int pageSize = 6;
            var pagedResult = await _articleService.GetPagedAsync(categoryId, search, page, pageSize);
            var categories = await _categoryService.GetAllAsync();

            var vm = new PublicArticleListViewModel
            {
                Articles = pagedResult.Items,
                Categories = categories,
                SelectedCategoryId = categoryId,
                Search = search,
                CurrentPage = pagedResult.Page,
                TotalPages = pagedResult.TotalPages,
                TotalCount = pagedResult.TotalCount
            };

            return View(vm);
        }

        public async Task<IActionResult> Detail(long id)
        {
            var article = await _articleService.GetPublishedByIdAsync(id);
            if (article == null)
            {
                return NotFound();
            }

            var relatedArticles = await _articleService.GetRelatedAsync(article.CategoryID, article.ArticleID, 3);

            var vm = new ArticleDetailViewModel
            {
                Article = article,
                RelatedArticles = relatedArticles
            };

            return View(vm);
        }
    }
}
