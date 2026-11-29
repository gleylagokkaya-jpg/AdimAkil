using AdimAkil.Data;
using AdimAkil.Models;
using Microsoft.EntityFrameworkCore;

namespace AdimAkil.Repositories
{
    public class ReservationRepository : GenericRepository<Reservation>
    {
        public ReservationRepository(AppDbContext context) : base(context)
        {
        }

        private IQueryable<Reservation> WithDetails() => _dbSet.AsNoTracking()
            .Include(r => r.Car).ThenInclude(c => c!.Brand)
            .Include(r => r.Car).ThenInclude(c => c!.Category)
            .Include(r => r.PickupLocation)
            .Include(r => r.ReturnLocation)
            .Include(r => r.User);

        public List<Reservation> GetListWithDetails(ReservationStatus? status = null, string? q = null)
        {
            var query = WithDetails();
            if (status.HasValue) query = query.Where(r => r.Status == status);
            if (!string.IsNullOrWhiteSpace(q))
                query = query.Where(r => r.Code.Contains(q) || r.FullName.Contains(q) || r.Email.Contains(q));
            return query.OrderByDescending(r => r.CreatedAt).ToList();
        }

        public Reservation? GetDetail(int id) => WithDetails().FirstOrDefault(r => r.Id == id);

        public Reservation? GetByCode(string code) =>
            WithDetails().FirstOrDefault(r => r.Code == code);

        public Reservation? GetByCodeAndEmail(string code, string email)
        {
            code = code.Trim().ToUpperInvariant();
            email = email.Trim().ToLowerInvariant();
            return WithDetails().FirstOrDefault(r => r.Code == code && r.Email.ToLower() == email);
        }

        public List<Reservation> GetByUser(int userId, string email)
        {
            email = email.ToLowerInvariant();
            return WithDetails().Where(r => r.UserId == userId || r.Email.ToLower() == email)
                .OrderByDescending(r => r.PickupDate).ToList();
        }

        public List<Reservation> GetLatest(int take) =>
            WithDetails().OrderByDescending(r => r.CreatedAt).Take(take).ToList();

        public string GenerateUniqueCode()
        {
            var rnd = new Random();
            string code;
            do
            {
                code = "AA-" + DbSeeder.RandomCode(rnd);
            } while (_dbSet.Any(r => r.Code == code));
            return code;
        }

        public bool ChangeStatus(int id, ReservationStatus status)
        {
            var r = _dbSet.Find(id);
            if (r == null) return false;
            r.Status = status;
            _context.SaveChanges();
            return true;
        }

        public decimal TotalRevenue(DateTime? from = null)
        {
            var q = _dbSet.Where(r => r.Status != ReservationStatus.Cancelled);
            if (from.HasValue) q = q.Where(r => r.CreatedAt >= from);
            return q.Sum(r => (decimal?)r.TotalPrice) ?? 0;
        }

        public Dictionary<ReservationStatus, int> StatusCounts() =>
            _dbSet.GroupBy(r => r.Status).Select(g => new { g.Key, Count = g.Count() })
                  .ToList().ToDictionary(x => x.Key, x => x.Count);

        public List<(string Name, int Count)> TopCars(int take) =>
            WithDetails().Where(r => r.Status != ReservationStatus.Cancelled).ToList()
                .GroupBy(r => r.Car?.FullName ?? "-")
                .Select(g => (Name: g.Key, Count: g.Count()))
                .OrderByDescending(x => x.Count).Take(take).ToList();

        public List<(string City, int Count)> TopCities(int take) =>
            WithDetails().Where(r => r.Status != ReservationStatus.Cancelled).ToList()
                .GroupBy(r => r.PickupLocation?.City ?? "-")
                .Select(g => (City: g.Key, Count: g.Count()))
                .OrderByDescending(x => x.Count).Take(take).ToList();
    }
}
