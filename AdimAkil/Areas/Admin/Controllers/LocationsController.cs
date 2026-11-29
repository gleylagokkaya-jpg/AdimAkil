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
    public class LocationsController : Controller
    {
        private readonly LocationRepository _locationRepository;

        public LocationsController(LocationRepository locationRepository)
        {
            _locationRepository = locationRepository;
        }

        public IActionResult Index()
        {
            return View(_locationRepository.GetAllOrdered());
        }

        public IActionResult Add()
        {
            ViewBag.Types = new SelectList(Lookups.LocationTypes);
            return View("Form", new Location());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Add(Location model)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.Types = new SelectList(Lookups.LocationTypes);
                return View("Form", model);
            }
            _locationRepository.Add(model);
            TempData["Success"] = "Lokasyon eklendi.";
            return RedirectToAction(nameof(Index));
        }

        public IActionResult Edit(int id)
        {
            var location = _locationRepository.GetById(id);
            if (location == null) return NotFound();
            ViewBag.Types = new SelectList(Lookups.LocationTypes);
            return View("Form", location);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(Location model)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.Types = new SelectList(Lookups.LocationTypes);
                return View("Form", model);
            }
            _locationRepository.Update(model);
            TempData["Success"] = "Lokasyon güncellendi.";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Delete(int id)
        {
            var ok = _locationRepository.Delete(id);
            return Json(new { success = ok, message = ok ? "Lokasyon silindi." : "Bu lokasyonda rezervasyon kayıtları var, silinemez. Pasife alabilirsiniz." });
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
