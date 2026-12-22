using AdimAkil.Models;
using AdimAkil.Repositories;
using AdimAkil.ViewModels;
using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace AdimAkil.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = AppRoles.Admin)]
    public class CommentsController : Controller
    {
        private readonly BlogCommentRepository _commentRepository;
        private readonly BlogRepository _blogRepository;
        private readonly IMapper _mapper;

        public CommentsController(BlogCommentRepository commentRepository, BlogRepository blogRepository, IMapper mapper)
        {
            _commentRepository = commentRepository;
            _blogRepository = blogRepository;
            _mapper = mapper;
        }

        public IActionResult Index(AdminCommentListViewModel model)
        {
            model.Comments = _mapper.Map<List<BlogCommentViewModel>>(_commentRepository.Search(model.Q, model.PostId, model.Approved));
            model.Comments.ForEach(c => c.CanDelete = true);
            model.Posts = _blogRepository.GetAllOrdered()
                .Select(p => new SelectListItem(p.Title, p.Id.ToString(), p.Id == model.PostId)).ToList();
            model.HiddenCount = _commentRepository.PendingCount();
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult ToggleApprove(int id)
        {
            var comment = _commentRepository.GetById(id);
            if (comment == null) return Json(new { success = false, message = "Yorum bulunamadı." });
            comment.IsApproved = !comment.IsApproved;
            _commentRepository.Save();
            return Json(new { success = true, value = comment.IsApproved });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Delete(int id)
        {
            var ok = _commentRepository.DeleteWithReplies(id);
            return Json(new { success = ok, message = ok ? "Yorum (ve yanıtları) silindi." : "Silme işlemi başarısız." });
        }
    }
}
