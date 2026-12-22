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
    public class LocationsController : Controller
    {
        private readonly LocationRepository _locationRepository;
        private readonly IMapper _mapper;

        public LocationsController(LocationRepository locationRepository, IMapper mapper)
        {
            _locationRepository = locationRepository;
            _mapper = mapper;
        }

        public IActionResult Index(AdminLocationListViewModel model)
        {
            var all = _mapper.Map<List<LocationViewModel>>(_locationRepository.GetAllWithCars());
            model.Cities = all.Select(l => l.City).Distinct().OrderBy(c => c).ToList();
            var q = model.Q?.Trim();
            model.Locations = all
                .Where(l => string.IsNullOrEmpty(model.City) || l.City == model.City)
                .Where(l => string.IsNullOrEmpty(q)
                            || l.Name.Contains(q, StringComparison.OrdinalIgnoreCase)
                            || (l.Code ?? "").Contains(q, StringComparison.OrdinalIgnoreCase)
                            || (l.Address ?? "").Contains(q, StringComparison.OrdinalIgnoreCase))
                .ToList();
            return View(model);
        }

        public IActionResult Add()
        {
            return View("Form", new LocationViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Add(LocationViewModel model)
        {
            if (!ModelState.IsValid) return View("Form", model);
            _locationRepository.Add(_mapper.Map<Location>(model));
            TempData["Success"] = "Lokasyon eklendi.";
            return RedirectToAction(nameof(Index));
        }

        public IActionResult Edit(int id)
        {
            var location = _locationRepository.GetById(id);
            if (location == null) return NotFound();
            return View("Form", _mapper.Map<LocationViewModel>(location));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(LocationViewModel model)
        {
            if (!ModelState.IsValid) return View("Form", model);
            var location = _locationRepository.GetById(model.Id);
            if (location == null) return NotFound();
            _mapper.Map(model, location);
            _locationRepository.Update(location);
            TempData["Success"] = "Lokasyon güncellendi.";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Delete(int id)
        {
            var ok = _locationRepository.Delete(id);
            return Json(new { success = ok, message = ok ? "Lokasyon silindi." : "Bu lokasyonda araç veya rezervasyon kaydı var, silinemez. Pasife alabilirsiniz." });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult TogglePopular(int id)
        {
            var location = _locationRepository.GetById(id);
            if (location == null) return Json(new { success = false });
            location.IsPopular = !location.IsPopular;
            _locationRepository.Save();
            return Json(new { success = true, value = location.IsPopular });
        }
    }
}
