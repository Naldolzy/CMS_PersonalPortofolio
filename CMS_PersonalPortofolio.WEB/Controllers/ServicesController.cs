using CMS_PersonalPortofolio.Service.Interfaces;
using CMS_PersonalPortofolio.WEB.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CMS_PersonalPortofolio.WEB.Controllers
{
    [Authorize(Roles = "Admin")]
    public class ServicesController : Controller
    {
        private readonly IContentManagementService _contentService;

        public ServicesController(IContentManagementService contentService)
        {
            _contentService = contentService;
        }

        public async Task<IActionResult> Index()
        {
            return View(await _contentService.GetServicesAsync());
        }

        [HttpGet]
        public IActionResult Create() => View(new ServiceFormViewModel());

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(ServiceFormViewModel model)
        {
            if (!ModelState.IsValid) return View(model);

            await _contentService.CreateServiceAsync(model.Name, model.Description);
            TempData["SuccessMessage"] = "Layanan/produk berhasil ditambahkan.";
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Edit(long id)
        {
            var service = await _contentService.GetServiceAsync(id);
            if (service == null) return NotFound();

            return View(new ServiceFormViewModel
            {
                Id = service.Id,
                Name = service.Name,
                Description = service.Description
            });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(ServiceFormViewModel model)
        {
            if (!ModelState.IsValid) return View(model);

            if (!await _contentService.UpdateServiceAsync(model.Id, model.Name, model.Description))
                return NotFound();

            TempData["SuccessMessage"] = "Layanan/produk berhasil diperbarui.";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(long id)
        {
            if (!await _contentService.DeleteServiceAsync(id))
                TempData["ErrorMessage"] = "Layanan/produk tidak ditemukan.";
            else
                TempData["SuccessMessage"] = "Layanan/produk berhasil dihapus.";

            return RedirectToAction(nameof(Index));
        }
    }
}
