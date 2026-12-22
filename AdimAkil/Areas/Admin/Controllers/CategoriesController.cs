using AdimAkil.Models;
using AdimAkil.Repositories;
using AdimAkil.Services;
using AdimAkil.ViewModels;
using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AdimAkil.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = AppRoles.Admin)]
    public class CategoriesController : Controller
    {
        private readonly CategoryRepository _categoryRepository;
        private readonly IMapper _mapper;

        public CategoriesController(CategoryRepository categoryRepository, IMapper mapper)
        {
            _categoryRepository = categoryRepository;
            _mapper = mapper;
        }

        public IActionResult Index()
        {
            return View(new AdminCategoryListViewModel
            {
                Categories = _mapper.Map<List<CategoryViewModel>>(_categoryRepository.GetListWithCars())
            });
        }

        public IActionResult Add()
        {
            return View("Form", new CategoryViewModel { SortOrder = _categoryRepository.Count() + 1 });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Add(CategoryViewModel model)
        {
            if (!ModelState.IsValid) return View("Form", model);
            model.Slug = string.IsNullOrWhiteSpace(model.Slug) ? SlugHelper.Create(model.Name) : SlugHelper.Create(model.Slug);
            _categoryRepository.Add(_mapper.Map<Category>(model));
            TempData["Success"] = "Kategori eklendi.";
            return RedirectToAction(nameof(Index));
        }

        public IActionResult Edit(int id)
        {
            var category = _categoryRepository.GetById(id);
            if (category == null) return NotFound();
            return View("Form", _mapper.Map<CategoryViewModel>(category));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(CategoryViewModel model)
        {
            if (!ModelState.IsValid) return View("Form", model);
            var category = _categoryRepository.GetById(model.Id);
            if (category == null) return NotFound();
            model.Slug = string.IsNullOrWhiteSpace(model.Slug) ? SlugHelper.Create(model.Name) : SlugHelper.Create(model.Slug);
            _mapper.Map(model, category);
            _categoryRepository.Update(category);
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
