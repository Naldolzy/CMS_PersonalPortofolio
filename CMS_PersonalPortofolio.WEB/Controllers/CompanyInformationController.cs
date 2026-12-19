using CMS_PersonalPortofolio.Service.Interfaces;
using CMS_PersonalPortofolio.WEB.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CMS_PersonalPortofolio.WEB.Controllers
{
    [Authorize(Roles = "Admin")]
    public class CompanyInformationController : Controller
    {
        private readonly IContentManagementService _contentService;

        public CompanyInformationController(IContentManagementService contentService)
        {
            _contentService = contentService;
        }

        public async Task<IActionResult> Index()
        {
            return View(await _contentService.GetCompanyInformationAsync());
        }

        [HttpGet]
        public IActionResult Create() => View(new CompanyInformationFormViewModel());

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CompanyInformationFormViewModel model)
        {
            if (!ModelState.IsValid) return View(model);

            await _contentService.CreateCompanyInformationAsync(
                model.Profile, model.History, model.Vision, model.Mission);
            TempData["SuccessMessage"] = "Profil, sejarah, visi, dan misi berhasil ditambahkan.";
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Edit(long id)
        {
            var information = await _contentService.GetCompanyInformationAsync(id);
            if (information == null) return NotFound();

            return View(new CompanyInformationFormViewModel
            {
                Id = information.Id,
                Profile = information.Profile,
                History = information.History,
                Vision = information.Vision,
                Mission = information.Mission
            });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(CompanyInformationFormViewModel model)
        {
            if (!ModelState.IsValid) return View(model);

            if (!await _contentService.UpdateCompanyInformationAsync(
                model.Id, model.Profile, model.History, model.Vision, model.Mission))
                return NotFound();

            TempData["SuccessMessage"] = "Profil, sejarah, visi, dan misi berhasil diperbarui.";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(long id)
        {
            if (!await _contentService.DeleteCompanyInformationAsync(id))
                TempData["ErrorMessage"] = "Informasi perusahaan tidak ditemukan.";
            else
                TempData["SuccessMessage"] = "Informasi perusahaan berhasil dihapus.";

            return RedirectToAction(nameof(Index));
        }
    }
}
