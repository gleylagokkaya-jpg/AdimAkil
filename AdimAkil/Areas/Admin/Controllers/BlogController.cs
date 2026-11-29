using AdimAkil.Models;
using AdimAkil.Repositories;
using AdimAkil.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AdimAkil.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class BlogController : Controller
    {
        private readonly BlogRepository _blogRepository;

        public BlogController(BlogRepository blogRepository)
        {
            _blogRepository = blogRepository;
        }

        public IActionResult Index()
        {
            return View(_blogRepository.GetAllOrdered());
        }

        public IActionResult Add()
        {
            return View("Form", new BlogPost { Author = User.GetFullName() });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Add(BlogPost model)
        {
            if (!ModelState.IsValid) return View("Form", model);
            model.Slug = UniqueSlug(model.Title, 0);
            model.CreatedAt = DateTime.Now;
            _blogRepository.Add(model);
            TempData["Success"] = "Blog yazısı yayınlandı.";
            return RedirectToAction(nameof(Index));
        }

        public IActionResult Edit(int id)
        {
            var post = _blogRepository.GetById(id);
            if (post == null) return NotFound();
            return View("Form", post);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(BlogPost model)
        {
            if (!ModelState.IsValid) return View("Form", model);
            model.Slug = UniqueSlug(model.Title, model.Id);
            _blogRepository.Update(model);
            TempData["Success"] = "Blog yazısı güncellendi.";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Delete(int id)
        {
            var ok = _blogRepository.Delete(id);
            return Json(new { success = ok, message = ok ? "Yazı silindi." : "Silme işlemi başarısız." });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult TogglePublish(int id)
        {
            var post = _blogRepository.GetById(id);
            if (post == null) return Json(new { success = false });
            post.IsPublished = !post.IsPublished;
            _blogRepository.Save();
            return Json(new { success = true, value = post.IsPublished });
        }

        private string UniqueSlug(string title, int id)
        {
            var slug = SlugHelper.Create(title);
            var candidate = slug;
            var i = 2;
            while (_blogRepository.Any(p => p.Slug == candidate && p.Id != id))
                candidate = $"{slug}-{i++}";
            return candidate;
        }
    }
}
