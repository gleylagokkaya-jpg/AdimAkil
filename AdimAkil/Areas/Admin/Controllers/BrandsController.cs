using AdimAkil.Models;
using AdimAkil.Repositories;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AdimAkil.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class BrandsController : Controller
    {
        private readonly BrandRepository _brandRepository;

        public BrandsController(BrandRepository brandRepository)
        {
            _brandRepository = brandRepository;
        }

        public IActionResult Index()
        {
            return View(_brandRepository.GetListWithCars());
        }

        public IActionResult Add()
        {
            return View("Form", new Brand());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Add(Brand model)
        {
            if (!ModelState.IsValid) return View("Form", model);
            _brandRepository.Add(model);
            TempData["Success"] = "Marka eklendi.";
            return RedirectToAction(nameof(Index));
        }

        public IActionResult Edit(int id)
        {
            var brand = _brandRepository.GetById(id);
            if (brand == null) return NotFound();
            return View("Form", brand);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(Brand model)
        {
            if (!ModelState.IsValid) return View("Form", model);
            _brandRepository.Update(model);
            TempData["Success"] = "Marka güncellendi.";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Delete(int id)
        {
            var ok = _brandRepository.Delete(id);
            return Json(new { success = ok, message = ok ? "Marka silindi." : "Bu markaya bağlı araçlar var, önce araçları silin veya taşıyın." });
        }
    }
}
