using AdimAkil.Data;
using AdimAkil.Models;
using AdimAkil.Repositories.Criteria;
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

        public List<Reservation> Search(ReservationSearchCriteria f)
        {
            var query = WithDetails();
            if (f.Status.HasValue) query = query.Where(r => r.Status == f.Status);
            if (!string.IsNullOrWhiteSpace(f.Q))
            {
                var t = f.Q.Trim();
                var plateKey = Services.PlateHelper.Key(t);
                query = query.Where(r => r.Code.Contains(t) || r.FullName.Contains(t) || r.Email.Contains(t)
                                      || r.Phone.Contains(t)
                                      || (plateKey != "" && r.Car!.Plate.Replace(" ", "").Contains(plateKey)));
            }
            if (f.From.HasValue) query = query.Where(r => r.PickupDate >= f.From.Value);
            if (f.To.HasValue)
            {
                var to = f.To.Value.Date.AddDays(1);
                query = query.Where(r => r.PickupDate < to);
            }
            if (f.LocationId.HasValue && f.LocationId > 0)
                query = query.Where(r => r.PickupLocationId == f.LocationId || r.ReturnLocationId == f.LocationId);
            if (f.CarId.HasValue && f.CarId > 0) query = query.Where(r => r.CarId == f.CarId);

            query = f.Sort switch
            {
                "pickup" => query.OrderBy(r => r.PickupDate),
                "pickup_desc" => query.OrderByDescending(r => r.PickupDate),
                "total" => query.OrderByDescending(r => r.TotalPrice),
                _ => query.OrderByDescending(r => r.CreatedAt)
            };
            return query.ToList();
        }

        public List<Reservation> GetForReport(ReportCriteria f)
        {
            var query = WithDetails();
            if (f.Status.HasValue) query = query.Where(r => r.Status == f.Status);
            else if (!f.IncludeCancelled) query = query.Where(r => r.Status != ReservationStatus.Cancelled);
            if (f.From.HasValue) query = query.Where(r => r.PickupDate >= f.From.Value);
            if (f.To.HasValue)
            {
                var to = f.To.Value.Date.AddDays(1);
                query = query.Where(r => r.PickupDate < to);
            }
            if (f.LocationId.HasValue && f.LocationId > 0) query = query.Where(r => r.PickupLocationId == f.LocationId);
            if (f.CategoryId.HasValue && f.CategoryId > 0) query = query.Where(r => r.Car!.CategoryId == f.CategoryId);
            if (f.BrandId.HasValue && f.BrandId > 0) query = query.Where(r => r.Car!.BrandId == f.BrandId);
            return query.OrderBy(r => r.PickupDate).ToList();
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
            if (status == ReservationStatus.Completed)
            {
                var car = _context.Cars.Find(r.CarId);
                if (car != null) car.CurrentLocationId = r.ReturnLocationId;
            }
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
