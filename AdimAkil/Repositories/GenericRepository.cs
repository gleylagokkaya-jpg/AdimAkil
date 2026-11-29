using System.Linq.Expressions;
using AdimAkil.Data;
using Microsoft.EntityFrameworkCore;

namespace AdimAkil.Repositories
{
    /// <summary>
    /// Tüm tablolar için ortak CRUD işlemleri (Repository deseni).
    /// Hocamızın ProductRepository örneğindeki GetList / GetById / Add / Update / Delete
    /// metotları burada generic hale getirilip Entity Framework Core ile SQL Server'a bağlandı.
    /// </summary>
    public class GenericRepository<T> where T : class
    {
        protected readonly AppDbContext _context;
        protected readonly DbSet<T> _dbSet;

        // Güncellemede formdan gelmeyen, korunması gereken alanlar
        private static readonly string[] ProtectedProperties = { "CreatedAt", "ViewCount", "PasswordHash" };

        public GenericRepository(AppDbContext context)
        {
            _context = context;
            _dbSet = context.Set<T>();
        }

        public virtual List<T> GetList()
        {
            return _dbSet.AsNoTracking().ToList();
        }

        public virtual List<T> GetList(Expression<Func<T, bool>> filter)
        {
            return _dbSet.AsNoTracking().Where(filter).ToList();
        }

        public virtual T? GetById(int id)
        {
            return _dbSet.Find(id);
        }

        public virtual int Count(Expression<Func<T, bool>>? filter = null)
        {
            return filter == null ? _dbSet.Count() : _dbSet.Count(filter);
        }

        public virtual bool Any(Expression<Func<T, bool>> filter)
        {
            return _dbSet.Any(filter);
        }

        public virtual void Add(T entity)
        {
            _dbSet.Add(entity);
            _context.SaveChanges();
        }

        public virtual void Update(T entity)
        {
            var idValue = typeof(T).GetProperty("Id")?.GetValue(entity);
            if (idValue is not int id) return;

            var existing = _dbSet.Find(id);
            if (existing == null) return;

            var entry = _context.Entry(existing);
            entry.CurrentValues.SetValues(entity);
            foreach (var name in ProtectedProperties)
            {
                if (entry.Metadata.FindProperty(name) != null)
                    entry.Property(name).IsModified = false;
            }
            _context.SaveChanges();
        }

        /// <summary>Kaydı siler. İlişkili kayıt varsa (ör. rezervasyonu olan araç) false döner.</summary>
        public virtual bool Delete(int id)
        {
            var entity = _dbSet.Find(id);
            if (entity == null) return false;
            try
            {
                _dbSet.Remove(entity);
                _context.SaveChanges();
                return true;
            }
            catch (DbUpdateException)
            {
                _context.Entry(entity).State = EntityState.Unchanged;
                return false;
            }
        }

        public void Save() => _context.SaveChanges();
    }
}
