using System.Linq.Expressions;
using AdimAkil.Data;
using Microsoft.EntityFrameworkCore;

namespace AdimAkil.Repositories
{
    public class GenericRepository<T> where T : class
    {
        protected readonly AppDbContext _context;
        protected readonly DbSet<T> _dbSet;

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
            _dbSet.Update(entity);
            _context.SaveChanges();
        }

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
