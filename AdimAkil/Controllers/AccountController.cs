using AdimAkil.Models;
using AdimAkil.Repositories;
using AdimAkil.Services;
using AdimAkil.ViewModels;
using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace AdimAkil.Controllers
{
    public class AccountController : Controller
    {
        private readonly UserManager<AppUser> _userManager;
        private readonly SignInManager<AppUser> _signInManager;
        private readonly ReservationRepository _reservationRepository;
        private readonly BlogLikeRepository _likeRepository;
        private readonly BlogCommentRepository _commentRepository;
        private readonly IMapper _mapper;

        public AccountController(UserManager<AppUser> userManager, SignInManager<AppUser> signInManager,
            ReservationRepository reservationRepository,
            BlogLikeRepository likeRepository, BlogCommentRepository commentRepository, IMapper mapper)
        {
            _userManager = userManager;
            _signInManager = signInManager;
            _reservationRepository = reservationRepository;
            _likeRepository = likeRepository;
            _commentRepository = commentRepository;
            _mapper = mapper;
        }

        public IActionResult Login(string? returnUrl)
        {
            if (User.Identity?.IsAuthenticated == true) return RedirectToAction("Index", "Home");
            return View(new LoginViewModel { ReturnUrl = returnUrl });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginViewModel model)
        {
            if (!ModelState.IsValid) return View(model);

            var user = await _userManager.FindByEmailAsync(model.Email.Trim());
            if (user == null)
            {
                ModelState.AddModelError(string.Empty, "E-posta veya şifre hatalı!");
                return View(model);
            }
            if (!user.IsActive)
            {
                ModelState.AddModelError(string.Empty, "Hesabınız pasif durumdadır. Lütfen bizimle iletişime geçin.");
                return View(model);
            }

            var result = await _signInManager.PasswordSignInAsync(user, model.Password, model.RememberMe, lockoutOnFailure: true);
            if (result.IsLockedOut)
            {
                ModelState.AddModelError(string.Empty, "Çok fazla hatalı deneme yapıldı. Hesabınız 5 dakika kilitlendi.");
                return View(model);
            }
            if (!result.Succeeded)
            {
                ModelState.AddModelError(string.Empty, "E-posta veya şifre hatalı!");
                return View(model);
            }

            if (!string.IsNullOrEmpty(model.ReturnUrl) && Url.IsLocalUrl(model.ReturnUrl))
                return Redirect(model.ReturnUrl);
            if (await _userManager.IsInRoleAsync(user, AppRoles.Admin) || await _userManager.IsInRoleAsync(user, AppRoles.Staff))
                return RedirectToAction("Index", "Dashboard", new { area = "Admin" });
            return RedirectToAction("Index", "Home");
        }

        public IActionResult Register()
        {
            if (User.Identity?.IsAuthenticated == true) return RedirectToAction("Index", "Home");
            return View(new RegisterViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Register(RegisterViewModel model)
        {
            if (!model.AcceptTerms)
                ModelState.AddModelError(nameof(model.AcceptTerms), "Devam etmek için koşulları kabul etmelisiniz!");
            if (!ModelState.IsValid) return View(model);

            var user = _mapper.Map<AppUser>(model);
            user.IsActive = true;
            user.CreatedAt = DateTime.Now;

            var result = await _userManager.CreateAsync(user, model.Password);
            if (!result.Succeeded)
            {
                foreach (var error in result.Errors)
                    ModelState.AddModelError(string.Empty, error.Description);
                return View(model);
            }

            await _userManager.AddToRoleAsync(user, AppRoles.Member);
            await _signInManager.SignInAsync(user, isPersistent: false);
            TempData["Success"] = $"Hoş geldin {user.FullName}! Hesabın oluşturuldu.";
            return RedirectToAction("Index", "Home");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Logout()
        {
            await _signInManager.SignOutAsync();
            return RedirectToAction("Index", "Home");
        }

        public async Task<IActionResult> AccessDenied(string? returnUrl)
        {
            var model = new AccessDeniedViewModel { ReturnUrl = returnUrl };
            if (User.Identity?.IsAuthenticated == true)
            {
                model.UserFullName = User.GetFullName();
                var user = await _userManager.GetUserAsync(User);
                if (user != null) model.Roles = (await _userManager.GetRolesAsync(user)).ToList();
            }
            return View(model);
        }

        [Authorize]
        public IActionResult MyReservations(string? filter)
        {
            var userId = User.GetUserId() ?? 0;
            var all = _mapper.Map<List<ReservationCardViewModel>>(_reservationRepository.GetByUser(userId, User.GetEmail()));
            var now = DateTime.Now;

            bool IsUpcoming(ReservationCardViewModel r) =>
                (r.Status == ReservationStatus.Pending || r.Status == ReservationStatus.Confirmed) && r.PickupDate >= now;
            bool IsActive(ReservationCardViewModel r) => r.Status == ReservationStatus.Active;
            bool IsPast(ReservationCardViewModel r) =>
                r.Status == ReservationStatus.Completed ||
                ((r.Status == ReservationStatus.Pending || r.Status == ReservationStatus.Confirmed) && r.PickupDate < now);
            bool IsCancelled(ReservationCardViewModel r) => r.Status == ReservationStatus.Cancelled;

            filter = string.IsNullOrWhiteSpace(filter) ? "all" : filter;
            var model = new MyReservationsViewModel
            {
                FullName = User.GetFullName(),
                Filter = filter,
                Reservations = filter switch
                {
                    "upcoming" => all.Where(IsUpcoming).OrderBy(r => r.PickupDate).ToList(),
                    "active" => all.Where(IsActive).ToList(),
                    "past" => all.Where(IsPast).ToList(),
                    "cancelled" => all.Where(IsCancelled).ToList(),
                    _ => all
                },
                AllCount = all.Count,
                UpcomingCount = all.Count(IsUpcoming),
                ActiveCount = all.Count(IsActive),
                PastCount = all.Count(IsPast),
                CancelledCount = all.Count(IsCancelled),
                TotalSpent = all.Where(r => r.Status != ReservationStatus.Cancelled).Sum(r => r.TotalPrice)
            };
            return View(model);
        }

        [Authorize]
        public async Task<IActionResult> Profile()
        {
            var model = await BuildProfileAsync();
            if (model == null) return RedirectToAction(nameof(Login));
            return View(model);
        }

        [Authorize]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Profile(ProfileViewModel model)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return RedirectToAction(nameof(Login));

            if (!ModelState.IsValid)
            {
                var current = await BuildProfileAsync();
                if (current != null)
                {
                    current.FullName = model.FullName;
                    current.Phone = model.Phone;
                    return View(current);
                }
                return View(model);
            }

            _mapper.Map(model, user);
            var result = await _userManager.UpdateAsync(user);
            if (!result.Succeeded)
            {
                foreach (var e in result.Errors) ModelState.AddModelError(string.Empty, e.Description);
                return View(await BuildProfileAsync());
            }

            await _signInManager.RefreshSignInAsync(user);
            TempData["Success"] = "Bilgileriniz güncellendi.";
            return RedirectToAction(nameof(Profile));
        }

        private async Task<ProfileViewModel?> BuildProfileAsync()
        {
            var userId = User.GetUserId() ?? 0;
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return null;
            var model = _mapper.Map<ProfileViewModel>(user);
            model.Roles = (await _userManager.GetRolesAsync(user)).ToList();
            model.ReservationCount = _reservationRepository.Count(r => r.UserId == userId);
            model.LikeCount = _likeRepository.Count(l => l.UserId == userId);
            model.CommentCount = _commentRepository.Count(c => c.UserId == userId);
            return model;
        }

        [Authorize]
        public IActionResult ChangePassword()
        {
            return View(new ChangePasswordViewModel());
        }

        [Authorize]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ChangePassword(ChangePasswordViewModel model)
        {
            if (!ModelState.IsValid) return View(model);
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return RedirectToAction(nameof(Login));

            var result = await _userManager.ChangePasswordAsync(user, model.CurrentPassword, model.NewPassword);
            if (!result.Succeeded)
            {
                foreach (var e in result.Errors) ModelState.AddModelError(string.Empty, e.Description);
                return View(model);
            }
            await _signInManager.RefreshSignInAsync(user);
            TempData["Success"] = "Şifreniz değiştirildi.";
            return RedirectToAction(nameof(Profile));
        }
    }
}
