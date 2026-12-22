using AdimAkil.Models;
using AdimAkil.Repositories;
using AdimAkil.Repositories.Criteria;
using AdimAkil.Services;
using AdimAkil.ViewModels;
using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AdimAkil.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = AppRoles.PanelRoles)]
    public class DashboardController : Controller
    {
        private readonly CarRepository _carRepository;
        private readonly BrandRepository _brandRepository;
        private readonly LocationRepository _locationRepository;
        private readonly ReservationRepository _reservationRepository;
        private readonly UserRepository _userRepository;
        private readonly ContactRepository _contactRepository;
        private readonly BlogCommentRepository _commentRepository;
        private readonly IMapper _mapper;

        public DashboardController(CarRepository carRepository, BrandRepository brandRepository,
            LocationRepository locationRepository, ReservationRepository reservationRepository,
            UserRepository userRepository, ContactRepository contactRepository,
            BlogCommentRepository commentRepository, IMapper mapper)
        {
            _carRepository = carRepository;
            _brandRepository = brandRepository;
            _locationRepository = locationRepository;
            _reservationRepository = reservationRepository;
            _userRepository = userRepository;
            _contactRepository = contactRepository;
            _commentRepository = commentRepository;
            _mapper = mapper;
        }

        public IActionResult Index()
        {
            var today = DateTime.Today;
            var monthStart = new DateTime(today.Year, today.Month, 1);
            var fleet = _carRepository.GetFleet(new FleetCriteria());
            var todays = _reservationRepository.Search(new ReservationSearchCriteria
            {
                From = today.AddDays(-60)
            });

            var model = new AdminDashboardViewModel
            {
                CarCount = fleet.Count,
                ActiveCarCount = fleet.Count(f => f.Car.IsActive),
                CaravanCount = fleet.Count(f => f.Car.Category?.Slug == "karavan"),
                BrandCount = _brandRepository.Count(),
                LocationCount = _locationRepository.Count(),
                UserCount = _userRepository.Count(),
                ReservationCount = _reservationRepository.Count(),
                PendingCount = _reservationRepository.Count(r => r.Status == ReservationStatus.Pending),
                ActiveRentalCount = _reservationRepository.Count(r => r.Status == ReservationStatus.Active),
                UnreadMessageCount = _contactRepository.UnreadCount(),
                CommentCount = _commentRepository.Count(),
                TotalRevenue = _reservationRepository.TotalRevenue(),
                MonthRevenue = _reservationRepository.TotalRevenue(monthStart),
                InOfficeCount = fleet.Count(f => f.State == CarState.InOffice),
                OverdueCount = fleet.Count(f => f.State == CarState.Overdue),
                OverdueCars = _mapper.Map<List<CarStatusViewModel>>(fleet.Where(f => f.State == CarState.Overdue).ToList()),
                LatestReservations = _mapper.Map<List<ReservationCardViewModel>>(_reservationRepository.GetLatest(6)),
                TodayPickups = _mapper.Map<List<ReservationCardViewModel>>(todays
                    .Where(r => r.PickupDate.Date == today && (r.Status == ReservationStatus.Pending || r.Status == ReservationStatus.Confirmed))
                    .OrderBy(r => r.PickupDate).ToList()),
                TodayReturns = _mapper.Map<List<ReservationCardViewModel>>(todays
                    .Where(r => r.ReturnDate.Date == today && r.Status == ReservationStatus.Active)
                    .OrderBy(r => r.ReturnDate).ToList()),
                StatusCounts = _reservationRepository.StatusCounts(),
                TopCars = _reservationRepository.TopCars(5),
                TopCities = _reservationRepository.TopCities(5)
            };
            return View(model);
        }
    }
}
