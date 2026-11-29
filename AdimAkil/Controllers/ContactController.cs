using AdimAkil.Models;
using AdimAkil.Repositories;
using AdimAkil.Services;
using Microsoft.AspNetCore.Mvc;

namespace AdimAkil.Controllers
{
    public class ContactController : Controller
    {
        private readonly ContactRepository _contactRepository;
        private readonly LocationRepository _locationRepository;

        public ContactController(ContactRepository contactRepository, LocationRepository locationRepository)
        {
            _contactRepository = contactRepository;
            _locationRepository = locationRepository;
        }

        public IActionResult Index()
        {
            ViewBag.Offices = _locationRepository.GetPopular();
            var model = new ContactMessage();
            if (User.Identity?.IsAuthenticated == true)
            {
                model.FullName = User.GetFullName();
                model.Email = User.GetEmail();
            }
            return View(model);
        }

        // AJAX: iletişim formu sayfa yenilenmeden gönderilir
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Send(ContactMessage model)
        {
            if (!ModelState.IsValid)
            {
                var errors = ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage).ToList();
                return Json(new { success = false, message = string.Join(" ", errors) });
            }
            model.Id = 0;
            model.IsRead = false;
            model.CreatedAt = DateTime.Now;
            _contactRepository.Add(model);
            return Json(new { success = true, message = $"Teşekkürler {model.FullName}! Mesajınız bize ulaştı, en kısa sürede dönüş yapacağız." });
        }
    }
}
