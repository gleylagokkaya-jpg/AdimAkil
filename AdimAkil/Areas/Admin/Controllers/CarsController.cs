using AdimAkil.Models;
using AdimAkil.Repositories;
using AdimAkil.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace AdimAkil.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class CarsController : Controller
    {
        private readonly CarRepository _carRepository;
        private readonly BrandRepository _brandRepository;
        private readonly CategoryRepository _categoryRepository;

        public CarsController(CarRepository carRepository, BrandRepository brandRepository, CategoryRepository categoryRepository)
        {
            _carRepository = carRepository;
            _brandRepository = brandRepository;
            _categoryRepository = categoryRepository;
        }

        private void FillLists()
        {
            ViewBag.Brands = new SelectList(_brandRepository.GetList().OrderBy(b => b.Name), "Id", "Name");
            ViewBag.Categories = new SelectList(_categoryRepository.GetList().OrderBy(c => c.SortOrder), "Id", "Name");
            ViewBag.BodyTypes = new SelectList(Lookups.BodyTypes);
            ViewBag.FuelTypes = new SelectList(Lookups.FuelTypes);
            ViewBag.Transmissions = new SelectList(Lookups.Transmissions);
        }

        public IActionResult Index(string? q, int? categoryId)
        {
            var cars = _carRepository.GetListWithDetails();
            if (!string.IsNullOrWhiteSpace(q))
                cars = cars.Where(c => c.FullName.Contains(q, StringComparison.OrdinalIgnoreCase)
                                    || c.Color.Contains(q, StringComparison.OrdinalIgnoreCase)).ToList();
            if (categoryId.HasValue && categoryId > 0)
                cars = cars.Where(c => c.CategoryId == categoryId).ToList();

            ViewBag.Q = q;
            ViewBag.CategoryId = categoryId;
            ViewBag.Categories = _categoryRepository.GetList().OrderBy(c => c.SortOrder).ToList();
            return View(cars);
        }

        public IActionResult Add()
        {
            FillLists();
            return View("Form", new Car());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Add(Car model)
        {
            if (!ModelState.IsValid)
            {
                FillLists();
                return View("Form", model);
            }
            model.CreatedAt = DateTime.Now;
            _carRepository.Add(model);
            TempData["Success"] = "Araç başarıyla eklendi.";
            return RedirectToAction(nameof(Index));
        }

        public IActionResult Edit(int id)
        {
            var car = _carRepository.GetById(id);
            if (car == null) return NotFound();
            FillLists();
            return View("Form", car);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(Car model)
        {
            if (!ModelState.IsValid)
            {
                FillLists();
                return View("Form", model);
            }
            _carRepository.Update(model);
            TempData["Success"] = "Araç bilgileri güncellendi.";
            return RedirectToAction(nameof(Index));
        }

        // AJAX: formda renk / kasa tipi değiştikçe araç çizimini yeniler
        [HttpGet]
        public IActionResult Preview(string? bodyType, string? colorHex, string? imageUrl)
        {
            var car = new Car
            {
                BodyType = string.IsNullOrWhiteSpace(bodyType) ? "Sedan" : bodyType,
                ColorHex = string.IsNullOrWhiteSpace(colorHex) ? "#e5e7eb" : colorHex,
                ImageUrl = imageUrl
            };
            return PartialView("~/Views/Shared/_CarVisual.cshtml", car);
        }

        // AJAX
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Delete(int id)
        {
            var ok = _carRepository.Delete(id);
            return Json(new
            {
                success = ok,
                message = ok ? "Araç silindi." : "Bu araca ait rezervasyon kayıtları olduğu için silinemez. Bunun yerine pasife alabilirsiniz."
            });
        }

        // AJAX
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult ToggleActive(int id)
        {
            _carRepository.ToggleActive(id);
            var car = _carRepository.GetById(id);
            return Json(new { success = car != null, value = car?.IsActive ?? false });
        }

        // AJAX
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult ToggleFeatured(int id)
        {
            _carRepository.ToggleFeatured(id);
            var car = _carRepository.GetById(id);
            return Json(new { success = car != null, value = car?.IsFeatured ?? false });
        }
    }
}
