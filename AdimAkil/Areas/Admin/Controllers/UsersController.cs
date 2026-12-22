using AdimAkil.Models;
using AdimAkil.Repositories;
using AdimAkil.Services;
using AdimAkil.ViewModels;
using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace AdimAkil.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = AppRoles.Admin)]
    public class UsersController : Controller
    {
        private readonly UserManager<AppUser> _userManager;
        private readonly RoleManager<AppRole> _roleManager;
        private readonly UserRepository _userRepository;
        private readonly IMapper _mapper;

        public UsersController(UserManager<AppUser> userManager, RoleManager<AppRole> roleManager,
            UserRepository userRepository, IMapper mapper)
        {
            _userManager = userManager;
            _roleManager = roleManager;
            _userRepository = userRepository;
            _mapper = mapper;
        }

        private List<RoleViewModel> AllRoles() =>
            _mapper.Map<List<RoleViewModel>>(_roleManager.Roles.OrderBy(r => r.Name).ToList());

        public IActionResult Index(string? q, string? role)
        {
            var roleMap = _userRepository.GetRoleMap();
            var users = _mapper.Map<List<UserRolesViewModel>>(_userRepository.Search(q, role));
            users.ForEach(u => u.Roles = roleMap.TryGetValue(u.Id, out var r) ? r : new List<string>());

            return View(new AdminUserListViewModel { Q = q, Role = role, Users = users, Roles = AllRoles() });
        }

        public async Task<IActionResult> Roles(int id)
        {
            var user = await _userManager.FindByIdAsync(id.ToString());
            if (user == null) return NotFound();
            var model = _mapper.Map<UserRolesViewModel>(user);
            model.Roles = (await _userManager.GetRolesAsync(user)).ToList();
            model.ReservationCount = _userRepository.ReservationCount(user.Id);
            model.AllRoles = AllRoles();
            model.AllRoles.ForEach(r => r.Selected = model.Roles.Contains(r.Name));
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Roles(UserRolesViewModel model)
        {
            var user = await _userManager.FindByIdAsync(model.Id.ToString());
            if (user == null) return NotFound();

            var selected = model.SelectedRoles ?? new List<string>();
            var current = await _userManager.GetRolesAsync(user);

            if (user.Id == User.GetUserId() && current.Contains(AppRoles.Admin) && !selected.Contains(AppRoles.Admin))
            {
                TempData["Error"] = "Kendi Admin yetkinizi kaldıramazsınız.";
                return RedirectToAction(nameof(Roles), new { id = model.Id });
            }

            var validRoles = _roleManager.Roles.Select(r => r.Name!).ToList();
            selected = selected.Where(validRoles.Contains).ToList();

            var remove = await _userManager.RemoveFromRolesAsync(user, current.Except(selected));
            var add = await _userManager.AddToRolesAsync(user, selected.Except(current));
            if (!remove.Succeeded || !add.Succeeded)
            {
                TempData["Error"] = string.Join(" ", remove.Errors.Concat(add.Errors).Select(e => e.Description));
                return RedirectToAction(nameof(Roles), new { id = model.Id });
            }

            await _userManager.UpdateSecurityStampAsync(user);
            TempData["Success"] = $"{user.FullName} kullanıcısının rolleri güncellendi: {(selected.Any() ? string.Join(", ", selected) : "rol yok")}.";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ToggleActive(int id)
        {
            if (id == User.GetUserId())
                return Json(new { success = false, message = "Kendi hesabınızı pasife alamazsınız." });
            var user = await _userManager.FindByIdAsync(id.ToString());
            if (user == null) return Json(new { success = false, message = "Kullanıcı bulunamadı." });
            user.IsActive = !user.IsActive;
            await _userManager.UpdateAsync(user);

            await _userManager.UpdateSecurityStampAsync(user);
            return Json(new { success = true, value = user.IsActive });
        }
    }
}
