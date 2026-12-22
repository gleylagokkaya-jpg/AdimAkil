using AdimAkil.Data;
using AdimAkil.Models;
using AdimAkil.Repositories.Criteria;
using Microsoft.EntityFrameworkCore;

namespace AdimAkil.Repositories
{
    public class BrandRepository : GenericRepository<Brand>
    {
        public BrandRepository(AppDbContext context) : base(context) { }

        public List<Brand> GetActive() =>
            _dbSet.AsNoTracking().Where(b => b.IsActive).OrderBy(b => b.Name).ToList();

        public List<Brand> GetListWithCars() =>
            _dbSet.AsNoTracking().Include(b => b.Cars).OrderBy(b => b.Name).ToList();
    }

    public class CategoryRepository : GenericRepository<Category>
    {
        public CategoryRepository(AppDbContext context) : base(context) { }

        public List<Category> GetActive() =>
            _dbSet.AsNoTracking().Where(c => c.IsActive).OrderBy(c => c.SortOrder).ToList();

        public List<Category> GetListWithCars() =>
            _dbSet.AsNoTracking().Include(c => c.Cars).OrderBy(c => c.SortOrder).ToList();
    }

    public class LocationRepository : GenericRepository<Location>
    {
        public LocationRepository(AppDbContext context) : base(context) { }

        public List<Location> GetActive() =>
            _dbSet.AsNoTracking().Where(l => l.IsActive)
                  .OrderBy(l => l.City).ThenByDescending(l => l.Type == "Havalimanı").ThenBy(l => l.Name).ToList();

        public List<Location> GetPopular() =>
            _dbSet.AsNoTracking().Where(l => l.IsActive && l.IsPopular)
                  .OrderByDescending(l => l.Type == "Havalimanı").ThenBy(l => l.City).ToList();

        public List<Location> GetAllWithCars() =>
            _dbSet.AsNoTracking().Include(l => l.Cars)
                  .OrderBy(l => l.City).ThenBy(l => l.Name).ToList();

        public List<Location> GetActiveWithCars() =>
            _dbSet.AsNoTracking().Include(l => l.Cars).Where(l => l.IsActive)
                  .OrderBy(l => l.City).ThenByDescending(l => l.Type == "Havalimanı").ThenBy(l => l.Name).ToList();
    }

    public class UserRepository : GenericRepository<AppUser>
    {
        public UserRepository(AppDbContext context) : base(context) { }

        public List<AppUser> Search(string? q, string? role)
        {
            var query = _dbSet.AsNoTracking().Include(u => u.Reservations).AsQueryable();
            if (!string.IsNullOrWhiteSpace(q))
            {
                var t = q.Trim();
                query = query.Where(u => u.FullName.Contains(t) || u.Email!.Contains(t) || (u.PhoneNumber != null && u.PhoneNumber.Contains(t)));
            }
            if (!string.IsNullOrWhiteSpace(role))
            {
                var roleId = _context.Roles.Where(r => r.Name == role).Select(r => r.Id).FirstOrDefault();
                query = query.Where(u => _context.UserRoles.Any(ur => ur.UserId == u.Id && ur.RoleId == roleId));
            }
            return query.OrderByDescending(u => u.CreatedAt).ToList();
        }

        public Dictionary<int, List<string>> GetRoleMap()
        {
            return (from ur in _context.UserRoles
                    join r in _context.Roles on ur.RoleId equals r.Id
                    select new { ur.UserId, r.Name }).ToList()
                   .GroupBy(x => x.UserId)
                   .ToDictionary(g => g.Key, g => g.Select(x => x.Name!).OrderBy(n => n).ToList());
        }

        public int ReservationCount(int userId) => _context.Reservations.Count(r => r.UserId == userId);

        public Dictionary<int, int> GetRoleUserCounts() =>
            _context.UserRoles.GroupBy(ur => ur.RoleId).Select(g => new { g.Key, Count = g.Count() })
                    .ToList().ToDictionary(x => x.Key, x => x.Count);
    }

    public class BlogRepository : GenericRepository<BlogPost>
    {
        public BlogRepository(AppDbContext context) : base(context) { }

        private IQueryable<BlogPost> WithStats() => _dbSet.AsNoTracking()
            .Include(p => p.Likes)
            .Include(p => p.Comments)
            .AsSplitQuery();

        public List<BlogPost> GetPublished(int? take = null)
        {
            var q = WithStats().Where(p => p.IsPublished).OrderByDescending(p => p.CreatedAt);
            return take.HasValue ? q.Take(take.Value).ToList() : q.ToList();
        }

        public (List<BlogPost> Items, int Total) Search(BlogSearchCriteria f)
        {
            var q = WithStats().Where(p => p.IsPublished);
            if (!string.IsNullOrWhiteSpace(f.Tag)) q = q.Where(p => p.Tag == f.Tag);
            if (!string.IsNullOrWhiteSpace(f.Q))
            {
                var t = f.Q.Trim();
                q = q.Where(p => p.Title.Contains(t) || p.Summary.Contains(t) || p.Content.Contains(t) || (p.Tag != null && p.Tag.Contains(t)));
            }
            var total = q.Count();
            q = f.Sort switch
            {
                "popular" => q.OrderByDescending(p => p.ViewCount),
                "liked" => q.OrderByDescending(p => p.Likes.Count).ThenByDescending(p => p.CreatedAt),
                "commented" => q.OrderByDescending(p => p.Comments.Count(c => c.IsApproved)).ThenByDescending(p => p.CreatedAt),
                _ => q.OrderByDescending(p => p.CreatedAt)
            };
            var page = Math.Max(1, f.Page);
            var items = q.Skip((page - 1) * f.PageSize).Take(f.PageSize).ToList();
            return (items, total);
        }

