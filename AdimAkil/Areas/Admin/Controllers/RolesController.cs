using AdimAkil.Models;
using AdimAkil.Repositories;
using AdimAkil.ViewModels;
using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace AdimAkil.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = AppRoles.Admin)]
    public class RolesController : Controller
    {
        private readonly RoleManager<AppRole> _roleManager;
        private readonly UserRepository _userRepository;
        private readonly IMapper _mapper;

        public RolesController(RoleManager<AppRole> roleManager, UserRepository userRepository, IMapper mapper)
        {
            _roleManager = roleManager;
            _userRepository = userRepository;
            _mapper = mapper;
        }

        public IActionResult Index()
        {
            var counts = _userRepository.GetRoleUserCounts();
            var roles = _mapper.Map<List<RoleViewModel>>(_roleManager.Roles.OrderBy(r => r.Name).ToList());
            roles.ForEach(r => r.UserCount = counts.TryGetValue(r.Id, out var c) ? c : 0);
            return View(new AdminRoleListViewModel { Roles = roles, UserCount = _userRepository.Count() });
        }

        public IActionResult Add()
        {
            return View("Form", new RoleViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Add(RoleViewModel model)
        {
            if (!ModelState.IsValid) return View("Form", model);
            var role = _mapper.Map<AppRole>(model);
            role.CreatedAt = DateTime.Now;
            var result = await _roleManager.CreateAsync(role);
            if (!result.Succeeded)
            {
                foreach (var e in result.Errors) ModelState.AddModelError(string.Empty, e.Description);
                return View("Form", model);
            }
            TempData["Success"] = $"\"{role.Name}\" rolü oluşturuldu.";
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Edit(int id)
        {
            var role = await _roleManager.FindByIdAsync(id.ToString());
            if (role == null) return NotFound();
            return View("Form", _mapper.Map<RoleViewModel>(role));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(RoleViewModel model)
        {
            var role = await _roleManager.FindByIdAsync(model.Id.ToString());
            if (role == null) return NotFound();
            var isSystem = AppRoles.System.Contains(role.Name);
            if (isSystem && model.Name != role.Name)
                ModelState.AddModelError(nameof(model.Name), "Sistem rollerinin adı değiştirilemez (kod içinde kullanılıyor).");
            if (!ModelState.IsValid)
            {
                model.IsSystem = isSystem;
                return View("Form", model);
            }

            _mapper.Map(model, role);
            var result = await _roleManager.UpdateAsync(role);
            if (!result.Succeeded)
            {
                foreach (var e in result.Errors) ModelState.AddModelError(string.Empty, e.Description);
                model.IsSystem = isSystem;
                return View("Form", model);
            }
            TempData["Success"] = "Rol güncellendi.";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var role = await _roleManager.FindByIdAsync(id.ToString());
            if (role == null) return Json(new { success = false, message = "Rol bulunamadı." });
            if (AppRoles.System.Contains(role.Name))
                return Json(new { success = false, message = "Sistem rolleri (Admin, Personel, Uye) silinemez." });
            var result = await _roleManager.DeleteAsync(role);
            return Json(new { success = result.Succeeded, message = result.Succeeded ? "Rol silindi." : "Silme işlemi başarısız." });
        }
    }
}
