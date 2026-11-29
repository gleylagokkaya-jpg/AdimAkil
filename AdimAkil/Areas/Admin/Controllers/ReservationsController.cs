using AdimAkil.Models;
using AdimAkil.Repositories;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AdimAkil.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class ReservationsController : Controller
    {
        private readonly ReservationRepository _reservationRepository;

        public ReservationsController(ReservationRepository reservationRepository)
        {
            _reservationRepository = reservationRepository;
        }

        public IActionResult Index(ReservationStatus? status, string? q)
        {
            ViewBag.Status = status;
            ViewBag.Q = q;
            ViewBag.Counts = _reservationRepository.StatusCounts();
            return View(_reservationRepository.GetListWithDetails(status, q));
        }

        public IActionResult Detail(int id)
        {
            var reservation = _reservationRepository.GetDetail(id);
            if (reservation == null) return NotFound();
            return View(reservation);
        }

        // AJAX: durum değiştirme
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult ChangeStatus(int id, ReservationStatus status)
        {
            var ok = _reservationRepository.ChangeStatus(id, status);
            return Json(new
            {
                success = ok,
                text = status.ToText(),
                badge = status.ToBadge(),
                message = ok ? $"Durum \"{status.ToText()}\" olarak güncellendi." : "Rezervasyon bulunamadı."
            });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Delete(int id)
        {
            var ok = _reservationRepository.Delete(id);
            return Json(new { success = ok, message = ok ? "Rezervasyon silindi." : "Silme işlemi başarısız." });
        }
    }
}
