using AdimAkil.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace AdimAkil.Controllers
{
    public class BlogController : Controller
    {
        private readonly BlogRepository _blogRepository;

        public BlogController(BlogRepository blogRepository)
        {
            _blogRepository = blogRepository;
        }

        public IActionResult Index(string? tag)
        {
            var posts = _blogRepository.GetPublished();
            ViewBag.Tags = posts.Where(p => !string.IsNullOrEmpty(p.Tag)).Select(p => p.Tag!).Distinct().ToList();
            ViewBag.ActiveTag = tag;
            if (!string.IsNullOrEmpty(tag)) posts = posts.Where(p => p.Tag == tag).ToList();
            return View(posts);
        }

        public IActionResult Detail(string id)
        {
            var post = _blogRepository.GetBySlug(id);
            if (post == null) return NotFound();
            _blogRepository.IncreaseView(post);
            ViewBag.Others = _blogRepository.GetPublished(4).Where(p => p.Id != post.Id).Take(3).ToList();
            return View(post);
        }
    }
}
