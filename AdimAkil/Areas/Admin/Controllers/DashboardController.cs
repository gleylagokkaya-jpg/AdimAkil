using AdimAkil.Models;
using AdimAkil.Repositories;
using AdimAkil.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AdimAkil.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class DashboardController : Controller
    {
        private readonly CarRepository _carRepository;
        private readonly BrandRepository _brandRepository;
        private readonly LocationRepository _locationRepository;
        private readonly ReservationRepository _reservationRepository;
        private readonly UserRepository _userRepository;
        private readonly ContactRepository _contactRepository;

        public DashboardController(CarRepository carRepository, BrandRepository brandRepository,
            LocationRepository locationRepository, ReservationRepository reservationRepository,
            UserRepository userRepository, ContactRepository contactRepository)
        {
            _carRepository = carRepository;
            _brandRepository = brandRepository;
            _locationRepository = locationRepository;
            _reservationRepository = reservationRepository;
            _userRepository = userRepository;
            _contactRepository = contactRepository;
        }

        public IActionResult Index()
        {
            var monthStart = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1);
            var model = new DashboardViewModel
            {
                CarCount = _carRepository.Count(),
                ActiveCarCount = _carRepository.Count(c => c.IsActive),
                CaravanCount = _carRepository.Count(c => c.Category!.Slug == "karavan"),
                BrandCount = _brandRepository.Count(),
                LocationCount = _locationRepository.Count(),
                UserCount = _userRepository.Count(),
                ReservationCount = _reservationRepository.Count(),
                PendingCount = _reservationRepository.Count(r => r.Status == ReservationStatus.Pending),
                ActiveRentalCount = _reservationRepository.Count(r => r.Status == ReservationStatus.Active),
                UnreadMessageCount = _contactRepository.UnreadCount(),
                TotalRevenue = _reservationRepository.TotalRevenue(),
                MonthRevenue = _reservationRepository.TotalRevenue(monthStart),
                LatestReservations = _reservationRepository.GetLatest(6),
                StatusCounts = _reservationRepository.StatusCounts(),
                TopCars = _reservationRepository.TopCars(5),
                TopCities = _reservationRepository.TopCities(5)
            };
            return View(model);
        }
    }
}
