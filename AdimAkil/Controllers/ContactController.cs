using AdimAkil.Models;
using AdimAkil.Repositories;
using AdimAkil.Services;
using AdimAkil.ViewModels;
using AutoMapper;
using Microsoft.AspNetCore.Mvc;

namespace AdimAkil.Controllers
{
    public class ContactController : Controller
    {
        private readonly ContactRepository _contactRepository;
        private readonly LocationRepository _locationRepository;
        private readonly AdminNotifier _notifier;
        private readonly IMapper _mapper;

        public ContactController(ContactRepository contactRepository, LocationRepository locationRepository,
            AdminNotifier notifier, IMapper mapper)
        {
            _contactRepository = contactRepository;
            _locationRepository = locationRepository;
            _notifier = notifier;
            _mapper = mapper;
        }

        public IActionResult Index()
        {
            var model = new ContactViewModel
            {
                Offices = _mapper.Map<List<LocationViewModel>>(_locationRepository.GetPopular())
            };
            if (User.Identity?.IsAuthenticated == true)
            {
                model.FullName = User.GetFullName();
                model.Email = User.GetEmail();
            }
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Send(ContactViewModel model)
        {
            if (!ModelState.IsValid)
            {
                var errors = ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage).ToList();
                return Json(new { success = false, message = string.Join(" ", errors) });
            }

            var message = _mapper.Map<ContactMessage>(model);
            message.IsRead = false;
            message.CreatedAt = DateTime.Now;
            _contactRepository.Add(message);

            await _notifier.NotifyAsync("message", "✉️", "Yeni iletişim mesajı",
                $"{message.FullName}: {message.Subject}", Url.Action("Index", "Messages", new { area = "Admin" }));

            return Json(new { success = true, message = $"Teşekkürler {message.FullName}! Mesajınız bize ulaştı, en kısa sürede dönüş yapacağız." });
        }
    }
}
