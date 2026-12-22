using AdimAkil.Repositories;
using AdimAkil.Repositories.Criteria;
using AdimAkil.Services;
using AdimAkil.ViewModels;
using AutoMapper;
using Microsoft.AspNetCore.Mvc;

namespace AdimAkil.Controllers
{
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

        private CarGridViewModel BuildGrid(CarListViewModel filter)
        {
            var criteria = _mapper.Map<CarSearchCriteria>(filter);
            var cars = _mapper.Map<List<CarCardViewModel>>(_carRepository.Search(criteria));
            var query = BuildQuery(filter);
            cars.ForEach(c => c.DetailQuery = query);
            return new CarGridViewModel { Cars = cars };
        }

        private CarListViewModel BuildList(CarListViewModel model)
        {
            model.Grid = BuildGrid(model);
            model.Brands = _mapper.Map<List<BrandViewModel>>(_brandRepository.GetActive());
            model.Categories = _mapper.Map<List<CategoryViewModel>>(_categoryRepository.GetActive());
            model.Cities = _carRepository.GetCities();

            if (model.PickupLocationId > 0)
                model.PickupLocationName = _locationRepository.GetById(model.PickupLocationId.Value)?.Name;
            if (model.ReturnLocationId > 0)
                model.ReturnLocationName = _locationRepository.GetById(model.ReturnLocationId.Value)?.Name;
            model.ReturnLocationName ??= model.PickupLocationName;
            if (model.HasDates)
                model.Days = PriceCalculator.GetDays(model.PickupDate!.Value, model.ReturnDate!.Value);
            return model;
        }

        private static string BuildQuery(CarListViewModel f)
        {
            var parts = new List<string>();
            var inv = System.Globalization.CultureInfo.InvariantCulture;
            if (f.PickupLocationId > 0) parts.Add($"PickupLocationId={f.PickupLocationId}");
            if (f.ReturnLocationId > 0) parts.Add($"ReturnLocationId={f.ReturnLocationId}");
            if (f.HasDates)
            {
                parts.Add("PickupDate=" + Uri.EscapeDataString(f.PickupDate!.Value.ToString("yyyy-MM-ddTHH:mm", inv)));
                parts.Add("ReturnDate=" + Uri.EscapeDataString(f.ReturnDate!.Value.ToString("yyyy-MM-ddTHH:mm", inv)));
            }
            if (f.DriverAge > 0) parts.Add($"DriverAge={f.DriverAge}");
            return parts.Count == 0 ? string.Empty : "?" + string.Join("&", parts);
        }

        public IActionResult Index(CarListViewModel model)
        {
            model.CaravanMode = false;
            model.Title = model.HasDates ? "Seçtiğiniz tarihlerde müsait araçlar" : "Tüm Araçlar";
            return View(BuildList(model));
        }

        public IActionResult Caravans(CarListViewModel model)
        {
            model.CaravanMode = true;
            model.Title = "Karavanlar";
            return View("Index", BuildList(model));
        }

        [HttpGet]
        public IActionResult Filter(CarListViewModel model, bool caravan = false)
        {
            model.CaravanMode = caravan;
            return PartialView("_CarGrid", BuildGrid(model));
        }

        public IActionResult Detail(int id, CarListViewModel filter)
        {
            var car = _carRepository.GetDetail(id);
            if (car == null || !car.IsActive) return NotFound();

            var vm = _mapper.Map<CarDetailViewModel>(car);
            vm.SimilarCars = _mapper.Map<List<CarCardViewModel>>(_carRepository.GetSimilar(car));
            vm.Reservation = new ReservationCreateViewModel
            {
                CarId = car.Id,
                LocationOptions = LocationOptions(),
                PickupLocationId = filter.PickupLocationId ?? car.CurrentLocationId ?? 0
            };
            vm.Reservation.ReturnLocationId = filter.ReturnLocationId ?? vm.Reservation.PickupLocationId;
            if (filter.HasDates)
            {
                vm.Reservation.PickupDate = filter.PickupDate!.Value;
                vm.Reservation.ReturnDate = filter.ReturnDate!.Value;
            }
            if (filter.DriverAge.HasValue) vm.Reservation.DriverAge = filter.DriverAge.Value;

            if (User.Identity?.IsAuthenticated == true)
            {
                vm.Reservation.FullName = User.GetFullName();
                vm.Reservation.Email = User.GetEmail();
                vm.Reservation.Phone = User.GetPhone();
            }
            return View(vm);
        }

        private LocationOptionsViewModel LocationOptions() => new()
        {
            Locations = _mapper.Map<List<LocationViewModel>>(_locationRepository.GetActive())
        };

        [HttpGet]
        public IActionResult Quote(int carId, int pickupLocationId, int returnLocationId,
            DateTime pickupDate, DateTime returnDate, int driverAge,
            bool additionalDriver = false, bool childSeat = false, bool fullInsurance = false)
        {
            var car = _carRepository.GetById(carId);
            if (car == null) return Json(new { isValid = false, error = "Araç bulunamadı." });

            var pickup = pickupLocationId > 0 ? _locationRepository.GetById(pickupLocationId) : null;
            var ret = returnLocationId > 0 ? _locationRepository.GetById(returnLocationId) : pickup;

            var quote = PriceCalculator.Calculate(car, pickup, ret, pickupDate, returnDate, driverAge,
                additionalDriver, childSeat, fullInsurance);

            var available = quote.IsValid && _carRepository.IsAvailable(carId, pickupDate, returnDate);
            if (quote.IsValid && !available)
            {
                quote.IsValid = false;
                quote.Error = "Bu araç seçtiğiniz tarihlerde dolu. Lütfen farklı tarih veya araç seçin.";
            }

            return Json(new
            {
                isValid = quote.IsValid,
                error = quote.Error,
                days = quote.Days,
                dailyPrice = quote.DailyPrice,
                discountRate = quote.DiscountRate,
                total = quote.Total,
                deposit = quote.Deposit,
                lines = quote.Lines.Select(l => new { title = l.Title, amount = l.Amount })
            });
        }

        [HttpGet]
        public IActionResult Estimate(int? categoryId, int? brandId, DateTime? pickupDate, DateTime? returnDate, int? driverAge)
        {
            var stats = _carRepository.GetPriceStats(categoryId, brandId);
            if (stats.Count == 0)
                return Json(new { success = false, message = "Bu kriterlere uygun araç bulunamadı." });

            var days = (pickupDate.HasValue && returnDate.HasValue && returnDate > pickupDate)
                ? PriceCalculator.GetDays(pickupDate.Value, returnDate.Value) : 1;
            var rate = PriceCalculator.GetDiscountRate(days);
            var young = (driverAge.HasValue && driverAge < 25) ? PriceCalculator.YoungDriverDailyFee * days : 0;

            decimal Total(decimal daily) => Math.Round(daily * days * (100 - rate) / 100m + young, 0);

            return Json(new
            {
                success = true,
                count = stats.Count,
                days,
                discountRate = rate,
                youngDriverFee = young,
                avgDaily = stats.Avg,
                minDaily = stats.Min,
                maxDaily = stats.Max,
                avgTotal = Total(stats.Avg),
                minTotal = Total(stats.Min),
                maxTotal = Total(stats.Max)
            });
        }
    }
}
