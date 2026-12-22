using AdimAkil.Models;
using AdimAkil.Repositories;
using AdimAkil.Services;
using AdimAkil.ViewModels;
using AutoMapper;
using Microsoft.AspNetCore.Mvc;

namespace AdimAkil.Controllers
{
    public class ReservationController : Controller
    {
        private readonly ReservationRepository _reservationRepository;
        private readonly CarRepository _carRepository;
        private readonly LocationRepository _locationRepository;
        private readonly AdminNotifier _notifier;
        private readonly IMapper _mapper;

        public ReservationController(ReservationRepository reservationRepository,
            CarRepository carRepository, LocationRepository locationRepository,
            AdminNotifier notifier, IMapper mapper)
        {
            _reservationRepository = reservationRepository;
            _carRepository = carRepository;
            _locationRepository = locationRepository;
            _notifier = notifier;
            _mapper = mapper;
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(ReservationCreateViewModel model)
        {
            var car = _carRepository.GetDetail(model.CarId);
            if (car == null || !car.IsActive) return NotFound();

            if (!model.AcceptTerms)
                ModelState.AddModelError(nameof(model.AcceptTerms), "Kiralama koşullarını kabul etmelisiniz!");

            var pickup = _locationRepository.GetById(model.PickupLocationId);
            var ret = _locationRepository.GetById(model.ReturnLocationId);
            if (pickup == null) ModelState.AddModelError(nameof(model.PickupLocationId), "Alış yerini seçiniz!");
            if (ret == null) ModelState.AddModelError(nameof(model.ReturnLocationId), "Dönüş yerini seçiniz!");

            PriceQuote? quote = null;
            if (ModelState.IsValid)
            {
                quote = PriceCalculator.Calculate(car, pickup, ret, model.PickupDate, model.ReturnDate,
                    model.DriverAge, model.AdditionalDriver, model.ChildSeat, model.FullInsurance);
                if (!quote.IsValid)
                    ModelState.AddModelError(string.Empty, quote.Error!);
                else if (!_carRepository.IsAvailable(car.Id, model.PickupDate, model.ReturnDate))
                    ModelState.AddModelError(string.Empty, "Bu araç seçtiğiniz tarihlerde dolu. Lütfen farklı tarih seçin.");
            }

            if (!ModelState.IsValid || quote == null)
            {
                var vm = _mapper.Map<CarDetailViewModel>(car);
                vm.SimilarCars = _mapper.Map<List<CarCardViewModel>>(_carRepository.GetSimilar(car));
                model.LocationOptions = new LocationOptionsViewModel
                {
                    Locations = _mapper.Map<List<LocationViewModel>>(_locationRepository.GetActive())
                };
                vm.Reservation = model;
                return View("~/Views/Cars/Detail.cshtml", vm);
            }

            var reservation = _mapper.Map<Reservation>(model);
            reservation.Code = _reservationRepository.GenerateUniqueCode();
            reservation.TotalDays = quote.Days;
            reservation.DailyPrice = car.DailyPrice;
            reservation.ExtrasTotal = quote.ExtrasTotal;
            reservation.TotalPrice = quote.Total;
            reservation.Status = ReservationStatus.Pending;
            reservation.UserId = User.GetUserId();
            reservation.CreatedAt = DateTime.Now;
            _reservationRepository.Add(reservation);

            await _notifier.NotifyAsync("reservation", "🧾", "Yeni rezervasyon",
                $"{reservation.Code} · {car.FullName} ({car.Plate}) · {reservation.FullName} · {reservation.TotalPrice:N0} ₺",
                Url.Action("Detail", "Reservations", new { area = "Admin", id = reservation.Id }));

            return RedirectToAction(nameof(Success), new { id = reservation.Code });
        }

        public IActionResult Success(string id)
        {
            var reservation = _reservationRepository.GetByCode(id);
            if (reservation == null) return NotFound();
            var model = new ReservationSuccessViewModel
            {
                Code = reservation.Code,
                Reservation = _mapper.Map<ReservationCardViewModel>(reservation),
                IsAuthenticated = User.Identity?.IsAuthenticated == true
            };
            return View(model);
        }

        public IActionResult Check(string? code)
        {
            var model = new ReservationCheckViewModel { Code = code ?? string.Empty };
            if (User.Identity?.IsAuthenticated == true) model.Email = User.GetEmail();
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Lookup(ReservationCheckViewModel model)
        {
            if (!ModelState.IsValid)
                return Json(new { success = false, message = "Rezervasyon kodu ve e-posta adresini doğru giriniz." });

            var reservation = _reservationRepository.GetByCodeAndEmail(model.Code, model.Email);
            if (reservation == null)
                return Json(new { success = false, message = "Bu bilgilerle eşleşen bir rezervasyon bulunamadı." });

            return PartialView("_ReservationCard", _mapper.Map<ReservationCardViewModel>(reservation));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Cancel(string code, string email)
        {
            var reservation = _reservationRepository.GetByCodeAndEmail(code ?? "", email ?? "");
            if (reservation == null)
                return Json(new { success = false, message = "Rezervasyon bulunamadı." });

            if (reservation.Status != ReservationStatus.Pending && reservation.Status != ReservationStatus.Confirmed)
                return Json(new { success = false, message = "Bu rezervasyon artık iptal edilemez." });

            if (reservation.PickupDate < DateTime.Now.AddHours(24))
                return Json(new { success = false, message = "Alış saatine 24 saatten az kaldığı için online iptal yapılamaz. Lütfen bizi arayın." });

            _reservationRepository.ChangeStatus(reservation.Id, ReservationStatus.Cancelled);

            await _notifier.NotifyAsync("cancel", "❌", "Rezervasyon iptal edildi",
                $"{reservation.Code} · {reservation.FullName} müşteri tarafından iptal edildi.",
                Url.Action("Detail", "Reservations", new { area = "Admin", id = reservation.Id }));

            return Json(new { success = true, message = "Rezervasyonunuz iptal edildi." });
        }
    }
}
