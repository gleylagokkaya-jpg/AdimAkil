using AdimAkil.Models;
using AdimAkil.Repositories;
using AdimAkil.ViewModels;
using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AdimAkil.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = AppRoles.Admin)]
    public class BrandsController : Controller
    {
        private readonly BrandRepository _brandRepository;
        private readonly IMapper _mapper;

        public BrandsController(BrandRepository brandRepository, IMapper mapper)
        {
            _brandRepository = brandRepository;
            _mapper = mapper;
        }

        public IActionResult Index(string? q)
        {
            var brands = _brandRepository.GetListWithCars();
            if (!string.IsNullOrWhiteSpace(q))
                brands = brands.Where(b => b.Name.Contains(q, StringComparison.OrdinalIgnoreCase)
                                        || (b.Country ?? "").Contains(q, StringComparison.OrdinalIgnoreCase)).ToList();
            return View(new AdminBrandListViewModel { Q = q, Brands = _mapper.Map<List<BrandViewModel>>(brands) });
        }

        public IActionResult Add()
        {
            return View("Form", new BrandViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Add(BrandViewModel model)
        {
            if (_brandRepository.Any(b => b.Name == model.Name))
                ModelState.AddModelError(nameof(model.Name), "Bu isimde bir marka zaten var!");
            if (!ModelState.IsValid) return View("Form", model);
            _brandRepository.Add(_mapper.Map<Brand>(model));
            TempData["Success"] = "Marka eklendi.";
            return RedirectToAction(nameof(Index));
        }

        public IActionResult Edit(int id)
        {
            var brand = _brandRepository.GetById(id);
            if (brand == null) return NotFound();
            return View("Form", _mapper.Map<BrandViewModel>(brand));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(BrandViewModel model)
        {
            if (_brandRepository.Any(b => b.Name == model.Name && b.Id != model.Id))
                ModelState.AddModelError(nameof(model.Name), "Bu isimde bir marka zaten var!");
            if (!ModelState.IsValid) return View("Form", model);
            var brand = _brandRepository.GetById(model.Id);
            if (brand == null) return NotFound();
            _mapper.Map(model, brand);
            _brandRepository.Update(brand);
            TempData["Success"] = "Marka güncellendi.";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Delete(int id)
        {
            var ok = _brandRepository.Delete(id);
            return Json(new { success = ok, message = ok ? "Marka silindi." : "Bu markaya ait araçlar var, silinemez." });
        }
    }
}
