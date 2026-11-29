using AdimAkil.Repositories;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AdimAkil.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class MessagesController : Controller
    {
        private readonly ContactRepository _contactRepository;

        public MessagesController(ContactRepository contactRepository)
        {
            _contactRepository = contactRepository;
        }

        public IActionResult Index()
        {
            return View(_contactRepository.GetAllOrdered());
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
