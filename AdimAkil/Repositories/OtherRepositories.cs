using AdimAkil.Data;
using AdimAkil.Models;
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

        public List<Location> GetAllOrdered() =>
            _dbSet.AsNoTracking().OrderBy(l => l.City).ThenBy(l => l.Name).ToList();
    }

    public class UserRepository : GenericRepository<AppUser>
    {
        public UserRepository(AppDbContext context) : base(context) { }

        public AppUser? GetByEmail(string email)
        {
            email = email.Trim().ToLowerInvariant();
            return _dbSet.FirstOrDefault(u => u.Email == email);
        }

        public List<AppUser> GetListWithReservations() =>
            _dbSet.AsNoTracking().Include(u => u.Reservations).OrderByDescending(u => u.CreatedAt).ToList();
    }

    public class BlogRepository : GenericRepository<BlogPost>
    {
        public BlogRepository(AppDbContext context) : base(context) { }

        public List<BlogPost> GetPublished(int? take = null)
        {
            var q = _dbSet.AsNoTracking().Where(p => p.IsPublished).OrderByDescending(p => p.CreatedAt);
            return take.HasValue ? q.Take(take.Value).ToList() : q.ToList();
        }

        public List<BlogPost> GetAllOrdered() =>
            _dbSet.AsNoTracking().OrderByDescending(p => p.CreatedAt).ToList();

        public BlogPost? GetBySlug(string slug) =>
            _dbSet.FirstOrDefault(p => p.Slug == slug && p.IsPublished);

        public void IncreaseView(BlogPost post)
        {
            post.ViewCount++;
            _context.SaveChanges();
        }
    }

    public class ContactRepository : GenericRepository<ContactMessage>
    {
        public ContactRepository(AppDbContext context) : base(context) { }

        public List<ContactMessage> GetAllOrdered() =>
            _dbSet.AsNoTracking().OrderBy(m => m.IsRead).ThenByDescending(m => m.CreatedAt).ToList();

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
