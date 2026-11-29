using AdimAkil.Models;
using AdimAkil.Repositories;
using AdimAkil.Services;
using AdimAkil.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace AdimAkil.Controllers
{
    public class CarsController : Controller
    {
        private readonly CarRepository _carRepository;
        private readonly BrandRepository _brandRepository;
        private readonly CategoryRepository _categoryRepository;
        private readonly LocationRepository _locationRepository;

        public CarsController(CarRepository carRepository, BrandRepository brandRepository,
            CategoryRepository categoryRepository, LocationRepository locationRepository)
        {
            _carRepository = carRepository;
            _brandRepository = brandRepository;
            _categoryRepository = categoryRepository;
            _locationRepository = locationRepository;
        }

        private CarListViewModel BuildList(CarFilterViewModel filter, string? categorySlug = null)
        {
            return new CarListViewModel
            {
                Filter = filter,
                Cars = _carRepository.Search(filter, categorySlug),
                Brands = _brandRepository.GetActive(),
                Categories = _categoryRepository.GetActive(),
                Locations = _locationRepository.GetActive()
            };
        }

        // Seçilen alış/dönüş bilgilerini araç detay linklerine taşımak için
        private static string BuildQuery(CarFilterViewModel f)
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

        // Tüm araçlar + ana sayfa araması sonuçları
        public IActionResult Index(CarFilterViewModel filter)
        {
            var model = BuildList(filter);
            model.Title = filter.HasDates ? "Seçtiğiniz tarihlerde müsait araçlar" : "Tüm Araçlar";
            ViewData["Query"] = BuildQuery(filter);
            return View(model);
        }

        // Karavanlar için özel kategori sayfası
        public IActionResult Caravans(CarFilterViewModel filter)
        {
            var model = BuildList(filter, "karavan");
            model.Title = "Karavanlar";
            model.CaravanMode = true;
            ViewData["Query"] = BuildQuery(filter);
            return View("Index", model);
        }

        // AJAX: filtre değiştikçe araç listesini yeniler (sayfa yenilenmeden)
        [HttpGet]
        public IActionResult Filter(CarFilterViewModel filter, bool caravan = false)
        {
            var cars = _carRepository.Search(filter, caravan ? "karavan" : null);
            ViewData["Query"] = BuildQuery(filter);
            return PartialView("_CarGrid", cars);
        }

        public IActionResult Detail(int id, CarFilterViewModel filter)
        {
            var car = _carRepository.GetDetail(id);
            if (car == null || !car.IsActive) return NotFound();

            var vm = new CarDetailViewModel
            {
                Car = car,
                Locations = _locationRepository.GetActive(),
                SimilarCars = _carRepository.GetSimilar(car)
            };
            vm.Reservation.CarId = car.Id;
            if (filter.PickupLocationId.HasValue) vm.Reservation.PickupLocationId = filter.PickupLocationId.Value;
            vm.Reservation.ReturnLocationId = filter.ReturnLocationId ?? filter.PickupLocationId ?? 0;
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

        // AJAX: Rezervasyon formunda anlık fiyat hesaplama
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

        // AJAX: Ana sayfadaki "Ortalama ücret hesapla" aracı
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
