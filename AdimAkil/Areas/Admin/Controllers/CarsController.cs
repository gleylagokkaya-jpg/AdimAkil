using AdimAkil.Models;
using AdimAkil.Repositories;
using AdimAkil.Repositories.Criteria;
using AdimAkil.Services;
using AdimAkil.ViewModels;
using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace AdimAkil.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = AppRoles.PanelRoles)]
    public class CarsController : Controller
    {
        private readonly CarRepository _carRepository;
        private readonly BrandRepository _brandRepository;
        private readonly CategoryRepository _categoryRepository;
        private readonly LocationRepository _locationRepository;
        private readonly IMapper _mapper;

        public CarsController(CarRepository carRepository, BrandRepository brandRepository,
            CategoryRepository categoryRepository, LocationRepository locationRepository, IMapper mapper)
        {
            _carRepository = carRepository;
            _brandRepository = brandRepository;
            _categoryRepository = categoryRepository;
            _locationRepository = locationRepository;
            _mapper = mapper;
        }

        public IActionResult Index(AdminCarListViewModel model)
        {
            var all = _carRepository.GetFleet(new FleetCriteria());
            var fleet = _carRepository.GetFleet(_mapper.Map<FleetCriteria>(model));

            model.Cars = _mapper.Map<List<CarStatusViewModel>>(fleet);
            model.Brands = _mapper.Map<List<BrandViewModel>>(_brandRepository.GetList().OrderBy(b => b.Name).ToList());
            model.Categories = _mapper.Map<List<CategoryViewModel>>(_categoryRepository.GetList().OrderBy(c => c.SortOrder).ToList());
            model.Locations = _mapper.Map<List<LocationViewModel>>(_locationRepository.GetAllWithCars());
            model.TotalCount = all.Count;
            model.InOfficeCount = all.Count(x => x.State == CarState.InOffice);
            model.RentedCount = all.Count(x => x.State == CarState.Rented || x.State == CarState.Overdue);
            model.OverdueCount = all.Count(x => x.State == CarState.Overdue);
            model.PassiveCount = all.Count(x => x.State == CarState.Passive);
            return View(model);
        }

        public IActionResult Track(string? plate, string? city)
        {
            var fleet = _mapper.Map<List<CarStatusViewModel>>(_carRepository.GetFleet(new FleetCriteria { City = city }));
            var locations = _mapper.Map<List<LocationViewModel>>(_locationRepository.GetAllWithCars());
            if (!string.IsNullOrWhiteSpace(city)) locations = locations.Where(l => l.City == city).ToList();

            var model = new AdminCarTrackViewModel
            {
                Plate = plate,
                City = city,
                Cities = locations.Select(l => l.City).Distinct().OrderBy(c => c).ToList(),
                OnTheRoad = fleet.Where(c => c.State == CarState.Rented || c.State == CarState.Overdue)
                                 .OrderByDescending(c => c.State).ThenBy(c => c.ActiveRental?.ReturnDate).ToList(),
                Unassigned = fleet.Where(c => c.LocationId == null && c.State != CarState.Rented && c.State != CarState.Overdue).ToList(),
                TotalCount = fleet.Count,
                InOfficeCount = fleet.Count(c => c.State == CarState.InOffice),
                RentedCount = fleet.Count(c => c.State == CarState.Rented),
                OverdueCount = fleet.Count(c => c.State == CarState.Overdue)
            };
            if (string.IsNullOrWhiteSpace(city))
                model.Cities = _locationRepository.GetList().Select(l => l.City).Distinct().OrderBy(c => c).ToList();

            model.Board = locations
                .Select(l => (Location: l, Cars: fleet.Where(c => c.LocationId == l.Id
                                                             && c.State != CarState.Rented
                                                             && c.State != CarState.Overdue).ToList()))
                .Where(x => x.Cars.Any() || x.Location.IsActive)
                .OrderByDescending(x => x.Cars.Count).ThenBy(x => x.Location.City).ToList();

            if (!string.IsNullOrWhiteSpace(plate))
            {
                var car = _carRepository.GetByPlate(plate);
                if (car != null) model.Result = BuildStatus(car.Id);
            }
            return View(model);
        }

        [HttpGet]
        public IActionResult Suggest(string? q)
        {
            if (string.IsNullOrWhiteSpace(q) || PlateHelper.Key(q).Length < 2)
                return Json(Array.Empty<object>());

            var cars = _carRepository.SearchByPlate(q);
            var fleet = _carRepository.GetFleet(new FleetCriteria { Q = q });
            var states = fleet.ToDictionary(f => f.Car.Id, f => f.State);
            return Json(cars.Select(c =>
            {
                var state = states.TryGetValue(c.Id, out var s) ? s : (c.IsActive ? CarState.InOffice : CarState.Passive);
                return new
                {
                    id = c.Id,
                    plate = c.Plate,
                    name = c.FullName,
                    color = c.ColorHex,
                    location = c.CurrentLocation?.Name,
                    city = c.CurrentLocation?.City,
                    state = state.ToText(),
                    badge = state.ToBadge(),
                    exact = PlateHelper.Key(c.Plate) == PlateHelper.Key(q)
                };
            }));
        }

        [HttpGet]
        public IActionResult Locate(string? plate, int? id)
        {
            int? carId = id;
            if (!carId.HasValue && !string.IsNullOrWhiteSpace(plate))
                carId = _carRepository.GetByPlate(plate)?.Id;
            if (!carId.HasValue || !_carRepository.Any(c => c.Id == carId))
                return Json(new { success = false, message = $"\"{plate}\" plakalı araç bulunamadı." });

            return PartialView("_CarStatus", BuildStatus(carId.Value));
        }

        private CarStatusViewModel BuildStatus(int carId)
        {
            var (item, history) = _carRepository.GetTracking(carId);
            var vm = _mapper.Map<CarStatusViewModel>(item);
            vm.History = _mapper.Map<List<ReservationCardViewModel>>(history);
            vm.History.ForEach(h => h.ShowCancel = false);
            return vm;
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Move(int id, int locationId)
        {
            var location = _locationRepository.GetById(locationId);
            if (location == null) return Json(new { success = false, message = "Lokasyon bulunamadı." });
            if (!_carRepository.Any(c => c.Id == id)) return Json(new { success = false, message = "Araç bulunamadı." });
            var fleet = _carRepository.GetTracking(id).Item;
            if (fleet.State == CarState.Rented || fleet.State == CarState.Overdue)
                return Json(new { success = false, message = "Araç şu an müşteride; teslim alınmadan transfer edilemez." });
            var ok = _carRepository.MoveTo(id, locationId);
            return Json(new { success = ok, message = ok ? $"Araç {location.Name} lokasyonuna taşındı." : "Araç bulunamadı." });
        }

        private CarFormViewModel FillLists(CarFormViewModel vm)
        {
            vm.Brands = _brandRepository.GetList().OrderBy(b => b.Name)
                .Select(b => new SelectListItem(b.Name, b.Id.ToString())).ToList();
            vm.Categories = _categoryRepository.GetList().OrderBy(c => c.SortOrder)
                .Select(c => new SelectListItem($"{c.Icon} {c.Name}", c.Id.ToString())).ToList();
            vm.Locations = _locationRepository.GetList().OrderBy(l => l.City).ThenBy(l => l.Name)
                .Select(l => new SelectListItem($"{l.City} · {l.Name}", l.Id.ToString())).ToList();
            vm.Visual = new CarVisualViewModel { BodyType = vm.BodyType, ColorHex = vm.ColorHex, ImageUrl = vm.ImageUrl, Title = vm.Model };
            return vm;
        }

        private void ValidatePlate(CarFormViewModel model)
        {
            if (!string.IsNullOrWhiteSpace(model.Plate) && _carRepository.PlateExists(model.Plate, model.Id))
                ModelState.AddModelError(nameof(model.Plate), $"{PlateHelper.Format(model.Plate)} plakası başka bir araçta kayıtlı!");
        }

        [Authorize(Roles = AppRoles.Admin)]
        public IActionResult Add()
        {
            return View("Form", FillLists(new CarFormViewModel()));
        }

        [Authorize(Roles = AppRoles.Admin)]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Add(CarFormViewModel model)
        {
            ValidatePlate(model);
            if (!ModelState.IsValid) return View("Form", FillLists(model));

            var car = _mapper.Map<Car>(model);
            car.CreatedAt = DateTime.Now;
            _carRepository.Add(car);
            TempData["Success"] = $"{car.Plate} plakalı araç eklendi.";
            return RedirectToAction(nameof(Index));
        }

        [Authorize(Roles = AppRoles.Admin)]
        public IActionResult Edit(int id)
        {
            var car = _carRepository.GetById(id);
            if (car == null) return NotFound();
            return View("Form", FillLists(_mapper.Map<CarFormViewModel>(car)));
        }

        [Authorize(Roles = AppRoles.Admin)]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(CarFormViewModel model)
        {
            ValidatePlate(model);
            if (!ModelState.IsValid) return View("Form", FillLists(model));

            var car = _carRepository.GetById(model.Id);
            if (car == null) return NotFound();
            _mapper.Map(model, car);
            _carRepository.Update(car);
            TempData["Success"] = $"{car.Plate} plakalı aracın bilgileri güncellendi.";
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public IActionResult Preview(string? bodyType, string? colorHex, string? imageUrl)
        {
            var vm = new CarVisualViewModel
            {
                BodyType = string.IsNullOrWhiteSpace(bodyType) ? "Sedan" : bodyType,
                ColorHex = string.IsNullOrWhiteSpace(colorHex) ? "#e5e7eb" : colorHex,
                ImageUrl = imageUrl
            };
            return PartialView("~/Views/Shared/_CarVisual.cshtml", vm);
        }

        [Authorize(Roles = AppRoles.Admin)]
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

        [Authorize(Roles = AppRoles.Admin)]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult ToggleActive(int id)
        {
            _carRepository.ToggleActive(id);
            var car = _carRepository.GetById(id);
            return Json(new { success = car != null, value = car?.IsActive ?? false });
        }

        [Authorize(Roles = AppRoles.Admin)]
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
