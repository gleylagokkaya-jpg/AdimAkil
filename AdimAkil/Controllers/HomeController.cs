using System.Diagnostics;
using AdimAkil.Models;
using AdimAkil.Repositories;
using AdimAkil.ViewModels;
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

        public HomeController(CarRepository carRepository, BrandRepository brandRepository,
            CategoryRepository categoryRepository, LocationRepository locationRepository,
            ReservationRepository reservationRepository, BlogRepository blogRepository)
        {
            _carRepository = carRepository;
            _brandRepository = brandRepository;
            _categoryRepository = categoryRepository;
            _locationRepository = locationRepository;
            _reservationRepository = reservationRepository;
            _blogRepository = blogRepository;
        }

        public IActionResult Index()
        {
            var allCars = _carRepository.GetActive();
            var model = new HomeViewModel
            {
                Filter = new CarFilterViewModel
                {
                    PickupDate = DateTime.Today.AddDays(1).AddHours(10),
                    ReturnDate = DateTime.Today.AddDays(4).AddHours(10),
                    DriverAge = 30
                },
                Locations = _locationRepository.GetActive(),
                PopularLocations = _locationRepository.GetPopular(),
                Brands = _brandRepository.GetActive(),
                Categories = _categoryRepository.GetActive(),
                FeaturedCars = _carRepository.GetFeatured(8),
                AllCars = allCars,
                Caravans = allCars.Where(c => c.Category?.Slug == "karavan").ToList(),
                LatestPosts = _blogRepository.GetPublished(3),
                CarCount = allCars.Count,
                BrandCount = allCars.Select(c => c.BrandId).Distinct().Count(),
                LocationCount = _locationRepository.Count(l => l.IsActive),
                ReservationCount = _reservationRepository.Count()
            };
            return View(model);
        }

        // Neden AdımAkıl?
        public IActionResult About()
        {
            ViewBag.CarCount = _carRepository.Count(c => c.IsActive);
            ViewBag.LocationCount = _locationRepository.Count(l => l.IsActive);
            ViewBag.ReservationCount = _reservationRepository.Count();
            return View();
        }

        // Kiralama koşulları ve KVKK
        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
