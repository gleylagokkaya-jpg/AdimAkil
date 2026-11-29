using AdimAkil.Models;
using AdimAkil.Repositories;
using AdimAkil.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AdimAkil.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class CategoriesController : Controller
    {
        private readonly CategoryRepository _categoryRepository;

        public CategoriesController(CategoryRepository categoryRepository)
        {
            _categoryRepository = categoryRepository;
        }

        public IActionResult Index()
        {
            return View(_categoryRepository.GetListWithCars());
        }

        public IActionResult Add()
        {
            return View("Form", new Category());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Add(Category model)
        {
            if (!ModelState.IsValid) return View("Form", model);
            model.Slug = string.IsNullOrWhiteSpace(model.Slug) ? SlugHelper.Create(model.Name) : SlugHelper.Create(model.Slug);
            _categoryRepository.Add(model);
            TempData["Success"] = "Kategori eklendi.";
            return RedirectToAction(nameof(Index));
        }

        public IActionResult Edit(int id)
        {
            var category = _categoryRepository.GetById(id);
            if (category == null) return NotFound();
            return View("Form", category);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(Category model)
        {
            if (!ModelState.IsValid) return View("Form", model);
            model.Slug = string.IsNullOrWhiteSpace(model.Slug) ? SlugHelper.Create(model.Name) : SlugHelper.Create(model.Slug);
            _categoryRepository.Update(model);
            TempData["Success"] = "Kategori güncellendi.";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Delete(int id)
        {
            var ok = _categoryRepository.Delete(id);
            return Json(new { success = ok, message = ok ? "Kategori silindi." : "Bu kategoride araçlar var, silinemez." });
        }
    }
}
