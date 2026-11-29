using AdimAkil.Repositories;
using AdimAkil.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AdimAkil.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class UsersController : Controller
    {
        private readonly UserRepository _userRepository;

        public UsersController(UserRepository userRepository)
        {
            _userRepository = userRepository;
        }

        public IActionResult Index()
        {
            return View(_userRepository.GetListWithReservations());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult ToggleActive(int id)
        {
            if (id == User.GetUserId())
                return Json(new { success = false, message = "Kendi hesabınızı pasife alamazsınız." });
            var user = _userRepository.GetById(id);
            if (user == null) return Json(new { success = false, message = "Kullanıcı bulunamadı." });
            user.IsActive = !user.IsActive;
            _userRepository.Save();
            return Json(new { success = true, value = user.IsActive });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult ToggleRole(int id)
        {
            if (id == User.GetUserId())
                return Json(new { success = false, message = "Kendi yetkinizi değiştiremezsiniz." });
            var user = _userRepository.GetById(id);
            if (user == null) return Json(new { success = false, message = "Kullanıcı bulunamadı." });
            user.Role = user.Role == "Admin" ? "Uye" : "Admin";
            _userRepository.Save();
            return Json(new { success = true, role = user.Role, message = $"{user.FullName} artık {(user.Role == "Admin" ? "Yönetici" : "Üye")}." });
        }
    }
}
