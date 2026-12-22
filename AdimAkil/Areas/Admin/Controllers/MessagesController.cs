using AdimAkil.Models;
using AdimAkil.Repositories;
using AdimAkil.ViewModels;
using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AdimAkil.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = AppRoles.Admin)]
    public class MessagesController : Controller
    {
        private readonly ContactRepository _contactRepository;
        private readonly IMapper _mapper;

        public MessagesController(ContactRepository contactRepository, IMapper mapper)
        {
            _contactRepository = contactRepository;
            _mapper = mapper;
        }

        public IActionResult Index(AdminMessageListViewModel model)
        {
            model.Messages = _mapper.Map<List<ContactViewModel>>(_contactRepository.Search(model.Q, model.OnlyUnread));
            model.UnreadCount = _contactRepository.UnreadCount();
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult MarkRead(int id)
        {
            _contactRepository.MarkRead(id);
            return Json(new { success = true, unread = _contactRepository.UnreadCount() });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Delete(int id)
        {
            var ok = _contactRepository.Delete(id);
            return Json(new { success = ok, message = ok ? "Mesaj silindi." : "Silme işlemi başarısız.", unread = _contactRepository.UnreadCount() });
        }
    }
}