        public List<string> GetTags() =>
            _dbSet.AsNoTracking().Where(p => p.IsPublished && p.Tag != null && p.Tag != "")
                  .Select(p => p.Tag!).Distinct().OrderBy(t => t).ToList();

        public List<BlogPost> GetAllOrdered() =>
            WithStats().OrderByDescending(p => p.CreatedAt).ToList();

        public BlogPost? GetBySlug(string slug) =>
            WithStats().FirstOrDefault(p => p.Slug == slug && p.IsPublished);

        public List<BlogPost> GetRelated(BlogPost post, int take = 3) =>
            WithStats().Where(p => p.IsPublished && p.Id != post.Id)
                       .OrderByDescending(p => p.Tag == post.Tag).ThenByDescending(p => p.CreatedAt)
                       .Take(take).ToList();

        public void IncreaseView(int id)
        {
            var post = _dbSet.Find(id);
            if (post == null) return;
            post.ViewCount++;
            _context.SaveChanges();
        }
    }

    public class BlogCommentRepository : GenericRepository<BlogComment>
    {
        public BlogCommentRepository(AppDbContext context) : base(context) { }

        private IQueryable<BlogComment> WithDetails() => _dbSet.AsNoTracking()
            .Include(c => c.User)
            .Include(c => c.BlogPost);

        public List<BlogComment> GetApprovedByPost(int postId) =>
            WithDetails().Where(c => c.BlogPostId == postId && c.IsApproved)
                         .OrderBy(c => c.CreatedAt).ToList();

        public BlogComment? GetDetail(int id) => WithDetails().FirstOrDefault(c => c.Id == id);

        public List<BlogComment> Search(string? q, int? postId, bool? approved)
        {
            var query = WithDetails();
            if (postId.HasValue && postId > 0) query = query.Where(c => c.BlogPostId == postId);
            if (approved.HasValue) query = query.Where(c => c.IsApproved == approved);
            if (!string.IsNullOrWhiteSpace(q))
            {
                var t = q.Trim();
                query = query.Where(c => c.Content.Contains(t) || c.User!.FullName.Contains(t));
            }
            return query.OrderByDescending(c => c.CreatedAt).ToList();
        }

        public bool DeleteWithReplies(int id)
        {
            var comment = _dbSet.Find(id);
            if (comment == null) return false;
            var replies = _dbSet.Where(c => c.ParentId == id).ToList();
            _dbSet.RemoveRange(replies);
            _dbSet.Remove(comment);
            _context.SaveChanges();
            return true;
        }

        public int PendingCount() => _dbSet.Count(c => !c.IsApproved);
    }

    public class BlogLikeRepository : GenericRepository<BlogLike>
    {
        public BlogLikeRepository(AppDbContext context) : base(context) { }

        public bool IsLiked(int postId, int userId) =>
            _dbSet.Any(l => l.BlogPostId == postId && l.UserId == userId);

        public int CountByPost(int postId) => _dbSet.Count(l => l.BlogPostId == postId);

        public (bool Liked, int Count) Toggle(int postId, int userId)
        {
            var existing = _dbSet.FirstOrDefault(l => l.BlogPostId == postId && l.UserId == userId);
            if (existing != null) _dbSet.Remove(existing);
            else _dbSet.Add(new BlogLike { BlogPostId = postId, UserId = userId, CreatedAt = DateTime.Now });
            _context.SaveChanges();
            return (existing == null, CountByPost(postId));
        }

        public List<int> GetLikedPostIds(int userId) =>
            _dbSet.Where(l => l.UserId == userId).Select(l => l.BlogPostId).ToList();
    }

    public class ContactRepository : GenericRepository<ContactMessage>
    {
        public ContactRepository(AppDbContext context) : base(context) { }

        public List<ContactMessage> Search(string? q, bool? onlyUnread)
        {
            var query = _dbSet.AsNoTracking().AsQueryable();
            if (onlyUnread == true) query = query.Where(m => !m.IsRead);
            if (!string.IsNullOrWhiteSpace(q))
            {
                var t = q.Trim();
                query = query.Where(m => m.FullName.Contains(t) || m.Email.Contains(t) || m.Subject.Contains(t) || m.Message.Contains(t));
            }
            return query.OrderBy(m => m.IsRead).ThenByDescending(m => m.CreatedAt).ToList();
        }

        public int UnreadCount() => _dbSet.Count(m => !m.IsRead);

        public void MarkRead(int id, bool read = true)
        {
            var m = _dbSet.Find(id);
            if (m == null) return;
            m.IsRead = read;
            _context.SaveChanges();
        }
    }
}
