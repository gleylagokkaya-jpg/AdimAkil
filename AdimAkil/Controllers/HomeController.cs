using System.Diagnostics;
using AdimAkil.Repositories;
using AdimAkil.Services;
using AdimAkil.ViewModels;
using AutoMapper;
using Microsoft.AspNetCore.Mvc;

namespace AdimAkil.Controllers
{
    public class HomeController : Controller
    {
        private readonly CarRepository _carRepository;
        private readonly BrandRepository _brandRepository;
        private readonly CategoryRepository _categoryRepository;
        private readonly LocationRepository _locationRepository;
        private readonly ReservationRepository _reservationRepository;
        private readonly BlogRepository _blogRepository;
        private readonly IMapper _mapper;

        public HomeController(CarRepository carRepository, BrandRepository brandRepository,
            CategoryRepository categoryRepository, LocationRepository locationRepository,
            ReservationRepository reservationRepository, BlogRepository blogRepository, IMapper mapper)
        {
            _carRepository = carRepository;
            _brandRepository = brandRepository;
            _categoryRepository = categoryRepository;
            _locationRepository = locationRepository;
            _reservationRepository = reservationRepository;
            _blogRepository = blogRepository;
            _mapper = mapper;
        }

        public IActionResult Index()
        {
            var allCars = _mapper.Map<List<CarCardViewModel>>(_carRepository.GetActive());
            var locations = _mapper.Map<List<LocationViewModel>>(_locationRepository.GetActive());

            var model = new HomeViewModel
            {
                LocationOptions = new LocationOptionsViewModel { Locations = locations },
                PopularLocations = locations.Where(l => l.IsPopular)
                    .OrderByDescending(l => l.IsAirport).ThenBy(l => l.City).ToList(),
                Brands = _mapper.Map<List<BrandViewModel>>(_brandRepository.GetActive()),
                Categories = _mapper.Map<List<CategoryViewModel>>(_categoryRepository.GetActive()),
                FeaturedCars = _mapper.Map<List<CarCardViewModel>>(_carRepository.GetFeatured(8)),
                AllCars = allCars,
                Caravans = allCars.Where(c => c.CategorySlug == "karavan").ToList(),
                LatestPosts = _mapper.Map<List<BlogCardViewModel>>(_blogRepository.GetPublished(3)),
                CarCount = allCars.Count,
                BrandCount = allCars.Select(c => c.BrandId).Distinct().Count(),
                LocationCount = locations.Count,
                ReservationCount = _reservationRepository.Count()
            };
            return View(model);
        }

        public IActionResult About()
        {
            var model = new AboutViewModel
            {
                CarCount = _carRepository.Count(c => c.IsActive),
                LocationCount = _locationRepository.Count(l => l.IsActive),
                CityCount = _locationRepository.GetActive().Select(l => l.City).Distinct().Count(),
                ReservationCount = _reservationRepository.Count()
            };
            return View(model);
        }

        public IActionResult Privacy()
        {
            var model = new PrivacyViewModel
            {
                YoungDriverDailyFee = PriceCalculator.YoungDriverDailyFee,
                OneWaySameCityFee = PriceCalculator.OneWaySameCityFee,
                OneWayOtherCityFee = PriceCalculator.OneWayOtherCityFee,
                FullInsuranceDaily = PriceCalculator.FullInsuranceDaily,
                AdditionalDriverDaily = PriceCalculator.AdditionalDriverDaily,
                ChildSeatDaily = PriceCalculator.ChildSeatDaily,
                MaxDays = PriceCalculator.MaxDays
            };
            return View(model);
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error(int? code)
        {
            return View(new ErrorViewModel
            {
                RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier,
                StatusCode = code
            });
        }
    }
}
