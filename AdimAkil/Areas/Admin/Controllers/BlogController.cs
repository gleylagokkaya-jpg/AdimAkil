using AdimAkil.Models;
using AdimAkil.Repositories;
using AdimAkil.Services;
using AdimAkil.ViewModels;
using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AdimAkil.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = AppRoles.Admin)]
    public class BlogController : Controller
    {
        private readonly BlogRepository _blogRepository;
        private readonly IMapper _mapper;

        public BlogController(BlogRepository blogRepository, IMapper mapper)
        {
            _blogRepository = blogRepository;
            _mapper = mapper;
        }

        public IActionResult Index(string? q)
        {
            var posts = _mapper.Map<List<BlogCardViewModel>>(_blogRepository.GetAllOrdered());
            var model = new AdminBlogListViewModel
            {
                Q = q,
                TotalViews = posts.Sum(p => p.ViewCount),
                TotalLikes = posts.Sum(p => p.LikeCount),
                TotalComments = posts.Sum(p => p.CommentCount),
                Posts = string.IsNullOrWhiteSpace(q)
                    ? posts
                    : posts.Where(p => p.Title.Contains(q, StringComparison.OrdinalIgnoreCase)
                                    || (p.Tag ?? "").Contains(q, StringComparison.OrdinalIgnoreCase)).ToList()
            };
            return View(model);
        }

        public IActionResult Add()
        {
            return View("Form", new BlogPostViewModel { Author = User.GetFullName() });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Add(BlogPostViewModel model)
        {
            if (!ModelState.IsValid) return View("Form", model);
            var post = _mapper.Map<BlogPost>(model);
            post.Slug = UniqueSlug(model.Title, 0);
            post.CreatedAt = DateTime.Now;
            _blogRepository.Add(post);
            TempData["Success"] = "Blog yazısı yayınlandı.";
            return RedirectToAction(nameof(Index));
        }

        public IActionResult Edit(int id)
        {
            var post = _blogRepository.GetById(id);
            if (post == null) return NotFound();
            return View("Form", _mapper.Map<BlogPostViewModel>(post));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(BlogPostViewModel model)
        {
            if (!ModelState.IsValid) return View("Form", model);
            var post = _blogRepository.GetById(model.Id);
            if (post == null) return NotFound();
            _mapper.Map(model, post);
            post.Slug = UniqueSlug(model.Title, model.Id);
            _blogRepository.Update(post);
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
