using AdimAkil.Models;
using AdimAkil.Repositories;
using AdimAkil.Repositories.Criteria;
using AdimAkil.Services;
using AdimAkil.ViewModels;
using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AdimAkil.Controllers
{
    public class BlogController : Controller
    {
        private const int PageSize = 6;

        private readonly BlogRepository _blogRepository;
        private readonly BlogCommentRepository _commentRepository;
        private readonly BlogLikeRepository _likeRepository;
        private readonly AdminNotifier _notifier;
        private readonly IMapper _mapper;

        public BlogController(BlogRepository blogRepository, BlogCommentRepository commentRepository,
            BlogLikeRepository likeRepository, AdminNotifier notifier, IMapper mapper)
        {
            _blogRepository = blogRepository;
            _commentRepository = commentRepository;
            _likeRepository = likeRepository;
            _notifier = notifier;
            _mapper = mapper;
        }

        public IActionResult Index(BlogListViewModel model)
        {
            var criteria = _mapper.Map<BlogSearchCriteria>(model);
            criteria.PageSize = PageSize;
            var (items, total) = _blogRepository.Search(criteria);

            model.Page = Math.Max(1, model.Page);
            model.Posts = _mapper.Map<List<BlogCardViewModel>>(items);
            model.TotalCount = total;
            model.TotalPages = (int)Math.Ceiling(total / (double)PageSize);
            model.Tags = _blogRepository.GetTags();
            model.PopularPosts = _mapper.Map<List<BlogCardViewModel>>(
                _blogRepository.GetPublished().OrderByDescending(p => p.ViewCount).Take(4).ToList());
            model.PopularPosts.ForEach(p => p.Size = "small");
            return View(model);
        }

        public IActionResult Detail(string id)
        {
            var post = _blogRepository.GetBySlug(id);
            if (post == null) return NotFound();
            _blogRepository.IncreaseView(post.Id);
            post.ViewCount++;

            var userId = User.GetUserId();
            var isAdmin = User.IsInRole(AppRoles.Admin);

            var vm = _mapper.Map<BlogDetailViewModel>(post);
            vm.IsAuthenticated = userId.HasValue;
            vm.IsLiked = userId.HasValue && _likeRepository.IsLiked(post.Id, userId.Value);
            vm.ShareUrl = $"{Request.Scheme}://{Request.Host}{Url.Action("Detail", new { id = post.Slug })}";
            vm.NewComment = new BlogCommentCreateViewModel
            {
                BlogPostId = post.Id,
                IsAuthenticated = userId.HasValue,
                UserFullName = User.GetFullName()
            };

            var comments = _mapper.Map<List<BlogCommentViewModel>>(_commentRepository.GetApprovedByPost(post.Id));
            foreach (var c in comments)
            {
                c.CanDelete = isAdmin || c.UserId == userId;
                c.CanReply = userId.HasValue && c.ParentId == null;
            }
            vm.Comments = comments.Where(c => c.ParentId == null).OrderByDescending(c => c.CreatedAt).ToList();
            foreach (var c in vm.Comments)
                c.Replies = comments.Where(r => r.ParentId == c.Id).OrderBy(r => r.CreatedAt).ToList();

            vm.Related = _mapper.Map<List<BlogCardViewModel>>(_blogRepository.GetRelated(post));
            vm.Related.ForEach(p => p.Size = "small");
            return View(vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Like(int id)
        {
            var userId = User.GetUserId();
            if (!userId.HasValue)
                return Json(new { success = false, login = true, message = "Beğenmek için giriş yapmalısınız." });
            if (!_blogRepository.Any(p => p.Id == id && p.IsPublished))
                return Json(new { success = false, message = "Yazı bulunamadı." });

            var (liked, count) = _likeRepository.Toggle(id, userId.Value);
            return Json(new { success = true, liked, count, message = liked ? "Yazıyı beğendin 💛" : "Beğeni geri alındı." });
        }

        [Authorize]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Comment(BlogCommentCreateViewModel model)
        {
            if (!ModelState.IsValid)
            {
                var errors = ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage);
                return Json(new { success = false, message = string.Join(" ", errors) });
            }
            var post = _blogRepository.GetById(model.BlogPostId);
            if (post == null || !post.IsPublished)
                return Json(new { success = false, message = "Yazı bulunamadı." });

            if (model.ParentId.HasValue)
            {
                var parent = _commentRepository.GetById(model.ParentId.Value);

                if (parent == null || parent.BlogPostId != post.Id) model.ParentId = null;
                else if (parent.ParentId.HasValue) model.ParentId = parent.ParentId;
            }

            var comment = _mapper.Map<BlogComment>(model);
            comment.UserId = User.GetUserId()!.Value;
            comment.IsApproved = true;
            comment.CreatedAt = DateTime.Now;
            _commentRepository.Add(comment);

            await _notifier.NotifyAsync("comment", "💬", "Yeni blog yorumu",
                $"{User.GetFullName()} → \"{post.Title}\"", Url.Action("Index", "Comments", new { area = "Admin" }));

            var vm = _mapper.Map<BlogCommentViewModel>(_commentRepository.GetDetail(comment.Id)!);
            vm.CanDelete = true;
            vm.CanReply = vm.ParentId == null;
            return PartialView("_Comment", vm);
        }

        [Authorize]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteComment(int id)
        {
            var comment = _commentRepository.GetById(id);
            if (comment == null) return Json(new { success = false, message = "Yorum bulunamadı." });
            if (comment.UserId != User.GetUserId() && !User.IsInRole(AppRoles.Admin))
                return Json(new { success = false, message = "Bu yorumu silme yetkiniz yok." });

            var ok = _commentRepository.DeleteWithReplies(id);
            return Json(new { success = ok, message = ok ? "Yorum silindi." : "Silme işlemi başarısız." });
        }
    }
}
