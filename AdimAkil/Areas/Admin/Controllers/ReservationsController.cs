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
    public class ReservationsController : Controller
    {
        private readonly ReservationRepository _reservationRepository;
        private readonly LocationRepository _locationRepository;
        private readonly CarRepository _carRepository;
        private readonly AdminNotifier _notifier;
        private readonly IMapper _mapper;

        public ReservationsController(ReservationRepository reservationRepository, LocationRepository locationRepository,
            CarRepository carRepository, AdminNotifier notifier, IMapper mapper)
        {
            _reservationRepository = reservationRepository;
            _locationRepository = locationRepository;
            _carRepository = carRepository;
            _notifier = notifier;
            _mapper = mapper;
        }

        public IActionResult Index(AdminReservationListViewModel model)
        {
            var list = _reservationRepository.Search(_mapper.Map<ReservationSearchCriteria>(model));
            model.Reservations = _mapper.Map<List<ReservationCardViewModel>>(list);
            model.Reservations.ForEach(r => r.ShowCancel = false);
            model.Locations = _mapper.Map<List<LocationViewModel>>(_locationRepository.GetList().OrderBy(l => l.City).ThenBy(l => l.Name).ToList());
            model.Counts = _reservationRepository.StatusCounts();
            model.FilteredTotal = list.Where(r => r.Status != ReservationStatus.Cancelled).Sum(r => r.TotalPrice);
            if (model.CarId > 0) model.CarPlate = _carRepository.GetById(model.CarId.Value)?.Plate;
            return View(model);
        }

        public IActionResult Detail(int id)
        {
            var reservation = _reservationRepository.GetDetail(id);
            if (reservation == null) return NotFound();

            var model = new AdminReservationDetailViewModel
            {
                Reservation = _mapper.Map<ReservationCardViewModel>(reservation)
            };
            model.Reservation.ShowCancel = false;
            var (car, _) = _carRepository.GetTracking(reservation.CarId, 0);
            model.Car = _mapper.Map<CarStatusViewModel>(car);
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ChangeStatus(int id, ReservationStatus status)
        {
            var reservation = _reservationRepository.GetDetail(id);
            if (reservation == null) return Json(new { success = false, message = "Rezervasyon bulunamadı." });

            if (status == ReservationStatus.Active)
            {
                var other = _reservationRepository.Any(r => r.CarId == reservation.CarId && r.Id != id && r.Status == ReservationStatus.Active);
                if (other) return Json(new { success = false, message = "Bu araç zaten başka bir müşteride (kirada). Önce o kiralamayı tamamlayın." });
            }

            var ok = _reservationRepository.ChangeStatus(id, status);
            if (ok)
            {
                await _notifier.NotifyAsync("status", "🔄", "Rezervasyon durumu",
                    $"{reservation.Code} → {status.ToText()} ({User.GetFullName()})",
                    Url.Action("Detail", new { id }));
            }
            var note = status == ReservationStatus.Completed
                ? $" Araç {reservation.ReturnLocation?.Name} lokasyonuna alındı."
                : status == ReservationStatus.Active ? " Araç müşteriye teslim edildi." : "";
            return Json(new
            {
                success = ok,
                text = status.ToText(),
                badge = status.ToBadge(),
                message = ok ? $"Durum \"{status.ToText()}\" olarak güncellendi.{note}" : "Rezervasyon bulunamadı."
            });
        }

        [Authorize(Roles = AppRoles.Admin)]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Delete(int id)
        {
            var ok = _reservationRepository.Delete(id);
            return Json(new { success = ok, message = ok ? "Rezervasyon silindi." : "Silme işlemi başarısız." });
        }
    }
}
