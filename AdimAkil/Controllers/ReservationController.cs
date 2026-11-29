using AdimAkil.Models;
using AdimAkil.Repositories;
using AdimAkil.Services;
using AdimAkil.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace AdimAkil.Controllers
{
    public class ReservationController : Controller
    {
        private readonly ReservationRepository _reservationRepository;
        private readonly CarRepository _carRepository;
        private readonly LocationRepository _locationRepository;

        public ReservationController(ReservationRepository reservationRepository,
            CarRepository carRepository, LocationRepository locationRepository)
        {
            _reservationRepository = reservationRepository;
            _carRepository = carRepository;
            _locationRepository = locationRepository;
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(ReservationCreateViewModel model)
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
                var vm = new CarDetailViewModel
                {
                    Car = car,
                    Locations = _locationRepository.GetActive(),
                    SimilarCars = _carRepository.GetSimilar(car),
                    Reservation = model
                };
                return View("~/Views/Cars/Detail.cshtml", vm);
            }

            var reservation = new Reservation
            {
                Code = _reservationRepository.GenerateUniqueCode(),
                CarId = car.Id,
                PickupLocationId = model.PickupLocationId,
                ReturnLocationId = model.ReturnLocationId,
                PickupDate = model.PickupDate,
                ReturnDate = model.ReturnDate,
                DriverAge = model.DriverAge,
                FullName = model.FullName.Trim(),
                Email = model.Email.Trim().ToLowerInvariant(),
                Phone = model.Phone.Trim(),
                Note = model.Note,
                AdditionalDriver = model.AdditionalDriver,
                ChildSeat = model.ChildSeat,
                FullInsurance = model.FullInsurance,
                TotalDays = quote.Days,
                DailyPrice = car.DailyPrice,
                ExtrasTotal = quote.ExtrasTotal,
                TotalPrice = quote.Total,
                Status = ReservationStatus.Pending,
                UserId = User.GetUserId(),
                CreatedAt = DateTime.Now
            };
            _reservationRepository.Add(reservation);

            return RedirectToAction(nameof(Success), new { id = reservation.Code });
        }

        public IActionResult Success(string id)
        {
            var reservation = _reservationRepository.GetByCode(id);
            if (reservation == null) return NotFound();
            return View(reservation);
        }

        // Aktif rezervasyon kontrolü sayfası
        public IActionResult Check(string? code)
        {
            return View(new ReservationLookupViewModel { Code = code ?? string.Empty });
        }

        // AJAX: kod + e-posta ile rezervasyon sorgulama
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Lookup(ReservationLookupViewModel model)
        {
            if (!ModelState.IsValid)
                return Json(new { success = false, message = "Rezervasyon kodu ve e-posta adresini doğru giriniz." });

            var reservation = _reservationRepository.GetByCodeAndEmail(model.Code, model.Email);
            if (reservation == null)
                return Json(new { success = false, message = "Bu bilgilerle eşleşen bir rezervasyon bulunamadı." });

            return PartialView("_ReservationCard", reservation);
        }

        // AJAX: müşteri kendi rezervasyonunu iptal eder
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Cancel(string code, string email)
        {
            var reservation = _reservationRepository.GetByCodeAndEmail(code ?? "", email ?? "");
            if (reservation == null)
                return Json(new { success = false, message = "Rezervasyon bulunamadı." });

            if (reservation.Status != ReservationStatus.Pending && reservation.Status != ReservationStatus.Confirmed)
                return Json(new { success = false, message = "Bu rezervasyon artık iptal edilemez." });

            if (reservation.PickupDate < DateTime.Now.AddHours(24))
                return Json(new { success = false, message = "Alış saatine 24 saatten az kaldığı için online iptal yapılamaz. Lütfen bizi arayın." });

            _reservationRepository.ChangeStatus(reservation.Id, ReservationStatus.Cancelled);
            return Json(new { success = true, message = "Rezervasyonunuz iptal edildi." });
        }
    }
}
