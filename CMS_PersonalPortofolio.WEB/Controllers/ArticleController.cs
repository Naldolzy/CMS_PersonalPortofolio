using System.Security.Claims;
using CMS_PersonalPortofolio.DataAccess.Models;
using CMS_PersonalPortofolio.Service.Interfaces;
using CMS_PersonalPortofolio.WEB.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace CMS_PersonalPortofolio.WEB.Controllers
{
    [Authorize]
    public class ArticleController : Controller
    {
        private readonly IArticleService _articleService;
        private readonly ICategoryService _categoryService;

        public ArticleController(IArticleService articleService, ICategoryService categoryService)
        {
            _articleService = articleService;
            _categoryService = categoryService;
        }

        public async Task<IActionResult> Index()
        {
            var articles = await _articleService.GetAllAsync();
            return View(articles);
        }

        [HttpGet]
        public async Task<IActionResult> Create()
        {
            var vm = new ArticleFormViewModel
            {
                Categories = await GetCategorySelectListAsync()
            };
            return View(vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(ArticleFormViewModel model)
        {
            if (!ModelState.IsValid)
            {
                model.Categories = await GetCategorySelectListAsync();
                return View(model);
            }

            var userIdClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (!long.TryParse(userIdClaim, out long userId))
            {
                return RedirectToAction("Login", "Account");
            }

            var result = await _articleService.CreateAsync(model.Title, model.Content, model.CategoryID, userId);
            if (!result.IsSuccess)
            {
                ModelState.AddModelError(string.Empty, result.Message);
                model.Categories = await GetCategorySelectListAsync();
                return View(model);
            }

            TempData["SuccessMessage"] = result.Message;
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var article = await _articleService.GetByIdAsync(id);
            if (article == null)
            {
                TempData["ErrorMessage"] = "Artikel tidak ditemukan.";
                return RedirectToAction(nameof(Index));
            }

            var vm = new ArticleFormViewModel
            {
                ArticleID = article.ArticleID,
                Title = article.Title,
                CategoryID = article.CategoryID,
                Content = article.Content,
                Categories = await GetCategorySelectListAsync()
            };

            return View(vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(ArticleFormViewModel model)
        {
            if (!ModelState.IsValid)
            {
                model.Categories = await GetCategorySelectListAsync();
                return View(model);
            }

            var result = await _articleService.UpdateAsync(model.ArticleID, model.Title, model.Content, model.CategoryID);
            if (!result.IsSuccess)
            {
                ModelState.AddModelError(string.Empty, result.Message);
                model.Categories = await GetCategorySelectListAsync();
                return View(model);
            }

            TempData["SuccessMessage"] = result.Message;
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var result = await _articleService.DeleteAsync(id);
            if (result.IsSuccess)
                TempData["SuccessMessage"] = result.Message;
            else
                TempData["ErrorMessage"] = result.Message;

            return RedirectToAction(nameof(Index));
        }

        private async Task<List<SelectListItem>> GetCategorySelectListAsync()
        {
            var categories = await _categoryService.GetAllAsync();
            return categories.Select(c => new SelectListItem
            {
                Value = c.CategoryID.ToString(),
                Text = c.Name
            }).ToList();
        }
    }

}

